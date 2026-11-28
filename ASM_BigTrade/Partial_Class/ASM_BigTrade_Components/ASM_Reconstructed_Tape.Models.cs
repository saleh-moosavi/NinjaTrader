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

    // Big Trade price movement
    public bool HasPriceMovement;
    public int PriceMovementTicks;
}
}
