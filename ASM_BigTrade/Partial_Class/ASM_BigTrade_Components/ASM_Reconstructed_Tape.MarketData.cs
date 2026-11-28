#region Using declarations
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text;
using System.Windows.Media;
using System.Xml.Serialization;
using NinjaTrader.Cbi;
using NinjaTrader.Data;
using NinjaTrader.Gui;
using NinjaTrader.Gui.Chart;
using NinjaTrader.Gui.Tools;
using NinjaTrader.NinjaScript;
using NinjaTrader.NinjaScript.DrawingTools;
#endregion

namespace NinjaTrader.NinjaScript.Indicators
{
    public partial class ASM_Reconstructed_Tape : Indicator
    {

        protected override void OnMarketData(MarketDataEventArgs e)
        {
            if (e == null) return;

            if (UseSeparateBboProvider && bbo != null)
            {
                if (e.MarketDataType == MarketDataType.Bid)
                {
                    bbo.SetBid(e.Price);
                    return;
                }
                if (e.MarketDataType == MarketDataType.Ask)
                {
                    bbo.SetAsk(e.Price);
                    return;
                }
            }

            if (e.MarketDataType != MarketDataType.Last) return;
            if (e.Volume <= 0 || e.Price <= 0) return;
			CapturePendingPriceMovement(e.Price);

            if (windowOpen &&
                (e.Time - windowEndTime).TotalMilliseconds > SubsecAggregationThreshold)
            {
                CloseWindow();
				CapturePendingPriceMovement(e.Price);
            }

            totalPrints++;

            if (EnableDebugPrint && totalPrints % 1000 == 0)
                Print("Prints=" + totalPrints + " | P=" + e.Price + " V=" + e.Volume +
                      " Bid=" + e.Bid + " Ask=" + e.Ask);

            ProcessPrint(e);
        }

        private void ClassifyPrint(double price, double eventBid, double eventAsk,
                                   out int side, out int location)
        {
            double tol = TickSize > 0 ? TickSize * 1.0e-6 : 0.0;

            bool useBbo = UseSeparateBboProvider && bbo != null
                          && bbo.HasTwoSidedQuote && !bbo.IsCrossed
                          && bbo.Bid > 0 && bbo.Ask > 0;

            double bid = useBbo ? bbo.Bid : eventBid;
            double ask = useBbo ? bbo.Ask : eventAsk;
            if (bid <= 0) bid = eventBid;
            if (ask <= 0) ask = eventAsk;

            bool twoSided = bid > 0 && ask > 0 && ask >= bid;

            if (ask > 0 && price >= ask - tol)
            {
                side = TapeConstCopy.Side_Buy;
                location = TapeConstCopy.Loc_AtAsk;
                return;
            }

            if (bid > 0 && price <= bid + tol)
            {
                side = TapeConstCopy.Side_Sell;
                location = TapeConstCopy.Loc_AtBid;
                return;
            }

            if (twoSided && price > bid + tol && price < ask - tol)
            {
                location = TapeConstCopy.Loc_IntraSpread;
                side = UseUpDownTickRuleForIntraspread
                    ? ApplyUpDownTickRule(price)
                    : lastTradeSide;
                return;
            }

            location = TapeConstCopy.Loc_Unknown;
            side = ApplyUpDownTickRule(price);
        }

        private int ApplyUpDownTickRule(double price)
        {
            if (lastTradePrice <= 0)
                return lastTradeSide;

            double tol = TickSize > 0 ? TickSize * 1.0e-6 : 0.0;

            if (price > lastTradePrice + tol) return TapeConstCopy.Side_Buy;
            if (price < lastTradePrice - tol) return TapeConstCopy.Side_Sell;
            return lastTradeSide;
        }

        private void ProcessPrint(MarketDataEventArgs e)
        {
            int side, location;
            ClassifyPrint(e.Price, e.Bid, e.Ask, out side, out location);

            long signedVol = side == TapeConstCopy.Side_Buy ? +e.Volume
                           : side == TapeConstCopy.Side_Sell ? -e.Volume
                           : 0;
            cumulativeDelta += signedVol;

            if (TapeMode == TapeConstCopy.Tape_Raw)
            {
                EmitTrade(e.Time, e.Price, e.Volume, side, 1, location);
                UpdateTickState(e.Price, side);
                return;
            }

            if (!windowOpen)
            {
                OpenWindow(e, side, location);
                UpdateTickState(e.Price, side);
                return;
            }

            bool sameDirection = side == TapeConstCopy.Side_Unknown || side == windowSide;

            bool locationCompatible = true;
            if (TapeMode == TapeConstCopy.Tape_Hybrid)
            {
                if (windowLocation != TapeConstCopy.Loc_Unknown
                    && location != TapeConstCopy.Loc_Unknown
                    && windowLocation != location)
                {
                    locationCompatible = false;
                }
            }

            if (sameDirection && locationCompatible)
            {
                MergeIntoWindow(e, location);
                UpdateTickState(e.Price, side);
                return;
            }

            CloseWindow();
			CapturePendingPriceMovement(e.Price);
            OpenWindow(e, side, location);
            UpdateTickState(e.Price, side);
        }

        private void OpenWindow(MarketDataEventArgs e, int side, int location)
        {
            windowOpen = true;
            windowStartTime = e.Time;
            windowEndTime = e.Time;
            windowNotional = e.Price * e.Volume;
            windowVolume = e.Volume;
            windowFills = 1;
            windowSide = side;
            windowLocation = location;
        }

        private void MergeIntoWindow(MarketDataEventArgs e, int location)
        {
            windowNotional += e.Price * e.Volume;
            windowVolume += e.Volume;
            windowFills++;
            windowEndTime = e.Time;

            if (windowLocation != location)
            {
                if (windowLocation == TapeConstCopy.Loc_Unknown)
                    windowLocation = location;
                else if (location != TapeConstCopy.Loc_Unknown)
                    windowLocation = TapeConstCopy.Loc_Mixed;
            }
        }

        private void CloseWindow()
        {
            if (!windowOpen) return;

            if (windowVolume > 0)
            {
                double avg = windowNotional / windowVolume;
                EmitTrade(windowStartTime, avg, windowVolume, windowSide,
                          windowFills, windowLocation);
            }

            windowOpen = false;
        }

        private void EmitTrade(DateTime start, double price, long size, int side, int fills, int location)
        {
            bool isBig = BigTradeSize > 0 && size >= BigTradeSize;
            bool isSplit = fills > 1;

            if (!DebugBypassFilters && !PassesFilters(size, location, isBig, isSplit))
                return;

            tradeIndex++;
            var trade = new StrMarkedTradeCopy
            {
                Index = tradeIndex,
                Time = start,
                Price = price,
                Size = size,
                Side = side,
                NumOfFills = fills,
                Location = location,
                IsBigTrade = isBig,
                CumulativeDeltaAtTrade = cumulativeDelta
            };
			int tradeListIndex = markedTrades.Count;

            markedTrades.Add(trade);
			if (isBig && ShowBigTradePriceMovement)
{
    pendingMovementTradeIndex = tradeListIndex;
}
            DrawMarkedTrade(trade);
            PruneOldLabels();

            if (EnableDebugPrint)
                Print("EMIT #" + trade.Index + " P=" + price.ToString("0.##", CultureInfo.InvariantCulture) +
                      " V=" + size + " SF=" + fills + " Side=" + side + " Loc=" + location +
                      " Big=" + isBig + " CD=" + cumulativeDelta);
        }

        private bool PassesFilters(long size, int location, bool isBig, bool isSplit)
        {
            switch (FilteringBySideMode)
            {
                case TapeConstCopy.Side_AtBid:
                    if (location != TapeConstCopy.Loc_AtBid) return false;
                    break;
                case TapeConstCopy.Side_AtAsk:
                    if (location != TapeConstCopy.Loc_AtAsk) return false;
                    break;
                case TapeConstCopy.Side_IntraSpread:
                    if (location != TapeConstCopy.Loc_IntraSpread) return false;
                    break;
            }

            switch (FilteringMode)
            {
                case TapeConstCopy.Filter_GE:
                    if (size < FilterSize) return false;
                    break;
                case TapeConstCopy.Filter_LE:
                    if (size > FilterSize) return false;
                    break;
                case TapeConstCopy.Filter_Between:
                    long low = Math.Min(FilterSizeMin, FilterSizeMax);
                    long high = Math.Max(FilterSizeMin, FilterSizeMax);
                    if (size < low || size > high) return false;
                    break;
            }

            if (ShowOnlyBigTrades && !isBig) return false;
            if (RequireSplitFills && !isSplit) return false;

            return true;
        }

        private void UpdateTickState(double price, int side)
        {
            lastTradePrice = price;

            if (side != TapeConstCopy.Side_Unknown)
                lastTradeSide = side;
        }
		
		private void CapturePendingPriceMovement(double destinationPrice)
{
    if (pendingMovementTradeIndex < 0)
        return;

    if (pendingMovementTradeIndex >= markedTrades.Count)
    {
        pendingMovementTradeIndex = -1;
        return;
    }

    if (TickSize <= 0 || destinationPrice <= 0)
        return;

    StrMarkedTradeCopy trade =
        markedTrades[pendingMovementTradeIndex];

    double movement =
        (destinationPrice - trade.Price) / TickSize;

    trade.PriceMovementTicks =
        (int)Math.Round(
            movement,
            MidpointRounding.AwayFromZero
        );

    trade.HasPriceMovement = true;

    // ذخیره نسخه جدید ساختار در لیست
    markedTrades[pendingMovementTradeIndex] = trade;

    // به‌روزرسانی همان نوشته قبلی
    DrawMarkedTrade(trade, false);

    // پایان محاسبه این Big Trade
    pendingMovementTradeIndex = -1;

    if (EnableDebugPrint)
    {
        Print(
            "BIG TRADE MOVEMENT | Index=" + trade.Index +
            " | Origin=" + trade.Price +
            " | Destination=" + destinationPrice +
            " | Ticks=" + trade.PriceMovementTicks
        );
    }
}

    }
}
