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
    public static class TapeConstCopy
    {
        public const int Tape_Raw = 0;
        public const int Tape_Basic = 1;
        public const int Tape_Hybrid = 2;

        public const int Filter_GE = 0;
        public const int Filter_LE = 1;
        public const int Filter_Between = 2;

        public const int Side_All = 0;
        public const int Side_AtBid = 1;
        public const int Side_AtAsk = 2;
        public const int Side_IntraSpread = 3;

        public const int Loc_Unknown = 0;
        public const int Loc_AtBid = 1;
        public const int Loc_AtAsk = 2;
        public const int Loc_IntraSpread = 3;
        public const int Loc_Mixed = 4;

        public const int Side_Unknown = 0;
        public const int Side_Sell = 1;
        public const int Side_Buy = 2;
    }

    public class BboProviderCopy
    {
        private const double PriceScale = 10000000.0;

        private long bid;
        private long ask;

        public double Bid { get { return ConvertPrice(bid); } }
        public double Ask { get { return ConvertPrice(ask); } }
        public bool HasTwoSidedQuote { get { return bid > 0 && ask > 0; } }
        public bool IsCrossed { get { return HasTwoSidedQuote && ask < bid; } }

        public void SetBid(double price)
        {
            long scaled = ToScaled(price);
            if (scaled <= 0 || scaled == bid) return;
            bid = scaled;
        }

        public void SetAsk(double price)
        {
            long scaled = ToScaled(price);
            if (scaled <= 0 || scaled == ask) return;
            ask = scaled;
        }

        public void Reset()
        {
            bid = 0;
            ask = 0;
        }

        private static long ToScaled(double price)
        {
            if (price <= 0 || double.IsNaN(price) || double.IsInfinity(price))
                return 0;
            return (long)Math.Round(price * PriceScale, MidpointRounding.AwayFromZero);
        }

        private static double ConvertPrice(long scaled)
        {
            return scaled <= 0 ? 0.0 : scaled / PriceScale;
        }
    }

    public struct StrMarkedTradeCopy
    {
        public int Index;
        public DateTime Time;
        public double Price;
        public long Size;
        public int Side;
        public int NumOfFills;
        public int Location;
        public bool IsBigTrade;
        public long CumulativeDeltaAtTrade;
    }

    [Description("ASM Reconstructed Tape (Copy) - CME-style aggressor classification, sub-second split-fill aggregation, big-trade detection, cumulative delta.")]
    public class ASM_Reconstructed_Tape : Indicator
    {
        private BboProviderCopy bbo;
        private double lastTradePrice;
        private int lastTradeSide;

        private bool windowOpen;
        private DateTime windowStartTime;
        private DateTime windowEndTime;
        private double windowNotional;
        private long windowVolume;
        private int windowFills;
        private int windowSide;
        private int windowLocation;

        private readonly List<StrMarkedTradeCopy> markedTrades = new List<StrMarkedTradeCopy>();
        private readonly Queue<string> drawnTags = new Queue<string>();
        private int tradeIndex;
        private long totalPrints;

        private long cumulativeDelta;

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

        public void FlushWindow()
        {
            if (windowOpen) CloseWindow();
        }

        protected override void OnStateChange()
        {
            if (State == State.SetDefaults)
            {
                Name = "ASM_Reconstructed_Tape";
                Description = "ASM Reconstructed Tape (Copy)";
                Calculate = Calculate.OnEachTick;
                IsOverlay = true;
                DisplayInDataBox = false;
                DrawOnPricePanel = true;
                PaintPriceMarkers = false;
                ScaleJustification = ScaleJustification.Right;
                IsSuspendedWhileInactive = true;

                TapeMode = TapeConstCopy.Tape_Basic;
                SubsecAggregationThreshold = 50;
                UseUpDownTickRuleForIntraspread = true;
                UseSeparateBboProvider = true;

                FilteringMode = TapeConstCopy.Filter_GE;
                FilterSize = 100;
                FilterSizeMin = 100;
                FilterSizeMax = 500;
                FilteringBySideMode = TapeConstCopy.Side_All;
                BigTradeSize = 15;
                ShowOnlyBigTrades = false;
                RequireSplitFills = false;

                MaxLabelsOnChart = 0;
                FontSize = 8;
                BigTradeFontSize = 12;
                ShowQuantity = true;
                ShowSplitFillCount = false;
                ShowTime = false;
                ShowCumDelta = false;

                BarOffset = 3;
                VerticalOffsetTicks = 0;

                BuyColor = Brushes.Lime;
                SellColor = Brushes.Red;
                UnknownColor = Brushes.Gray;
                BigBuyColor = Brushes.Cyan;
                BigSellColor = Brushes.Magenta;

                BuyShowBackground = true;
                BuyBackgroundColor = Brushes.Black;
                BuyBackgroundColor.Freeze();
                BuyBorderColor = Brushes.Lime;
                BuyBorderColor.Freeze();

                SellShowBackground = true;
                SellBackgroundColor = Brushes.Black;
                SellBackgroundColor.Freeze();
                SellBorderColor = Brushes.Red;
                SellBorderColor.Freeze();

                BorderWidth = 1;

                EnableDebugPrint = false;
                DebugBypassFilters = false;
            }
            else if (State == State.DataLoaded)
            {
                bbo = new BboProviderCopy();
                ResetState();

                if (EnableDebugPrint)
                {
                    Print("=== ASM_Reconstructed_Tape Loaded ===");
                    Print("State=" + State + " | IsTickReplay=" + Bars.IsTickReplay);
                }
            }
            else if (State == State.Realtime)
            {
                if (bbo != null) bbo.Reset();
                lastTradePrice = 0;
                lastTradeSide = TapeConstCopy.Side_Unknown;
                cumulativeDelta = 0;
            }
            else if (State == State.Transition)
            {
                FlushWindow();
            }
            else if (State == State.Terminated)
            {
                FlushWindow();
                if (EnableDebugPrint)
                {
                    Print("=== ASM_Reconstructed_Tape Terminated ===");
                    Print("TotalPrints=" + totalPrints + " | MarkedTrades=" + markedTrades.Count);
                }
            }
        }

        protected override void OnBarUpdate()
{
    if (State == State.Realtime && windowOpen
        && (DateTime.Now - windowEndTime).TotalMilliseconds > SubsecAggregationThreshold)
    {
        CloseWindow();
    }
}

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

            if (windowOpen &&
                (e.Time - windowEndTime).TotalMilliseconds > SubsecAggregationThreshold)
            {
                CloseWindow();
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

            markedTrades.Add(trade);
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

        private void DrawMarkedTrade(StrMarkedTradeCopy trade)
        {
            if (CurrentBar < 0 || BarsInProgress != 0) return;

            string tag = "ASMRT" + trade.Index;
            drawnTags.Enqueue(tag);

            bool isBuy = trade.Side == TapeConstCopy.Side_Buy;
            bool isSell = trade.Side == TapeConstCopy.Side_Sell;

            Brush textBrush = SelectTextBrush(trade);

            int fs = FontSize;
            if (trade.IsBigTrade)
                fs = BigTradeFontSize;
            else if (TapeMode == TapeConstCopy.Tape_Hybrid && trade.NumOfFills > 1)
                fs = Math.Max(FontSize, BigTradeFontSize - 1);

            double tradePrice = trade.Price;

            double labelY = tradePrice;
            if (VerticalOffsetTicks != 0 && TickSize > 0)
                labelY += VerticalOffsetTicks * TickSize;

            int barIdx = BarOffset;

            bool showBg;
            Brush bgBrush;
            Brush borderBrush;

            if (isBuy)
            {
                showBg = BuyShowBackground;
                bgBrush = BuyBackgroundColor ?? Brushes.Black;
                borderBrush = BuyBorderColor ?? Brushes.LimeGreen;
            }
            else if (isSell)
            {
                showBg = SellShowBackground;
                bgBrush = SellBackgroundColor ?? Brushes.Black;
                borderBrush = SellBorderColor ?? Brushes.OrangeRed;
            }
            else
            {
                showBg = BuyShowBackground;
                bgBrush = Brushes.Black;
                borderBrush = Brushes.Gray;
            }

            if (!showBg) bgBrush = Brushes.Transparent;
            if (BorderWidth <= 0) borderBrush = Brushes.Transparent;

            if ((BarOffset != 0 || VerticalOffsetTicks != 0) && TickSize > 0)
            {
                string lineTag = tag + "_L";
                drawnTags.Enqueue(lineTag);

                Draw.Line(this, lineTag, false, 0, tradePrice, barIdx, labelY,
                          textBrush, DashStyleHelper.Solid, 1);
            }

            Draw.Text(this, tag, true, BuildLabel(trade), barIdx, labelY, 0, textBrush,
                      new SimpleFont("Arial", fs),
                      System.Windows.TextAlignment.Center,
                      borderBrush,
                      bgBrush,
                      100);
        }

        private Brush SelectTextBrush(StrMarkedTradeCopy trade)
        {
            bool buy = trade.Side == TapeConstCopy.Side_Buy;
            bool sell = trade.Side == TapeConstCopy.Side_Sell;

            if (trade.IsBigTrade)
            {
                if (buy) return BigBuyColor ?? Brushes.Cyan;
                if (sell) return BigSellColor ?? Brushes.Magenta;
            }

            if (buy) return BuyColor ?? Brushes.LimeGreen;
            if (sell) return SellColor ?? Brushes.OrangeRed;

            return UnknownColor ?? Brushes.Gray;
        }

        private string BuildLabel(StrMarkedTradeCopy trade)
        {
            var sb = new StringBuilder();

            if (ShowTime)
                sb.Append(trade.Time.ToString("HH:mm:ss.fff", CultureInfo.InvariantCulture)).Append(' ');

            if (ShowQuantity)
                sb.Append(trade.Size.ToString(CultureInfo.InvariantCulture));

            if (ShowSplitFillCount || TapeMode == TapeConstCopy.Tape_Hybrid)
            {
                if (sb.Length > 0) sb.Append(" | ");
                sb.Append('x').Append(trade.NumOfFills.ToString(CultureInfo.InvariantCulture));
            }

            if (ShowCumDelta)
            {
                if (sb.Length > 0) sb.Append(" | ");
                long cd = trade.CumulativeDeltaAtTrade;
                if (cd >= 0) sb.Append("D+").Append(cd.ToString(CultureInfo.InvariantCulture));
                else sb.Append("D-").Append(Math.Abs(cd).ToString(CultureInfo.InvariantCulture));
            }

            if (sb.Length == 0) sb.Append(trade.Size.ToString(CultureInfo.InvariantCulture));

            return sb.ToString();
        }

        private void PruneOldLabels()
        {
            if (MaxLabelsOnChart <= 0) return;
            while (drawnTags.Count > MaxLabelsOnChart)
                RemoveDrawObject(drawnTags.Dequeue());
        }

        private void ResetState()
        {
            windowOpen = false;
            windowStartTime = DateTime.MinValue;
            windowEndTime = DateTime.MinValue;
            windowNotional = 0;
            windowVolume = 0;
            windowFills = 0;
            windowSide = TapeConstCopy.Side_Unknown;
            windowLocation = TapeConstCopy.Loc_Unknown;

            lastTradePrice = 0;
            lastTradeSide = TapeConstCopy.Side_Unknown;

            markedTrades.Clear();
            drawnTags.Clear();
            tradeIndex = 0;
            totalPrints = 0;
            cumulativeDelta = 0;
        }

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

#region NinjaScript generated code. Neither change nor remove.

namespace NinjaTrader.NinjaScript.Indicators
{
	public partial class Indicator : NinjaTrader.Gui.NinjaScript.IndicatorRenderBase
	{
		private ASM_Reconstructed_Tape[] cacheASM_Reconstructed_Tape;
		public ASM_Reconstructed_Tape ASM_Reconstructed_Tape(int tapeMode, int subsecAggregationThreshold, bool useUpDownTickRuleForIntraspread, bool useSeparateBboProvider, int filteringMode, long filterSize, long filterSizeMin, long filterSizeMax, int filteringBySideMode, long bigTradeSize, bool showOnlyBigTrades, bool requireSplitFills, int maxLabelsOnChart, int fontSize, int bigTradeFontSize, bool showQuantity, bool showSplitFillCount, bool showTime, bool showCumDelta, int barOffset, int verticalOffsetTicks, bool buyShowBackground, bool sellShowBackground, int borderWidth, bool enableDebugPrint, bool debugBypassFilters)
		{
			return ASM_Reconstructed_Tape(Input, tapeMode, subsecAggregationThreshold, useUpDownTickRuleForIntraspread, useSeparateBboProvider, filteringMode, filterSize, filterSizeMin, filterSizeMax, filteringBySideMode, bigTradeSize, showOnlyBigTrades, requireSplitFills, maxLabelsOnChart, fontSize, bigTradeFontSize, showQuantity, showSplitFillCount, showTime, showCumDelta, barOffset, verticalOffsetTicks, buyShowBackground, sellShowBackground, borderWidth, enableDebugPrint, debugBypassFilters);
		}

		public ASM_Reconstructed_Tape ASM_Reconstructed_Tape(ISeries<double> input, int tapeMode, int subsecAggregationThreshold, bool useUpDownTickRuleForIntraspread, bool useSeparateBboProvider, int filteringMode, long filterSize, long filterSizeMin, long filterSizeMax, int filteringBySideMode, long bigTradeSize, bool showOnlyBigTrades, bool requireSplitFills, int maxLabelsOnChart, int fontSize, int bigTradeFontSize, bool showQuantity, bool showSplitFillCount, bool showTime, bool showCumDelta, int barOffset, int verticalOffsetTicks, bool buyShowBackground, bool sellShowBackground, int borderWidth, bool enableDebugPrint, bool debugBypassFilters)
		{
			if (cacheASM_Reconstructed_Tape != null)
				for (int idx = 0; idx < cacheASM_Reconstructed_Tape.Length; idx++)
					if (cacheASM_Reconstructed_Tape[idx] != null && cacheASM_Reconstructed_Tape[idx].TapeMode == tapeMode && cacheASM_Reconstructed_Tape[idx].SubsecAggregationThreshold == subsecAggregationThreshold && cacheASM_Reconstructed_Tape[idx].UseUpDownTickRuleForIntraspread == useUpDownTickRuleForIntraspread && cacheASM_Reconstructed_Tape[idx].UseSeparateBboProvider == useSeparateBboProvider && cacheASM_Reconstructed_Tape[idx].FilteringMode == filteringMode && cacheASM_Reconstructed_Tape[idx].FilterSize == filterSize && cacheASM_Reconstructed_Tape[idx].FilterSizeMin == filterSizeMin && cacheASM_Reconstructed_Tape[idx].FilterSizeMax == filterSizeMax && cacheASM_Reconstructed_Tape[idx].FilteringBySideMode == filteringBySideMode && cacheASM_Reconstructed_Tape[idx].BigTradeSize == bigTradeSize && cacheASM_Reconstructed_Tape[idx].ShowOnlyBigTrades == showOnlyBigTrades && cacheASM_Reconstructed_Tape[idx].RequireSplitFills == requireSplitFills && cacheASM_Reconstructed_Tape[idx].MaxLabelsOnChart == maxLabelsOnChart && cacheASM_Reconstructed_Tape[idx].FontSize == fontSize && cacheASM_Reconstructed_Tape[idx].BigTradeFontSize == bigTradeFontSize && cacheASM_Reconstructed_Tape[idx].ShowQuantity == showQuantity && cacheASM_Reconstructed_Tape[idx].ShowSplitFillCount == showSplitFillCount && cacheASM_Reconstructed_Tape[idx].ShowTime == showTime && cacheASM_Reconstructed_Tape[idx].ShowCumDelta == showCumDelta && cacheASM_Reconstructed_Tape[idx].BarOffset == barOffset && cacheASM_Reconstructed_Tape[idx].VerticalOffsetTicks == verticalOffsetTicks && cacheASM_Reconstructed_Tape[idx].BuyShowBackground == buyShowBackground && cacheASM_Reconstructed_Tape[idx].SellShowBackground == sellShowBackground && cacheASM_Reconstructed_Tape[idx].BorderWidth == borderWidth && cacheASM_Reconstructed_Tape[idx].EnableDebugPrint == enableDebugPrint && cacheASM_Reconstructed_Tape[idx].DebugBypassFilters == debugBypassFilters && cacheASM_Reconstructed_Tape[idx].EqualsInput(input))
						return cacheASM_Reconstructed_Tape[idx];
			return CacheIndicator<ASM_Reconstructed_Tape>(new ASM_Reconstructed_Tape(){ TapeMode = tapeMode, SubsecAggregationThreshold = subsecAggregationThreshold, UseUpDownTickRuleForIntraspread = useUpDownTickRuleForIntraspread, UseSeparateBboProvider = useSeparateBboProvider, FilteringMode = filteringMode, FilterSize = filterSize, FilterSizeMin = filterSizeMin, FilterSizeMax = filterSizeMax, FilteringBySideMode = filteringBySideMode, BigTradeSize = bigTradeSize, ShowOnlyBigTrades = showOnlyBigTrades, RequireSplitFills = requireSplitFills, MaxLabelsOnChart = maxLabelsOnChart, FontSize = fontSize, BigTradeFontSize = bigTradeFontSize, ShowQuantity = showQuantity, ShowSplitFillCount = showSplitFillCount, ShowTime = showTime, ShowCumDelta = showCumDelta, BarOffset = barOffset, VerticalOffsetTicks = verticalOffsetTicks, BuyShowBackground = buyShowBackground, SellShowBackground = sellShowBackground, BorderWidth = borderWidth, EnableDebugPrint = enableDebugPrint, DebugBypassFilters = debugBypassFilters }, input, ref cacheASM_Reconstructed_Tape);
		}
	}
}

namespace NinjaTrader.NinjaScript.MarketAnalyzerColumns
{
	public partial class MarketAnalyzerColumn : MarketAnalyzerColumnBase
	{
		public Indicators.ASM_Reconstructed_Tape ASM_Reconstructed_Tape(int tapeMode, int subsecAggregationThreshold, bool useUpDownTickRuleForIntraspread, bool useSeparateBboProvider, int filteringMode, long filterSize, long filterSizeMin, long filterSizeMax, int filteringBySideMode, long bigTradeSize, bool showOnlyBigTrades, bool requireSplitFills, int maxLabelsOnChart, int fontSize, int bigTradeFontSize, bool showQuantity, bool showSplitFillCount, bool showTime, bool showCumDelta, int barOffset, int verticalOffsetTicks, bool buyShowBackground, bool sellShowBackground, int borderWidth, bool enableDebugPrint, bool debugBypassFilters)
		{
			return indicator.ASM_Reconstructed_Tape(Input, tapeMode, subsecAggregationThreshold, useUpDownTickRuleForIntraspread, useSeparateBboProvider, filteringMode, filterSize, filterSizeMin, filterSizeMax, filteringBySideMode, bigTradeSize, showOnlyBigTrades, requireSplitFills, maxLabelsOnChart, fontSize, bigTradeFontSize, showQuantity, showSplitFillCount, showTime, showCumDelta, barOffset, verticalOffsetTicks, buyShowBackground, sellShowBackground, borderWidth, enableDebugPrint, debugBypassFilters);
		}

		public Indicators.ASM_Reconstructed_Tape ASM_Reconstructed_Tape(ISeries<double> input , int tapeMode, int subsecAggregationThreshold, bool useUpDownTickRuleForIntraspread, bool useSeparateBboProvider, int filteringMode, long filterSize, long filterSizeMin, long filterSizeMax, int filteringBySideMode, long bigTradeSize, bool showOnlyBigTrades, bool requireSplitFills, int maxLabelsOnChart, int fontSize, int bigTradeFontSize, bool showQuantity, bool showSplitFillCount, bool showTime, bool showCumDelta, int barOffset, int verticalOffsetTicks, bool buyShowBackground, bool sellShowBackground, int borderWidth, bool enableDebugPrint, bool debugBypassFilters)
		{
			return indicator.ASM_Reconstructed_Tape(input, tapeMode, subsecAggregationThreshold, useUpDownTickRuleForIntraspread, useSeparateBboProvider, filteringMode, filterSize, filterSizeMin, filterSizeMax, filteringBySideMode, bigTradeSize, showOnlyBigTrades, requireSplitFills, maxLabelsOnChart, fontSize, bigTradeFontSize, showQuantity, showSplitFillCount, showTime, showCumDelta, barOffset, verticalOffsetTicks, buyShowBackground, sellShowBackground, borderWidth, enableDebugPrint, debugBypassFilters);
		}
	}
}

namespace NinjaTrader.NinjaScript.Strategies
{
	public partial class Strategy : NinjaTrader.Gui.NinjaScript.StrategyRenderBase
	{
		public Indicators.ASM_Reconstructed_Tape ASM_Reconstructed_Tape(int tapeMode, int subsecAggregationThreshold, bool useUpDownTickRuleForIntraspread, bool useSeparateBboProvider, int filteringMode, long filterSize, long filterSizeMin, long filterSizeMax, int filteringBySideMode, long bigTradeSize, bool showOnlyBigTrades, bool requireSplitFills, int maxLabelsOnChart, int fontSize, int bigTradeFontSize, bool showQuantity, bool showSplitFillCount, bool showTime, bool showCumDelta, int barOffset, int verticalOffsetTicks, bool buyShowBackground, bool sellShowBackground, int borderWidth, bool enableDebugPrint, bool debugBypassFilters)
		{
			return indicator.ASM_Reconstructed_Tape(Input, tapeMode, subsecAggregationThreshold, useUpDownTickRuleForIntraspread, useSeparateBboProvider, filteringMode, filterSize, filterSizeMin, filterSizeMax, filteringBySideMode, bigTradeSize, showOnlyBigTrades, requireSplitFills, maxLabelsOnChart, fontSize, bigTradeFontSize, showQuantity, showSplitFillCount, showTime, showCumDelta, barOffset, verticalOffsetTicks, buyShowBackground, sellShowBackground, borderWidth, enableDebugPrint, debugBypassFilters);
		}

		public Indicators.ASM_Reconstructed_Tape ASM_Reconstructed_Tape(ISeries<double> input , int tapeMode, int subsecAggregationThreshold, bool useUpDownTickRuleForIntraspread, bool useSeparateBboProvider, int filteringMode, long filterSize, long filterSizeMin, long filterSizeMax, int filteringBySideMode, long bigTradeSize, bool showOnlyBigTrades, bool requireSplitFills, int maxLabelsOnChart, int fontSize, int bigTradeFontSize, bool showQuantity, bool showSplitFillCount, bool showTime, bool showCumDelta, int barOffset, int verticalOffsetTicks, bool buyShowBackground, bool sellShowBackground, int borderWidth, bool enableDebugPrint, bool debugBypassFilters)
		{
			return indicator.ASM_Reconstructed_Tape(input, tapeMode, subsecAggregationThreshold, useUpDownTickRuleForIntraspread, useSeparateBboProvider, filteringMode, filterSize, filterSizeMin, filterSizeMax, filteringBySideMode, bigTradeSize, showOnlyBigTrades, requireSplitFills, maxLabelsOnChart, fontSize, bigTradeFontSize, showQuantity, showSplitFillCount, showTime, showCumDelta, barOffset, verticalOffsetTicks, buyShowBackground, sellShowBackground, borderWidth, enableDebugPrint, debugBypassFilters);
		}
	}
}

#endregion
