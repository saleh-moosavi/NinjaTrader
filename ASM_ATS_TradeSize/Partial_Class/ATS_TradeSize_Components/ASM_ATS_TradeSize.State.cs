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
       #region State
        protected override void OnStateChange()
        {
            if (State == State.SetDefaults)
            {
                Description = "Combined ATS Calculator and Trade Size display.";
                Name = "ASM_ATS_TradeSize";
                Calculate = Calculate.OnEachTick;

                IsOverlay = true;
                DisplayInDataBox = false;
                DrawOnPricePanel = true;
                PaintPriceMarkers = false;

                // Display switches
                ShowATS = true;
                ShowTradeSize = true;

                // ATS defaults
                HighATS = 3;
                AtsRowHeight = 22;
                AtsFontSize = 12;
                AtsFontFamily = "Arial";
                AtsTextColor = Brushes.White;
                AtsHighTextColor = Brushes.White;
                AtsBackgroundColor = Brushes.Black;
                AtsHighBackgroundColor = Brushes.Crimson;
                AtsBorderColor = Brushes.White;
                AtsAlignment = WpfTextAlignment.Center;

                // Trade Size defaults
                MinTradeSize = 80;
                HighTradeSize = 1000;
                MaxLabelsPerBar = 5;
                TradeVerticalOffset = 10;
                TradeHorizontalOffset = 0;
                LabelSpacing = 1;
                TradeFontSize = 12;
                TradeFontFamily = "Arial";
                LabelPadding = 2;
                BullishTextColor = Brushes.White;
                BullishBackgroundColor = Brushes.SeaGreen;
                BearishTextColor = Brushes.White;
                BearishBackgroundColor = Brushes.Crimson;
                TradeBorderColor = Brushes.Transparent;
				HighTradeBackgroundColor = Brushes.Indigo;
            }
            else if (State == State.DataLoaded)
            {
                barATSData = new Dictionary<int, BarATSData>();
                barTradeData = new Dictionary<int, List<TradeInfo>>();

                lastTradePrice = double.NaN;
                lastTradeDirection = false;
                hasLastTradeDirection = false;

                // Reset ATS cache
                cachedAtsFont = null;
                cachedAtsFontFamily = null;
                cachedAtsFontSize = -1;
                atsNormalColorInit = false;
                atsHighColorInit = false;
                atsNormalBgInit = false;
                atsHighBgInit = false;
                atsBorderInit = false;

                // Reset Trade Size cache
                cachedTradeFont = null;
                cachedTradeFontBold = null;
                cachedTradeFontFamily = null;
                cachedTradeFontSize = -1;
                bullishTextInit = false;
                bullishBgInit = false;
                bearishTextInit = false;
                bearishBgInit = false;
                tradeBorderInit = false;
            }
            else if (State == State.Terminated)
            {
                DisposeAtsResources();
                DisposeTradeResources();

                if (barATSData != null)
                {
                    lock (atsLock) barATSData.Clear();
                    barATSData = null;
                }

                if (barTradeData != null)
                {
                    lock (tradeLock) barTradeData.Clear();
                    barTradeData = null;
                }
            }
        }
        #endregion

        #region Bar cleanup
        protected override void OnBarUpdate()
        {
            if (barTradeData == null || CurrentBar < BarsToKeep)
                return;

            int cutoff = CurrentBar - BarsToKeep;

            lock (tradeLock)
            {
                if (barTradeData.Count == 0)
                    return;

                List<int> removeKeys = null;
                foreach (int key in barTradeData.Keys)
                {
                    if (key < cutoff)
                    {
                        if (removeKeys == null) removeKeys = new List<int>();
                        removeKeys.Add(key);
                    }
                }

                if (removeKeys != null)
                {
                    foreach (int key in removeKeys)
                        barTradeData.Remove(key);
                }
            }
        }
        #endregion

    }
}

