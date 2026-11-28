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
		
		private ASM_ATS_TradeSize[] cacheASM_ATS_TradeSize;

		
		public ASM_ATS_TradeSize ASM_ATS_TradeSize(bool showATS, bool showTradeSize, int highATS, int atsRowHeight, int atsFontSize, string atsFontFamily, WpfTextAlignment atsAlignment, int minTradeSize, int highTradeSize, int maxLabelsPerBar, int tradeVerticalOffset, int tradeHorizontalOffset, int labelSpacing, int tradeFontSize, string tradeFontFamily, int labelPadding)
		{
			return ASM_ATS_TradeSize(Input, showATS, showTradeSize, highATS, atsRowHeight, atsFontSize, atsFontFamily, atsAlignment, minTradeSize, highTradeSize, maxLabelsPerBar, tradeVerticalOffset, tradeHorizontalOffset, labelSpacing, tradeFontSize, tradeFontFamily, labelPadding);
		}


		
		public ASM_ATS_TradeSize ASM_ATS_TradeSize(ISeries<double> input, bool showATS, bool showTradeSize, int highATS, int atsRowHeight, int atsFontSize, string atsFontFamily, WpfTextAlignment atsAlignment, int minTradeSize, int highTradeSize, int maxLabelsPerBar, int tradeVerticalOffset, int tradeHorizontalOffset, int labelSpacing, int tradeFontSize, string tradeFontFamily, int labelPadding)
		{
			if (cacheASM_ATS_TradeSize != null)
				for (int idx = 0; idx < cacheASM_ATS_TradeSize.Length; idx++)
					if (cacheASM_ATS_TradeSize[idx].ShowATS == showATS && cacheASM_ATS_TradeSize[idx].ShowTradeSize == showTradeSize && cacheASM_ATS_TradeSize[idx].HighATS == highATS && cacheASM_ATS_TradeSize[idx].AtsRowHeight == atsRowHeight && cacheASM_ATS_TradeSize[idx].AtsFontSize == atsFontSize && cacheASM_ATS_TradeSize[idx].AtsFontFamily == atsFontFamily && cacheASM_ATS_TradeSize[idx].AtsAlignment == atsAlignment && cacheASM_ATS_TradeSize[idx].MinTradeSize == minTradeSize && cacheASM_ATS_TradeSize[idx].HighTradeSize == highTradeSize && cacheASM_ATS_TradeSize[idx].MaxLabelsPerBar == maxLabelsPerBar && cacheASM_ATS_TradeSize[idx].TradeVerticalOffset == tradeVerticalOffset && cacheASM_ATS_TradeSize[idx].TradeHorizontalOffset == tradeHorizontalOffset && cacheASM_ATS_TradeSize[idx].LabelSpacing == labelSpacing && cacheASM_ATS_TradeSize[idx].TradeFontSize == tradeFontSize && cacheASM_ATS_TradeSize[idx].TradeFontFamily == tradeFontFamily && cacheASM_ATS_TradeSize[idx].LabelPadding == labelPadding && cacheASM_ATS_TradeSize[idx].EqualsInput(input))
						return cacheASM_ATS_TradeSize[idx];
			return CacheIndicator<ASM_ATS_TradeSize>(new ASM_ATS_TradeSize(){ ShowATS = showATS, ShowTradeSize = showTradeSize, HighATS = highATS, AtsRowHeight = atsRowHeight, AtsFontSize = atsFontSize, AtsFontFamily = atsFontFamily, AtsAlignment = atsAlignment, MinTradeSize = minTradeSize, HighTradeSize = highTradeSize, MaxLabelsPerBar = maxLabelsPerBar, TradeVerticalOffset = tradeVerticalOffset, TradeHorizontalOffset = tradeHorizontalOffset, LabelSpacing = labelSpacing, TradeFontSize = tradeFontSize, TradeFontFamily = tradeFontFamily, LabelPadding = labelPadding }, input, ref cacheASM_ATS_TradeSize);
		}

	}
}

namespace NinjaTrader.NinjaScript.MarketAnalyzerColumns
{
	public partial class MarketAnalyzerColumn : MarketAnalyzerColumnBase
	{
		
		public Indicators.ASM_ATS_TradeSize ASM_ATS_TradeSize(bool showATS, bool showTradeSize, int highATS, int atsRowHeight, int atsFontSize, string atsFontFamily, WpfTextAlignment atsAlignment, int minTradeSize, int highTradeSize, int maxLabelsPerBar, int tradeVerticalOffset, int tradeHorizontalOffset, int labelSpacing, int tradeFontSize, string tradeFontFamily, int labelPadding)
		{
			return indicator.ASM_ATS_TradeSize(Input, showATS, showTradeSize, highATS, atsRowHeight, atsFontSize, atsFontFamily, atsAlignment, minTradeSize, highTradeSize, maxLabelsPerBar, tradeVerticalOffset, tradeHorizontalOffset, labelSpacing, tradeFontSize, tradeFontFamily, labelPadding);
		}


		
		public Indicators.ASM_ATS_TradeSize ASM_ATS_TradeSize(ISeries<double> input , bool showATS, bool showTradeSize, int highATS, int atsRowHeight, int atsFontSize, string atsFontFamily, WpfTextAlignment atsAlignment, int minTradeSize, int highTradeSize, int maxLabelsPerBar, int tradeVerticalOffset, int tradeHorizontalOffset, int labelSpacing, int tradeFontSize, string tradeFontFamily, int labelPadding)
		{
			return indicator.ASM_ATS_TradeSize(input, showATS, showTradeSize, highATS, atsRowHeight, atsFontSize, atsFontFamily, atsAlignment, minTradeSize, highTradeSize, maxLabelsPerBar, tradeVerticalOffset, tradeHorizontalOffset, labelSpacing, tradeFontSize, tradeFontFamily, labelPadding);
		}
	
	}
}

namespace NinjaTrader.NinjaScript.Strategies
{
	public partial class Strategy : NinjaTrader.Gui.NinjaScript.StrategyRenderBase
	{
		
		public Indicators.ASM_ATS_TradeSize ASM_ATS_TradeSize(bool showATS, bool showTradeSize, int highATS, int atsRowHeight, int atsFontSize, string atsFontFamily, WpfTextAlignment atsAlignment, int minTradeSize, int highTradeSize, int maxLabelsPerBar, int tradeVerticalOffset, int tradeHorizontalOffset, int labelSpacing, int tradeFontSize, string tradeFontFamily, int labelPadding)
		{
			return indicator.ASM_ATS_TradeSize(Input, showATS, showTradeSize, highATS, atsRowHeight, atsFontSize, atsFontFamily, atsAlignment, minTradeSize, highTradeSize, maxLabelsPerBar, tradeVerticalOffset, tradeHorizontalOffset, labelSpacing, tradeFontSize, tradeFontFamily, labelPadding);
		}


		
		public Indicators.ASM_ATS_TradeSize ASM_ATS_TradeSize(ISeries<double> input , bool showATS, bool showTradeSize, int highATS, int atsRowHeight, int atsFontSize, string atsFontFamily, WpfTextAlignment atsAlignment, int minTradeSize, int highTradeSize, int maxLabelsPerBar, int tradeVerticalOffset, int tradeHorizontalOffset, int labelSpacing, int tradeFontSize, string tradeFontFamily, int labelPadding)
		{
			return indicator.ASM_ATS_TradeSize(input, showATS, showTradeSize, highATS, atsRowHeight, atsFontSize, atsFontFamily, atsAlignment, minTradeSize, highTradeSize, maxLabelsPerBar, tradeVerticalOffset, tradeHorizontalOffset, labelSpacing, tradeFontSize, tradeFontFamily, labelPadding);
		}

	}
}

#endregion
