#region Using declarations
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Xml.Serialization;
using System.Windows.Media;

using NinjaTrader.Gui;
using NinjaTrader.Gui.Chart;
using NinjaTrader.Gui.Tools;
using NinjaTrader.NinjaScript;
using NinjaTrader.Data;

using SharpDX;
using SharpDX.Direct2D1;
using SharpDX.DirectWrite;

using WpfBrush = System.Windows.Media.Brush;
using WpfColor = System.Windows.Media.Color;
using WpfSolidColorBrush = System.Windows.Media.SolidColorBrush;
using DXBrush = SharpDX.Direct2D1.SolidColorBrush;
using DXTextFormat = SharpDX.DirectWrite.TextFormat;
#endregion

namespace NinjaTrader.NinjaScript.Indicators
{
    public partial class ASM_FootPrint
    {
        #region Market Data
        protected override void OnMarketData(MarketDataEventArgs e)
        {
            if (e.MarketDataType != MarketDataType.Last) return;
            if (CurrentBar < 0) return;
            if (!ShowFootprint || barFootprintData == null) return;

            bool isBuy = ClassifyTrade(e);
            lastTradePrice = e.Price;

            double tickPrice = Instrument.MasterInstrument.RoundToTickSize(e.Price);

            lock (dataLock)
            {
                Dictionary<double, TickVolume> tickDict;
                if (!barFootprintData.TryGetValue(CurrentBar, out tickDict))
                {
                    tickDict = new Dictionary<double, TickVolume>();
                    barFootprintData[CurrentBar] = tickDict;
                }

                TickVolume tv;
                if (!tickDict.TryGetValue(tickPrice, out tv)) { tv = new TickVolume(); tickDict[tickPrice] = tv; }

                if (isBuy) tv.BuyVolume += (long)e.Volume;
                else       tv.SellVolume += (long)e.Volume;

                BarSummary summary;
                if (!barSummaryData.TryGetValue(CurrentBar, out summary)) { summary = new BarSummary(); barSummaryData[CurrentBar] = summary; }

                summary.TotalVolume += (long)e.Volume;
                if (isBuy) summary.Delta += (long)e.Volume;
                else       summary.Delta -= (long)e.Volume;

                if (ShowAbsorption || ShowSweep || ShowExhaustion || ShowStackedImbalance)
                    RecalculateSignals(CurrentBar, tickDict);
            }
        }

        private bool ClassifyTrade(MarketDataEventArgs e)
        {
            if (e.Ask > 0 && e.Price >= e.Ask) { lastTradeDirection = true;  hasLastTradeDirection = true; return true; }
            if (e.Bid > 0 && e.Price <= e.Bid) { lastTradeDirection = false; hasLastTradeDirection = true; return false; }

            if (!double.IsNaN(lastTradePrice))
            {
                if (e.Price > lastTradePrice)      { lastTradeDirection = true;  hasLastTradeDirection = true; }
                else if (e.Price < lastTradePrice) { lastTradeDirection = false; hasLastTradeDirection = true; }
            }
            if (!hasLastTradeDirection && e.Bid > 0 && e.Ask > e.Bid)
            {
                lastTradeDirection = e.Price >= (e.Bid + e.Ask) / 2.0;
                hasLastTradeDirection = true;
            }
            return hasLastTradeDirection && lastTradeDirection;
        }

        // =====================================================================
        //  Master signal recalculation: Absorption + Sweep + Exhaustion + Stacked Imb
        // =====================================================================
        private void RecalculateSignals(int barIdx, Dictionary<double, TickVolume> tickDict)
{
    if (tickDict == null || tickDict.Count == 0)
    {
        barSignalsData[barIdx] = new Dictionary<double, TickSignals>();
        return;
    }

    double tickSize = Instrument.MasterInstrument.TickSize;
    double closePrice = Close.GetValueAt(barIdx);

    Dictionary<double, TickSignals> signals = new Dictionary<double, TickSignals>();
    List<double> sorted = new List<double>(tickDict.Keys);
    sorted.Sort();

    // -----------------------------------------------------------------
    // 1) ABSORPTION
    // -----------------------------------------------------------------
    if (ShowAbsorption)
    {
        double pct = AbsorptionPercent / 100.0;
        int depth = AbsorptionDepth;
        long minVol = AbsorptionMinVolume;

        foreach (KeyValuePair<double, TickVolume> kv in tickDict)
        {
            double price = kv.Key;

            double priceAbove = Instrument.MasterInstrument.RoundToTickSize(price + tickSize);
            long bidHere = kv.Value.SellVolume;
            long askAbove = 0;
            TickVolume tvA;
            if (tickDict.TryGetValue(priceAbove, out tvA)) askAbove = tvA.BuyVolume;

            bool bidImb = (askAbove == 0 && bidHere > 0)
                       || (askAbove > 0 && (double)bidHere / askAbove >= 1.0 + pct);
            int depthBid = (int)Math.Floor((closePrice - price) / tickSize);

            double priceBelow = Instrument.MasterInstrument.RoundToTickSize(price - tickSize);
            long askHere = kv.Value.BuyVolume;
            long bidBelow = 0;
            TickVolume tvB;
            if (tickDict.TryGetValue(priceBelow, out tvB)) bidBelow = tvB.SellVolume;

            bool askImb = (bidBelow == 0 && askHere > 0)
                       || (bidBelow > 0 && (double)askHere / bidBelow >= 1.0 + pct);
            int depthAsk = (int)Math.Floor((price - closePrice) / tickSize);

            if (bidImb && bidHere >= minVol && depthBid >= depth) EnsureSignal(signals, price).BidAbsorbed = true;
            if (askImb && askHere >= minVol && depthAsk >= depth) EnsureSignal(signals, price).AskAbsorbed = true;
        }
    }

    // -----------------------------------------------------------------
    // 2) SWEEP
    // -----------------------------------------------------------------
    if (ShowSweep)
    {
        long thresh = SweepLowVolumeThreshold;
        int minRun = SweepMinConsecutiveLevels;

        int runStart = -1;
        int runLen = 0;
        for (int i = 0; i < sorted.Count; i++)
        {
            double price = sorted[i];
            bool adjacent = false;
            if (i > 0) adjacent = Math.Abs((price - sorted[i - 1]) - tickSize) < tickSize * 0.1;
            if (!adjacent) { runStart = -1; runLen = 0; }

            TickVolume tv = tickDict[price];
            if (tv.BuyVolume <= thresh)
            {
                if (runStart < 0) runStart = i;
                runLen++;
                if (runLen >= minRun)
                {
                    for (int k = runStart; k <= i; k++)
                        EnsureSignal(signals, sorted[k]).AskSwept = true;
                }
            }
            else { runStart = -1; runLen = 0; }
        }

        runStart = -1; runLen = 0;
        for (int i = 0; i < sorted.Count; i++)
        {
            double price = sorted[i];
            bool adjacent = false;
            if (i > 0) adjacent = Math.Abs((price - sorted[i - 1]) - tickSize) < tickSize * 0.1;
            if (!adjacent) { runStart = -1; runLen = 0; }

            TickVolume tv = tickDict[price];
            if (tv.SellVolume <= thresh)
            {
                if (runStart < 0) runStart = i;
                runLen++;
                if (runLen >= minRun)
                {
                    for (int k = runStart; k <= i; k++)
                        EnsureSignal(signals, sorted[k]).BidSwept = true;
                }
            }
            else { runStart = -1; runLen = 0; }
        }
    }

    // -----------------------------------------------------------------
    // 3) EXHAUSTION
    // -----------------------------------------------------------------
    if (ShowExhaustion)
    {
        long thresh = ExhaustionVolumeThreshold;
        int range = ExhaustionRangeTicks;
        bool isGreen = Close.GetValueAt(barIdx) >= Open.GetValueAt(barIdx);
        double lowPrice = Low.GetValueAt(barIdx);
        double highPrice = High.GetValueAt(barIdx);

        foreach (KeyValuePair<double, TickVolume> kv in tickDict)
        {
            double price = kv.Key;
            if (isGreen)
            {
                if (price <= lowPrice + range * tickSize + tickSize * 0.5)
                {
                    if (kv.Value.SellVolume < thresh)
                        EnsureSignal(signals, price).BidExhausted = true;
                }
            }
            else
            {
                if (price >= highPrice - range * tickSize - tickSize * 0.5)
                {
                    if (kv.Value.BuyVolume < thresh)
                        EnsureSignal(signals, price).AskExhausted = true;
                }
            }
        }
    }

    // -----------------------------------------------------------------
    // 4) STACKED IMBALANCE
    // -----------------------------------------------------------------
    if (ShowStackedImbalance)
    {
        double ratio = StackedImbalanceRatio;
        int minRun = StackedImbalanceMinLevels;

        Dictionary<double, bool> bidFlag = new Dictionary<double, bool>();
        Dictionary<double, bool> askFlag = new Dictionary<double, bool>();

        foreach (double price in sorted)
        {
            TickVolume tv = tickDict[price];

            double priceAbove = Instrument.MasterInstrument.RoundToTickSize(price + tickSize);
            TickVolume tvAbove;
            long askAbove = (tickDict.TryGetValue(priceAbove, out tvAbove)) ? tvAbove.BuyVolume : 0;
            bool bidImb = (askAbove == 0 && tv.SellVolume > 0)
                       || (askAbove > 0 && tv.SellVolume >= ratio * askAbove);
            bidFlag[price] = bidImb;

            double priceBelow = Instrument.MasterInstrument.RoundToTickSize(price - tickSize);
            TickVolume tvBelow;
            long bidBelow = (tickDict.TryGetValue(priceBelow, out tvBelow)) ? tvBelow.SellVolume : 0;
            bool askImb = (bidBelow == 0 && tv.BuyVolume > 0)
                       || (bidBelow > 0 && tv.BuyVolume >= ratio * bidBelow);
            askFlag[price] = askImb;
        }

        int bidRunStart = -1, bidRun = 0;
        int askRunStart = -1, askRun = 0;

        for (int i = 0; i < sorted.Count; i++)
        {
            double price = sorted[i];
            bool adjacent = false;
            if (i > 0) adjacent = Math.Abs((price - sorted[i - 1]) - tickSize) < tickSize * 0.1;

            if (!adjacent) { bidRunStart = -1; bidRun = 0; askRunStart = -1; askRun = 0; }

            if (bidFlag[price])
            {
                if (bidRunStart < 0) bidRunStart = i;
                bidRun++;
                if (bidRun >= minRun)
                    for (int k = bidRunStart; k <= i; k++)
                        EnsureSignal(signals, sorted[k]).BidStackedImbalance = true;
            }
            else { bidRunStart = -1; bidRun = 0; }

            if (askFlag[price])
            {
                if (askRunStart < 0) askRunStart = i;
                askRun++;
                if (askRun >= minRun)
                    for (int k = askRunStart; k <= i; k++)
                        EnsureSignal(signals, sorted[k]).AskStackedImbalance = true;
            }
            else { askRunStart = -1; askRun = 0; }
        }
    }

    barSignalsData[barIdx] = signals;
}
private TickSignals EnsureSignal(Dictionary<double, TickSignals> dict, double price)
{
    TickSignals s;
    if (!dict.TryGetValue(price, out s))
    {
        s = new TickSignals();
        dict[price] = s;
    }
    return s;
}
		
		
                   #endregion
    }
}
