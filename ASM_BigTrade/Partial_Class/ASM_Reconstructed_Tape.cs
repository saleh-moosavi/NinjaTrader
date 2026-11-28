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
    [Description("ASM Reconstructed Tape (Copy) - CME-style aggressor classification, sub-second split-fill aggregation, big-trade detection, cumulative delta.")]
    public partial class ASM_Reconstructed_Tape : Indicator
    {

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
				ShowBigTradePriceMovement = true;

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
				pendingMovementTradeIndex = -1;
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

    }
}


#region NinjaScript generated code. Neither change nor remove.

namespace NinjaTrader.NinjaScript.Indicators
{
	public partial class Indicator : NinjaTrader.Gui.NinjaScript.IndicatorRenderBase
	{
		private ASM_Reconstructed_Tape[] cacheASM_Reconstructed_Tape;
		public ASM_Reconstructed_Tape ASM_Reconstructed_Tape()
		{
			return ASM_Reconstructed_Tape(Input);
		}

		public ASM_Reconstructed_Tape ASM_Reconstructed_Tape(ISeries<double> input)
		{
			if (cacheASM_Reconstructed_Tape != null)
				for (int idx = 0; idx < cacheASM_Reconstructed_Tape.Length; idx++)
					if (cacheASM_Reconstructed_Tape[idx] != null &&  cacheASM_Reconstructed_Tape[idx].EqualsInput(input))
						return cacheASM_Reconstructed_Tape[idx];
			return CacheIndicator<ASM_Reconstructed_Tape>(new ASM_Reconstructed_Tape(), input, ref cacheASM_Reconstructed_Tape);
		}
	}
}

namespace NinjaTrader.NinjaScript.MarketAnalyzerColumns
{
	public partial class MarketAnalyzerColumn : MarketAnalyzerColumnBase
	{
		public Indicators.ASM_Reconstructed_Tape ASM_Reconstructed_Tape()
		{
			return indicator.ASM_Reconstructed_Tape(Input);
		}

		public Indicators.ASM_Reconstructed_Tape ASM_Reconstructed_Tape(ISeries<double> input )
		{
			return indicator.ASM_Reconstructed_Tape(input);
		}
	}
}

namespace NinjaTrader.NinjaScript.Strategies
{
	public partial class Strategy : NinjaTrader.Gui.NinjaScript.StrategyRenderBase
	{
		public Indicators.ASM_Reconstructed_Tape ASM_Reconstructed_Tape()
		{
			return indicator.ASM_Reconstructed_Tape(Input);
		}

		public Indicators.ASM_Reconstructed_Tape ASM_Reconstructed_Tape(ISeries<double> input )
		{
			return indicator.ASM_Reconstructed_Tape(input);
		}
	}
}

#endregion
