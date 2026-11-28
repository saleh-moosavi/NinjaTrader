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

        [NinjaScriptProperty]
        [Range(0, 2)]
        [Display(Name = "Tape Mode (0=Raw, 1=Basic, 2=Hybrid)", Order = 1, GroupName = "1. Tape")]
        public int TapeMode { get; set; }

        [NinjaScriptProperty]
        [Range(1, 5000)]
        [Display(Name = "Aggregation Threshold (ms)", Order = 2, GroupName = "1. Tape")]
        public int SubsecAggregationThreshold { get; set; }

        [NinjaScriptProperty]
        [Display(Name = "Use Up/Down Tick Rule Inside Spread", Order = 3, GroupName = "1. Tape")]
        public bool UseUpDownTickRuleForIntraspread { get; set; }

        [NinjaScriptProperty]
        [Display(Name = "Track Bid/Ask Separately (BboProvider)", Order = 4, GroupName = "1. Tape")]
        public bool UseSeparateBboProvider { get; set; }

        [NinjaScriptProperty]
        [Range(0, 2)]
        [Display(Name = "Size Filter Mode (0=>=, 1=<=, 2=InBetween)", Order = 1, GroupName = "2. Filters")]
        public int FilteringMode { get; set; }

        [NinjaScriptProperty]
        [Range(1, long.MaxValue)]
        [Display(Name = "Filter Size", Order = 2, GroupName = "2. Filters")]
        public long FilterSize { get; set; }

        [NinjaScriptProperty]
        [Range(1, long.MaxValue)]
        [Display(Name = "Filter Size Min", Order = 3, GroupName = "2. Filters")]
        public long FilterSizeMin { get; set; }

        [NinjaScriptProperty]
        [Range(1, long.MaxValue)]
        [Display(Name = "Filter Size Max", Order = 4, GroupName = "2. Filters")]
        public long FilterSizeMax { get; set; }

        [NinjaScriptProperty]
        [Range(0, 3)]
        [Display(Name = "Side Filter (0=All, 1=AtBid, 2=AtAsk, 3=IntraSpread)", Order = 5, GroupName = "2. Filters")]
        public int FilteringBySideMode { get; set; }

        [NinjaScriptProperty]
        [Range(1, long.MaxValue)]
        [Display(Name = "Big Trade Size", Order = 6, GroupName = "2. Filters")]
        public long BigTradeSize { get; set; }

        [NinjaScriptProperty]
        [Display(Name = "Show Only Big Trades", Order = 7, GroupName = "2. Filters")]
        public bool ShowOnlyBigTrades { get; set; }

        [NinjaScriptProperty]
        [Display(Name = "Require Split Fills (SF > 1)", Order = 8, GroupName = "2. Filters")]
        public bool RequireSplitFills { get; set; }

        [NinjaScriptProperty]
        [Range(0, 100000)]
        [Display(Name = "Max Labels On Chart (0 = unlimited)", Order = 1, GroupName = "3. Display")]
        public int MaxLabelsOnChart { get; set; }

        [NinjaScriptProperty]
        [Range(1, 72)]
        [Display(Name = "Font Size", Order = 2, GroupName = "3. Display")]
        public int FontSize { get; set; }

        [NinjaScriptProperty]
        [Range(1, 72)]
        [Display(Name = "Big Trade Font Size", Order = 3, GroupName = "3. Display")]
        public int BigTradeFontSize { get; set; }

        [NinjaScriptProperty]
        [Display(Name = "Show Quantity", Order = 4, GroupName = "3. Display")]
        public bool ShowQuantity { get; set; }

        [NinjaScriptProperty]
        [Display(Name = "Show Split-Fill Count (SF)", Order = 5, GroupName = "3. Display")]
        public bool ShowSplitFillCount { get; set; }

        [NinjaScriptProperty]
        [Display(Name = "Show Time", Order = 6, GroupName = "3. Display")]
        public bool ShowTime { get; set; }

        [NinjaScriptProperty]
        [Display(Name = "Show Cumulative Delta", Order = 7, GroupName = "3. Display")]
        public bool ShowCumDelta { get; set; }
		
		[NinjaScriptProperty]
[Display(Name = "Show Big Trade Price Movement", Order = 8, GroupName = "3. Display")]
public bool ShowBigTradePriceMovement { get; set; }

        [NinjaScriptProperty]
        [Range(-50, 50)]
        [Display(Name = "Bar Offset (right +, left -)", Order = 8, GroupName = "3. Display")]
        public int BarOffset { get; set; }

        [NinjaScriptProperty]
        [Range(-50, 50)]
        [Display(Name = "Vertical Offset (ticks)", Order = 9, GroupName = "3. Display")]
        public int VerticalOffsetTicks { get; set; }

        [XmlIgnore]
        [Display(Name = "Buy Color", Order = 10, GroupName = "3. Display")]
        public Brush BuyColor { get; set; }

        [XmlIgnore]
        [Display(Name = "Sell Color", Order = 11, GroupName = "3. Display")]
        public Brush SellColor { get; set; }

        [XmlIgnore]
        [Display(Name = "Unknown Color", Order = 12, GroupName = "3. Display")]
        public Brush UnknownColor { get; set; }

        [XmlIgnore]
        [Display(Name = "Big Buy Color", Order = 13, GroupName = "3. Display")]
        public Brush BigBuyColor { get; set; }

        [XmlIgnore]
        [Display(Name = "Big Sell Color", Order = 14, GroupName = "3. Display")]
        public Brush BigSellColor { get; set; }

        [NinjaScriptProperty]
        [Display(Name = "Buy Show Background", Order = 15, GroupName = "3. Display")]
        public bool BuyShowBackground { get; set; }

        [XmlIgnore]
        [Display(Name = "Buy Background Color", Order = 16, GroupName = "3. Display")]
        public Brush BuyBackgroundColor { get; set; }

        [XmlIgnore]
        [Display(Name = "Buy Border Color", Order = 17, GroupName = "3. Display")]
        public Brush BuyBorderColor { get; set; }

        [NinjaScriptProperty]
        [Display(Name = "Sell Show Background", Order = 18, GroupName = "3. Display")]
        public bool SellShowBackground { get; set; }

        [XmlIgnore]
        [Display(Name = "Sell Background Color", Order = 19, GroupName = "3. Display")]
        public Brush SellBackgroundColor { get; set; }

        [XmlIgnore]
        [Display(Name = "Sell Border Color", Order = 20, GroupName = "3. Display")]
        public Brush SellBorderColor { get; set; }

        [NinjaScriptProperty]
        [Range(0, 10)]
        [Display(Name = "Border Width (0 = no border)", Order = 21, GroupName = "3. Display")]
        public int BorderWidth { get; set; }

        [NinjaScriptProperty]
        [Display(Name = "Enable Debug Print", Order = 1, GroupName = "4. Debug")]
        public bool EnableDebugPrint { get; set; }

        [NinjaScriptProperty]
        [Display(Name = "Debug: Bypass All Filters", Order = 2, GroupName = "4. Debug")]
        public bool DebugBypassFilters { get; set; }

        [Browsable(false), XmlIgnore]
        public IList<StrMarkedTradeCopy> MarkedTrades { get { return markedTrades; } }

        private static string SerializeBrush(Brush brush)
        {
            var solid = brush as SolidColorBrush;
            return solid == null ? string.Empty : solid.Color.ToString(CultureInfo.InvariantCulture);
        }

        private static Brush DeserializeBrush(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return null;
            try
            {
                object converted = ColorConverter.ConvertFromString(value);
                if (converted == null) return null;
                var brush = new SolidColorBrush((Color)converted);
                brush.Freeze();
                return brush;
            }
            catch { return null; }
        }

        [Browsable(false), XmlElement("BuyColor")]
        public string BuyColorSerializable
        {
            get { return SerializeBrush(BuyColor); }
            set { BuyColor = DeserializeBrush(value); }
        }

        [Browsable(false), XmlElement("SellColor")]
        public string SellColorSerializable
        {
            get { return SerializeBrush(SellColor); }
            set { SellColor = DeserializeBrush(value); }
        }

        [Browsable(false), XmlElement("UnknownColor")]
        public string UnknownColorSerializable
        {
            get { return SerializeBrush(UnknownColor); }
            set { UnknownColor = DeserializeBrush(value); }
        }

        [Browsable(false), XmlElement("BigBuyColor")]
        public string BigBuyColorSerializable
        {
            get { return SerializeBrush(BigBuyColor); }
            set { BigBuyColor = DeserializeBrush(value); }
        }

        [Browsable(false), XmlElement("BigSellColor")]
        public string BigSellColorSerializable
        {
            get { return SerializeBrush(BigSellColor); }
            set { BigSellColor = DeserializeBrush(value); }
        }

        [Browsable(false), XmlElement("BuyBackgroundColor")]
        public string BuyBackgroundColorSerializable
        {
            get { return SerializeBrush(BuyBackgroundColor); }
            set { BuyBackgroundColor = DeserializeBrush(value); }
        }

        [Browsable(false), XmlElement("BuyBorderColor")]
        public string BuyBorderColorSerializable
        {
            get { return SerializeBrush(BuyBorderColor); }
            set { BuyBorderColor = DeserializeBrush(value); }
        }

        [Browsable(false), XmlElement("SellBackgroundColor")]
        public string SellBackgroundColorSerializable
        {
            get { return SerializeBrush(SellBackgroundColor); }
            set { SellBackgroundColor = DeserializeBrush(value); }
        }

        [Browsable(false), XmlElement("SellBorderColor")]
        public string SellBorderColorSerializable
        {
            get { return SerializeBrush(SellBorderColor); }
            set { SellBorderColor = DeserializeBrush(value); }
        }
    }
}
