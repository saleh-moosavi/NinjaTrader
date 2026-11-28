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
    [Gui.CategoryOrder("Display", 1)]
    [Gui.CategoryOrder("Footprint Settings", 2)]
    [Gui.CategoryOrder("Summary Settings", 3)]
    [Gui.CategoryOrder("Volume Cluster", 4)]
    [Gui.CategoryOrder("Absorption", 5)]
    [Gui.CategoryOrder("Sweep", 6)]
    [Gui.CategoryOrder("Exhaustion", 7)]
    [Gui.CategoryOrder("Stacked Imbalance", 8)]
    [Gui.CategoryOrder("Colors", 9)]
    public partial class ASM_FootPrint : Indicator
    {
    }
}

#region NinjaScript generated code. Neither change nor remove.

namespace NinjaTrader.NinjaScript.Indicators
{
	public partial class Indicator : NinjaTrader.Gui.NinjaScript.IndicatorRenderBase
	{
		private ASM_FootPrint[] cacheASM_FootPrint;
		public ASM_FootPrint ASM_FootPrint(bool showFootprint, double barWidthRatio, int hideBelowBarSpacing, int fontSize, string fontFamily, int candleHorizontalGap, float borderWidth, int combineTicksAbove, int summaryFontSize, string summaryFontFamily, int summaryVerticalOffset, double hideSummaryBelowBarSpacingRatio, long cluster1Threshold, DateTime cluster1StartTime, DateTime cluster1EndTime, long cluster2Threshold, DateTime cluster2StartTime, DateTime cluster2EndTime, long cluster3Threshold, DateTime cluster3StartTime, DateTime cluster3EndTime, long cluster4Threshold, DateTime cluster4StartTime, DateTime cluster4EndTime, long cluster5Threshold, DateTime cluster5StartTime, DateTime cluster5EndTime, bool showAbsorption, double absorptionPercent, int absorptionDepth, long absorptionMinVolume, float absorptionBorderWidth, bool showSweep, long sweepLowVolumeThreshold, int sweepMinConsecutiveLevels, float sweepBorderWidth, bool showExhaustion, long exhaustionVolumeThreshold, int exhaustionRangeTicks, float exhaustionBorderWidth, bool showStackedImbalance, double stackedImbalanceRatio, int stackedImbalanceMinLevels, float stackedImbalanceBorderWidth)
		{
			return ASM_FootPrint(Input, showFootprint, barWidthRatio, hideBelowBarSpacing, fontSize, fontFamily, candleHorizontalGap, borderWidth, combineTicksAbove, summaryFontSize, summaryFontFamily, summaryVerticalOffset, hideSummaryBelowBarSpacingRatio, cluster1Threshold, cluster1StartTime, cluster1EndTime, cluster2Threshold, cluster2StartTime, cluster2EndTime, cluster3Threshold, cluster3StartTime, cluster3EndTime, cluster4Threshold, cluster4StartTime, cluster4EndTime, cluster5Threshold, cluster5StartTime, cluster5EndTime, showAbsorption, absorptionPercent, absorptionDepth, absorptionMinVolume, absorptionBorderWidth, showSweep, sweepLowVolumeThreshold, sweepMinConsecutiveLevels, sweepBorderWidth, showExhaustion, exhaustionVolumeThreshold, exhaustionRangeTicks, exhaustionBorderWidth, showStackedImbalance, stackedImbalanceRatio, stackedImbalanceMinLevels, stackedImbalanceBorderWidth);
		}

		public ASM_FootPrint ASM_FootPrint(ISeries<double> input, bool showFootprint, double barWidthRatio, int hideBelowBarSpacing, int fontSize, string fontFamily, int candleHorizontalGap, float borderWidth, int combineTicksAbove, int summaryFontSize, string summaryFontFamily, int summaryVerticalOffset, double hideSummaryBelowBarSpacingRatio, long cluster1Threshold, DateTime cluster1StartTime, DateTime cluster1EndTime, long cluster2Threshold, DateTime cluster2StartTime, DateTime cluster2EndTime, long cluster3Threshold, DateTime cluster3StartTime, DateTime cluster3EndTime, long cluster4Threshold, DateTime cluster4StartTime, DateTime cluster4EndTime, long cluster5Threshold, DateTime cluster5StartTime, DateTime cluster5EndTime, bool showAbsorption, double absorptionPercent, int absorptionDepth, long absorptionMinVolume, float absorptionBorderWidth, bool showSweep, long sweepLowVolumeThreshold, int sweepMinConsecutiveLevels, float sweepBorderWidth, bool showExhaustion, long exhaustionVolumeThreshold, int exhaustionRangeTicks, float exhaustionBorderWidth, bool showStackedImbalance, double stackedImbalanceRatio, int stackedImbalanceMinLevels, float stackedImbalanceBorderWidth)
		{
			if (cacheASM_FootPrint != null)
				for (int idx = 0; idx < cacheASM_FootPrint.Length; idx++)
					if (cacheASM_FootPrint[idx] != null && cacheASM_FootPrint[idx].ShowFootprint == showFootprint && cacheASM_FootPrint[idx].BarWidthRatio == barWidthRatio && cacheASM_FootPrint[idx].HideBelowBarSpacing == hideBelowBarSpacing && cacheASM_FootPrint[idx].FontSize == fontSize && cacheASM_FootPrint[idx].FontFamily == fontFamily && cacheASM_FootPrint[idx].CandleHorizontalGap == candleHorizontalGap && cacheASM_FootPrint[idx].BorderWidth == borderWidth && cacheASM_FootPrint[idx].CombineTicksAbove == combineTicksAbove && cacheASM_FootPrint[idx].SummaryFontSize == summaryFontSize && cacheASM_FootPrint[idx].SummaryFontFamily == summaryFontFamily && cacheASM_FootPrint[idx].SummaryVerticalOffset == summaryVerticalOffset && cacheASM_FootPrint[idx].HideSummaryBelowBarSpacingRatio == hideSummaryBelowBarSpacingRatio && cacheASM_FootPrint[idx].Cluster1Threshold == cluster1Threshold && cacheASM_FootPrint[idx].Cluster1StartTime == cluster1StartTime && cacheASM_FootPrint[idx].Cluster1EndTime == cluster1EndTime && cacheASM_FootPrint[idx].Cluster2Threshold == cluster2Threshold && cacheASM_FootPrint[idx].Cluster2StartTime == cluster2StartTime && cacheASM_FootPrint[idx].Cluster2EndTime == cluster2EndTime && cacheASM_FootPrint[idx].Cluster3Threshold == cluster3Threshold && cacheASM_FootPrint[idx].Cluster3StartTime == cluster3StartTime && cacheASM_FootPrint[idx].Cluster3EndTime == cluster3EndTime && cacheASM_FootPrint[idx].Cluster4Threshold == cluster4Threshold && cacheASM_FootPrint[idx].Cluster4StartTime == cluster4StartTime && cacheASM_FootPrint[idx].Cluster4EndTime == cluster4EndTime && cacheASM_FootPrint[idx].Cluster5Threshold == cluster5Threshold && cacheASM_FootPrint[idx].Cluster5StartTime == cluster5StartTime && cacheASM_FootPrint[idx].Cluster5EndTime == cluster5EndTime && cacheASM_FootPrint[idx].ShowAbsorption == showAbsorption && cacheASM_FootPrint[idx].AbsorptionPercent == absorptionPercent && cacheASM_FootPrint[idx].AbsorptionDepth == absorptionDepth && cacheASM_FootPrint[idx].AbsorptionMinVolume == absorptionMinVolume && cacheASM_FootPrint[idx].AbsorptionBorderWidth == absorptionBorderWidth && cacheASM_FootPrint[idx].ShowSweep == showSweep && cacheASM_FootPrint[idx].SweepLowVolumeThreshold == sweepLowVolumeThreshold && cacheASM_FootPrint[idx].SweepMinConsecutiveLevels == sweepMinConsecutiveLevels && cacheASM_FootPrint[idx].SweepBorderWidth == sweepBorderWidth && cacheASM_FootPrint[idx].ShowExhaustion == showExhaustion && cacheASM_FootPrint[idx].ExhaustionVolumeThreshold == exhaustionVolumeThreshold && cacheASM_FootPrint[idx].ExhaustionRangeTicks == exhaustionRangeTicks && cacheASM_FootPrint[idx].ExhaustionBorderWidth == exhaustionBorderWidth && cacheASM_FootPrint[idx].ShowStackedImbalance == showStackedImbalance && cacheASM_FootPrint[idx].StackedImbalanceRatio == stackedImbalanceRatio && cacheASM_FootPrint[idx].StackedImbalanceMinLevels == stackedImbalanceMinLevels && cacheASM_FootPrint[idx].StackedImbalanceBorderWidth == stackedImbalanceBorderWidth && cacheASM_FootPrint[idx].EqualsInput(input))
						return cacheASM_FootPrint[idx];
			return CacheIndicator<ASM_FootPrint>(new ASM_FootPrint(){ ShowFootprint = showFootprint, BarWidthRatio = barWidthRatio, HideBelowBarSpacing = hideBelowBarSpacing, FontSize = fontSize, FontFamily = fontFamily, CandleHorizontalGap = candleHorizontalGap, BorderWidth = borderWidth, CombineTicksAbove = combineTicksAbove, SummaryFontSize = summaryFontSize, SummaryFontFamily = summaryFontFamily, SummaryVerticalOffset = summaryVerticalOffset, HideSummaryBelowBarSpacingRatio = hideSummaryBelowBarSpacingRatio, Cluster1Threshold = cluster1Threshold, Cluster1StartTime = cluster1StartTime, Cluster1EndTime = cluster1EndTime, Cluster2Threshold = cluster2Threshold, Cluster2StartTime = cluster2StartTime, Cluster2EndTime = cluster2EndTime, Cluster3Threshold = cluster3Threshold, Cluster3StartTime = cluster3StartTime, Cluster3EndTime = cluster3EndTime, Cluster4Threshold = cluster4Threshold, Cluster4StartTime = cluster4StartTime, Cluster4EndTime = cluster4EndTime, Cluster5Threshold = cluster5Threshold, Cluster5StartTime = cluster5StartTime, Cluster5EndTime = cluster5EndTime, ShowAbsorption = showAbsorption, AbsorptionPercent = absorptionPercent, AbsorptionDepth = absorptionDepth, AbsorptionMinVolume = absorptionMinVolume, AbsorptionBorderWidth = absorptionBorderWidth, ShowSweep = showSweep, SweepLowVolumeThreshold = sweepLowVolumeThreshold, SweepMinConsecutiveLevels = sweepMinConsecutiveLevels, SweepBorderWidth = sweepBorderWidth, ShowExhaustion = showExhaustion, ExhaustionVolumeThreshold = exhaustionVolumeThreshold, ExhaustionRangeTicks = exhaustionRangeTicks, ExhaustionBorderWidth = exhaustionBorderWidth, ShowStackedImbalance = showStackedImbalance, StackedImbalanceRatio = stackedImbalanceRatio, StackedImbalanceMinLevels = stackedImbalanceMinLevels, StackedImbalanceBorderWidth = stackedImbalanceBorderWidth }, input, ref cacheASM_FootPrint);
		}
	}
}

namespace NinjaTrader.NinjaScript.MarketAnalyzerColumns
{
	public partial class MarketAnalyzerColumn : MarketAnalyzerColumnBase
	{
		public Indicators.ASM_FootPrint ASM_FootPrint(bool showFootprint, double barWidthRatio, int hideBelowBarSpacing, int fontSize, string fontFamily, int candleHorizontalGap, float borderWidth, int combineTicksAbove, int summaryFontSize, string summaryFontFamily, int summaryVerticalOffset, double hideSummaryBelowBarSpacingRatio, long cluster1Threshold, DateTime cluster1StartTime, DateTime cluster1EndTime, long cluster2Threshold, DateTime cluster2StartTime, DateTime cluster2EndTime, long cluster3Threshold, DateTime cluster3StartTime, DateTime cluster3EndTime, long cluster4Threshold, DateTime cluster4StartTime, DateTime cluster4EndTime, long cluster5Threshold, DateTime cluster5StartTime, DateTime cluster5EndTime, bool showAbsorption, double absorptionPercent, int absorptionDepth, long absorptionMinVolume, float absorptionBorderWidth, bool showSweep, long sweepLowVolumeThreshold, int sweepMinConsecutiveLevels, float sweepBorderWidth, bool showExhaustion, long exhaustionVolumeThreshold, int exhaustionRangeTicks, float exhaustionBorderWidth, bool showStackedImbalance, double stackedImbalanceRatio, int stackedImbalanceMinLevels, float stackedImbalanceBorderWidth)
		{
			return indicator.ASM_FootPrint(Input, showFootprint, barWidthRatio, hideBelowBarSpacing, fontSize, fontFamily, candleHorizontalGap, borderWidth, combineTicksAbove, summaryFontSize, summaryFontFamily, summaryVerticalOffset, hideSummaryBelowBarSpacingRatio, cluster1Threshold, cluster1StartTime, cluster1EndTime, cluster2Threshold, cluster2StartTime, cluster2EndTime, cluster3Threshold, cluster3StartTime, cluster3EndTime, cluster4Threshold, cluster4StartTime, cluster4EndTime, cluster5Threshold, cluster5StartTime, cluster5EndTime, showAbsorption, absorptionPercent, absorptionDepth, absorptionMinVolume, absorptionBorderWidth, showSweep, sweepLowVolumeThreshold, sweepMinConsecutiveLevels, sweepBorderWidth, showExhaustion, exhaustionVolumeThreshold, exhaustionRangeTicks, exhaustionBorderWidth, showStackedImbalance, stackedImbalanceRatio, stackedImbalanceMinLevels, stackedImbalanceBorderWidth);
		}

		public Indicators.ASM_FootPrint ASM_FootPrint(ISeries<double> input , bool showFootprint, double barWidthRatio, int hideBelowBarSpacing, int fontSize, string fontFamily, int candleHorizontalGap, float borderWidth, int combineTicksAbove, int summaryFontSize, string summaryFontFamily, int summaryVerticalOffset, double hideSummaryBelowBarSpacingRatio, long cluster1Threshold, DateTime cluster1StartTime, DateTime cluster1EndTime, long cluster2Threshold, DateTime cluster2StartTime, DateTime cluster2EndTime, long cluster3Threshold, DateTime cluster3StartTime, DateTime cluster3EndTime, long cluster4Threshold, DateTime cluster4StartTime, DateTime cluster4EndTime, long cluster5Threshold, DateTime cluster5StartTime, DateTime cluster5EndTime, bool showAbsorption, double absorptionPercent, int absorptionDepth, long absorptionMinVolume, float absorptionBorderWidth, bool showSweep, long sweepLowVolumeThreshold, int sweepMinConsecutiveLevels, float sweepBorderWidth, bool showExhaustion, long exhaustionVolumeThreshold, int exhaustionRangeTicks, float exhaustionBorderWidth, bool showStackedImbalance, double stackedImbalanceRatio, int stackedImbalanceMinLevels, float stackedImbalanceBorderWidth)
		{
			return indicator.ASM_FootPrint(input, showFootprint, barWidthRatio, hideBelowBarSpacing, fontSize, fontFamily, candleHorizontalGap, borderWidth, combineTicksAbove, summaryFontSize, summaryFontFamily, summaryVerticalOffset, hideSummaryBelowBarSpacingRatio, cluster1Threshold, cluster1StartTime, cluster1EndTime, cluster2Threshold, cluster2StartTime, cluster2EndTime, cluster3Threshold, cluster3StartTime, cluster3EndTime, cluster4Threshold, cluster4StartTime, cluster4EndTime, cluster5Threshold, cluster5StartTime, cluster5EndTime, showAbsorption, absorptionPercent, absorptionDepth, absorptionMinVolume, absorptionBorderWidth, showSweep, sweepLowVolumeThreshold, sweepMinConsecutiveLevels, sweepBorderWidth, showExhaustion, exhaustionVolumeThreshold, exhaustionRangeTicks, exhaustionBorderWidth, showStackedImbalance, stackedImbalanceRatio, stackedImbalanceMinLevels, stackedImbalanceBorderWidth);
		}
	}
}

namespace NinjaTrader.NinjaScript.Strategies
{
	public partial class Strategy : NinjaTrader.Gui.NinjaScript.StrategyRenderBase
	{
		public Indicators.ASM_FootPrint ASM_FootPrint(bool showFootprint, double barWidthRatio, int hideBelowBarSpacing, int fontSize, string fontFamily, int candleHorizontalGap, float borderWidth, int combineTicksAbove, int summaryFontSize, string summaryFontFamily, int summaryVerticalOffset, double hideSummaryBelowBarSpacingRatio, long cluster1Threshold, DateTime cluster1StartTime, DateTime cluster1EndTime, long cluster2Threshold, DateTime cluster2StartTime, DateTime cluster2EndTime, long cluster3Threshold, DateTime cluster3StartTime, DateTime cluster3EndTime, long cluster4Threshold, DateTime cluster4StartTime, DateTime cluster4EndTime, long cluster5Threshold, DateTime cluster5StartTime, DateTime cluster5EndTime, bool showAbsorption, double absorptionPercent, int absorptionDepth, long absorptionMinVolume, float absorptionBorderWidth, bool showSweep, long sweepLowVolumeThreshold, int sweepMinConsecutiveLevels, float sweepBorderWidth, bool showExhaustion, long exhaustionVolumeThreshold, int exhaustionRangeTicks, float exhaustionBorderWidth, bool showStackedImbalance, double stackedImbalanceRatio, int stackedImbalanceMinLevels, float stackedImbalanceBorderWidth)
		{
			return indicator.ASM_FootPrint(Input, showFootprint, barWidthRatio, hideBelowBarSpacing, fontSize, fontFamily, candleHorizontalGap, borderWidth, combineTicksAbove, summaryFontSize, summaryFontFamily, summaryVerticalOffset, hideSummaryBelowBarSpacingRatio, cluster1Threshold, cluster1StartTime, cluster1EndTime, cluster2Threshold, cluster2StartTime, cluster2EndTime, cluster3Threshold, cluster3StartTime, cluster3EndTime, cluster4Threshold, cluster4StartTime, cluster4EndTime, cluster5Threshold, cluster5StartTime, cluster5EndTime, showAbsorption, absorptionPercent, absorptionDepth, absorptionMinVolume, absorptionBorderWidth, showSweep, sweepLowVolumeThreshold, sweepMinConsecutiveLevels, sweepBorderWidth, showExhaustion, exhaustionVolumeThreshold, exhaustionRangeTicks, exhaustionBorderWidth, showStackedImbalance, stackedImbalanceRatio, stackedImbalanceMinLevels, stackedImbalanceBorderWidth);
		}

		public Indicators.ASM_FootPrint ASM_FootPrint(ISeries<double> input , bool showFootprint, double barWidthRatio, int hideBelowBarSpacing, int fontSize, string fontFamily, int candleHorizontalGap, float borderWidth, int combineTicksAbove, int summaryFontSize, string summaryFontFamily, int summaryVerticalOffset, double hideSummaryBelowBarSpacingRatio, long cluster1Threshold, DateTime cluster1StartTime, DateTime cluster1EndTime, long cluster2Threshold, DateTime cluster2StartTime, DateTime cluster2EndTime, long cluster3Threshold, DateTime cluster3StartTime, DateTime cluster3EndTime, long cluster4Threshold, DateTime cluster4StartTime, DateTime cluster4EndTime, long cluster5Threshold, DateTime cluster5StartTime, DateTime cluster5EndTime, bool showAbsorption, double absorptionPercent, int absorptionDepth, long absorptionMinVolume, float absorptionBorderWidth, bool showSweep, long sweepLowVolumeThreshold, int sweepMinConsecutiveLevels, float sweepBorderWidth, bool showExhaustion, long exhaustionVolumeThreshold, int exhaustionRangeTicks, float exhaustionBorderWidth, bool showStackedImbalance, double stackedImbalanceRatio, int stackedImbalanceMinLevels, float stackedImbalanceBorderWidth)
		{
			return indicator.ASM_FootPrint(input, showFootprint, barWidthRatio, hideBelowBarSpacing, fontSize, fontFamily, candleHorizontalGap, borderWidth, combineTicksAbove, summaryFontSize, summaryFontFamily, summaryVerticalOffset, hideSummaryBelowBarSpacingRatio, cluster1Threshold, cluster1StartTime, cluster1EndTime, cluster2Threshold, cluster2StartTime, cluster2EndTime, cluster3Threshold, cluster3StartTime, cluster3EndTime, cluster4Threshold, cluster4StartTime, cluster4EndTime, cluster5Threshold, cluster5StartTime, cluster5EndTime, showAbsorption, absorptionPercent, absorptionDepth, absorptionMinVolume, absorptionBorderWidth, showSweep, sweepLowVolumeThreshold, sweepMinConsecutiveLevels, sweepBorderWidth, showExhaustion, exhaustionVolumeThreshold, exhaustionRangeTicks, exhaustionBorderWidth, showStackedImbalance, stackedImbalanceRatio, stackedImbalanceMinLevels, stackedImbalanceBorderWidth);
		}
	}
}

#endregion
