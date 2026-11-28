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

        private BboProviderCopy bbo;
        private double lastTradePrice;
		private int pendingMovementTradeIndex = -1;
        private int lastTradeSide;

        private bool windowOpen;
        private DateTime windowStartTime;
        private DateTime windowEndTime;
        private double windowNotional;
        private long windowVolume;
        private int windowFills;
        private int windowSide;
        private int windowLocation;

        private readonly List<StrMarkedTradeCopy> markedTrades = new List<StrMarkedTradeCopy>();
        private readonly Queue<string> drawnTags = new Queue<string>();
        private int tradeIndex;
        private long totalPrints;

        private long cumulativeDelta;

        private void ResetState()
        {
			pendingMovementTradeIndex = -1;
            windowOpen = false;
            windowStartTime = DateTime.MinValue;
            windowEndTime = DateTime.MinValue;
            windowNotional = 0;
            windowVolume = 0;
            windowFills = 0;
            windowSide = TapeConstCopy.Side_Unknown;
            windowLocation = TapeConstCopy.Loc_Unknown;

            lastTradePrice = 0;
            lastTradeSide = TapeConstCopy.Side_Unknown;

            markedTrades.Clear();
            drawnTags.Clear();
            tradeIndex = 0;
            totalPrints = 0;
            cumulativeDelta = 0;
        }

    }
}
