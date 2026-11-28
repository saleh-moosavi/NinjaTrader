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
	[Gui.CategoryOrder("Display", 1)]
	[Gui.CategoryOrder("ATS Settings", 2)]
	[Gui.CategoryOrder("Trade Size Settings", 3)]
	
    public class ASM_ATS_TradeSize : Indicator
    {
        #region Display Switches
        [NinjaScriptProperty]
        [Display(Name = "Show ATS", Order = 1, GroupName = "Display")]
        public bool ShowATS { get; set; }

        [NinjaScriptProperty]
        [Display(Name = "Show Trade Size", Order = 2, GroupName = "Display")]
        public bool ShowTradeSize { get; set; }
        #endregion

        #region ATS Parameters
        [NinjaScriptProperty]
        [Range(0, 1000000)]
        [Display(Name = "High ATS Value", Order = 3, GroupName = "ATS Settings")]
        public int HighATS { get; set; }

        [NinjaScriptProperty]
        [Range(10, 100)]
        [Display(Name = "ATS Row Height (px)", Order = 4, GroupName = "ATS Settings")]
        public int AtsRowHeight { get; set; }

        [NinjaScriptProperty]
        [Range(1, 100)]
        [Display(Name = "ATS Font Size", Order = 5, GroupName = "ATS Settings")]
        public int AtsFontSize { get; set; }

        [NinjaScriptProperty]
        [Display(Name = "ATS Font Family", Order = 6, GroupName = "ATS Settings")]
        public string AtsFontFamily { get; set; }

        [XmlIgnore]
        [Display(Name = "ATS Text Color", Order = 7, GroupName = "ATS Settings")]
        public WpfBrush AtsTextColor { get; set; }

        [Browsable(false)]
        public string AtsTextColorSerializable
        {
            get { return Serialize.BrushToString(AtsTextColor); }
            set { AtsTextColor = Serialize.StringToBrush(value); }
        }

        [XmlIgnore]
        [Display(Name = "ATS High Text Color", Order = 8, GroupName = "ATS Settings")]
        public WpfBrush AtsHighTextColor { get; set; }

        [Browsable(false)]
        public string AtsHighTextColorSerializable
        {
            get { return Serialize.BrushToString(AtsHighTextColor); }
            set { AtsHighTextColor = Serialize.StringToBrush(value); }
        }

        [XmlIgnore]
        [Display(Name = "ATS Bar Background", Order = 9, GroupName = "ATS Settings")]
        public WpfBrush AtsBackgroundColor { get; set; }

        [Browsable(false)]
        public string AtsBackgroundColorSerializable
        {
            get { return Serialize.BrushToString(AtsBackgroundColor); }
            set { AtsBackgroundColor = Serialize.StringToBrush(value); }
        }

        [XmlIgnore]
        [Display(Name = "ATS High Background", Order = 10, GroupName = "ATS Settings")]
        public WpfBrush AtsHighBackgroundColor { get; set; }

        [Browsable(false)]
        public string AtsHighBackgroundColorSerializable
        {
            get { return Serialize.BrushToString(AtsHighBackgroundColor); }
            set { AtsHighBackgroundColor = Serialize.StringToBrush(value); }
        }

        [XmlIgnore]
        [Display(Name = "ATS Border Color", Order = 11, GroupName = "ATS Settings")]
        public WpfBrush AtsBorderColor { get; set; }

        [Browsable(false)]
        public string AtsBorderColorSerializable
        {
            get { return Serialize.BrushToString(AtsBorderColor); }
            set { AtsBorderColor = Serialize.StringToBrush(value); }
        }

        [NinjaScriptProperty]
        [Display(Name = "ATS Text Alignment", Order = 12, GroupName = "ATS Settings")]
        public WpfTextAlignment AtsAlignment { get; set; }
        #endregion

        #region Trade Size Parameters
        [NinjaScriptProperty]
        [Range(1, 1000000)]
        [Display(Name = "Min Trade Size (Filter)", Order = 13, GroupName = "Trade Size Settings")]
        public int MinTradeSize { get; set; }

        [NinjaScriptProperty]
        [Range(1, 1000000)]
        [Display(Name = "High Trade Size (Bold)", Order = 14, GroupName = "Trade Size Settings")]
        public int HighTradeSize { get; set; }

        [NinjaScriptProperty]
        [Range(1, 1000)]
        [Display(Name = "Max Labels Per Bar", Order = 15, GroupName = "Trade Size Settings")]
        public int MaxLabelsPerBar { get; set; }

        [NinjaScriptProperty]
        [Range(0, 500)]
        [Display(Name = "Vertical Offset (px)", Order = 16, GroupName = "Trade Size Settings")]
        public int TradeVerticalOffset { get; set; }

        [NinjaScriptProperty]
        [Range(-500, 500)]
        [Display(Name = "Horizontal Offset (px)", Order = 17, GroupName = "Trade Size Settings")]
        public int TradeHorizontalOffset { get; set; }

        [NinjaScriptProperty]
        [Range(0, 100)]
        [Display(Name = "Spacing Between Labels (px)", Order = 18, GroupName = "Trade Size Settings")]
        public int LabelSpacing { get; set; }

        [NinjaScriptProperty]
        [Range(1, 100)]
        [Display(Name = "Trade Size Font Size", Order = 19, GroupName = "Trade Size Settings")]
        public int TradeFontSize { get; set; }

        [NinjaScriptProperty]
        [Display(Name = "Trade Size Font Family", Order = 20, GroupName = "Trade Size Settings")]
        public string TradeFontFamily { get; set; }

        [NinjaScriptProperty]
        [Range(0, 20)]
        [Display(Name = "Label Padding (px)", Order = 21, GroupName = "Trade Size Settings")]
        public int LabelPadding { get; set; }

        [XmlIgnore]
        [Display(Name = "Bullish Text Color", Order = 22, GroupName = "Trade Size Settings")]
        public WpfBrush BullishTextColor { get; set; }

        [Browsable(false)]
        public string BullishTextColorSerializable
        {
            get { return Serialize.BrushToString(BullishTextColor); }
            set { BullishTextColor = Serialize.StringToBrush(value); }
        }

        [XmlIgnore]
        [Display(Name = "Bullish Background", Order = 23, GroupName = "Trade Size Settings")]
        public WpfBrush BullishBackgroundColor { get; set; }

        [Browsable(false)]
        public string BullishBackgroundColorSerializable
        {
            get { return Serialize.BrushToString(BullishBackgroundColor); }
            set { BullishBackgroundColor = Serialize.StringToBrush(value); }
        }

        [XmlIgnore]
        [Display(Name = "Bearish Text Color", Order = 24, GroupName = "Trade Size Settings")]
        public WpfBrush BearishTextColor { get; set; }

        [Browsable(false)]
        public string BearishTextColorSerializable
        {
            get { return Serialize.BrushToString(BearishTextColor); }
            set { BearishTextColor = Serialize.StringToBrush(value); }
        }

        [XmlIgnore]
        [Display(Name = "Bearish Background", Order = 25, GroupName = "Trade Size Settings")]
        public WpfBrush BearishBackgroundColor { get; set; }

        [Browsable(false)]
        public string BearishBackgroundColorSerializable
        {
            get { return Serialize.BrushToString(BearishBackgroundColor); }
            set { BearishBackgroundColor = Serialize.StringToBrush(value); }
        }

        [XmlIgnore]
        [Display(Name = "Trade Label Border Color", Order = 26, GroupName = "Trade Size Settings")]
        public WpfBrush TradeBorderColor { get; set; }
		
		[XmlIgnore]
[Display(Name = "High Trade Background", Order = 27, GroupName = "Trade Size Settings")]
public WpfBrush HighTradeBackgroundColor { get; set; }

[Browsable(false)]
public string HighTradeBackgroundColorSerializable
{
    get { return Serialize.BrushToString(HighTradeBackgroundColor); }
    set { HighTradeBackgroundColor = Serialize.StringToBrush(value); }
}

        [Browsable(false)]
        public string TradeBorderColorSerializable
        {
            get { return Serialize.BrushToString(TradeBorderColor); }
            set { TradeBorderColor = Serialize.StringToBrush(value); }
        }
        #endregion

        #region ATS Data Storage
        private class BarATSData
        {
            public double TotalVolume;
            public long TradeCount;
            public double ATS
            {
                get { return TradeCount > 0 ? TotalVolume / TradeCount : 0; }
            }
        }

        private readonly object atsLock = new object();
        private Dictionary<int, BarATSData> barATSData;
        #endregion

        #region Trade Size Data Storage
        private class TradeInfo
        {
            public double Price;
            public long Volume;
            public bool IsBuy;
        }

        private readonly object tradeLock = new object();
        private Dictionary<int, List<TradeInfo>> barTradeData;

        private double lastTradePrice = double.NaN;
        private bool lastTradeDirection;
        private bool hasLastTradeDirection;

        private const int BarsToKeep = 50000;
        #endregion

        #region ATS Render Cache
        private DXTextFormat cachedAtsFont;
        private DXBrush atsNormalBrush;
        private DXBrush atsHighBrush;
        private DXBrush atsNormalBgBrush;
        private DXBrush atsHighBgBrush;
        private DXBrush atsBorderBrush;

        private string cachedAtsFontFamily;
        private int cachedAtsFontSize = -1;

        private WpfColor cachedAtsNormalColor;
        private WpfColor cachedAtsHighColor;
        private WpfColor cachedAtsNormalBgColor;
        private WpfColor cachedAtsHighBgColor;
        private WpfColor cachedAtsBorderColor;

        private bool atsNormalColorInit;
        private bool atsHighColorInit;
        private bool atsNormalBgInit;
        private bool atsHighBgInit;
        private bool atsBorderInit;
        #endregion

        #region Trade Size Render Cache
        private DXTextFormat cachedTradeFont;
        private DXTextFormat cachedTradeFontBold;

        private DXBrush bullishTextBrush;
        private DXBrush bullishBgBrush;
        private DXBrush bearishTextBrush;
        private DXBrush bearishBgBrush;
        private DXBrush tradeBorderBrush;
		private DXBrush highTradeBgBrush;

        private string cachedTradeFontFamily;
        private int cachedTradeFontSize = -1;

        private WpfColor cachedBullishText;
        private WpfColor cachedBullishBg;
        private WpfColor cachedBearishText;
        private WpfColor cachedBearishBg;
        private WpfColor cachedTradeBorder;
		private WpfColor cachedHighTradeBg;

        private bool bullishTextInit;
        private bool bullishBgInit;
        private bool bearishTextInit;
        private bool bearishBgInit;
        private bool tradeBorderInit;
		private bool highTradeBgInit;
        #endregion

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
                MinTradeSize = 40;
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

        #region ATS Font / Brush Cache
        private void UpdateAtsFontCache()
        {
            if (cachedAtsFont == null || cachedAtsFontFamily != AtsFontFamily || cachedAtsFontSize != AtsFontSize)
            {
                if (cachedAtsFont != null) cachedAtsFont.Dispose();

                cachedAtsFont = new DXTextFormat(
                    NinjaTrader.Core.Globals.DirectWriteFactory,
                    AtsFontFamily,
                    AtsFontSize);
                cachedAtsFont.TextAlignment = GetDXAlignment(AtsAlignment);
                cachedAtsFont.ParagraphAlignment = SharpDX.DirectWrite.ParagraphAlignment.Center;

                cachedAtsFontFamily = AtsFontFamily;
                cachedAtsFontSize = AtsFontSize;
            }
            else if (cachedAtsFont.TextAlignment != GetDXAlignment(AtsAlignment))
            {
                cachedAtsFont.TextAlignment = GetDXAlignment(AtsAlignment);
            }
        }

        private SharpDX.DirectWrite.TextAlignment GetDXAlignment(WpfTextAlignment alignment)
        {
            switch (alignment)
            {
                case WpfTextAlignment.Left: return SharpDX.DirectWrite.TextAlignment.Leading;
                case WpfTextAlignment.Right: return SharpDX.DirectWrite.TextAlignment.Trailing;
                default: return SharpDX.DirectWrite.TextAlignment.Center;
            }
        }

        private void UpdateAtsBrushCache()
        {
            WpfColor normalColor = GetBrushColor(AtsTextColor, Colors.Cyan);
            WpfColor highColor = GetBrushColor(AtsHighTextColor, Colors.Black);
            WpfColor normalBg = GetBrushColor(AtsBackgroundColor, WpfColor.FromArgb(240, 30, 30, 30));
            WpfColor highBg = GetBrushColor(AtsHighBackgroundColor, WpfColor.FromArgb(255, 100, 149, 237));
            WpfColor borderCol = GetBrushColor(AtsBorderColor, WpfColor.FromArgb(255, 80, 80, 80));

            if (!atsNormalColorInit || !normalColor.Equals(cachedAtsNormalColor))
            {
                if (atsNormalBrush != null) atsNormalBrush.Dispose();
                atsNormalBrush = CreateBrush(normalColor);
                cachedAtsNormalColor = normalColor;
                atsNormalColorInit = true;
            }

            if (!atsHighColorInit || !highColor.Equals(cachedAtsHighColor))
            {
                if (atsHighBrush != null) atsHighBrush.Dispose();
                atsHighBrush = CreateBrush(highColor);
                cachedAtsHighColor = highColor;
                atsHighColorInit = true;
            }

            if (!atsNormalBgInit || !normalBg.Equals(cachedAtsNormalBgColor))
            {
                if (atsNormalBgBrush != null) atsNormalBgBrush.Dispose();
                atsNormalBgBrush = CreateBrush(normalBg);
                cachedAtsNormalBgColor = normalBg;
                atsNormalBgInit = true;
            }

            if (!atsHighBgInit || !highBg.Equals(cachedAtsHighBgColor))
            {
                if (atsHighBgBrush != null) atsHighBgBrush.Dispose();
                atsHighBgBrush = CreateBrush(highBg);
                cachedAtsHighBgColor = highBg;
                atsHighBgInit = true;
            }

            if (!atsBorderInit || !borderCol.Equals(cachedAtsBorderColor))
            {
                if (atsBorderBrush != null) atsBorderBrush.Dispose();
                atsBorderBrush = CreateBrush(borderCol);
                cachedAtsBorderColor = borderCol;
                atsBorderInit = true;
            }
        }
        #endregion

        #region Trade Size Font / Brush Cache
        private void UpdateTradeFontCache()
        {
            string family = string.IsNullOrWhiteSpace(TradeFontFamily) ? "Arial" : TradeFontFamily;

            if (cachedTradeFont == null || cachedTradeFontBold == null
                || cachedTradeFontFamily != family || cachedTradeFontSize != TradeFontSize)
            {
                if (cachedTradeFont != null) { cachedTradeFont.Dispose(); cachedTradeFont = null; }
                if (cachedTradeFontBold != null) { cachedTradeFontBold.Dispose(); cachedTradeFontBold = null; }

                cachedTradeFont = new DXTextFormat(
                    NinjaTrader.Core.Globals.DirectWriteFactory,
                    family,
                    (float)TradeFontSize);

                cachedTradeFont.TextAlignment = SharpDX.DirectWrite.TextAlignment.Center;
                cachedTradeFont.ParagraphAlignment = SharpDX.DirectWrite.ParagraphAlignment.Center;

                cachedTradeFontBold = new DXTextFormat(
                    NinjaTrader.Core.Globals.DirectWriteFactory,
                    family,
                    SharpDX.DirectWrite.FontWeight.Bold,
                    SharpDX.DirectWrite.FontStyle.Normal,
                    SharpDX.DirectWrite.FontStretch.Normal,
                    (float)TradeFontSize);

                cachedTradeFontBold.TextAlignment = SharpDX.DirectWrite.TextAlignment.Center;
                cachedTradeFontBold.ParagraphAlignment = SharpDX.DirectWrite.ParagraphAlignment.Center;

                cachedTradeFontFamily = family;
                cachedTradeFontSize = TradeFontSize;
            }
        }

        private void UpdateTradeBrushCache()
        {
            WpfColor bullText = GetBrushColor(BullishTextColor, Colors.White);
            WpfColor bullBg = GetBrushColor(BullishBackgroundColor, WpfColor.FromArgb(230, 0, 180, 0));
            WpfColor bearText = GetBrushColor(BearishTextColor, Colors.White);
            WpfColor bearBg = GetBrushColor(BearishBackgroundColor, WpfColor.FromArgb(230, 200, 0, 0));
            WpfColor borderCol = GetBrushColor(TradeBorderColor, WpfColor.FromArgb(255, 60, 60, 60));

            if (!bullishTextInit || !bullText.Equals(cachedBullishText))
            {
                if (bullishTextBrush != null) bullishTextBrush.Dispose();
                bullishTextBrush = CreateBrush(bullText);
                cachedBullishText = bullText;
                bullishTextInit = true;
            }

            if (!bullishBgInit || !bullBg.Equals(cachedBullishBg))
            {
                if (bullishBgBrush != null) bullishBgBrush.Dispose();
                bullishBgBrush = CreateBrush(bullBg);
                cachedBullishBg = bullBg;
                bullishBgInit = true;
            }

            if (!bearishTextInit || !bearText.Equals(cachedBearishText))
            {
                if (bearishTextBrush != null) bearishTextBrush.Dispose();
                bearishTextBrush = CreateBrush(bearText);
                cachedBearishText = bearText;
                bearishTextInit = true;
            }

            if (!bearishBgInit || !bearBg.Equals(cachedBearishBg))
            {
                if (bearishBgBrush != null) bearishBgBrush.Dispose();
                bearishBgBrush = CreateBrush(bearBg);
                cachedBearishBg = bearBg;
                bearishBgInit = true;
            }

            if (!tradeBorderInit || !borderCol.Equals(cachedTradeBorder))
            {
                if (tradeBorderBrush != null) tradeBorderBrush.Dispose();
                tradeBorderBrush = CreateBrush(borderCol);
                cachedTradeBorder = borderCol;
                tradeBorderInit = true;
            }
			
			WpfColor highTradeBg = GetBrushColor(HighTradeBackgroundColor, Colors.Gold);

if (!highTradeBgInit || !highTradeBg.Equals(cachedHighTradeBg))
{
    if (highTradeBgBrush != null) highTradeBgBrush.Dispose();
    highTradeBgBrush = CreateBrush(highTradeBg);
    cachedHighTradeBg = highTradeBg;
    highTradeBgInit = true;
}
			
        }
        #endregion

        #region Common Brush Helpers
        private DXBrush CreateBrush(WpfColor c)
        {
            return new DXBrush(
                RenderTarget,
                new Color4(c.R / 255f, c.G / 255f, c.B / 255f, c.A / 255f));
        }

        private WpfColor GetBrushColor(WpfBrush brush, WpfColor fallback)
        {
            WpfSolidColorBrush solid = brush as WpfSolidColorBrush;
            return solid != null ? solid.Color : fallback;
        }
        #endregion

        #region Render Target Cleanup
        public override void OnRenderTargetChanged()
        {
            DisposeAtsBrushes();
            DisposeTradeBrushes();

            atsNormalColorInit = false;
            atsHighColorInit = false;
            atsNormalBgInit = false;
            atsHighBgInit = false;
            atsBorderInit = false;

            bullishTextInit = false;
            bullishBgInit = false;
            bearishTextInit = false;
            bearishBgInit = false;
            tradeBorderInit = false;
			highTradeBgInit = false;

            base.OnRenderTargetChanged();
        }

        private void DisposeAtsBrushes()
        {
            if (atsNormalBrush != null) { atsNormalBrush.Dispose(); atsNormalBrush = null; }
            if (atsHighBrush != null) { atsHighBrush.Dispose(); atsHighBrush = null; }
            if (atsNormalBgBrush != null) { atsNormalBgBrush.Dispose(); atsNormalBgBrush = null; }
            if (atsHighBgBrush != null) { atsHighBgBrush.Dispose(); atsHighBgBrush = null; }
            if (atsBorderBrush != null) { atsBorderBrush.Dispose(); atsBorderBrush = null; }
        }

        private void DisposeTradeBrushes()
        {
            if (bullishTextBrush != null) { bullishTextBrush.Dispose(); bullishTextBrush = null; }
            if (bullishBgBrush != null) { bullishBgBrush.Dispose(); bullishBgBrush = null; }
            if (bearishTextBrush != null) { bearishTextBrush.Dispose(); bearishTextBrush = null; }
            if (bearishBgBrush != null) { bearishBgBrush.Dispose(); bearishBgBrush = null; }
            if (tradeBorderBrush != null) { tradeBorderBrush.Dispose(); tradeBorderBrush = null; }
			if (highTradeBgBrush != null) { highTradeBgBrush.Dispose(); highTradeBgBrush = null; }
        }

        private void DisposeAtsResources()
        {
            DisposeAtsBrushes();
            if (cachedAtsFont != null) { cachedAtsFont.Dispose(); cachedAtsFont = null; }
        }

        private void DisposeTradeResources()
        {
            DisposeTradeBrushes();
            if (cachedTradeFont != null) { cachedTradeFont.Dispose(); cachedTradeFont = null; }
            if (cachedTradeFontBold != null) { cachedTradeFontBold.Dispose(); cachedTradeFontBold = null; }
        }
        #endregion

        #region OnRender
        protected override void OnRender(ChartControl chartControl, ChartScale chartScale)
        {
            base.OnRender(chartControl, chartScale);

            if (RenderTarget == null || ChartBars == null || CurrentBar < 0)
                return;

            ChartPanel panel = ChartPanel;
            if (panel == null) return;

            int firstBar = ChartBars.FromIndex;
            int lastBar = Math.Min(ChartBars.ToIndex, CurrentBar);

            if (firstBar < 0 || lastBar < firstBar)
                return;

            // Render ATS bottom bar first (so trade labels can overlay if overlapping)
            if (ShowATS && barATSData != null)
                RenderATS(chartControl, chartScale, panel, firstBar, lastBar);

            // Render Trade Size labels on top
            if (ShowTradeSize && barTradeData != null)
                RenderTradeSize(chartControl, chartScale, panel, firstBar, lastBar);
        }

        private void RenderATS(ChartControl chartControl, ChartScale chartScale, ChartPanel panel, int firstBar, int lastBar)
        {
            UpdateAtsFontCache();
            UpdateAtsBrushCache();

            if (cachedAtsFont == null || atsNormalBrush == null || atsHighBrush == null
                || atsNormalBgBrush == null || atsHighBgBrush == null || atsBorderBrush == null)
                return;

            float panelLeft = panel.X;
            float panelRight = panel.X + panel.W - chartControl.Properties.BarMarginRight;
            float panelBottom = panel.Y + panel.H;
            float panelTop = panel.Y;

            float rowHeight = AtsRowHeight;
            float rowY = panelBottom - rowHeight;
            float rowBottom = panelBottom;

            if (rowY < panelTop) return;

            RectangleF bgRect = new RectangleF(panelLeft, rowY, panelRight - panelLeft, rowHeight);
            RenderTarget.FillRectangle(bgRect, atsNormalBgBrush);

            RenderTarget.DrawLine(
                new Vector2(panelLeft, rowY),
                new Vector2(panelRight, rowY),
                atsBorderBrush, 1f);

            lock (atsLock)
            {
                for (int i = firstBar; i <= lastBar; i++)
                {
                    double ats = 0;
                    bool hasData = false;

                    BarATSData data;
                    if (barATSData.TryGetValue(i, out data) && data.TradeCount > 0)
                    {
                        ats = data.ATS;
                        hasData = true;
                    }

                    float barX = chartControl.GetXByBarIndex(ChartBars, i);
                    if (barX < panelLeft - 30 || barX > panelRight + 30)
                        continue;

                    float cellWidth;
                    if (i < CurrentBar)
                    {
                        float nextX = chartControl.GetXByBarIndex(ChartBars, i + 1);
                        cellWidth = Math.Abs(nextX - barX);
                    }
                    else if (i > 0)
                    {
                        float prevX = chartControl.GetXByBarIndex(ChartBars, i - 1);
                        cellWidth = Math.Abs(barX - prevX);
                    }
                    else
                    {
                        cellWidth = 20f;
                    }

                    if (cellWidth < 15f) cellWidth = 15f;
                    if (cellWidth > 120f) cellWidth = 120f;

                    RectangleF cellRect = new RectangleF(barX - cellWidth / 2f, rowY, cellWidth, rowHeight);

                    bool isHigh = hasData && ats >= HighATS && ats > 0;
                    DXBrush fg = isHigh ? atsHighBrush : atsNormalBrush;
                    DXBrush bg = isHigh ? atsHighBgBrush : atsNormalBgBrush;

                    RenderTarget.FillRectangle(cellRect, bg);

                    RenderTarget.DrawLine(
                        new Vector2(cellRect.Right, rowY),
                        new Vector2(cellRect.Right, rowBottom),
                        atsBorderBrush, 0.5f);

                    string displayText = hasData ? ats.ToString("F2") : "N/A";

                    RenderTarget.DrawText(displayText, cachedAtsFont, cellRect, fg);
                }
            }
        }

        
		private void RenderTradeSize(ChartControl chartControl, ChartScale chartScale, ChartPanel panel, int firstBar, int lastBar)
{
    UpdateTradeFontCache();
    UpdateTradeBrushCache();

    if (cachedTradeFont == null || cachedTradeFontBold == null
        || bullishTextBrush == null || bullishBgBrush == null
        || bearishTextBrush == null || bearishBgBrush == null
        || tradeBorderBrush == null || highTradeBgBrush == null)
        return;

    float panelTop = panel.Y;
    float panelBottom = panel.Y + panel.H;
    float panelLeft = panel.X;
    float panelRight = panel.X + panel.W;

    float labelHeight = TradeFontSize + 6f + LabelPadding * 2f;
    float labelPadX = 3f + LabelPadding;

    Dictionary<int, List<TradeInfo>> visibleTrades = new Dictionary<int, List<TradeInfo>>();

    lock (tradeLock)
    {
        for (int i = firstBar; i <= lastBar; i++)
        {
            List<TradeInfo> source;
            if (barTradeData.TryGetValue(i, out source) && source.Count > 0)
                visibleTrades[i] = new List<TradeInfo>(source);
        }
    }

    foreach (KeyValuePair<int, List<TradeInfo>> entry in visibleTrades)
    {
        int barIndex = entry.Key;
        List<TradeInfo> displayTrades = entry.Value;

        float barX = chartControl.GetXByBarIndex(ChartBars, barIndex);
        if (barX < panelLeft - 200 || barX > panelRight + 200)
            continue;

        // تشخیص جهت کندل: صعودی اگر Close >= Open
        bool isBullishBar = Close.GetValueAt(barIndex) >= Open.GetValueAt(barIndex);

        double barHigh = High.GetValueAt(barIndex);
        double barLow = Low.GetValueAt(barIndex);
        float anchorHighY = chartScale.GetYByValue(barHigh);
        float anchorLowY = chartScale.GetYByValue(barLow);

        displayTrades.Sort((a, b) => b.Volume.CompareTo(a.Volume));

        // برای کندل صعودی: از بالا به سمت بالا بچین
        // برای کندل نزولی: از پایین به سمت پایین بچین
        float stackY = isBullishBar
            ? anchorHighY - TradeVerticalOffset
            : anchorLowY + TradeVerticalOffset;

        for (int k = 0; k < displayTrades.Count; k++)
        {
            TradeInfo trade = displayTrades[k];

            bool isHighTrade = trade.Volume >= HighTradeSize;
            DXBrush foreground = trade.IsBuy ? bullishTextBrush : bearishTextBrush;
            DXBrush background;
            if (isHighTrade)
                background = highTradeBgBrush;
            else
                background = trade.IsBuy ? bullishBgBrush : bearishBgBrush;
            DXTextFormat font = cachedTradeFont;

            string labelText = trade.Volume.ToString();
            float textWidth = MeasureTextWidth(labelText, font);
            float labelWidth = textWidth + labelPadX * 2f;

            float centerX = barX + TradeHorizontalOffset;
            float labelY;

            if (isBullishBar)
            {
                // برچسب بالای کندل: بالای stackY قرار می‌گیرد
                labelY = stackY - labelHeight;
                labelY = ClampY(labelY, labelHeight, panelTop, panelBottom);
                stackY = labelY - LabelSpacing;
            }
            else
            {
                // برچسب پایین کندل: از stackY به سمت پایین
                labelY = stackY;
                labelY = ClampY(labelY, labelHeight, panelTop, panelBottom);
                stackY = labelY + labelHeight + LabelSpacing;
            }

            centerX = ClampX(centerX, labelWidth, panelLeft, panelRight);

            RectangleF labelRect = new RectangleF(
                centerX - labelWidth / 2f,
                labelY,
                labelWidth,
                labelHeight);

            RenderTarget.FillRectangle(labelRect, background);
            RenderTarget.DrawRectangle(labelRect, tradeBorderBrush, 0.8f);
            RenderTarget.DrawText(labelText, font, labelRect, foreground);
        }
    }
}
		
        private float MeasureTextWidth(string text, DXTextFormat font)
        {
            using (TextLayout layout = new TextLayout(
                NinjaTrader.Core.Globals.DirectWriteFactory,
                text,
                font,
                1000f,
                1000f))
            {
                return layout.Metrics.Width;
            }
        }

        private float ClampY(float y, float height, float top, float bottom)
        {
            if (y < top) return top;
            if (y + height > bottom) return bottom - height;
            return y;
        }

        private float ClampX(float centerX, float width, float left, float right)
        {
            float halfWidth = width / 2f;
            if (centerX - halfWidth < left) return left + halfWidth;
            if (centerX + halfWidth > right) return right - halfWidth;
            return centerX;
        }
        #endregion
    }
}

#region NinjaScript generated code. Neither change nor remove.

namespace NinjaTrader.NinjaScript.Indicators
{
	public partial class Indicator : NinjaTrader.Gui.NinjaScript.IndicatorRenderBase
	{
		private ASM_ATS_TradeSize[] cacheASM_ATS_TradeSize;
		public ASM_ATS_TradeSize ASM_ATS_TradeSize(bool showATS, bool showTradeSize, int highATS, int atsRowHeight, int atsFontSize, string atsFontFamily, WpfTextAlignment atsAlignment, int minTradeSize, int highTradeSize, int maxLabelsPerBar, int tradeVerticalOffset, int tradeHorizontalOffset, int labelSpacing, int tradeFontSize, string tradeFontFamily, int labelPadding)
		{
			return ASM_ATS_TradeSize(Input, showATS, showTradeSize, highATS, atsRowHeight, atsFontSize, atsFontFamily, atsAlignment, minTradeSize, highTradeSize, maxLabelsPerBar, tradeVerticalOffset, tradeHorizontalOffset, labelSpacing, tradeFontSize, tradeFontFamily, labelPadding);
		}

		public ASM_ATS_TradeSize ASM_ATS_TradeSize(ISeries<double> input, bool showATS, bool showTradeSize, int highATS, int atsRowHeight, int atsFontSize, string atsFontFamily, WpfTextAlignment atsAlignment, int minTradeSize, int highTradeSize, int maxLabelsPerBar, int tradeVerticalOffset, int tradeHorizontalOffset, int labelSpacing, int tradeFontSize, string tradeFontFamily, int labelPadding)
		{
			if (cacheASM_ATS_TradeSize != null)
				for (int idx = 0; idx < cacheASM_ATS_TradeSize.Length; idx++)
					if (cacheASM_ATS_TradeSize[idx] != null && cacheASM_ATS_TradeSize[idx].ShowATS == showATS && cacheASM_ATS_TradeSize[idx].ShowTradeSize == showTradeSize && cacheASM_ATS_TradeSize[idx].HighATS == highATS && cacheASM_ATS_TradeSize[idx].AtsRowHeight == atsRowHeight && cacheASM_ATS_TradeSize[idx].AtsFontSize == atsFontSize && cacheASM_ATS_TradeSize[idx].AtsFontFamily == atsFontFamily && cacheASM_ATS_TradeSize[idx].AtsAlignment == atsAlignment && cacheASM_ATS_TradeSize[idx].MinTradeSize == minTradeSize && cacheASM_ATS_TradeSize[idx].HighTradeSize == highTradeSize && cacheASM_ATS_TradeSize[idx].MaxLabelsPerBar == maxLabelsPerBar && cacheASM_ATS_TradeSize[idx].TradeVerticalOffset == tradeVerticalOffset && cacheASM_ATS_TradeSize[idx].TradeHorizontalOffset == tradeHorizontalOffset && cacheASM_ATS_TradeSize[idx].LabelSpacing == labelSpacing && cacheASM_ATS_TradeSize[idx].TradeFontSize == tradeFontSize && cacheASM_ATS_TradeSize[idx].TradeFontFamily == tradeFontFamily && cacheASM_ATS_TradeSize[idx].LabelPadding == labelPadding && cacheASM_ATS_TradeSize[idx].EqualsInput(input))
						return cacheASM_ATS_TradeSize[idx];
			return CacheIndicator<ASM_ATS_TradeSize>(new ASM_ATS_TradeSize(){ ShowATS = showATS, ShowTradeSize = showTradeSize, HighATS = highATS, AtsRowHeight = atsRowHeight, AtsFontSize = atsFontSize, AtsFontFamily = atsFontFamily, AtsAlignment = atsAlignment, MinTradeSize = minTradeSize, HighTradeSize = highTradeSize, MaxLabelsPerBar = maxLabelsPerBar, TradeVerticalOffset = tradeVerticalOffset, TradeHorizontalOffset = tradeHorizontalOffset, LabelSpacing = labelSpacing, TradeFontSize = tradeFontSize, TradeFontFamily = tradeFontFamily, LabelPadding = labelPadding }, input, ref cacheASM_ATS_TradeSize);
		}
	}
}

namespace NinjaTrader.NinjaScript.MarketAnalyzerColumns
{
	public partial class MarketAnalyzerColumn : MarketAnalyzerColumnBase
	{
		public Indicators.ASM_ATS_TradeSize ASM_ATS_TradeSize(bool showATS, bool showTradeSize, int highATS, int atsRowHeight, int atsFontSize, string atsFontFamily, WpfTextAlignment atsAlignment, int minTradeSize, int highTradeSize, int maxLabelsPerBar, int tradeVerticalOffset, int tradeHorizontalOffset, int labelSpacing, int tradeFontSize, string tradeFontFamily, int labelPadding)
		{
			return indicator.ASM_ATS_TradeSize(Input, showATS, showTradeSize, highATS, atsRowHeight, atsFontSize, atsFontFamily, atsAlignment, minTradeSize, highTradeSize, maxLabelsPerBar, tradeVerticalOffset, tradeHorizontalOffset, labelSpacing, tradeFontSize, tradeFontFamily, labelPadding);
		}

		public Indicators.ASM_ATS_TradeSize ASM_ATS_TradeSize(ISeries<double> input , bool showATS, bool showTradeSize, int highATS, int atsRowHeight, int atsFontSize, string atsFontFamily, WpfTextAlignment atsAlignment, int minTradeSize, int highTradeSize, int maxLabelsPerBar, int tradeVerticalOffset, int tradeHorizontalOffset, int labelSpacing, int tradeFontSize, string tradeFontFamily, int labelPadding)
		{
			return indicator.ASM_ATS_TradeSize(input, showATS, showTradeSize, highATS, atsRowHeight, atsFontSize, atsFontFamily, atsAlignment, minTradeSize, highTradeSize, maxLabelsPerBar, tradeVerticalOffset, tradeHorizontalOffset, labelSpacing, tradeFontSize, tradeFontFamily, labelPadding);
		}
	}
}

namespace NinjaTrader.NinjaScript.Strategies
{
	public partial class Strategy : NinjaTrader.Gui.NinjaScript.StrategyRenderBase
	{
		public Indicators.ASM_ATS_TradeSize ASM_ATS_TradeSize(bool showATS, bool showTradeSize, int highATS, int atsRowHeight, int atsFontSize, string atsFontFamily, WpfTextAlignment atsAlignment, int minTradeSize, int highTradeSize, int maxLabelsPerBar, int tradeVerticalOffset, int tradeHorizontalOffset, int labelSpacing, int tradeFontSize, string tradeFontFamily, int labelPadding)
		{
			return indicator.ASM_ATS_TradeSize(Input, showATS, showTradeSize, highATS, atsRowHeight, atsFontSize, atsFontFamily, atsAlignment, minTradeSize, highTradeSize, maxLabelsPerBar, tradeVerticalOffset, tradeHorizontalOffset, labelSpacing, tradeFontSize, tradeFontFamily, labelPadding);
		}

		public Indicators.ASM_ATS_TradeSize ASM_ATS_TradeSize(ISeries<double> input , bool showATS, bool showTradeSize, int highATS, int atsRowHeight, int atsFontSize, string atsFontFamily, WpfTextAlignment atsAlignment, int minTradeSize, int highTradeSize, int maxLabelsPerBar, int tradeVerticalOffset, int tradeHorizontalOffset, int labelSpacing, int tradeFontSize, string tradeFontFamily, int labelPadding)
		{
			return indicator.ASM_ATS_TradeSize(input, showATS, showTradeSize, highATS, atsRowHeight, atsFontSize, atsFontFamily, atsAlignment, minTradeSize, highTradeSize, maxLabelsPerBar, tradeVerticalOffset, tradeHorizontalOffset, labelSpacing, tradeFontSize, tradeFontFamily, labelPadding);
		}
	}
}

#endregion
