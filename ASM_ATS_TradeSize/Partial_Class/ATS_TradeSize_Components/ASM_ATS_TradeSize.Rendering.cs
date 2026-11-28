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
            ? anchorLowY + TradeVerticalOffset
            : anchorHighY - TradeVerticalOffset;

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
                // برچسب پایین کندل: از stackY به سمت پایین
                labelY = stackY;
                labelY = ClampY(labelY, labelHeight, panelTop, panelBottom);
                stackY = labelY + labelHeight + LabelSpacing;
            }
            else
            {
                // برچسب بالای کندل: بالای stackY قرار می‌گیرد
                labelY = stackY - labelHeight;
                labelY = ClampY(labelY, labelHeight, panelTop, panelBottom);
                stackY = labelY - LabelSpacing;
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






