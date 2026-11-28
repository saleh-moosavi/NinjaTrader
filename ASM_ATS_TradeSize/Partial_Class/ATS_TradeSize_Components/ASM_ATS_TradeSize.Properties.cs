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
    }
}
