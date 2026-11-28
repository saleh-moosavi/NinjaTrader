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
        #region State
        protected override void OnStateChange()
        {
            if (State == State.SetDefaults)
            {
                Description = "Footprint indicator with Absorption, Sweep, Exhaustion, Stacked Imbalance.";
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

                BuyTextColor = Brushes.White;
                BuyBackgroundColor = Brushes.Transparent;
                SellTextColor = Brushes.White;
                SellBackgroundColor = Brushes.Transparent;
                BorderColor = Brushes.Gray;
                VolumeTextColor = Brushes.White;
                DeltaPositiveColor = Brushes.LimeGreen;
                DeltaNegativeColor = Brushes.Red;
                DeltaZeroColor = Brushes.Gray;

                // Absorption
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
                SweepBackgroundColor = Brushes.Transparent;

                // Exhaustion
                ShowExhaustion = false;
                ExhaustionVolumeThreshold = 10;
                ExhaustionRangeTicks = 0;
                ExhaustionBorderWidth = 2f;
                ExhaustionBorderColor = Brushes.Magenta;
                ExhaustionBackgroundColor = Brushes.Transparent;

                // Stacked Imbalance
                ShowStackedImbalance = false;
                StackedImbalanceRatio = 4.0;
                StackedImbalanceMinLevels = 3;
                StackedImbalanceBorderWidth = 2f;
                StackedBidBorderColor = Brushes.OrangeRed;
                StackedBidBackgroundColor = Brushes.Transparent;
                StackedAskBorderColor = Brushes.Lime;
                StackedAskBackgroundColor = Brushes.Transparent;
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
    }
}
