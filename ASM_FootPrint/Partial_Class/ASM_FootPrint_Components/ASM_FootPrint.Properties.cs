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

        [NinjaScriptProperty][Range(0.5, 20.0)]
        [Display(Name = "Sweep Border Width", Order = 4, GroupName = "Sweep")]
        public float SweepBorderWidth { get; set; }

        [XmlIgnore][Display(Name = "Sweep Border Color", Order = 5, GroupName = "Sweep")]
        public WpfBrush SweepBorderColor { get; set; }
        [Browsable(false)] public string SweepBorderColorSerializable
        { get { return Serialize.BrushToString(SweepBorderColor); } set { SweepBorderColor = Serialize.StringToBrush(value); } }

        [XmlIgnore][Display(Name = "Sweep Background", Order = 6, GroupName = "Sweep")]
        public WpfBrush SweepBackgroundColor { get; set; }
        [Browsable(false)] public string SweepBackgroundColorSerializable
        { get { return Serialize.BrushToString(SweepBackgroundColor); } set { SweepBackgroundColor = Serialize.StringToBrush(value); } }
        #endregion

        #region Exhaustion Settings
        [NinjaScriptProperty]
        [Display(Name = "Show Exhaustion", Order = 1, GroupName = "Exhaustion")]
        public bool ShowExhaustion { get; set; }

        [NinjaScriptProperty][Range(0, 1000000000)]
        [Display(Name = "Exhaustion Volume Threshold", Order = 2, GroupName = "Exhaustion")]
        public long ExhaustionVolumeThreshold { get; set; }

        [NinjaScriptProperty][Range(0, 50)]
        [Display(Name = "Exhaustion Range (ticks from extreme)", Order = 3, GroupName = "Exhaustion")]
        public int ExhaustionRangeTicks { get; set; }

        [NinjaScriptProperty][Range(0.5, 20.0)]
        [Display(Name = "Exhaustion Border Width", Order = 4, GroupName = "Exhaustion")]
        public float ExhaustionBorderWidth { get; set; }

        [XmlIgnore][Display(Name = "Exhaustion Border Color", Order = 5, GroupName = "Exhaustion")]
        public WpfBrush ExhaustionBorderColor { get; set; }
        [Browsable(false)] public string ExhaustionBorderColorSerializable
        { get { return Serialize.BrushToString(ExhaustionBorderColor); } set { ExhaustionBorderColor = Serialize.StringToBrush(value); } }

        [XmlIgnore][Display(Name = "Exhaustion Background", Order = 6, GroupName = "Exhaustion")]
        public WpfBrush ExhaustionBackgroundColor { get; set; }
        [Browsable(false)] public string ExhaustionBackgroundColorSerializable
        { get { return Serialize.BrushToString(ExhaustionBackgroundColor); } set { ExhaustionBackgroundColor = Serialize.StringToBrush(value); } }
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

        [XmlIgnore][Display(Name = "Stacked Bid Background", Order = 6, GroupName = "Stacked Imbalance")]
        public WpfBrush StackedBidBackgroundColor { get; set; }
        [Browsable(false)] public string StackedBidBackgroundColorSerializable
        { get { return Serialize.BrushToString(StackedBidBackgroundColor); } set { StackedBidBackgroundColor = Serialize.StringToBrush(value); } }

        [XmlIgnore][Display(Name = "Stacked Ask Border Color", Order = 7, GroupName = "Stacked Imbalance")]
        public WpfBrush StackedAskBorderColor { get; set; }
        [Browsable(false)] public string StackedAskBorderColorSerializable
        { get { return Serialize.BrushToString(StackedAskBorderColor); } set { StackedAskBorderColor = Serialize.StringToBrush(value); } }

        [XmlIgnore][Display(Name = "Stacked Ask Background", Order = 8, GroupName = "Stacked Imbalance")]
        public WpfBrush StackedAskBackgroundColor { get; set; }
        [Browsable(false)] public string StackedAskBackgroundColorSerializable
        { get { return Serialize.BrushToString(StackedAskBackgroundColor); } set { StackedAskBackgroundColor = Serialize.StringToBrush(value); } }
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
    }
}
