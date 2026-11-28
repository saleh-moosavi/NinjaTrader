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
        #region Render Cache
        private DXTextFormat cachedFont;
        private DXTextFormat cachedSummaryFont;

        private DXBrush buyTextBrush, buyBgBrush, sellTextBrush, sellBgBrush, borderBrush;
        private DXBrush volumeTextBrush;
        private DXBrush deltaPositiveBrush, deltaNegativeBrush, deltaZeroBrush;

        private DXBrush cluster1Brush, cluster2Brush, cluster3Brush, cluster4Brush, cluster5Brush;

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

            // Absorption
            WpfColor absB = GetBrushColor(AbsorptionBorderColor, Colors.Yellow);
            WpfColor absG = GetBrushColor(AbsorptionBackgroundColor, WpfColor.FromArgb(0,0,0,0));
            if (!absorptionBorderInit || !absB.Equals(cachedAbsorptionBorder)) { if (absorptionBorderBrush!=null)absorptionBorderBrush.Dispose(); absorptionBorderBrush=CreateBrush(absB); cachedAbsorptionBorder=absB; absorptionBorderInit=true; }
            if (!absorptionBgInit || !absG.Equals(cachedAbsorptionBg)) { if (absorptionBgBrush!=null)absorptionBgBrush.Dispose(); absorptionBgBrush=CreateBrush(absG); absorptionBgHasAlpha = absG.A>0; cachedAbsorptionBg=absG; absorptionBgInit=true; }

            // Sweep
            WpfColor swB = GetBrushColor(SweepBorderColor, Colors.Cyan);
            WpfColor swG = GetBrushColor(SweepBackgroundColor, WpfColor.FromArgb(0,0,0,0));
            if (!sweepBorderInit || !swB.Equals(cachedSweepBorder)) { if (sweepBorderBrush!=null)sweepBorderBrush.Dispose(); sweepBorderBrush=CreateBrush(swB); cachedSweepBorder=swB; sweepBorderInit=true; }
            if (!sweepBgInit || !swG.Equals(cachedSweepBg)) { if (sweepBgBrush!=null)sweepBgBrush.Dispose(); sweepBgBrush=CreateBrush(swG); sweepBgHasAlpha = swG.A>0; cachedSweepBg=swG; sweepBgInit=true; }

            // Exhaustion
            WpfColor exB = GetBrushColor(ExhaustionBorderColor, Colors.Magenta);
            WpfColor exG = GetBrushColor(ExhaustionBackgroundColor, WpfColor.FromArgb(0,0,0,0));
            if (!exhaustionBorderInit || !exB.Equals(cachedExhaustionBorder)) { if (exhaustionBorderBrush!=null)exhaustionBorderBrush.Dispose(); exhaustionBorderBrush=CreateBrush(exB); cachedExhaustionBorder=exB; exhaustionBorderInit=true; }
            if (!exhaustionBgInit || !exG.Equals(cachedExhaustionBg)) { if (exhaustionBgBrush!=null)exhaustionBgBrush.Dispose(); exhaustionBgBrush=CreateBrush(exG); exhaustionBgHasAlpha = exG.A>0; cachedExhaustionBg=exG; exhaustionBgInit=true; }

            // Stacked Imbalance (bid side)
            WpfColor sbiB = GetBrushColor(StackedBidBorderColor, Colors.OrangeRed);
            WpfColor sbiG = GetBrushColor(StackedBidBackgroundColor, WpfColor.FromArgb(0,0,0,0));
            if (!stackedBidBorderInit || !sbiB.Equals(cachedStackedBidBorder)) { if (stackedBidBorderBrush!=null)stackedBidBorderBrush.Dispose(); stackedBidBorderBrush=CreateBrush(sbiB); cachedStackedBidBorder=sbiB; stackedBidBorderInit=true; }
            if (!stackedBidBgInit || !sbiG.Equals(cachedStackedBidBg)) { if (stackedBidBgBrush!=null)stackedBidBgBrush.Dispose(); stackedBidBgBrush=CreateBrush(sbiG); stackedBidBgHasAlpha = sbiG.A>0; cachedStackedBidBg=sbiG; stackedBidBgInit=true; }

            // Stacked Imbalance (ask side)
            WpfColor sakB = GetBrushColor(StackedAskBorderColor, Colors.Lime);
            WpfColor sakG = GetBrushColor(StackedAskBackgroundColor, WpfColor.FromArgb(0,0,0,0));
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

        private DXBrush FindClusterBrush(long buyVol, long sellVol, DateTime barTime)
        {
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
    }
}
