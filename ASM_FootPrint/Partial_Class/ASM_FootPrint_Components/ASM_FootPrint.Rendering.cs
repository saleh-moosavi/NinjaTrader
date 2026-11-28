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

                        DXBrush clusterBrush = FindClusterBrush(tv.BuyVolume, tv.SellVolume, barTime);
                        DXBrush sellFill = clusterBrush ?? sellBgBrush;
                        DXBrush buyFill  = clusterBrush ?? buyBgBrush;

                        RenderTarget.FillRectangle(sellRect, sellFill);
                        if (drawBorders) RenderTarget.DrawRectangle(sellRect, usedBorderBrush, BorderWidth);
                        if (!hideColumnText) RenderTarget.DrawText(tv.SellVolume.ToString(), cachedFont, sellRect, sellTextBrush);

                        RenderTarget.FillRectangle(buyRect, buyFill);
                        if (drawBorders) RenderTarget.DrawRectangle(buyRect, usedBorderBrush, BorderWidth);
                        if (!hideColumnText) RenderTarget.DrawText(tv.BuyVolume.ToString(), cachedFont, buyRect, buyTextBrush);

                        // Signals at this level
                        TickSignals sig;
                        if (sigMap != null && sigMap.TryGetValue(price, out sig)) DrawSignals(sig, buyRect, sellRect, drawBorders,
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
                        bool anyExBid = false, anyExAsk = false;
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
                                if (s.BidExhausted) anyExBid = true;
                                if (s.AskExhausted) anyExAsk = true;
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

                            DXBrush clusterBrush = FindClusterBrush(sumBuy, sumSell, barTime);
                            DXBrush sellFill = clusterBrush ?? sellBgBrush;
                            DXBrush buyFill  = clusterBrush ?? buyBgBrush;

                            RenderTarget.FillRectangle(sellRect, sellFill);
                            if (drawBorders) RenderTarget.DrawRectangle(sellRect, usedBorderBrush, BorderWidth);
                            if (!hideColumnText) RenderTarget.DrawText(sumSell.ToString(), cachedFont, sellRect, sellTextBrush);

                            RenderTarget.FillRectangle(buyRect, buyFill);
                            if (drawBorders) RenderTarget.DrawRectangle(buyRect, usedBorderBrush, BorderWidth);
                            if (!hideColumnText) RenderTarget.DrawText(sumBuy.ToString(), cachedFont, buyRect, buyTextBrush);

                            TickSignals combined = new TickSignals
                            {
                                BidAbsorbed = anyAbsBid, AskAbsorbed = anyAbsAsk,
                                BidSwept = anySwBid, AskSwept = anySwAsk,
                                BidExhausted = anyExBid, AskExhausted = anyExAsk,
                                BidStackedImbalance = anyStkBid, AskStackedImbalance = anyStkAsk
                            };
                            DrawSignals(combined, buyRect, sellRect, drawBorders,
                                usedAbsorption, usedSweep, usedExhaustion, usedStackedBid, usedStackedAsk);
                        }

                        idx = endIdx + 1;
                    }
                }

                // Summary (unchanged)
                if (summary != null && !hideSummary)
                {
                    bool isBullish = Close.GetValueAt(i) >= Open.GetValueAt(i);
                    float highY = chartScale.GetYByValue(High.GetValueAt(i));
                    float lowY = chartScale.GetYByValue(Low.GetValueAt(i));
                    float lineHeight = SummaryFontSize + 4f;
                    float labelWidth = Math.Max(100f, totalWidth);

                    string volumeText = summary.TotalVolume.ToString();
                    string deltaText = summary.Delta.ToString();

                    DXBrush deltaBrush = summary.Delta > 0 ? deltaPositiveBrush
                                       : summary.Delta < 0 ? deltaNegativeBrush
                                       : deltaZeroBrush;

                    float offset = SummaryVerticalOffset;
                    float labelY = isBullish ? lowY + offset : highY - (lineHeight * 2f) - offset;

                    RectangleF volumeRect = new RectangleF(barX - labelWidth / 2f, labelY, labelWidth, lineHeight);
                    RectangleF deltaRect  = new RectangleF(barX - labelWidth / 2f, labelY + lineHeight, labelWidth, lineHeight);

                    RenderTarget.DrawText(volumeText, cachedSummaryFont, volumeRect, volumeTextBrush);
                    RenderTarget.DrawText(deltaText,  cachedSummaryFont, deltaRect,  deltaBrush);
                }
            }
        }

        // Draw all per-level signals over the given buy/sell rects
        private void DrawSignals(TickSignals sig, RectangleF buyRect, RectangleF sellRect, bool drawBorders,
            DXBrush absorptionBorder, DXBrush sweepBorder, DXBrush exhaustionBorder,
            DXBrush stackedBidBorder, DXBrush stackedAskBorder)
        {
            // ABSORPTION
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

            // SWEEP
            if (ShowSweep && (sig.BidSwept || sig.AskSwept))
            {
                if (sweepBgHasAlpha && sweepBgBrush != null)
                {
                    RenderTarget.FillRectangle(buyRect, sweepBgBrush);
                    RenderTarget.FillRectangle(sellRect, sweepBgBrush);
                }
                if (drawBorders && sweepBorder != null)
                {
                    RenderTarget.DrawRectangle(buyRect, sweepBorder, SweepBorderWidth);
                    RenderTarget.DrawRectangle(sellRect, sweepBorder, SweepBorderWidth);
                }
            }

            // EXHAUSTION
            if (ShowExhaustion && (sig.BidExhausted || sig.AskExhausted))
            {
                if (exhaustionBgHasAlpha && exhaustionBgBrush != null)
                {
                    RenderTarget.FillRectangle(buyRect, exhaustionBgBrush);
                    RenderTarget.FillRectangle(sellRect, exhaustionBgBrush);
                }
                if (drawBorders && exhaustionBorder != null)
                {
                    RenderTarget.DrawRectangle(buyRect, exhaustionBorder, ExhaustionBorderWidth);
                    RenderTarget.DrawRectangle(sellRect, exhaustionBorder, ExhaustionBorderWidth);
                }
            }

            // STACKED IMBALANCE (bid side → highlight sellRect; ask side → highlight buyRect)
            if (ShowStackedImbalance)
            {
                if (sig.BidStackedImbalance)
                {
                    if (stackedBidBgHasAlpha && stackedBidBgBrush != null)
                        RenderTarget.FillRectangle(sellRect, stackedBidBgBrush);
                    if (drawBorders && stackedBidBorder != null)
                        RenderTarget.DrawRectangle(sellRect, stackedBidBorder, StackedImbalanceBorderWidth);
                }
                if (sig.AskStackedImbalance)
                {
                    if (stackedAskBgHasAlpha && stackedAskBgBrush != null)
                        RenderTarget.FillRectangle(buyRect, stackedAskBgBrush);
                    if (drawBorders && stackedAskBorder != null)
                        RenderTarget.DrawRectangle(buyRect, stackedAskBorder, StackedImbalanceBorderWidth);
                }
            }
        }
        #endregion
    }
}
