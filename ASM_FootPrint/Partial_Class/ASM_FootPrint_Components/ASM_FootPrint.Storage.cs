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
        #region Bar Cleanup
        protected override void OnBarUpdate()
        {
            if (barFootprintData == null || CurrentBar < BarsToKeep) return;
            int cutoff = CurrentBar - BarsToKeep;

            lock (dataLock)
            {
                RemoveKeysBelow(barFootprintData, cutoff);
                RemoveKeysBelow(barSummaryData, cutoff);
                if (barSignalsData != null) RemoveKeysBelow(barSignalsData, cutoff);
            }
        }

        private static void RemoveKeysBelow<T>(Dictionary<int, T> dict, int cutoff)
        {
            if (dict == null || dict.Count == 0) return;
            List<int> toRemove = null;
            foreach (int k in dict.Keys) { if (k < cutoff) { if (toRemove == null) toRemove = new List<int>(); toRemove.Add(k); } }
            if (toRemove != null) foreach (int k in toRemove) dict.Remove(k);
        }
        #endregion
    }
}
