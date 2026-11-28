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
        #region Data Storage
        private class TickVolume
        {
            public long BuyVolume;
            public long SellVolume;
        }

        private class BarSummary
        {
            public long TotalVolume;
            public long Delta;
        }

        // Extended: now holds all per-level signals
        private class TickSignals
        {
            // Absorption
            public bool BidAbsorbed;
            public bool AskAbsorbed;
            // Sweep
            public bool BidSwept;
            public bool AskSwept;
            // Exhaustion
            public bool BidExhausted;
            public bool AskExhausted;
            // Stacked Imbalance
            public bool BidStackedImbalance;
            public bool AskStackedImbalance;
        }

        private readonly object dataLock = new object();
        private Dictionary<int, Dictionary<double, TickVolume>> barFootprintData;
        private Dictionary<int, BarSummary> barSummaryData;
        private Dictionary<int, Dictionary<double, TickSignals>> barSignalsData;

        private double lastTradePrice = double.NaN;
        private bool lastTradeDirection;
        private bool hasLastTradeDirection;

        private const int BarsToKeep = 50000;
        #endregion
    }
}
