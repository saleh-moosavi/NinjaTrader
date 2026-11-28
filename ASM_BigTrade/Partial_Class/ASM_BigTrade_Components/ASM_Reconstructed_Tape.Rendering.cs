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

        private void DrawMarkedTrade(StrMarkedTradeCopy trade, bool registerTags = true)
        {
            if (CurrentBar < 0 || BarsInProgress != 0) return;

            string tag = "ASMRT" + trade.Index;
            if (registerTags)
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

            // Keep barsAgo inside the range currently available on the chart.
            // Once enough bars are loaded, the configured BarOffset is used unchanged.
            int barIdx = Math.Min(Math.Max(0, BarOffset), CurrentBar);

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
                if (registerTags)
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
			
			// نمایش جابه‌جایی قیمت Big Trade
if (ShowBigTradePriceMovement &&
    trade.IsBigTrade &&
    trade.HasPriceMovement)
{
    if (sb.Length > 0)
        sb.Append(" ");

    if (trade.PriceMovementTicks >= 0)
        sb.Append("+");

    sb.Append(
        trade.PriceMovementTicks.ToString(
            CultureInfo.InvariantCulture
        )
    );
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

    }
}
