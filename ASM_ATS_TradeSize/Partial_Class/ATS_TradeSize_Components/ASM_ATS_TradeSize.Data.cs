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
        #region ATS Data Storage
        private class BarATSData
        {
            public double TotalVolume;
            public long TradeCount;
            public double ATS
            {
                get { return TradeCount > 0 ? TotalVolume / TradeCount : 0; }
            }
        }

        private readonly object atsLock = new object();
        private Dictionary<int, BarATSData> barATSData;
        #endregion

        #region Trade Size Data Storage
        private class TradeInfo
        {
            public double Price;
            public long Volume;
            public bool IsBuy;
        }

        private readonly object tradeLock = new object();
        private Dictionary<int, List<TradeInfo>> barTradeData;

        private double lastTradePrice = double.NaN;
        private bool lastTradeDirection;
        private bool hasLastTradeDirection;

        private const int BarsToKeep = 50000;
        #endregion

    }
}
