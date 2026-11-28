#region Using declarations
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Xml.Serialization;
using NinjaTrader.Cbi;
using NinjaTrader.Gui;
using NinjaTrader.Gui.Chart;
using NinjaTrader.Gui.SuperDom;
using NinjaTrader.Gui.Tools;
using NinjaTrader.Data;
using NinjaTrader.NinjaScript;
using NinjaTrader.Core.FloatingPoint;

#endregion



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
					if (cacheASM_Reconstructed_Tape[idx].TapeMode == tapeMode && cacheASM_Reconstructed_Tape[idx].SubsecAggregationThreshold == subsecAggregationThreshold && cacheASM_Reconstructed_Tape[idx].UseUpDownTickRuleForIntraspread == useUpDownTickRuleForIntraspread && cacheASM_Reconstructed_Tape[idx].UseSeparateBboProvider == useSeparateBboProvider && cacheASM_Reconstructed_Tape[idx].FilteringMode == filteringMode && cacheASM_Reconstructed_Tape[idx].FilterSize == filterSize && cacheASM_Reconstructed_Tape[idx].FilterSizeMin == filterSizeMin && cacheASM_Reconstructed_Tape[idx].FilterSizeMax == filterSizeMax && cacheASM_Reconstructed_Tape[idx].FilteringBySideMode == filteringBySideMode && cacheASM_Reconstructed_Tape[idx].BigTradeSize == bigTradeSize && cacheASM_Reconstructed_Tape[idx].ShowOnlyBigTrades == showOnlyBigTrades && cacheASM_Reconstructed_Tape[idx].RequireSplitFills == requireSplitFills && cacheASM_Reconstructed_Tape[idx].MaxLabelsOnChart == maxLabelsOnChart && cacheASM_Reconstructed_Tape[idx].FontSize == fontSize && cacheASM_Reconstructed_Tape[idx].BigTradeFontSize == bigTradeFontSize && cacheASM_Reconstructed_Tape[idx].ShowQuantity == showQuantity && cacheASM_Reconstructed_Tape[idx].ShowSplitFillCount == showSplitFillCount && cacheASM_Reconstructed_Tape[idx].ShowTime == showTime && cacheASM_Reconstructed_Tape[idx].ShowCumDelta == showCumDelta && cacheASM_Reconstructed_Tape[idx].BarOffset == barOffset && cacheASM_Reconstructed_Tape[idx].VerticalOffsetTicks == verticalOffsetTicks && cacheASM_Reconstructed_Tape[idx].BuyShowBackground == buyShowBackground && cacheASM_Reconstructed_Tape[idx].SellShowBackground == sellShowBackground && cacheASM_Reconstructed_Tape[idx].BorderWidth == borderWidth && cacheASM_Reconstructed_Tape[idx].EnableDebugPrint == enableDebugPrint && cacheASM_Reconstructed_Tape[idx].DebugBypassFilters == debugBypassFilters && cacheASM_Reconstructed_Tape[idx].EqualsInput(input))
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
