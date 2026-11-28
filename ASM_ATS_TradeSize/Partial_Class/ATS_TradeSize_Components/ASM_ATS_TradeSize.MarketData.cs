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
using WpfTextAlignment = System.Windows.TextAlignment;
#endregion

namespace NinjaTrader.NinjaScript.Indicators
{
    public partial class ASM_ATS_TradeSize
    {
       #region Market Data
        protected override void OnMarketData(MarketDataEventArgs e)
        {
            if (e.MarketDataType != MarketDataType.Last)
                return;

            if (CurrentBar < 0)
                return;

            // ---- ATS accumulation ----
            if (ShowATS && barATSData != null)
            {
                lock (atsLock)
                {
                    BarATSData data;
                    if (!barATSData.TryGetValue(CurrentBar, out data))
                    {
                        data = new BarATSData();
                        barATSData[CurrentBar] = data;
                    }
                    data.TotalVolume += e.Volume;
                    data.TradeCount++;
                }
            }

            // ---- Trade Size accumulation ----
            if (ShowTradeSize && barTradeData != null)
            {
                bool isBuy = ClassifyTrade(e);
                lastTradePrice = e.Price;

                if (e.Volume >= MinTradeSize)
                {
                    lock (tradeLock)
                    {
                        List<TradeInfo> trades;
                        if (!barTradeData.TryGetValue(CurrentBar, out trades))
                        {
                            trades = new List<TradeInfo>(MaxLabelsPerBar);
                            barTradeData[CurrentBar] = trades;
                        }

                        TradeInfo newTrade = new TradeInfo
                        {
                            Price = e.Price,
                            Volume = e.Volume,
                            IsBuy = isBuy
                        };

                        if (trades.Count < MaxLabelsPerBar)
                        {
                            trades.Add(newTrade);
                        }
                        else
                        {
                            int smallestIndex = 0;
                            for (int i = 1; i < trades.Count; i++)
                            {
                                if (trades[i].Volume < trades[smallestIndex].Volume)
                                    smallestIndex = i;
                            }
                            if (newTrade.Volume > trades[smallestIndex].Volume)
                                trades[smallestIndex] = newTrade;
                        }
                    }
                }
            }
        }

        private bool ClassifyTrade(MarketDataEventArgs e)
        {
            if (e.Ask > 0 && e.Price >= e.Ask)
            {
                lastTradeDirection = true;
                hasLastTradeDirection = true;
                return true;
            }

            if (e.Bid > 0 && e.Price <= e.Bid)
            {
                lastTradeDirection = false;
                hasLastTradeDirection = true;
                return false;
            }

            if (!double.IsNaN(lastTradePrice))
            {
                if (e.Price > lastTradePrice)
                {
                    lastTradeDirection = true;
                    hasLastTradeDirection = true;
                }
                else if (e.Price < lastTradePrice)
                {
                    lastTradeDirection = false;
                    hasLastTradeDirection = true;
                }
            }

            if (!hasLastTradeDirection && e.Bid > 0 && e.Ask > e.Bid)
            {
                lastTradeDirection = e.Price >= (e.Bid + e.Ask) / 2.0;
                hasLastTradeDirection = true;
            }

            return hasLastTradeDirection && lastTradeDirection;
        }
        #endregion

    }
}
