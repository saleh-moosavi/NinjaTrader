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
    [Gui.CategoryOrder("Display", 1)]
    [Gui.CategoryOrder("Footprint Settings", 2)]
    [Gui.CategoryOrder("Summary Settings", 3)]
    [Gui.CategoryOrder("Volume Cluster", 4)]
    [Gui.CategoryOrder("Absorption", 5)]
    [Gui.CategoryOrder("Sweep", 6)]
    [Gui.CategoryOrder("Exhaustion", 7)]
    [Gui.CategoryOrder("Stacked Imbalance", 8)]
    [Gui.CategoryOrder("Colors", 9)]
    public class ASM_FootPrint : Indicator
    {
        #region Display
        [NinjaScriptProperty]
        [Display(Name = "Show Footprint", Order = 1, GroupName = "Display")]
        public bool ShowFootprint { get; set; }

        [NinjaScriptProperty]
        [Range(0.1, 5.0)]
        [Display(Name = "Bar Width Ratio", Order = 2, GroupName = "Display")]
        public double BarWidthRatio { get; set; }

        [NinjaScriptProperty]
        [Range(1, 100)]
        [Display(Name = "Hide Text Below Bar Spacing (px)", Order = 3, GroupName = "Display")]
        public int HideBelowBarSpacing { get; set; }
        #endregion

        #region Footprint Settings
        [NinjaScriptProperty]
        [Range(1, 100)]
        [Display(Name = "Footprint Font Size", Order = 1, GroupName = "Footprint Settings")]
        public int FontSize { get; set; }

        [NinjaScriptProperty]
        [Display(Name = "Footprint Font Family", Order = 2, GroupName = "Footprint Settings")]
        public string FontFamily { get; set; }

        [NinjaScriptProperty]
        [Range(0, 20)]
        [Display(Name = "Candle Horizontal Gap (px)", Order = 3, GroupName = "Footprint Settings")]
        public int CandleHorizontalGap { get; set; }

        [NinjaScriptProperty]
        [Range(0.1, 10.0)]
        [Display(Name = "Border Width", Order = 4, GroupName = "Footprint Settings")]
        public float BorderWidth { get; set; }

        [NinjaScriptProperty]
        [Range(0, 20)]
        [Display(Name = "Combine Ticks Above", Order = 5, GroupName = "Footprint Settings")]
        public int CombineTicksAbove { get; set; }
        #endregion

        #region Summary Settings
        [NinjaScriptProperty]
        [Range(1, 100)]
        [Display(Name = "Summary Font Size", Order = 1, GroupName = "Summary Settings")]
        public int SummaryFontSize { get; set; }

        [NinjaScriptProperty]
        [Display(Name = "Summary Font Family", Order = 2, GroupName = "Summary Settings")]
        public string SummaryFontFamily { get; set; }

        [NinjaScriptProperty]
        [Range(-200, 200)]
        [Display(Name = "Summary Vertical Offset (px)", Order = 3, GroupName = "Summary Settings")]
        public int SummaryVerticalOffset { get; set; }

        [NinjaScriptProperty]
        [Range(1.0, 5.0)]
        [Display(Name = "Hide Summary Below Bar Spacing Ratio", Order = 4, GroupName = "Summary Settings")]
        public double HideSummaryBelowBarSpacingRatio { get; set; }
        #endregion

        #region Volume Clusters
        [NinjaScriptProperty][Range(0, 1000000000)]
        [Display(Name = "Cluster 1 Threshold", Order = 1, GroupName = "Volume Cluster")]
        public long Cluster1Threshold { get; set; }
        [XmlIgnore][Display(Name = "Cluster 1 Color", Order = 2, GroupName = "Volume Cluster")]
        public WpfBrush Cluster1Color { get; set; }
        [Browsable(false)] public string Cluster1ColorSerializable
        { get { return Serialize.BrushToString(Cluster1Color); } set { Cluster1Color = Serialize.StringToBrush(value); } }
        [PropertyEditor("NinjaTrader.Gui.Tools.TimeEditorKey")][NinjaScriptProperty]
        [Display(Name = "Cluster 1 Start Time", Order = 3, GroupName = "Volume Cluster")]
        public DateTime Cluster1StartTime { get; set; }
        [PropertyEditor("NinjaTrader.Gui.Tools.TimeEditorKey")][NinjaScriptProperty]
        [Display(Name = "Cluster 1 End Time", Order = 4, GroupName = "Volume Cluster")]
        public DateTime Cluster1EndTime { get; set; }

        [NinjaScriptProperty][Range(0, 1000000000)]
        [Display(Name = "Cluster 2 Threshold", Order = 5, GroupName = "Volume Cluster")]
        public long Cluster2Threshold { get; set; }
        [XmlIgnore][Display(Name = "Cluster 2 Color", Order = 6, GroupName = "Volume Cluster")]
        public WpfBrush Cluster2Color { get; set; }
        [Browsable(false)] public string Cluster2ColorSerializable
        { get { return Serialize.BrushToString(Cluster2Color); } set { Cluster2Color = Serialize.StringToBrush(value); } }
        [PropertyEditor("NinjaTrader.Gui.Tools.TimeEditorKey")][NinjaScriptProperty]
        [Display(Name = "Cluster 2 Start Time", Order = 7, GroupName = "Volume Cluster")]
        public DateTime Cluster2StartTime { get; set; }
        [PropertyEditor("NinjaTrader.Gui.Tools.TimeEditorKey")][NinjaScriptProperty]
        [Display(Name = "Cluster 2 End Time", Order = 8, GroupName = "Volume Cluster")]
        public DateTime Cluster2EndTime { get; set; }

        [NinjaScriptProperty][Range(0, 1000000000)]
        [Display(Name = "Cluster 3 Threshold", Order = 9, GroupName = "Volume Cluster")]
        public long Cluster3Threshold { get; set; }
        [XmlIgnore][Display(Name = "Cluster 3 Color", Order = 10, GroupName = "Volume Cluster")]
        public WpfBrush Cluster3Color { get; set; }
        [Browsable(false)] public string Cluster3ColorSerializable
        { get { return Serialize.BrushToString(Cluster3Color); } set { Cluster3Color = Serialize.StringToBrush(value); } }
        [PropertyEditor("NinjaTrader.Gui.Tools.TimeEditorKey")][NinjaScriptProperty]
        [Display(Name = "Cluster 3 Start Time", Order = 11, GroupName = "Volume Cluster")]
        public DateTime Cluster3StartTime { get; set; }
        [PropertyEditor("NinjaTrader.Gui.Tools.TimeEditorKey")][NinjaScriptProperty]
        [Display(Name = "Cluster 3 End Time", Order = 12, GroupName = "Volume Cluster")]
        public DateTime Cluster3EndTime { get; set; }

        [NinjaScriptProperty][Range(0, 1000000000)]
        [Display(Name = "Cluster 4 Threshold", Order = 13, GroupName = "Volume Cluster")]
        public long Cluster4Threshold { get; set; }
        [XmlIgnore][Display(Name = "Cluster 4 Color", Order = 14, GroupName = "Volume Cluster")]
        public WpfBrush Cluster4Color { get; set; }
        [Browsable(false)] public string Cluster4ColorSerializable
        { get { return Serialize.BrushToString(Cluster4Color); } set { Cluster4Color = Serialize.StringToBrush(value); } }
        [PropertyEditor("NinjaTrader.Gui.Tools.TimeEditorKey")][NinjaScriptProperty]
        [Display(Name = "Cluster 4 Start Time", Order = 15, GroupName = "Volume Cluster")]
        public DateTime Cluster4StartTime { get; set; }
        [PropertyEditor("NinjaTrader.Gui.Tools.TimeEditorKey")][NinjaScriptProperty]
        [Display(Name = "Cluster 4 End Time", Order = 16, GroupName = "Volume Cluster")]
        public DateTime Cluster4EndTime { get; set; }

        [NinjaScriptProperty][Range(0, 1000000000)]
        [Display(Name = "Cluster 5 Threshold", Order = 17, GroupName = "Volume Cluster")]
        public long Cluster5Threshold { get; set; }
        [XmlIgnore][Display(Name = "Cluster 5 Color", Order = 18, GroupName = "Volume Cluster")]
        public WpfBrush Cluster5Color { get; set; }
        [Browsable(false)] public string Cluster5ColorSerializable
        { get { return Serialize.BrushToString(Cluster5Color); } set { Cluster5Color = Serialize.StringToBrush(value); } }
        [PropertyEditor("NinjaTrader.Gui.Tools.TimeEditorKey")][NinjaScriptProperty]
        [Display(Name = "Cluster 5 Start Time", Order = 19, GroupName = "Volume Cluster")]
        public DateTime Cluster5StartTime { get; set; }
        [PropertyEditor("NinjaTrader.Gui.Tools.TimeEditorKey")][NinjaScriptProperty]
        [Display(Name = "Cluster 5 End Time", Order = 20, GroupName = "Volume Cluster")]
        public DateTime Cluster5EndTime { get; set; }

        [NinjaScriptProperty]
        [Display(Name = "Automatic RVOL Mode", Order = 21, GroupName = "Volume Cluster")]
        public bool UseAutoClusters { get; set; }

        [NinjaScriptProperty]
        [Range(0.01, 100.0)]
        [Display(Name = "RVOL Minimum (Auto Mode)", Order = 22, GroupName = "Volume Cluster")]
        public double AutoClusterRvolThreshold { get; set; }

        [XmlIgnore][Display(Name = "RVOL Cluster Background Color", Order = 23, GroupName = "Volume Cluster")]
        public WpfBrush AutoClusterBackgroundColor { get; set; }
        [Browsable(false)] public string AutoClusterBackgroundColorSerializable
        { get { return Serialize.BrushToString(AutoClusterBackgroundColor); } set { AutoClusterBackgroundColor = Serialize.StringToBrush(value); } }

        [NinjaScriptProperty]
        [Range(1, 200)]
        [Display(Name = "Previous Candles for RVOL", Order = 24, GroupName = "Volume Cluster")]
        public int RvolAveragePeriod { get; set; }
        #endregion

        #region Absorption Settings
        [NinjaScriptProperty]
        [Display(Name = "Show Absorption", Order = 1, GroupName = "Absorption")]
        public bool ShowAbsorption { get; set; }

        [NinjaScriptProperty][Range(0.1, 100000.0)]
        [Display(Name = "Absorption %", Order = 2, GroupName = "Absorption")]
        public double AbsorptionPercent { get; set; }

        [NinjaScriptProperty][Range(0, 20)]
        [Display(Name = "Absorption Depth (ticks)", Order = 3, GroupName = "Absorption")]
        public int AbsorptionDepth { get; set; }

        [NinjaScriptProperty][Range(0, 1000000000)]
        [Display(Name = "Absorption Min Volume", Order = 4, GroupName = "Absorption")]
        public long AbsorptionMinVolume { get; set; }

        [NinjaScriptProperty][Range(0.5, 20.0)]
        [Display(Name = "Absorption Border Width", Order = 5, GroupName = "Absorption")]
        public float AbsorptionBorderWidth { get; set; }

        [XmlIgnore][Display(Name = "Absorption Border Color", Order = 6, GroupName = "Absorption")]
        public WpfBrush AbsorptionBorderColor { get; set; }
        [Browsable(false)] public string AbsorptionBorderColorSerializable
        { get { return Serialize.BrushToString(AbsorptionBorderColor); } set { AbsorptionBorderColor = Serialize.StringToBrush(value); } }

        [XmlIgnore][Display(Name = "Absorption Background", Order = 7, GroupName = "Absorption")]
        public WpfBrush AbsorptionBackgroundColor { get; set; }
        [Browsable(false)] public string AbsorptionBackgroundColorSerializable
        { get { return Serialize.BrushToString(AbsorptionBackgroundColor); } set { AbsorptionBackgroundColor = Serialize.StringToBrush(value); } }
        #endregion



        #region Sweep Settings
        [NinjaScriptProperty]
        [Display(Name = "Show Sweep", Order = 1, GroupName = "Sweep")]
        public bool ShowSweep { get; set; }

        [NinjaScriptProperty][Range(0, 1000000000)]
        [Display(Name = "Sweep Low Volume Threshold", Order = 2, GroupName = "Sweep")]
        public long SweepLowVolumeThreshold { get; set; }

        [NinjaScriptProperty][Range(1, 50)]
        [Display(Name = "Sweep Min Consecutive Levels", Order = 3, GroupName = "Sweep")]
        public int SweepMinConsecutiveLevels { get; set; }

        [NinjaScriptProperty][Browsable(false)]
        [Range(0.5, 20.0)]
        [Display(Name = "Sweep Border Width", Order = 4, GroupName = "Sweep")]
        public float SweepBorderWidth { get; set; }

        [Browsable(false)]
        [XmlIgnore][Display(Name = "Sweep Border Color", Order = 5, GroupName = "Sweep")]
        public WpfBrush SweepBorderColor { get; set; }
        [Browsable(false)] public string SweepBorderColorSerializable
        { get { return Serialize.BrushToString(SweepBorderColor); } set { SweepBorderColor = Serialize.StringToBrush(value); } }

        [XmlIgnore][Display(Name = "Sweep Text Color", Order = 6, GroupName = "Sweep")]
        public WpfBrush SweepTextColor { get; set; }
        [Browsable(false)] public string SweepTextColorSerializable
        { get { return Serialize.BrushToString(SweepTextColor); } set { SweepTextColor = Serialize.StringToBrush(value); } }
        #endregion

        #region Exhaustion Settings
        [NinjaScriptProperty]
        [Display(Name = "Show Exhaustion", Order = 1, GroupName = "Exhaustion")]
        public bool ShowExhaustion { get; set; }
        [Browsable(false)]
        

        [NinjaScriptProperty][Range(0, 1000000000)]
        [Display(Name = "Exhaustion Volume Threshold", Order = 2, GroupName = "Exhaustion")]
        public long ExhaustionVolumeThreshold { get; set; }
        [Browsable(false)]
        

        [NinjaScriptProperty][Range(0, 50)]
        [Display(Name = "Exhaustion Range (ticks from extreme)", Order = 3, GroupName = "Exhaustion")]
        public int ExhaustionRangeTicks { get; set; }
        [Browsable(false)]
        

        [Range(0.5, 20.0)]
        [Display(Name = "Exhaustion Border Width", Order = 4, GroupName = "Exhaustion")]
        public float ExhaustionBorderWidth { get; set; }
        [Browsable(false)]
        

        [XmlIgnore][Display(Name = "Exhaustion Border Color", Order = 5, GroupName = "Exhaustion")]
        public WpfBrush ExhaustionBorderColor { get; set; }
        [Browsable(false)] public string ExhaustionBorderColorSerializable
        { get { return Serialize.BrushToString(ExhaustionBorderColor); } set { ExhaustionBorderColor = Serialize.StringToBrush(value); } }

        [XmlIgnore][Display(Name = "Exhaustion Text Color", Order = 6, GroupName = "Exhaustion")]
        public WpfBrush ExhaustionTextColor { get; set; }
        [Browsable(false)] public string ExhaustionTextColorSerializable
        { get { return Serialize.BrushToString(ExhaustionTextColor); } set { ExhaustionTextColor = Serialize.StringToBrush(value); } }

        [NinjaScriptProperty]
        [Range(0.0, 20.0)]
        [Display(Name = "Allowed Extension (ticks)", Order = 7, GroupName = "Exhaustion")]
        public double ExhaustionAllowedExtensionTicks { get; set; }
        #endregion

        #region Stacked Imbalance Settings
        [NinjaScriptProperty]
        [Display(Name = "Show Stacked Imbalance", Order = 1, GroupName = "Stacked Imbalance")]
        public bool ShowStackedImbalance { get; set; }

        [NinjaScriptProperty][Range(1.0, 100.0)]
        [Display(Name = "Imbalance Ratio (e.g. 4.0 = 4x)", Order = 2, GroupName = "Stacked Imbalance")]
        public double StackedImbalanceRatio { get; set; }

        [NinjaScriptProperty][Range(1, 50)]
        [Display(Name = "Stacked Min Consecutive Levels", Order = 3, GroupName = "Stacked Imbalance")]
        public int StackedImbalanceMinLevels { get; set; }

        [NinjaScriptProperty][Range(0.5, 20.0)]
        [Display(Name = "Stacked Imbalance Border Width", Order = 4, GroupName = "Stacked Imbalance")]
        public float StackedImbalanceBorderWidth { get; set; }

        [XmlIgnore][Display(Name = "Stacked Bid Border Color", Order = 5, GroupName = "Stacked Imbalance")]
        public WpfBrush StackedBidBorderColor { get; set; }
        [Browsable(false)] public string StackedBidBorderColorSerializable
        { get { return Serialize.BrushToString(StackedBidBorderColor); } set { StackedBidBorderColor = Serialize.StringToBrush(value); } }

        [XmlIgnore][Display(Name = "Stacked Bid Text Color", Order = 6, GroupName = "Stacked Imbalance")]
        public WpfBrush StackedBidTextColor { get; set; }
        [Browsable(false)] public string StackedBidTextColorSerializable
        { get { return Serialize.BrushToString(StackedBidTextColor); } set { StackedBidTextColor = Serialize.StringToBrush(value); } }

        [XmlIgnore][Display(Name = "Stacked Ask Border Color", Order = 7, GroupName = "Stacked Imbalance")]
        public WpfBrush StackedAskBorderColor { get; set; }
        [Browsable(false)] public string StackedAskBorderColorSerializable
        { get { return Serialize.BrushToString(StackedAskBorderColor); } set { StackedAskBorderColor = Serialize.StringToBrush(value); } }

        [XmlIgnore][Display(Name = "Stacked Ask Text Color", Order = 8, GroupName = "Stacked Imbalance")]
        public WpfBrush StackedAskTextColor { get; set; }
        [Browsable(false)] public string StackedAskTextColorSerializable
        { get { return Serialize.BrushToString(StackedAskTextColor); } set { StackedAskTextColor = Serialize.StringToBrush(value); } }
        #endregion

        #region Colors
        [XmlIgnore][Display(Name = "Buy Text Color", Order = 1, GroupName = "Colors")]
        public WpfBrush BuyTextColor { get; set; }
        [Browsable(false)] public string BuyTextColorSerializable
        { get { return Serialize.BrushToString(BuyTextColor); } set { BuyTextColor = Serialize.StringToBrush(value); } }

        [XmlIgnore][Display(Name = "Buy Background", Order = 2, GroupName = "Colors")]
        public WpfBrush BuyBackgroundColor { get; set; }
        [Browsable(false)] public string BuyBackgroundColorSerializable
        { get { return Serialize.BrushToString(BuyBackgroundColor); } set { BuyBackgroundColor = Serialize.StringToBrush(value); } }

        [XmlIgnore][Display(Name = "Sell Text Color", Order = 3, GroupName = "Colors")]
        public WpfBrush SellTextColor { get; set; }
        [Browsable(false)] public string SellTextColorSerializable
        { get { return Serialize.BrushToString(SellTextColor); } set { SellTextColor = Serialize.StringToBrush(value); } }

        [XmlIgnore][Display(Name = "Sell Background", Order = 4, GroupName = "Colors")]
        public WpfBrush SellBackgroundColor { get; set; }
        [Browsable(false)] public string SellBackgroundColorSerializable
        { get { return Serialize.BrushToString(SellBackgroundColor); } set { SellBackgroundColor = Serialize.StringToBrush(value); } }

        [XmlIgnore][Display(Name = "Border Color", Order = 5, GroupName = "Colors")]
        public WpfBrush BorderColor { get; set; }
        [Browsable(false)] public string BorderColorSerializable
        { get { return Serialize.BrushToString(BorderColor); } set { BorderColor = Serialize.StringToBrush(value); } }

        [XmlIgnore][Display(Name = "Volume Text Color", Order = 6, GroupName = "Colors")]
        public WpfBrush VolumeTextColor { get; set; }
        [Browsable(false)] public string VolumeTextColorSerializable
        { get { return Serialize.BrushToString(VolumeTextColor); } set { VolumeTextColor = Serialize.StringToBrush(value); } }

        [XmlIgnore][Display(Name = "Delta Positive Color", Order = 7, GroupName = "Colors")]
        public WpfBrush DeltaPositiveColor { get; set; }
        [Browsable(false)] public string DeltaPositiveColorSerializable
        { get { return Serialize.BrushToString(DeltaPositiveColor); } set { DeltaPositiveColor = Serialize.StringToBrush(value); } }

        [XmlIgnore][Display(Name = "Delta Negative Color", Order = 8, GroupName = "Colors")]
        public WpfBrush DeltaNegativeColor { get; set; }
        [Browsable(false)] public string DeltaNegativeColorSerializable
        { get { return Serialize.BrushToString(DeltaNegativeColor); } set { DeltaNegativeColor = Serialize.StringToBrush(value); } }

        [XmlIgnore][Display(Name = "Delta Zero Color", Order = 9, GroupName = "Colors")]
        public WpfBrush DeltaZeroColor { get; set; }
        [Browsable(false)] public string DeltaZeroColorSerializable
        { get { return Serialize.BrushToString(DeltaZeroColor); } set { DeltaZeroColor = Serialize.StringToBrush(value); } }
        #endregion

        #region Data Storage
        private class TickVolume
        {
            public long BuyVolume;
            public long SellVolume;
        }

        private class BarSummary
        {
            public long TotalVolume;
            public long Delta;
            public long BuyVolume;
            public long SellVolume;
            public bool BuyerExhausted;
            public bool SellerExhausted;
        }

        // Extended: now holds all per-level signals
        private class TickSignals
        {
            // Absorption
            public bool BidAbsorbed;
            public bool AskAbsorbed;
            // Sweep
            public bool BidSwept;
            public bool AskSwept;
            // Stacked Imbalance
            public bool BidStackedImbalance;
            public bool AskStackedImbalance;
        }

        private readonly object dataLock = new object();
        private Dictionary<int, Dictionary<double, TickVolume>> barFootprintData;
        private Dictionary<int, BarSummary> barSummaryData;
        private Dictionary<int, Dictionary<double, TickSignals>> barSignalsData;

        private double lastTradePrice = double.NaN;
        private bool lastTradeDirection;
        private bool hasLastTradeDirection;

        private const int BarsToKeep = 50000;
        #endregion

        #region Render Cache
        private DXTextFormat cachedFont;
        private DXTextFormat cachedSummaryFont;

        private DXBrush buyTextBrush, buyBgBrush, sellTextBrush, sellBgBrush, borderBrush;
        private DXBrush volumeTextBrush;
        private DXBrush deltaPositiveBrush, deltaNegativeBrush, deltaZeroBrush;

        private DXBrush cluster1Brush, cluster2Brush, cluster3Brush, cluster4Brush, cluster5Brush;
        private DXBrush autoClusterBrush;
        private WpfColor cachedAutoClusterColor;
        private bool autoClusterInit;

        private DXBrush absorptionBorderBrush, absorptionBgBrush;
        private DXBrush sweepBorderBrush, sweepBgBrush;
        private DXBrush exhaustionBorderBrush, exhaustionBgBrush;
        private DXBrush stackedBidBorderBrush, stackedBidBgBrush;
        private DXBrush stackedAskBorderBrush, stackedAskBgBrush;

        private DXBrush fadedBorderBrush;
        private float cachedFadedBorderAlpha = -1f;
        private WpfColor cachedFadedBorderColor;

        private DXBrush fadedAbsorptionBorderBrush;
        private float cachedFadedAbsorptionAlpha = -1f;
        private WpfColor cachedFadedAbsorptionColor;

        private DXBrush fadedSweepBorderBrush;
        private float cachedFadedSweepAlpha = -1f;
        private WpfColor cachedFadedSweepColor;

        private DXBrush fadedExhaustionBorderBrush;
        private float cachedFadedExhaustionAlpha = -1f;
        private WpfColor cachedFadedExhaustionColor;

        private DXBrush fadedStackedBidBorderBrush;
        private float cachedFadedStackedBidAlpha = -1f;
        private WpfColor cachedFadedStackedBidColor;

        private DXBrush fadedStackedAskBorderBrush;
        private float cachedFadedStackedAskAlpha = -1f;
        private WpfColor cachedFadedStackedAskColor;

        private string cachedFontFamily;
        private int cachedFontSize = -1;
        private string cachedSummaryFontFamily;
        private int cachedSummaryFontSize = -1;

        private WpfColor cachedBuyText, cachedBuyBg, cachedSellText, cachedSellBg, cachedBorder;
        private WpfColor cachedVolumeText, cachedDeltaPositive, cachedDeltaNegative, cachedDeltaZero;
        private WpfColor cachedCluster1Color, cachedCluster2Color, cachedCluster3Color;
        private WpfColor cachedCluster4Color, cachedCluster5Color;
        private WpfColor cachedAbsorptionBorder, cachedAbsorptionBg;
        private WpfColor cachedSweepBorder, cachedSweepBg;
        private WpfColor cachedExhaustionBorder, cachedExhaustionBg;
        private WpfColor cachedStackedBidBorder, cachedStackedBidBg;
        private WpfColor cachedStackedAskBorder, cachedStackedAskBg;

        private bool buyTextInit, buyBgInit, sellTextInit, sellBgInit, borderInit;
        private bool volumeTextInit, deltaPositiveInit, deltaNegativeInit, deltaZeroInit;
        private bool cluster1Init, cluster2Init, cluster3Init, cluster4Init, cluster5Init;
        private bool absorptionBorderInit, absorptionBgInit, absorptionBgHasAlpha;
        private bool sweepBorderInit, sweepBgInit, sweepBgHasAlpha;
        private bool exhaustionBorderInit, exhaustionBgInit, exhaustionBgHasAlpha;
        private bool stackedBidBorderInit, stackedBidBgInit, stackedBidBgHasAlpha;
        private bool stackedAskBorderInit, stackedAskBgInit, stackedAskBgHasAlpha;
        #endregion

        #region State
        protected override void OnStateChange()
        {
            if (State == State.SetDefaults)
            {
                Description = "Footprint indicator with Absorption, RVOL clusters, Sweep, Exhaustion, Stacked Imbalance.";
                Name = "ASM_FootPrint";
                Calculate = Calculate.OnEachTick;
                IsOverlay = true;
                DisplayInDataBox = false;
                DrawOnPricePanel = true;
                PaintPriceMarkers = false;

                ShowFootprint = true;
                BarWidthRatio = 0.85;
                HideBelowBarSpacing = 50;

                FontSize = 14;
                FontFamily = "Arial";
                CandleHorizontalGap = 5;
                BorderWidth = 1f;
                CombineTicksAbove = 0;

                SummaryFontSize = 14;
                SummaryFontFamily = "Arial";
                SummaryVerticalOffset = 40;
                HideSummaryBelowBarSpacingRatio = 1.5;

                Cluster1Threshold = 200;   Cluster1Color = Brushes.DarkOrange;
                Cluster1StartTime = DateTime.Parse("00:00", System.Globalization.CultureInfo.InvariantCulture);
                Cluster1EndTime   = DateTime.Parse("00:00", System.Globalization.CultureInfo.InvariantCulture);
                Cluster2Threshold = 300;   Cluster2Color = Brushes.OrangeRed;
                Cluster2StartTime = DateTime.Parse("00:00", System.Globalization.CultureInfo.InvariantCulture);
                Cluster2EndTime   = DateTime.Parse("00:00", System.Globalization.CultureInfo.InvariantCulture);
                Cluster3Threshold = 400;   Cluster3Color = Brushes.Crimson;
                Cluster3StartTime = DateTime.Parse("00:00", System.Globalization.CultureInfo.InvariantCulture);
                Cluster3EndTime   = DateTime.Parse("00:00", System.Globalization.CultureInfo.InvariantCulture);
                Cluster4Threshold = 5000;  Cluster4Color = Brushes.Purple;
                Cluster4StartTime = DateTime.Parse("00:00", System.Globalization.CultureInfo.InvariantCulture);
                Cluster4EndTime   = DateTime.Parse("00:00", System.Globalization.CultureInfo.InvariantCulture);
                Cluster5Threshold = 10000; Cluster5Color = Brushes.BlueViolet;
                Cluster5StartTime = DateTime.Parse("00:00", System.Globalization.CultureInfo.InvariantCulture);
                Cluster5EndTime   = DateTime.Parse("00:00", System.Globalization.CultureInfo.InvariantCulture);
                UseAutoClusters = true;
                AutoClusterRvolThreshold = 4;
                AutoClusterBackgroundColor = Brushes.DarkOrange;
                RvolAveragePeriod = 20;

                BuyTextColor = Brushes.White;
                BuyBackgroundColor = Brushes.Transparent;
                SellTextColor = Brushes.White;
                SellBackgroundColor = Brushes.Transparent;
                BorderColor = Brushes.Gray;
                VolumeTextColor = Brushes.White;
                DeltaPositiveColor = Brushes.LimeGreen;
                DeltaNegativeColor = Brushes.Red;
                DeltaZeroColor = Brushes.Gray;

                // Absorption (restored to the original per-price-level logic)
                ShowAbsorption = true;
                AbsorptionPercent = 690.0;
                AbsorptionDepth = 1;
                AbsorptionMinVolume = 10;
                AbsorptionBorderWidth = 2f;
                AbsorptionBorderColor = Brushes.Yellow;
                AbsorptionBackgroundColor = Brushes.Transparent;

                // Sweep
                ShowSweep = false;
                SweepLowVolumeThreshold = 5;
                SweepMinConsecutiveLevels = 3;
                SweepBorderWidth = 2f;
                SweepBorderColor = Brushes.Cyan;
                SweepTextColor = Brushes.Cyan;

                // Exhaustion
                ShowExhaustion = false;
                ExhaustionVolumeThreshold = 10;
                ExhaustionRangeTicks = 0;
                ExhaustionBorderWidth = 2f;
                ExhaustionBorderColor = Brushes.Magenta;
                ExhaustionTextColor = Brushes.Magenta;
                ExhaustionAllowedExtensionTicks = 1.0;

                // Stacked Imbalance
                ShowStackedImbalance = false;
                StackedImbalanceRatio = 4.0;
                StackedImbalanceMinLevels = 3;
                StackedImbalanceBorderWidth = 2f;
                StackedBidBorderColor = Brushes.OrangeRed;
                StackedBidTextColor = Brushes.OrangeRed;
                StackedAskBorderColor = Brushes.Lime;
                StackedAskTextColor = Brushes.Lime;
            }
            else if (State == State.DataLoaded)
            {
                barFootprintData = new Dictionary<int, Dictionary<double, TickVolume>>();
                barSummaryData = new Dictionary<int, BarSummary>();
                barSignalsData = new Dictionary<int, Dictionary<double, TickSignals>>();

                lastTradePrice = double.NaN;
                lastTradeDirection = false;
                hasLastTradeDirection = false;

                cachedFont = null; cachedSummaryFont = null;
                cachedFontFamily = null; cachedFontSize = -1;
                cachedSummaryFontFamily = null; cachedSummaryFontSize = -1;

                buyTextInit = buyBgInit = sellTextInit = sellBgInit = borderInit = false;
                volumeTextInit = deltaPositiveInit = deltaNegativeInit = deltaZeroInit = false;
                cluster1Init = cluster2Init = cluster3Init = cluster4Init = cluster5Init = false;
                absorptionBorderInit = absorptionBgInit = absorptionBgHasAlpha = false;
                sweepBorderInit = sweepBgInit = sweepBgHasAlpha = false;
                exhaustionBorderInit = exhaustionBgInit = exhaustionBgHasAlpha = false;
                stackedBidBorderInit = stackedBidBgInit = stackedBidBgHasAlpha = false;
                stackedAskBorderInit = stackedAskBgInit = stackedAskBgHasAlpha = false;

                ClearFadedBrushes();
            }
            else if (State == State.Terminated)
            {
                DisposeResources();
                if (barFootprintData != null) { lock (dataLock) barFootprintData.Clear(); barFootprintData = null; }
                if (barSummaryData != null)   { lock (dataLock) barSummaryData.Clear();   barSummaryData = null; }
                if (barSignalsData != null)   { lock (dataLock) barSignalsData.Clear();   barSignalsData = null; }
            }
        }

        private void ClearFadedBrushes()
        {
            if (fadedBorderBrush != null) { fadedBorderBrush.Dispose(); fadedBorderBrush = null; }
            cachedFadedBorderAlpha = -1f;
            if (fadedAbsorptionBorderBrush != null) { fadedAbsorptionBorderBrush.Dispose(); fadedAbsorptionBorderBrush = null; }
            cachedFadedAbsorptionAlpha = -1f;
            if (fadedSweepBorderBrush != null) { fadedSweepBorderBrush.Dispose(); fadedSweepBorderBrush = null; }
            cachedFadedSweepAlpha = -1f;
            if (fadedExhaustionBorderBrush != null) { fadedExhaustionBorderBrush.Dispose(); fadedExhaustionBorderBrush = null; }
            cachedFadedExhaustionAlpha = -1f;
            if (fadedStackedBidBorderBrush != null) { fadedStackedBidBorderBrush.Dispose(); fadedStackedBidBorderBrush = null; }
            cachedFadedStackedBidAlpha = -1f;
            if (fadedStackedAskBorderBrush != null) { fadedStackedAskBorderBrush.Dispose(); fadedStackedAskBorderBrush = null; }
            cachedFadedStackedAskAlpha = -1f;
        }
        #endregion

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
                if (isBuy)
                {
                    summary.BuyVolume += (long)e.Volume;
                    summary.Delta += (long)e.Volume;
                }
                else
                {
                    summary.SellVolume += (long)e.Volume;
                    summary.Delta -= (long)e.Volume;
                }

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

    // Exhaustion is evaluated at bar level after the footprint aggregation.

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

        #region Bar Cleanup
        protected override void OnBarUpdate()
        {
            if (barFootprintData == null || CurrentBar < BarsToKeep) return;
            int cutoff = CurrentBar - BarsToKeep;

            lock (dataLock)
            {
                RemoveKeysBelow(barFootprintData, cutoff);
                RemoveKeysBelow(barSummaryData, cutoff);
                if (barSignalsData != null) RemoveKeysBelow(barSignalsData, cutoff);
            }
        }

        private static void RemoveKeysBelow<T>(Dictionary<int, T> dict, int cutoff)
        {
            if (dict == null || dict.Count == 0) return;
            List<int> toRemove = null;
            foreach (int k in dict.Keys) { if (k < cutoff) { if (toRemove == null) toRemove = new List<int>(); toRemove.Add(k); } }
            if (toRemove != null) foreach (int k in toRemove) dict.Remove(k);
        }
        #endregion

        #region Font / Brush Cache
        private void UpdateFontCache()
        {
            string family = string.IsNullOrWhiteSpace(FontFamily) ? "Arial" : FontFamily;
            if (cachedFont == null || cachedFontFamily != family || cachedFontSize != FontSize)
            {
                if (cachedFont != null) cachedFont.Dispose();
                cachedFont = new DXTextFormat(NinjaTrader.Core.Globals.DirectWriteFactory, family, (float)FontSize);
                cachedFont.TextAlignment = SharpDX.DirectWrite.TextAlignment.Center;
                cachedFont.ParagraphAlignment = SharpDX.DirectWrite.ParagraphAlignment.Center;
                cachedFontFamily = family; cachedFontSize = FontSize;
            }

            string sfamily = string.IsNullOrWhiteSpace(SummaryFontFamily) ? "Arial" : SummaryFontFamily;
            if (cachedSummaryFont == null || cachedSummaryFontFamily != sfamily || cachedSummaryFontSize != SummaryFontSize)
            {
                if (cachedSummaryFont != null) cachedSummaryFont.Dispose();
                cachedSummaryFont = new DXTextFormat(NinjaTrader.Core.Globals.DirectWriteFactory, sfamily, (float)SummaryFontSize);
                cachedSummaryFont.TextAlignment = SharpDX.DirectWrite.TextAlignment.Center;
                cachedSummaryFont.ParagraphAlignment = SharpDX.DirectWrite.ParagraphAlignment.Center;
                cachedSummaryFontFamily = sfamily; cachedSummaryFontSize = SummaryFontSize;
            }
        }

        private void UpdateBrushCache()
        {
            WpfColor buyText   = GetBrushColor(BuyTextColor, Colors.White);
            WpfColor buyBg     = GetBrushColor(BuyBackgroundColor, WpfColor.FromArgb(0,0,0,0));
            WpfColor sellText  = GetBrushColor(SellTextColor, Colors.White);
            WpfColor sellBg    = GetBrushColor(SellBackgroundColor, WpfColor.FromArgb(0,0,0,0));
            WpfColor border    = GetBrushColor(BorderColor, Colors.White);
            WpfColor volText   = GetBrushColor(VolumeTextColor, Colors.White);
            WpfColor dPos      = GetBrushColor(DeltaPositiveColor, Colors.LimeGreen);
            WpfColor dNeg      = GetBrushColor(DeltaNegativeColor, Colors.Red);
            WpfColor dZero     = GetBrushColor(DeltaZeroColor, Colors.Gray);

            if (!buyTextInit || !buyText.Equals(cachedBuyText))   { if (buyTextBrush != null) buyTextBrush.Dispose();   buyTextBrush = CreateBrush(buyText);  cachedBuyText = buyText;  buyTextInit = true; }
            if (!buyBgInit   || !buyBg.Equals(cachedBuyBg))       { if (buyBgBrush != null) buyBgBrush.Dispose();       buyBgBrush = CreateBrush(buyBg);      cachedBuyBg = buyBg;      buyBgInit = true; }
            if (!sellTextInit|| !sellText.Equals(cachedSellText)) { if (sellTextBrush != null) sellTextBrush.Dispose(); sellTextBrush = CreateBrush(sellText); cachedSellText = sellText; sellTextInit = true; }
            if (!sellBgInit  || !sellBg.Equals(cachedSellBg))     { if (sellBgBrush != null) sellBgBrush.Dispose();     sellBgBrush = CreateBrush(sellBg);    cachedSellBg = sellBg;    sellBgInit = true; }
            if (!borderInit  || !border.Equals(cachedBorder))     { if (borderBrush != null) borderBrush.Dispose();     borderBrush = CreateBrush(border);    cachedBorder = border;    borderInit = true; }
            if (!volumeTextInit||!volText.Equals(cachedVolumeText)){ if (volumeTextBrush != null) volumeTextBrush.Dispose(); volumeTextBrush = CreateBrush(volText); cachedVolumeText = volText; volumeTextInit = true; }
            if (!deltaPositiveInit||!dPos.Equals(cachedDeltaPositive)){ if (deltaPositiveBrush != null) deltaPositiveBrush.Dispose(); deltaPositiveBrush = CreateBrush(dPos); cachedDeltaPositive = dPos; deltaPositiveInit = true; }
            if (!deltaNegativeInit||!dNeg.Equals(cachedDeltaNegative)){ if (deltaNegativeBrush != null) deltaNegativeBrush.Dispose(); deltaNegativeBrush = CreateBrush(dNeg); cachedDeltaNegative = dNeg; deltaNegativeInit = true; }
            if (!deltaZeroInit||!dZero.Equals(cachedDeltaZero)){ if (deltaZeroBrush != null) deltaZeroBrush.Dispose(); deltaZeroBrush = CreateBrush(dZero); cachedDeltaZero = dZero; deltaZeroInit = true; }

            WpfColor c1 = GetBrushColor(Cluster1Color, Colors.DarkOrange);
            WpfColor c2 = GetBrushColor(Cluster2Color, Colors.OrangeRed);
            WpfColor c3 = GetBrushColor(Cluster3Color, Colors.Crimson);
            WpfColor c4 = GetBrushColor(Cluster4Color, Colors.Purple);
            WpfColor c5 = GetBrushColor(Cluster5Color, Colors.BlueViolet);
            if (!cluster1Init||!c1.Equals(cachedCluster1Color)){ if (cluster1Brush!=null)cluster1Brush.Dispose(); cluster1Brush=CreateBrush(c1); cachedCluster1Color=c1; cluster1Init=true; }
            if (!cluster2Init||!c2.Equals(cachedCluster2Color)){ if (cluster2Brush!=null)cluster2Brush.Dispose(); cluster2Brush=CreateBrush(c2); cachedCluster2Color=c2; cluster2Init=true; }
            if (!cluster3Init||!c3.Equals(cachedCluster3Color)){ if (cluster3Brush!=null)cluster3Brush.Dispose(); cluster3Brush=CreateBrush(c3); cachedCluster3Color=c3; cluster3Init=true; }
            if (!cluster4Init||!c4.Equals(cachedCluster4Color)){ if (cluster4Brush!=null)cluster4Brush.Dispose(); cluster4Brush=CreateBrush(c4); cachedCluster4Color=c4; cluster4Init=true; }
            if (!cluster5Init||!c5.Equals(cachedCluster5Color)){ if (cluster5Brush!=null)cluster5Brush.Dispose(); cluster5Brush=CreateBrush(c5); cachedCluster5Color=c5; cluster5Init=true; }
            WpfColor autoClusterColor = GetBrushColor(AutoClusterBackgroundColor, Colors.DarkOrange);
            if (!autoClusterInit || !autoClusterColor.Equals(cachedAutoClusterColor))
            {
                if (autoClusterBrush != null) autoClusterBrush.Dispose();
                autoClusterBrush = CreateBrush(autoClusterColor);
                cachedAutoClusterColor = autoClusterColor;
                autoClusterInit = true;
            }

            // Absorption (original settings and brushes)
            WpfColor absB = GetBrushColor(AbsorptionBorderColor, Colors.Yellow);
            WpfColor absG = GetBrushColor(AbsorptionBackgroundColor, WpfColor.FromArgb(0,0,0,0));
            if (!absorptionBorderInit || !absB.Equals(cachedAbsorptionBorder)) { if (absorptionBorderBrush!=null)absorptionBorderBrush.Dispose(); absorptionBorderBrush=CreateBrush(absB); cachedAbsorptionBorder=absB; absorptionBorderInit=true; }
            if (!absorptionBgInit || !absG.Equals(cachedAbsorptionBg)) { if (absorptionBgBrush!=null)absorptionBgBrush.Dispose(); absorptionBgBrush=CreateBrush(absG); absorptionBgHasAlpha = absG.A>0; cachedAbsorptionBg=absG; absorptionBgInit=true; }

            // Sweep
            WpfColor swB = GetBrushColor(SweepBorderColor, Colors.Cyan);
            WpfColor swG = GetBrushColor(SweepTextColor, WpfColor.FromArgb(0,0,0,0));
            if (!sweepBorderInit || !swB.Equals(cachedSweepBorder)) { if (sweepBorderBrush!=null)sweepBorderBrush.Dispose(); sweepBorderBrush=CreateBrush(swB); cachedSweepBorder=swB; sweepBorderInit=true; }
            if (!sweepBgInit || !swG.Equals(cachedSweepBg)) { if (sweepBgBrush!=null)sweepBgBrush.Dispose(); sweepBgBrush=CreateBrush(swG); sweepBgHasAlpha = swG.A>0; cachedSweepBg=swG; sweepBgInit=true; }

            // Exhaustion
            WpfColor exB = GetBrushColor(ExhaustionBorderColor, Colors.Magenta);
            WpfColor exG = GetBrushColor(ExhaustionTextColor, WpfColor.FromArgb(0,0,0,0));
            if (!exhaustionBorderInit || !exB.Equals(cachedExhaustionBorder)) { if (exhaustionBorderBrush!=null)exhaustionBorderBrush.Dispose(); exhaustionBorderBrush=CreateBrush(exB); cachedExhaustionBorder=exB; exhaustionBorderInit=true; }
            if (!exhaustionBgInit || !exG.Equals(cachedExhaustionBg)) { if (exhaustionBgBrush!=null)exhaustionBgBrush.Dispose(); exhaustionBgBrush=CreateBrush(exG); exhaustionBgHasAlpha = exG.A>0; cachedExhaustionBg=exG; exhaustionBgInit=true; }

            // Stacked Imbalance (bid side)
            WpfColor sbiB = GetBrushColor(StackedBidBorderColor, Colors.OrangeRed);
            WpfColor sbiG = GetBrushColor(StackedBidTextColor, WpfColor.FromArgb(0,0,0,0));
            if (!stackedBidBorderInit || !sbiB.Equals(cachedStackedBidBorder)) { if (stackedBidBorderBrush!=null)stackedBidBorderBrush.Dispose(); stackedBidBorderBrush=CreateBrush(sbiB); cachedStackedBidBorder=sbiB; stackedBidBorderInit=true; }
            if (!stackedBidBgInit || !sbiG.Equals(cachedStackedBidBg)) { if (stackedBidBgBrush!=null)stackedBidBgBrush.Dispose(); stackedBidBgBrush=CreateBrush(sbiG); stackedBidBgHasAlpha = sbiG.A>0; cachedStackedBidBg=sbiG; stackedBidBgInit=true; }

            // Stacked Imbalance (ask side)
            WpfColor sakB = GetBrushColor(StackedAskBorderColor, Colors.Lime);
            WpfColor sakG = GetBrushColor(StackedAskTextColor, WpfColor.FromArgb(0,0,0,0));
            if (!stackedAskBorderInit || !sakB.Equals(cachedStackedAskBorder)) { if (stackedAskBorderBrush!=null)stackedAskBorderBrush.Dispose(); stackedAskBorderBrush=CreateBrush(sakB); cachedStackedAskBorder=sakB; stackedAskBorderInit=true; }
            if (!stackedAskBgInit || !sakG.Equals(cachedStackedAskBg)) { if (stackedAskBgBrush!=null)stackedAskBgBrush.Dispose(); stackedAskBgBrush=CreateBrush(sakG); stackedAskBgHasAlpha = sakG.A>0; cachedStackedAskBg=sakG; stackedAskBgInit=true; }
        }

        private DXBrush CreateBrush(WpfColor c)
        {
            return new DXBrush(RenderTarget, new Color4(c.R / 255f, c.G / 255f, c.B / 255f, c.A / 255f));
        }

        private DXBrush GetFadedBrush(WpfColor baseColor, float alpha, ref DXBrush target, ref float cachedAlpha, ref WpfColor cachedColor)
        {
            if (alpha < 0f) alpha = 0f;
            if (alpha > 1f) alpha = 1f;
            float rounded = (float)(Math.Round(alpha * 20.0) / 20.0);
            if (target == null || Math.Abs(cachedAlpha - rounded) > 0.01f || !cachedColor.Equals(baseColor))
            {
                if (target != null) target.Dispose();
                byte a = (byte)(baseColor.A * rounded);
                target = new DXBrush(RenderTarget, new Color4(baseColor.R/255f, baseColor.G/255f, baseColor.B/255f, a/255f));
                cachedAlpha = rounded;
                cachedColor = baseColor;
            }
            return target;
        }

        private WpfColor GetBrushColor(WpfBrush brush, WpfColor fallback)
        {
            var scb = brush as WpfSolidColorBrush;
            return scb != null ? scb.Color : fallback;
        }

        private bool IsInTimeWindow(DateTime startTime, DateTime endTime, DateTime barTime)
        {
            TimeSpan start = startTime.TimeOfDay;
            TimeSpan end = endTime.TimeOfDay;
            TimeSpan current = barTime.TimeOfDay;
            if (start == TimeSpan.Zero && end == TimeSpan.Zero) return true;
            if (start > end) return current >= start || current <= end;
            return current >= start && current <= end;
        }

        private double GetPriceRangeRvol(int barIdx, Dictionary<double, TickVolume> currentDict, IList<double> levels)
        {
            if (currentDict == null || levels == null || levels.Count == 0) return 0.0;
            long currentVolume = 0;
            foreach (double price in levels)
            {
                TickVolume currentLevel;
                if (currentDict.TryGetValue(price, out currentLevel))
                    currentVolume += currentLevel.BuyVolume + currentLevel.SellVolume;
            }
            if (currentVolume <= 0) return 0.0;

            int period = Math.Max(1, RvolAveragePeriod);
            double historicalTotal = 0.0;
            int validBars = 0;
            lock (dataLock)
            {
                for (int idx = barIdx - 1; idx >= 0 && validBars < period; idx--)
                {
                    Dictionary<double, TickVolume> priorDict;
                    if (!barFootprintData.TryGetValue(idx, out priorDict) || priorDict == null) continue;
                    long priorVolume = 0;
                    foreach (double price in levels)
                    {
                        TickVolume priorLevel;
                        if (priorDict.TryGetValue(price, out priorLevel))
                            priorVolume += priorLevel.BuyVolume + priorLevel.SellVolume;
                    }
                    if (priorVolume > 0)
                    {
                        historicalTotal += priorVolume;
                        validBars++;
                    }
                }
            }
            if (validBars == 0) return 0.0;
            double average = historicalTotal / validBars;
            return average > 0.0 ? currentVolume / average : 0.0;
        }

        private DXBrush FindClusterBrush(long buyVol, long sellVol, DateTime barTime, double barRvol)
        {
            if (UseAutoClusters)
                return barRvol >= AutoClusterRvolThreshold ? autoClusterBrush : null;

            long total = buyVol + sellVol;
            DXBrush best = null;
            long bestThreshold = -1;

            if (Cluster1Threshold > 0 && total >= Cluster1Threshold && IsInTimeWindow(Cluster1StartTime, Cluster1EndTime, barTime) && Cluster1Threshold > bestThreshold && cluster1Brush != null) { bestThreshold = Cluster1Threshold; best = cluster1Brush; }
            if (Cluster2Threshold > 0 && total >= Cluster2Threshold && IsInTimeWindow(Cluster2StartTime, Cluster2EndTime, barTime) && Cluster2Threshold > bestThreshold && cluster2Brush != null) { bestThreshold = Cluster2Threshold; best = cluster2Brush; }
            if (Cluster3Threshold > 0 && total >= Cluster3Threshold && IsInTimeWindow(Cluster3StartTime, Cluster3EndTime, barTime) && Cluster3Threshold > bestThreshold && cluster3Brush != null) { bestThreshold = Cluster3Threshold; best = cluster3Brush; }
            if (Cluster4Threshold > 0 && total >= Cluster4Threshold && IsInTimeWindow(Cluster4StartTime, Cluster4EndTime, barTime) && Cluster4Threshold > bestThreshold && cluster4Brush != null) { bestThreshold = Cluster4Threshold; best = cluster4Brush; }
            if (Cluster5Threshold > 0 && total >= Cluster5Threshold && IsInTimeWindow(Cluster5StartTime, Cluster5EndTime, barTime) && Cluster5Threshold > bestThreshold && cluster5Brush != null) { bestThreshold = Cluster5Threshold; best = cluster5Brush; }
            return best;
        }
        #endregion

        #region Render Target Cleanup
        public override void OnRenderTargetChanged()
        {
            DisposeBrushes();

            buyTextInit=buyBgInit=sellTextInit=sellBgInit=borderInit=false;
            volumeTextInit=deltaPositiveInit=deltaNegativeInit=deltaZeroInit=false;
            cluster1Init=cluster2Init=cluster3Init=cluster4Init=cluster5Init=false;
            autoClusterInit=false;
            absorptionBorderInit=absorptionBgInit=absorptionBgHasAlpha=false;
            sweepBorderInit=sweepBgInit=sweepBgHasAlpha=false;
            exhaustionBorderInit=exhaustionBgInit=exhaustionBgHasAlpha=false;
            stackedBidBorderInit=stackedBidBgInit=stackedBidBgHasAlpha=false;
            stackedAskBorderInit=stackedAskBgInit=stackedAskBgHasAlpha=false;

            ClearFadedBrushes();

            base.OnRenderTargetChanged();
        }

        private void DisposeBrushes()
        {
            if (buyTextBrush != null) { buyTextBrush.Dispose(); buyTextBrush = null; }
            if (buyBgBrush != null) { buyBgBrush.Dispose(); buyBgBrush = null; }
            if (sellTextBrush != null) { sellTextBrush.Dispose(); sellTextBrush = null; }
            if (sellBgBrush != null) { sellBgBrush.Dispose(); sellBgBrush = null; }
            if (borderBrush != null) { borderBrush.Dispose(); borderBrush = null; }
            if (volumeTextBrush != null) { volumeTextBrush.Dispose(); volumeTextBrush = null; }
            if (deltaPositiveBrush != null) { deltaPositiveBrush.Dispose(); deltaPositiveBrush = null; }
            if (deltaNegativeBrush != null) { deltaNegativeBrush.Dispose(); deltaNegativeBrush = null; }
            if (deltaZeroBrush != null) { deltaZeroBrush.Dispose(); deltaZeroBrush = null; }
            if (cluster1Brush != null) { cluster1Brush.Dispose(); cluster1Brush = null; }
            if (cluster2Brush != null) { cluster2Brush.Dispose(); cluster2Brush = null; }
            if (cluster3Brush != null) { cluster3Brush.Dispose(); cluster3Brush = null; }
            if (cluster4Brush != null) { cluster4Brush.Dispose(); cluster4Brush = null; }
            if (cluster5Brush != null) { cluster5Brush.Dispose(); cluster5Brush = null; }
            if (autoClusterBrush != null) { autoClusterBrush.Dispose(); autoClusterBrush = null; }
            if (absorptionBorderBrush != null) { absorptionBorderBrush.Dispose(); absorptionBorderBrush = null; }
            if (absorptionBgBrush != null) { absorptionBgBrush.Dispose(); absorptionBgBrush = null; }
            if (sweepBorderBrush != null) { sweepBorderBrush.Dispose(); sweepBorderBrush = null; }
            if (sweepBgBrush != null) { sweepBgBrush.Dispose(); sweepBgBrush = null; }
            if (exhaustionBorderBrush != null) { exhaustionBorderBrush.Dispose(); exhaustionBorderBrush = null; }
            if (exhaustionBgBrush != null) { exhaustionBgBrush.Dispose(); exhaustionBgBrush = null; }
            if (stackedBidBorderBrush != null) { stackedBidBorderBrush.Dispose(); stackedBidBorderBrush = null; }
            if (stackedBidBgBrush != null) { stackedBidBgBrush.Dispose(); stackedBidBgBrush = null; }
            if (stackedAskBorderBrush != null) { stackedAskBorderBrush.Dispose(); stackedAskBorderBrush = null; }
            if (stackedAskBgBrush != null) { stackedAskBgBrush.Dispose(); stackedAskBgBrush = null; }
            ClearFadedBrushes();
        }

        private void DisposeResources()
        {
            DisposeBrushes();
            if (cachedFont != null) { cachedFont.Dispose(); cachedFont = null; }
            if (cachedSummaryFont != null) { cachedSummaryFont.Dispose(); cachedSummaryFont = null; }
        }
        #endregion

        #region OnRender
        protected override void OnRender(ChartControl chartControl, ChartScale chartScale)
        {
            base.OnRender(chartControl, chartScale);
            if (!ShowFootprint || RenderTarget == null || ChartBars == null || CurrentBar < 0) return;
            ChartPanel panel = ChartPanel;
            if (panel == null) return;

            int firstBar = ChartBars.FromIndex;
            int lastBar = Math.Min(ChartBars.ToIndex, CurrentBar);
            if (firstBar < 0 || lastBar < firstBar) return;

            UpdateFontCache();
            UpdateBrushCache();

            if (cachedFont == null || cachedSummaryFont == null
                || buyTextBrush == null || buyBgBrush == null
                || sellTextBrush == null || sellBgBrush == null || borderBrush == null
                || volumeTextBrush == null || deltaPositiveBrush == null
                || deltaNegativeBrush == null || deltaZeroBrush == null)
                return;

            float panelTop = panel.Y;
            float panelBottom = panel.Y + panel.H;
            float panelLeft = panel.X;
            float panelRight = panel.X + panel.W;

            double tickSize = Instrument.MasterInstrument.TickSize;
            int combineAbove = CombineTicksAbove < 0 ? 0 : CombineTicksAbove;

            double summaryRatio = HideSummaryBelowBarSpacingRatio;
            if (summaryRatio < 1.0) summaryRatio = 1.0;
            float hideSummaryBelow = (float)(HideBelowBarSpacing / summaryRatio);
            if (hideSummaryBelow < 0.5f) hideSummaryBelow = 0.5f;

            float fadeStart = HideBelowBarSpacing;
            float fadeEnd   = hideSummaryBelow;
            float fadeSpan  = fadeStart - fadeEnd;
            if (fadeSpan < 0.01f) fadeSpan = 0.01f;

            for (int i = firstBar; i <= lastBar; i++)
            {
                Dictionary<double, TickVolume> tickDict;
                BarSummary summary = null;
                Dictionary<double, TickSignals> sigMap = null;

                lock (dataLock)
                {
                    if (!barFootprintData.TryGetValue(i, out tickDict) || tickDict.Count == 0) continue;
                    tickDict = new Dictionary<double, TickVolume>(tickDict);
                    barSummaryData.TryGetValue(i, out summary);
                    if (barSignalsData != null) barSignalsData.TryGetValue(i, out sigMap);
                }

                float barX = chartControl.GetXByBarIndex(ChartBars, i);
                if (barX < panelLeft - 100 || barX > panelRight + 100) continue;

                float barSpacing;
                if (i < CurrentBar) { float nx = chartControl.GetXByBarIndex(ChartBars, i + 1); barSpacing = Math.Abs(nx - barX); }
                else if (i > 0)    { float px = chartControl.GetXByBarIndex(ChartBars, i - 1); barSpacing = Math.Abs(barX - px); }
                else barSpacing = 20f;
                if (barSpacing < 0.5f) barSpacing = 0.5f;

                bool hideColumnText = barSpacing < HideBelowBarSpacing;
                bool hideSummary = barSpacing < hideSummaryBelow;

                float borderAlpha;
                if (barSpacing >= fadeStart) borderAlpha = 1f;
                else if (barSpacing <= fadeEnd) borderAlpha = 0f;
                else { borderAlpha = (barSpacing - fadeEnd) / fadeSpan; if (borderAlpha < 0f) borderAlpha = 0f; if (borderAlpha > 1f) borderAlpha = 1f; }

                bool drawBorders = borderAlpha > 0.001f;

                // Faded variants for all border brushes
                DXBrush usedBorderBrush = borderBrush;
                DXBrush usedAbsorption = absorptionBorderBrush;
                DXBrush usedSweep = sweepBorderBrush;
                DXBrush usedExhaustion = exhaustionBorderBrush;
                DXBrush usedStackedBid = stackedBidBorderBrush;
                DXBrush usedStackedAsk = stackedAskBorderBrush;

                if (drawBorders && borderAlpha < 0.999f)
                {
                    usedBorderBrush = GetFadedBrush(cachedBorder, borderAlpha, ref fadedBorderBrush, ref cachedFadedBorderAlpha, ref cachedFadedBorderColor);
                    if (absorptionBorderBrush != null) usedAbsorption = GetFadedBrush(cachedAbsorptionBorder, borderAlpha, ref fadedAbsorptionBorderBrush, ref cachedFadedAbsorptionAlpha, ref cachedFadedAbsorptionColor);
                    if (sweepBorderBrush != null) usedSweep = GetFadedBrush(cachedSweepBorder, borderAlpha, ref fadedSweepBorderBrush, ref cachedFadedSweepAlpha, ref cachedFadedSweepColor);
                    if (exhaustionBorderBrush != null) usedExhaustion = GetFadedBrush(cachedExhaustionBorder, borderAlpha, ref fadedExhaustionBorderBrush, ref cachedFadedExhaustionAlpha, ref cachedFadedExhaustionColor);
                    if (stackedBidBorderBrush != null) usedStackedBid = GetFadedBrush(cachedStackedBidBorder, borderAlpha, ref fadedStackedBidBorderBrush, ref cachedFadedStackedBidAlpha, ref cachedFadedStackedBidColor);
                    if (stackedAskBorderBrush != null) usedStackedAsk = GetFadedBrush(cachedStackedAskBorder, borderAlpha, ref fadedStackedAskBorderBrush, ref cachedFadedStackedAskAlpha, ref cachedFadedStackedAskColor);
                }

                float totalWidth = barSpacing * (float)BarWidthRatio;
                float halfWidth = totalWidth / 2f;
                float candleHalfWidth = Math.Max(2f, (float)(chartControl.BarWidth * 0.5f));
                float candleGap = CandleHorizontalGap;
                float cellWidth = Math.Max(8f, halfWidth - candleHalfWidth - candleGap - 1f);

                DateTime barTime = Time.GetValueAt(i);
                List<double> prices = new List<double>(tickDict.Keys);
                prices.Sort((a, b) => b.CompareTo(a));

                if (combineAbove == 0)
                {
                    for (int p = 0; p < prices.Count; p++)
                    {
                        double price = prices[p];
                        TickVolume tv = tickDict[price];

                        float yTop = chartScale.GetYByValue(price + tickSize / 2.0);
                        float yBottom = chartScale.GetYByValue(price - tickSize / 2.0);
                        float rowHeight = Math.Abs(yBottom - yTop);
                        if (rowHeight < 1f) rowHeight = 1f;
                        float rowTop = Math.Min(yTop, yBottom);
                        if (rowTop + rowHeight < panelTop || rowTop > panelBottom) continue;

                        RectangleF sellRect = new RectangleF(barX - candleHalfWidth - candleGap - cellWidth, rowTop, cellWidth, rowHeight);
                        RectangleF buyRect  = new RectangleF(barX + candleHalfWidth + candleGap,              rowTop, cellWidth, rowHeight);

                        DXBrush clusterBrush = FindClusterBrush(tv.BuyVolume, tv.SellVolume, barTime, GetPriceRangeRvol(i, tickDict, new List<double> { price }));
                        DXBrush sellFill = UseAutoClusters
                            ? (tv.SellVolume > 0 && clusterBrush != null ? clusterBrush : sellBgBrush)
                            : (clusterBrush ?? sellBgBrush);
                        DXBrush buyFill = UseAutoClusters
                            ? (tv.BuyVolume > 0 && clusterBrush != null ? clusterBrush : buyBgBrush)
                            : (clusterBrush ?? buyBgBrush);

                        RenderTarget.FillRectangle(sellRect, sellFill);
                        if (drawBorders) RenderTarget.DrawRectangle(sellRect, usedBorderBrush, BorderWidth);
                        TickSignals sig = null;
                        bool hasSignals = sigMap != null && sigMap.TryGetValue(price, out sig);
                        DXBrush sellNumberBrush = hasSignals && sig.BidStackedImbalance && stackedBidBgBrush != null
                            ? stackedBidBgBrush : sellTextBrush;
                        DXBrush buyNumberBrush = hasSignals && sig.AskStackedImbalance && stackedAskBgBrush != null
                            ? stackedAskBgBrush : buyTextBrush;

                        if (!hideColumnText) RenderTarget.DrawText(tv.SellVolume.ToString(), cachedFont, sellRect, sellNumberBrush);

                        RenderTarget.FillRectangle(buyRect, buyFill);
                        if (drawBorders) RenderTarget.DrawRectangle(buyRect, usedBorderBrush, BorderWidth);
                        if (!hideColumnText) RenderTarget.DrawText(tv.BuyVolume.ToString(), cachedFont, buyRect, buyNumberBrush);

                        // Signals at this level
                        if (hasSignals) DrawSignals(sig, buyRect, sellRect, drawBorders,
                            usedAbsorption, usedSweep, usedExhaustion, usedStackedBid, usedStackedAsk);
                    }
                }
                else
                {
                    double minPrice = double.MaxValue, maxPrice = double.MinValue;
                    foreach (double p in prices) { if (p < minPrice) minPrice = p; if (p > maxPrice) maxPrice = p; }

                    List<double> fullPrices = new List<double>();
                    for (double p = minPrice; p <= maxPrice + tickSize * 0.5; p += tickSize) fullPrices.Add(p);

                    int idx = 0;
                    while (idx < fullPrices.Count)
                    {
                        double basePrice = fullPrices[idx];
                        int endIdx = Math.Min(idx + combineAbove, fullPrices.Count - 1);

                        long sumBuy = 0, sumSell = 0;
                        bool anyAbsBid = false, anyAbsAsk = false;
                        bool anySwBid = false, anySwAsk = false;
                        bool anyStkBid = false, anyStkAsk = false;

                        for (int k = idx; k <= endIdx; k++)
                        {
                            TickVolume tvItem;
                            if (tickDict.TryGetValue(fullPrices[k], out tvItem)) { sumBuy += tvItem.BuyVolume; sumSell += tvItem.SellVolume; }

                            TickSignals s;
                            if (sigMap != null && sigMap.TryGetValue(fullPrices[k], out s))
                            {
                                if (s.BidAbsorbed) anyAbsBid = true;
                                if (s.AskAbsorbed) anyAbsAsk = true;
                                if (s.BidSwept) anySwBid = true;
                                if (s.AskSwept) anySwAsk = true;
                                if (s.BidStackedImbalance) anyStkBid = true;
                                if (s.AskStackedImbalance) anyStkAsk = true;
                            }
                        }

                        double topPrice = fullPrices[endIdx] + tickSize * 0.5;
                        double bottomPrice = basePrice - tickSize * 0.5;
                        float yTop = chartScale.GetYByValue(topPrice);
                        float yBottom = chartScale.GetYByValue(bottomPrice);
                        float rowHeight = Math.Abs(yBottom - yTop);
                        float rowTop = Math.Min(yTop, yBottom);

                        if (rowHeight >= 1f && rowTop + rowHeight >= panelTop && rowTop <= panelBottom)
                        {
                            RectangleF sellRect = new RectangleF(barX - candleHalfWidth - candleGap - cellWidth, rowTop, cellWidth, rowHeight);
                            RectangleF buyRect  = new RectangleF(barX + candleHalfWidth + candleGap,              rowTop, cellWidth, rowHeight);

                            DXBrush clusterBrush = FindClusterBrush(sumBuy, sumSell, barTime, GetPriceRangeRvol(i, tickDict, fullPrices.GetRange(idx, endIdx - idx + 1)));
                            DXBrush sellFill = UseAutoClusters
                                ? (sumSell > 0 && clusterBrush != null ? clusterBrush : sellBgBrush)
                                : (clusterBrush ?? sellBgBrush);
                            DXBrush buyFill = UseAutoClusters
                                ? (sumBuy > 0 && clusterBrush != null ? clusterBrush : buyBgBrush)
                                : (clusterBrush ?? buyBgBrush);

                            RenderTarget.FillRectangle(sellRect, sellFill);
                            if (drawBorders) RenderTarget.DrawRectangle(sellRect, usedBorderBrush, BorderWidth);
                            if (!hideColumnText) RenderTarget.DrawText(sumSell.ToString(), cachedFont, sellRect,
                                anyStkBid && stackedBidBgBrush != null ? stackedBidBgBrush : sellTextBrush);

                            RenderTarget.FillRectangle(buyRect, buyFill);
                            if (drawBorders) RenderTarget.DrawRectangle(buyRect, usedBorderBrush, BorderWidth);
                            if (!hideColumnText) RenderTarget.DrawText(sumBuy.ToString(), cachedFont, buyRect,
                                anyStkAsk && stackedAskBgBrush != null ? stackedAskBgBrush : buyTextBrush);

                            TickSignals combined = new TickSignals
                            {
                                BidAbsorbed = anyAbsBid, AskAbsorbed = anyAbsAsk,
                                BidSwept = anySwBid, AskSwept = anySwAsk,
                                BidStackedImbalance = anyStkBid, AskStackedImbalance = anyStkAsk
                            };
                            DrawSignals(combined, buyRect, sellRect, drawBorders,
                                usedAbsorption, usedSweep, usedExhaustion, usedStackedBid, usedStackedAsk);
                        }

                        idx = endIdx + 1;
                    }
                }

                // Summary: Volume, Delta, Delta %, then optional Sweep / Exhaustion tags.
                if (summary != null && !hideSummary)
                {
                    bool isBullish = Close.GetValueAt(i) >= Open.GetValueAt(i);
                    float highY = chartScale.GetYByValue(High.GetValueAt(i));
                    float lowY = chartScale.GetYByValue(Low.GetValueAt(i));
                    float lineHeight = SummaryFontSize + 4f;
                    float labelWidth = Math.Max(100f, totalWidth);

                    string volumeText = summary.TotalVolume.ToString();
                    string deltaText = summary.Delta.ToString();

                    // Delta percentage = (Buyer % - Seller %) using the bar's total volume.
                    long totalBuyVolume = 0;
                    long totalSellVolume = 0;
                    foreach (TickVolume tickVolume in tickDict.Values)
                    {
                        totalBuyVolume += tickVolume.BuyVolume;
                        totalSellVolume += tickVolume.SellVolume;
                    }

                    double deltaPercent = summary.TotalVolume > 0
                        ? ((double)totalBuyVolume / summary.TotalVolume * 100.0)
                          - ((double)totalSellVolume / summary.TotalVolume * 100.0)
                        : 0.0;
                    string deltaPercentText = Math.Round(deltaPercent, MidpointRounding.AwayFromZero)
                        .ToString("0", System.Globalization.CultureInfo.InvariantCulture) + "%";

                    DXBrush deltaBrush = summary.Delta > 0 ? deltaPositiveBrush
                                       : summary.Delta < 0 ? deltaNegativeBrush
                                       : deltaZeroBrush;
                    DXBrush deltaPercentBrush = deltaPercent > 0 ? deltaPositiveBrush
                                              : deltaPercent < 0 ? deltaNegativeBrush
                                              : deltaZeroBrush;

                    bool hasSweep = false;
                    if (sigMap != null)
                    {
                        foreach (TickSignals signal in sigMap.Values)
                        {
                            if (signal.BidSwept || signal.AskSwept) hasSweep = true;
                            if ((!ShowSweep || hasSweep)) break;
                        }
                    }

                    int exhaustionLines = ShowExhaustion ? ((summary.BuyerExhausted ? 1 : 0) + (summary.SellerExhausted ? 1 : 0)) : 0;
                    int extraLines = (ShowSweep && hasSweep ? 1 : 0) + exhaustionLines;
                    int totalLines = 3 + extraLines;
                    float offset = SummaryVerticalOffset;
                    float labelY = isBullish ? lowY + offset : highY - (lineHeight * totalLines) - offset;

                    RectangleF volumeRect = new RectangleF(barX - labelWidth / 2f, labelY, labelWidth, lineHeight);
                    RectangleF deltaRect  = new RectangleF(barX - labelWidth / 2f, labelY + lineHeight, labelWidth, lineHeight);
                    RectangleF deltaPercentRect = new RectangleF(barX - labelWidth / 2f, labelY + lineHeight * 2, labelWidth, lineHeight);

                    RenderTarget.DrawText(volumeText, cachedSummaryFont, volumeRect, volumeTextBrush);
                    RenderTarget.DrawText(deltaText, cachedSummaryFont, deltaRect, deltaBrush);
                    RenderTarget.DrawText(deltaPercentText, cachedSummaryFont, deltaPercentRect, deltaPercentBrush);

                    int nextLine = 3;
                    if (ShowSweep && hasSweep && sweepBgBrush != null)
                    {
                        RectangleF sweepRect = new RectangleF(barX - labelWidth / 2f, labelY + lineHeight * nextLine, labelWidth, lineHeight);
                        RenderTarget.DrawText("SWP", cachedSummaryFont, sweepRect, sweepBgBrush);
                        nextLine++;
                    }
                    if (ShowExhaustion)
                    {
                        if (summary.BuyerExhausted)
                        {
                            RectangleF exhaustionRect = new RectangleF(barX - labelWidth / 2f, labelY + lineHeight * nextLine, labelWidth, lineHeight);
                            RenderTarget.DrawText("EXH+", cachedSummaryFont, exhaustionRect, exhaustionBgBrush ?? volumeTextBrush);
                            nextLine++;
                        }
                        if (summary.SellerExhausted)
                        {
                            RectangleF exhaustionRect = new RectangleF(barX - labelWidth / 2f, labelY + lineHeight * nextLine, labelWidth, lineHeight);
                            RenderTarget.DrawText("EXH-", cachedSummaryFont, exhaustionRect, exhaustionBgBrush ?? volumeTextBrush);
                            nextLine++;
                        }
                    }


                }
            }
        }

        // Draw all per-level signals over the given buy/sell rects
        private void DrawSignals(TickSignals sig, RectangleF buyRect, RectangleF sellRect, bool drawBorders,
            DXBrush absorptionBorder, DXBrush sweepBorder, DXBrush exhaustionBorder,
            DXBrush stackedBidBorder, DXBrush stackedAskBorder)
        {
            // ABSORPTION (restored to original per-level border/background behavior)
            if (ShowAbsorption && (sig.BidAbsorbed || sig.AskAbsorbed))
            {
                if (absorptionBgHasAlpha && absorptionBgBrush != null)
                {
                    RenderTarget.FillRectangle(buyRect, absorptionBgBrush);
                    RenderTarget.FillRectangle(sellRect, absorptionBgBrush);
                }
                if (drawBorders && absorptionBorder != null)
                {
                    RenderTarget.DrawRectangle(buyRect, absorptionBorder, AbsorptionBorderWidth);
                    RenderTarget.DrawRectangle(sellRect, absorptionBorder, AbsorptionBorderWidth);
                }
            }

            // STACKED IMBALANCE (bid side → highlight sellRect; ask side → highlight buyRect)
            if (ShowStackedImbalance)
            {
                if (sig.BidStackedImbalance)
                {
                    if (drawBorders && stackedBidBorder != null)
                        RenderTarget.DrawRectangle(sellRect, stackedBidBorder, StackedImbalanceBorderWidth);
                }
                if (sig.AskStackedImbalance)
                {
                    if (drawBorders && stackedAskBorder != null)
                        RenderTarget.DrawRectangle(buyRect, stackedAskBorder, StackedImbalanceBorderWidth);
                }
            }
        }
        #endregion
    }
}

#region NinjaScript generated code. Neither change nor remove.

namespace NinjaTrader.NinjaScript.Indicators
{
	public partial class Indicator : NinjaTrader.Gui.NinjaScript.IndicatorRenderBase
	{
		private ASM_FootPrint[] cacheASM_FootPrint;
		public ASM_FootPrint ASM_FootPrint(bool showFootprint, double barWidthRatio, int hideBelowBarSpacing, int fontSize, string fontFamily, int candleHorizontalGap, float borderWidth, int combineTicksAbove, int summaryFontSize, string summaryFontFamily, int summaryVerticalOffset, double hideSummaryBelowBarSpacingRatio, long cluster1Threshold, DateTime cluster1StartTime, DateTime cluster1EndTime, long cluster2Threshold, DateTime cluster2StartTime, DateTime cluster2EndTime, long cluster3Threshold, DateTime cluster3StartTime, DateTime cluster3EndTime, long cluster4Threshold, DateTime cluster4StartTime, DateTime cluster4EndTime, long cluster5Threshold, DateTime cluster5StartTime, DateTime cluster5EndTime, bool useAutoClusters, double autoClusterRvolThreshold, int rvolAveragePeriod, bool showAbsorption, double absorptionPercent, int absorptionDepth, long absorptionMinVolume, float absorptionBorderWidth, bool showSweep, long sweepLowVolumeThreshold, int sweepMinConsecutiveLevels, float sweepBorderWidth, bool showExhaustion, long exhaustionVolumeThreshold, int exhaustionRangeTicks, double exhaustionAllowedExtensionTicks, bool showStackedImbalance, double stackedImbalanceRatio, int stackedImbalanceMinLevels, float stackedImbalanceBorderWidth)
		{
			return ASM_FootPrint(Input, showFootprint, barWidthRatio, hideBelowBarSpacing, fontSize, fontFamily, candleHorizontalGap, borderWidth, combineTicksAbove, summaryFontSize, summaryFontFamily, summaryVerticalOffset, hideSummaryBelowBarSpacingRatio, cluster1Threshold, cluster1StartTime, cluster1EndTime, cluster2Threshold, cluster2StartTime, cluster2EndTime, cluster3Threshold, cluster3StartTime, cluster3EndTime, cluster4Threshold, cluster4StartTime, cluster4EndTime, cluster5Threshold, cluster5StartTime, cluster5EndTime, useAutoClusters, autoClusterRvolThreshold, rvolAveragePeriod, showAbsorption, absorptionPercent, absorptionDepth, absorptionMinVolume, absorptionBorderWidth, showSweep, sweepLowVolumeThreshold, sweepMinConsecutiveLevels, sweepBorderWidth, showExhaustion, exhaustionVolumeThreshold, exhaustionRangeTicks, exhaustionAllowedExtensionTicks, showStackedImbalance, stackedImbalanceRatio, stackedImbalanceMinLevels, stackedImbalanceBorderWidth);
		}

		public ASM_FootPrint ASM_FootPrint(ISeries<double> input, bool showFootprint, double barWidthRatio, int hideBelowBarSpacing, int fontSize, string fontFamily, int candleHorizontalGap, float borderWidth, int combineTicksAbove, int summaryFontSize, string summaryFontFamily, int summaryVerticalOffset, double hideSummaryBelowBarSpacingRatio, long cluster1Threshold, DateTime cluster1StartTime, DateTime cluster1EndTime, long cluster2Threshold, DateTime cluster2StartTime, DateTime cluster2EndTime, long cluster3Threshold, DateTime cluster3StartTime, DateTime cluster3EndTime, long cluster4Threshold, DateTime cluster4StartTime, DateTime cluster4EndTime, long cluster5Threshold, DateTime cluster5StartTime, DateTime cluster5EndTime, bool useAutoClusters, double autoClusterRvolThreshold, int rvolAveragePeriod, bool showAbsorption, double absorptionPercent, int absorptionDepth, long absorptionMinVolume, float absorptionBorderWidth, bool showSweep, long sweepLowVolumeThreshold, int sweepMinConsecutiveLevels, float sweepBorderWidth, bool showExhaustion, long exhaustionVolumeThreshold, int exhaustionRangeTicks, double exhaustionAllowedExtensionTicks, bool showStackedImbalance, double stackedImbalanceRatio, int stackedImbalanceMinLevels, float stackedImbalanceBorderWidth)
		{
			if (cacheASM_FootPrint != null)
				for (int idx = 0; idx < cacheASM_FootPrint.Length; idx++)
					if (cacheASM_FootPrint[idx] != null && cacheASM_FootPrint[idx].ShowFootprint == showFootprint && cacheASM_FootPrint[idx].BarWidthRatio == barWidthRatio && cacheASM_FootPrint[idx].HideBelowBarSpacing == hideBelowBarSpacing && cacheASM_FootPrint[idx].FontSize == fontSize && cacheASM_FootPrint[idx].FontFamily == fontFamily && cacheASM_FootPrint[idx].CandleHorizontalGap == candleHorizontalGap && cacheASM_FootPrint[idx].BorderWidth == borderWidth && cacheASM_FootPrint[idx].CombineTicksAbove == combineTicksAbove && cacheASM_FootPrint[idx].SummaryFontSize == summaryFontSize && cacheASM_FootPrint[idx].SummaryFontFamily == summaryFontFamily && cacheASM_FootPrint[idx].SummaryVerticalOffset == summaryVerticalOffset && cacheASM_FootPrint[idx].HideSummaryBelowBarSpacingRatio == hideSummaryBelowBarSpacingRatio && cacheASM_FootPrint[idx].Cluster1Threshold == cluster1Threshold && cacheASM_FootPrint[idx].Cluster1StartTime == cluster1StartTime && cacheASM_FootPrint[idx].Cluster1EndTime == cluster1EndTime && cacheASM_FootPrint[idx].Cluster2Threshold == cluster2Threshold && cacheASM_FootPrint[idx].Cluster2StartTime == cluster2StartTime && cacheASM_FootPrint[idx].Cluster2EndTime == cluster2EndTime && cacheASM_FootPrint[idx].Cluster3Threshold == cluster3Threshold && cacheASM_FootPrint[idx].Cluster3StartTime == cluster3StartTime && cacheASM_FootPrint[idx].Cluster3EndTime == cluster3EndTime && cacheASM_FootPrint[idx].Cluster4Threshold == cluster4Threshold && cacheASM_FootPrint[idx].Cluster4StartTime == cluster4StartTime && cacheASM_FootPrint[idx].Cluster4EndTime == cluster4EndTime && cacheASM_FootPrint[idx].Cluster5Threshold == cluster5Threshold && cacheASM_FootPrint[idx].Cluster5StartTime == cluster5StartTime && cacheASM_FootPrint[idx].Cluster5EndTime == cluster5EndTime && cacheASM_FootPrint[idx].UseAutoClusters == useAutoClusters && cacheASM_FootPrint[idx].AutoClusterRvolThreshold == autoClusterRvolThreshold && cacheASM_FootPrint[idx].RvolAveragePeriod == rvolAveragePeriod && cacheASM_FootPrint[idx].ShowAbsorption == showAbsorption && cacheASM_FootPrint[idx].AbsorptionPercent == absorptionPercent && cacheASM_FootPrint[idx].AbsorptionDepth == absorptionDepth && cacheASM_FootPrint[idx].AbsorptionMinVolume == absorptionMinVolume && cacheASM_FootPrint[idx].AbsorptionBorderWidth == absorptionBorderWidth && cacheASM_FootPrint[idx].ShowSweep == showSweep && cacheASM_FootPrint[idx].SweepLowVolumeThreshold == sweepLowVolumeThreshold && cacheASM_FootPrint[idx].SweepMinConsecutiveLevels == sweepMinConsecutiveLevels && cacheASM_FootPrint[idx].SweepBorderWidth == sweepBorderWidth && cacheASM_FootPrint[idx].ShowExhaustion == showExhaustion && cacheASM_FootPrint[idx].ExhaustionVolumeThreshold == exhaustionVolumeThreshold && cacheASM_FootPrint[idx].ExhaustionRangeTicks == exhaustionRangeTicks && cacheASM_FootPrint[idx].ExhaustionAllowedExtensionTicks == exhaustionAllowedExtensionTicks && cacheASM_FootPrint[idx].ShowStackedImbalance == showStackedImbalance && cacheASM_FootPrint[idx].StackedImbalanceRatio == stackedImbalanceRatio && cacheASM_FootPrint[idx].StackedImbalanceMinLevels == stackedImbalanceMinLevels && cacheASM_FootPrint[idx].StackedImbalanceBorderWidth == stackedImbalanceBorderWidth && cacheASM_FootPrint[idx].EqualsInput(input))
						return cacheASM_FootPrint[idx];
			return CacheIndicator<ASM_FootPrint>(new ASM_FootPrint(){ ShowFootprint = showFootprint, BarWidthRatio = barWidthRatio, HideBelowBarSpacing = hideBelowBarSpacing, FontSize = fontSize, FontFamily = fontFamily, CandleHorizontalGap = candleHorizontalGap, BorderWidth = borderWidth, CombineTicksAbove = combineTicksAbove, SummaryFontSize = summaryFontSize, SummaryFontFamily = summaryFontFamily, SummaryVerticalOffset = summaryVerticalOffset, HideSummaryBelowBarSpacingRatio = hideSummaryBelowBarSpacingRatio, Cluster1Threshold = cluster1Threshold, Cluster1StartTime = cluster1StartTime, Cluster1EndTime = cluster1EndTime, Cluster2Threshold = cluster2Threshold, Cluster2StartTime = cluster2StartTime, Cluster2EndTime = cluster2EndTime, Cluster3Threshold = cluster3Threshold, Cluster3StartTime = cluster3StartTime, Cluster3EndTime = cluster3EndTime, Cluster4Threshold = cluster4Threshold, Cluster4StartTime = cluster4StartTime, Cluster4EndTime = cluster4EndTime, Cluster5Threshold = cluster5Threshold, Cluster5StartTime = cluster5StartTime, Cluster5EndTime = cluster5EndTime, UseAutoClusters = useAutoClusters, AutoClusterRvolThreshold = autoClusterRvolThreshold, RvolAveragePeriod = rvolAveragePeriod, ShowAbsorption = showAbsorption, AbsorptionPercent = absorptionPercent, AbsorptionDepth = absorptionDepth, AbsorptionMinVolume = absorptionMinVolume, AbsorptionBorderWidth = absorptionBorderWidth, ShowSweep = showSweep, SweepLowVolumeThreshold = sweepLowVolumeThreshold, SweepMinConsecutiveLevels = sweepMinConsecutiveLevels, SweepBorderWidth = sweepBorderWidth, ShowExhaustion = showExhaustion, ExhaustionVolumeThreshold = exhaustionVolumeThreshold, ExhaustionRangeTicks = exhaustionRangeTicks, ExhaustionAllowedExtensionTicks = exhaustionAllowedExtensionTicks, ShowStackedImbalance = showStackedImbalance, StackedImbalanceRatio = stackedImbalanceRatio, StackedImbalanceMinLevels = stackedImbalanceMinLevels, StackedImbalanceBorderWidth = stackedImbalanceBorderWidth }, input, ref cacheASM_FootPrint);
		}
	}
}

namespace NinjaTrader.NinjaScript.MarketAnalyzerColumns
{
	public partial class MarketAnalyzerColumn : MarketAnalyzerColumnBase
	{
		public Indicators.ASM_FootPrint ASM_FootPrint(bool showFootprint, double barWidthRatio, int hideBelowBarSpacing, int fontSize, string fontFamily, int candleHorizontalGap, float borderWidth, int combineTicksAbove, int summaryFontSize, string summaryFontFamily, int summaryVerticalOffset, double hideSummaryBelowBarSpacingRatio, long cluster1Threshold, DateTime cluster1StartTime, DateTime cluster1EndTime, long cluster2Threshold, DateTime cluster2StartTime, DateTime cluster2EndTime, long cluster3Threshold, DateTime cluster3StartTime, DateTime cluster3EndTime, long cluster4Threshold, DateTime cluster4StartTime, DateTime cluster4EndTime, long cluster5Threshold, DateTime cluster5StartTime, DateTime cluster5EndTime, bool useAutoClusters, double autoClusterRvolThreshold, int rvolAveragePeriod, bool showAbsorption, double absorptionPercent, int absorptionDepth, long absorptionMinVolume, float absorptionBorderWidth, bool showSweep, long sweepLowVolumeThreshold, int sweepMinConsecutiveLevels, float sweepBorderWidth, bool showExhaustion, long exhaustionVolumeThreshold, int exhaustionRangeTicks, double exhaustionAllowedExtensionTicks, bool showStackedImbalance, double stackedImbalanceRatio, int stackedImbalanceMinLevels, float stackedImbalanceBorderWidth)
		{
			return indicator.ASM_FootPrint(Input, showFootprint, barWidthRatio, hideBelowBarSpacing, fontSize, fontFamily, candleHorizontalGap, borderWidth, combineTicksAbove, summaryFontSize, summaryFontFamily, summaryVerticalOffset, hideSummaryBelowBarSpacingRatio, cluster1Threshold, cluster1StartTime, cluster1EndTime, cluster2Threshold, cluster2StartTime, cluster2EndTime, cluster3Threshold, cluster3StartTime, cluster3EndTime, cluster4Threshold, cluster4StartTime, cluster4EndTime, cluster5Threshold, cluster5StartTime, cluster5EndTime, useAutoClusters, autoClusterRvolThreshold, rvolAveragePeriod, showAbsorption, absorptionPercent, absorptionDepth, absorptionMinVolume, absorptionBorderWidth, showSweep, sweepLowVolumeThreshold, sweepMinConsecutiveLevels, sweepBorderWidth, showExhaustion, exhaustionVolumeThreshold, exhaustionRangeTicks, exhaustionAllowedExtensionTicks, showStackedImbalance, stackedImbalanceRatio, stackedImbalanceMinLevels, stackedImbalanceBorderWidth);
		}

		public Indicators.ASM_FootPrint ASM_FootPrint(ISeries<double> input , bool showFootprint, double barWidthRatio, int hideBelowBarSpacing, int fontSize, string fontFamily, int candleHorizontalGap, float borderWidth, int combineTicksAbove, int summaryFontSize, string summaryFontFamily, int summaryVerticalOffset, double hideSummaryBelowBarSpacingRatio, long cluster1Threshold, DateTime cluster1StartTime, DateTime cluster1EndTime, long cluster2Threshold, DateTime cluster2StartTime, DateTime cluster2EndTime, long cluster3Threshold, DateTime cluster3StartTime, DateTime cluster3EndTime, long cluster4Threshold, DateTime cluster4StartTime, DateTime cluster4EndTime, long cluster5Threshold, DateTime cluster5StartTime, DateTime cluster5EndTime, bool useAutoClusters, double autoClusterRvolThreshold, int rvolAveragePeriod, bool showAbsorption, double absorptionPercent, int absorptionDepth, long absorptionMinVolume, float absorptionBorderWidth, bool showSweep, long sweepLowVolumeThreshold, int sweepMinConsecutiveLevels, float sweepBorderWidth, bool showExhaustion, long exhaustionVolumeThreshold, int exhaustionRangeTicks, double exhaustionAllowedExtensionTicks, bool showStackedImbalance, double stackedImbalanceRatio, int stackedImbalanceMinLevels, float stackedImbalanceBorderWidth)
		{
			return indicator.ASM_FootPrint(input, showFootprint, barWidthRatio, hideBelowBarSpacing, fontSize, fontFamily, candleHorizontalGap, borderWidth, combineTicksAbove, summaryFontSize, summaryFontFamily, summaryVerticalOffset, hideSummaryBelowBarSpacingRatio, cluster1Threshold, cluster1StartTime, cluster1EndTime, cluster2Threshold, cluster2StartTime, cluster2EndTime, cluster3Threshold, cluster3StartTime, cluster3EndTime, cluster4Threshold, cluster4StartTime, cluster4EndTime, cluster5Threshold, cluster5StartTime, cluster5EndTime, useAutoClusters, autoClusterRvolThreshold, rvolAveragePeriod, showAbsorption, absorptionPercent, absorptionDepth, absorptionMinVolume, absorptionBorderWidth, showSweep, sweepLowVolumeThreshold, sweepMinConsecutiveLevels, sweepBorderWidth, showExhaustion, exhaustionVolumeThreshold, exhaustionRangeTicks, exhaustionAllowedExtensionTicks, showStackedImbalance, stackedImbalanceRatio, stackedImbalanceMinLevels, stackedImbalanceBorderWidth);
		}
	}
}

namespace NinjaTrader.NinjaScript.Strategies
{
	public partial class Strategy : NinjaTrader.Gui.NinjaScript.StrategyRenderBase
	{
		public Indicators.ASM_FootPrint ASM_FootPrint(bool showFootprint, double barWidthRatio, int hideBelowBarSpacing, int fontSize, string fontFamily, int candleHorizontalGap, float borderWidth, int combineTicksAbove, int summaryFontSize, string summaryFontFamily, int summaryVerticalOffset, double hideSummaryBelowBarSpacingRatio, long cluster1Threshold, DateTime cluster1StartTime, DateTime cluster1EndTime, long cluster2Threshold, DateTime cluster2StartTime, DateTime cluster2EndTime, long cluster3Threshold, DateTime cluster3StartTime, DateTime cluster3EndTime, long cluster4Threshold, DateTime cluster4StartTime, DateTime cluster4EndTime, long cluster5Threshold, DateTime cluster5StartTime, DateTime cluster5EndTime, bool useAutoClusters, double autoClusterRvolThreshold, int rvolAveragePeriod, bool showAbsorption, double absorptionPercent, int absorptionDepth, long absorptionMinVolume, float absorptionBorderWidth, bool showSweep, long sweepLowVolumeThreshold, int sweepMinConsecutiveLevels, float sweepBorderWidth, bool showExhaustion, long exhaustionVolumeThreshold, int exhaustionRangeTicks, double exhaustionAllowedExtensionTicks, bool showStackedImbalance, double stackedImbalanceRatio, int stackedImbalanceMinLevels, float stackedImbalanceBorderWidth)
		{
			return indicator.ASM_FootPrint(Input, showFootprint, barWidthRatio, hideBelowBarSpacing, fontSize, fontFamily, candleHorizontalGap, borderWidth, combineTicksAbove, summaryFontSize, summaryFontFamily, summaryVerticalOffset, hideSummaryBelowBarSpacingRatio, cluster1Threshold, cluster1StartTime, cluster1EndTime, cluster2Threshold, cluster2StartTime, cluster2EndTime, cluster3Threshold, cluster3StartTime, cluster3EndTime, cluster4Threshold, cluster4StartTime, cluster4EndTime, cluster5Threshold, cluster5StartTime, cluster5EndTime, useAutoClusters, autoClusterRvolThreshold, rvolAveragePeriod, showAbsorption, absorptionPercent, absorptionDepth, absorptionMinVolume, absorptionBorderWidth, showSweep, sweepLowVolumeThreshold, sweepMinConsecutiveLevels, sweepBorderWidth, showExhaustion, exhaustionVolumeThreshold, exhaustionRangeTicks, exhaustionAllowedExtensionTicks, showStackedImbalance, stackedImbalanceRatio, stackedImbalanceMinLevels, stackedImbalanceBorderWidth);
		}

		public Indicators.ASM_FootPrint ASM_FootPrint(ISeries<double> input , bool showFootprint, double barWidthRatio, int hideBelowBarSpacing, int fontSize, string fontFamily, int candleHorizontalGap, float borderWidth, int combineTicksAbove, int summaryFontSize, string summaryFontFamily, int summaryVerticalOffset, double hideSummaryBelowBarSpacingRatio, long cluster1Threshold, DateTime cluster1StartTime, DateTime cluster1EndTime, long cluster2Threshold, DateTime cluster2StartTime, DateTime cluster2EndTime, long cluster3Threshold, DateTime cluster3StartTime, DateTime cluster3EndTime, long cluster4Threshold, DateTime cluster4StartTime, DateTime cluster4EndTime, long cluster5Threshold, DateTime cluster5StartTime, DateTime cluster5EndTime, bool useAutoClusters, double autoClusterRvolThreshold, int rvolAveragePeriod, bool showAbsorption, double absorptionPercent, int absorptionDepth, long absorptionMinVolume, float absorptionBorderWidth, bool showSweep, long sweepLowVolumeThreshold, int sweepMinConsecutiveLevels, float sweepBorderWidth, bool showExhaustion, long exhaustionVolumeThreshold, int exhaustionRangeTicks, double exhaustionAllowedExtensionTicks, bool showStackedImbalance, double stackedImbalanceRatio, int stackedImbalanceMinLevels, float stackedImbalanceBorderWidth)
		{
			return indicator.ASM_FootPrint(input, showFootprint, barWidthRatio, hideBelowBarSpacing, fontSize, fontFamily, candleHorizontalGap, borderWidth, combineTicksAbove, summaryFontSize, summaryFontFamily, summaryVerticalOffset, hideSummaryBelowBarSpacingRatio, cluster1Threshold, cluster1StartTime, cluster1EndTime, cluster2Threshold, cluster2StartTime, cluster2EndTime, cluster3Threshold, cluster3StartTime, cluster3EndTime, cluster4Threshold, cluster4StartTime, cluster4EndTime, cluster5Threshold, cluster5StartTime, cluster5EndTime, useAutoClusters, autoClusterRvolThreshold, rvolAveragePeriod, showAbsorption, absorptionPercent, absorptionDepth, absorptionMinVolume, absorptionBorderWidth, showSweep, sweepLowVolumeThreshold, sweepMinConsecutiveLevels, sweepBorderWidth, showExhaustion, exhaustionVolumeThreshold, exhaustionRangeTicks, exhaustionAllowedExtensionTicks, showStackedImbalance, stackedImbalanceRatio, stackedImbalanceMinLevels, stackedImbalanceBorderWidth);
		}
	}
}

#endregion
