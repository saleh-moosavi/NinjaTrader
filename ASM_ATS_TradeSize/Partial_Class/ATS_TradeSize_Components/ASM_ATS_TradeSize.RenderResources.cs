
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
       #region ATS Render Cache
        private DXTextFormat cachedAtsFont;
        private DXBrush atsNormalBrush;
        private DXBrush atsHighBrush;
        private DXBrush atsNormalBgBrush;
        private DXBrush atsHighBgBrush;
        private DXBrush atsBorderBrush;

        private string cachedAtsFontFamily;
        private int cachedAtsFontSize = -1;

        private WpfColor cachedAtsNormalColor;
        private WpfColor cachedAtsHighColor;
        private WpfColor cachedAtsNormalBgColor;
        private WpfColor cachedAtsHighBgColor;
        private WpfColor cachedAtsBorderColor;

        private bool atsNormalColorInit;
        private bool atsHighColorInit;
        private bool atsNormalBgInit;
        private bool atsHighBgInit;
        private bool atsBorderInit;
        #endregion

        #region Trade Size Render Cache
        private DXTextFormat cachedTradeFont;
        private DXTextFormat cachedTradeFontBold;

        private DXBrush bullishTextBrush;
        private DXBrush bullishBgBrush;
        private DXBrush bearishTextBrush;
        private DXBrush bearishBgBrush;
        private DXBrush tradeBorderBrush;
		private DXBrush highTradeBgBrush;

        private string cachedTradeFontFamily;
        private int cachedTradeFontSize = -1;

        private WpfColor cachedBullishText;
        private WpfColor cachedBullishBg;
        private WpfColor cachedBearishText;
        private WpfColor cachedBearishBg;
        private WpfColor cachedTradeBorder;
		private WpfColor cachedHighTradeBg;

        private bool bullishTextInit;
        private bool bullishBgInit;
        private bool bearishTextInit;
        private bool bearishBgInit;
        private bool tradeBorderInit;
		private bool highTradeBgInit;
        #endregion

        #region ATS Font / Brush Cache
        private void UpdateAtsFontCache()
        {
            if (cachedAtsFont == null || cachedAtsFontFamily != AtsFontFamily || cachedAtsFontSize != AtsFontSize)
            {
                if (cachedAtsFont != null) cachedAtsFont.Dispose();

                cachedAtsFont = new DXTextFormat(
                    NinjaTrader.Core.Globals.DirectWriteFactory,
                    AtsFontFamily,
                    AtsFontSize);
                cachedAtsFont.TextAlignment = GetDXAlignment(AtsAlignment);
                cachedAtsFont.ParagraphAlignment = SharpDX.DirectWrite.ParagraphAlignment.Center;

                cachedAtsFontFamily = AtsFontFamily;
                cachedAtsFontSize = AtsFontSize;
            }
            else if (cachedAtsFont.TextAlignment != GetDXAlignment(AtsAlignment))
            {
                cachedAtsFont.TextAlignment = GetDXAlignment(AtsAlignment);
            }
        }

        private SharpDX.DirectWrite.TextAlignment GetDXAlignment(WpfTextAlignment alignment)
        {
            switch (alignment)
            {
                case WpfTextAlignment.Left: return SharpDX.DirectWrite.TextAlignment.Leading;
                case WpfTextAlignment.Right: return SharpDX.DirectWrite.TextAlignment.Trailing;
                default: return SharpDX.DirectWrite.TextAlignment.Center;
            }
        }

        private void UpdateAtsBrushCache()
        {
            WpfColor normalColor = GetBrushColor(AtsTextColor, Colors.Cyan);
            WpfColor highColor = GetBrushColor(AtsHighTextColor, Colors.Black);
            WpfColor normalBg = GetBrushColor(AtsBackgroundColor, WpfColor.FromArgb(240, 30, 30, 30));
            WpfColor highBg = GetBrushColor(AtsHighBackgroundColor, WpfColor.FromArgb(255, 100, 149, 237));
            WpfColor borderCol = GetBrushColor(AtsBorderColor, WpfColor.FromArgb(255, 80, 80, 80));

            if (!atsNormalColorInit || !normalColor.Equals(cachedAtsNormalColor))
            {
                if (atsNormalBrush != null) atsNormalBrush.Dispose();
                atsNormalBrush = CreateBrush(normalColor);
                cachedAtsNormalColor = normalColor;
                atsNormalColorInit = true;
            }

            if (!atsHighColorInit || !highColor.Equals(cachedAtsHighColor))
            {
                if (atsHighBrush != null) atsHighBrush.Dispose();
                atsHighBrush = CreateBrush(highColor);
                cachedAtsHighColor = highColor;
                atsHighColorInit = true;
            }

            if (!atsNormalBgInit || !normalBg.Equals(cachedAtsNormalBgColor))
            {
                if (atsNormalBgBrush != null) atsNormalBgBrush.Dispose();
                atsNormalBgBrush = CreateBrush(normalBg);
                cachedAtsNormalBgColor = normalBg;
                atsNormalBgInit = true;
            }

            if (!atsHighBgInit || !highBg.Equals(cachedAtsHighBgColor))
            {
                if (atsHighBgBrush != null) atsHighBgBrush.Dispose();
                atsHighBgBrush = CreateBrush(highBg);
                cachedAtsHighBgColor = highBg;
                atsHighBgInit = true;
            }

            if (!atsBorderInit || !borderCol.Equals(cachedAtsBorderColor))
            {
                if (atsBorderBrush != null) atsBorderBrush.Dispose();
                atsBorderBrush = CreateBrush(borderCol);
                cachedAtsBorderColor = borderCol;
                atsBorderInit = true;
            }
        }
        #endregion

        #region Trade Size Font / Brush Cache
        private void UpdateTradeFontCache()
        {
            string family = string.IsNullOrWhiteSpace(TradeFontFamily) ? "Arial" : TradeFontFamily;

            if (cachedTradeFont == null || cachedTradeFontBold == null
                || cachedTradeFontFamily != family || cachedTradeFontSize != TradeFontSize)
            {
                if (cachedTradeFont != null) { cachedTradeFont.Dispose(); cachedTradeFont = null; }
                if (cachedTradeFontBold != null) { cachedTradeFontBold.Dispose(); cachedTradeFontBold = null; }

                cachedTradeFont = new DXTextFormat(
                    NinjaTrader.Core.Globals.DirectWriteFactory,
                    family,
                    (float)TradeFontSize);

                cachedTradeFont.TextAlignment = SharpDX.DirectWrite.TextAlignment.Center;
                cachedTradeFont.ParagraphAlignment = SharpDX.DirectWrite.ParagraphAlignment.Center;

                cachedTradeFontBold = new DXTextFormat(
                    NinjaTrader.Core.Globals.DirectWriteFactory,
                    family,
                    SharpDX.DirectWrite.FontWeight.Bold,
                    SharpDX.DirectWrite.FontStyle.Normal,
                    SharpDX.DirectWrite.FontStretch.Normal,
                    (float)TradeFontSize);

                cachedTradeFontBold.TextAlignment = SharpDX.DirectWrite.TextAlignment.Center;
                cachedTradeFontBold.ParagraphAlignment = SharpDX.DirectWrite.ParagraphAlignment.Center;

                cachedTradeFontFamily = family;
                cachedTradeFontSize = TradeFontSize;
            }
        }

        private void UpdateTradeBrushCache()
        {
            WpfColor bullText = GetBrushColor(BullishTextColor, Colors.White);
            WpfColor bullBg = GetBrushColor(BullishBackgroundColor, WpfColor.FromArgb(230, 0, 180, 0));
            WpfColor bearText = GetBrushColor(BearishTextColor, Colors.White);
            WpfColor bearBg = GetBrushColor(BearishBackgroundColor, WpfColor.FromArgb(230, 200, 0, 0));
            WpfColor borderCol = GetBrushColor(TradeBorderColor, WpfColor.FromArgb(255, 60, 60, 60));

            if (!bullishTextInit || !bullText.Equals(cachedBullishText))
            {
                if (bullishTextBrush != null) bullishTextBrush.Dispose();
                bullishTextBrush = CreateBrush(bullText);
                cachedBullishText = bullText;
                bullishTextInit = true;
            }

            if (!bullishBgInit || !bullBg.Equals(cachedBullishBg))
            {
                if (bullishBgBrush != null) bullishBgBrush.Dispose();
                bullishBgBrush = CreateBrush(bullBg);
                cachedBullishBg = bullBg;
                bullishBgInit = true;
            }

            if (!bearishTextInit || !bearText.Equals(cachedBearishText))
            {
                if (bearishTextBrush != null) bearishTextBrush.Dispose();
                bearishTextBrush = CreateBrush(bearText);
                cachedBearishText = bearText;
                bearishTextInit = true;
            }

            if (!bearishBgInit || !bearBg.Equals(cachedBearishBg))
            {
                if (bearishBgBrush != null) bearishBgBrush.Dispose();
                bearishBgBrush = CreateBrush(bearBg);
                cachedBearishBg = bearBg;
                bearishBgInit = true;
            }

            if (!tradeBorderInit || !borderCol.Equals(cachedTradeBorder))
            {
                if (tradeBorderBrush != null) tradeBorderBrush.Dispose();
                tradeBorderBrush = CreateBrush(borderCol);
                cachedTradeBorder = borderCol;
                tradeBorderInit = true;
            }
			
			WpfColor highTradeBg = GetBrushColor(HighTradeBackgroundColor, Colors.Gold);

if (!highTradeBgInit || !highTradeBg.Equals(cachedHighTradeBg))
{
    if (highTradeBgBrush != null) highTradeBgBrush.Dispose();
    highTradeBgBrush = CreateBrush(highTradeBg);
    cachedHighTradeBg = highTradeBg;
    highTradeBgInit = true;
}
			
        }
        #endregion

        #region Common Brush Helpers
        private DXBrush CreateBrush(WpfColor c)
        {
            return new DXBrush(
                RenderTarget,
                new Color4(c.R / 255f, c.G / 255f, c.B / 255f, c.A / 255f));
        }

        private WpfColor GetBrushColor(WpfBrush brush, WpfColor fallback)
        {
            WpfSolidColorBrush solid = brush as WpfSolidColorBrush;
            return solid != null ? solid.Color : fallback;
        }
        #endregion

        #region Render Target Cleanup
        public override void OnRenderTargetChanged()
        {
            DisposeAtsBrushes();
            DisposeTradeBrushes();

            atsNormalColorInit = false;
            atsHighColorInit = false;
            atsNormalBgInit = false;
            atsHighBgInit = false;
            atsBorderInit = false;

            bullishTextInit = false;
            bullishBgInit = false;
            bearishTextInit = false;
            bearishBgInit = false;
            tradeBorderInit = false;
			highTradeBgInit = false;

            base.OnRenderTargetChanged();
        }

        private void DisposeAtsBrushes()
        {
            if (atsNormalBrush != null) { atsNormalBrush.Dispose(); atsNormalBrush = null; }
            if (atsHighBrush != null) { atsHighBrush.Dispose(); atsHighBrush = null; }
            if (atsNormalBgBrush != null) { atsNormalBgBrush.Dispose(); atsNormalBgBrush = null; }
            if (atsHighBgBrush != null) { atsHighBgBrush.Dispose(); atsHighBgBrush = null; }
            if (atsBorderBrush != null) { atsBorderBrush.Dispose(); atsBorderBrush = null; }
        }

        private void DisposeTradeBrushes()
        {
            if (bullishTextBrush != null) { bullishTextBrush.Dispose(); bullishTextBrush = null; }
            if (bullishBgBrush != null) { bullishBgBrush.Dispose(); bullishBgBrush = null; }
            if (bearishTextBrush != null) { bearishTextBrush.Dispose(); bearishTextBrush = null; }
            if (bearishBgBrush != null) { bearishBgBrush.Dispose(); bearishBgBrush = null; }
            if (tradeBorderBrush != null) { tradeBorderBrush.Dispose(); tradeBorderBrush = null; }
			if (highTradeBgBrush != null) { highTradeBgBrush.Dispose(); highTradeBgBrush = null; }
        }

        private void DisposeAtsResources()
        {
            DisposeAtsBrushes();
            if (cachedAtsFont != null) { cachedAtsFont.Dispose(); cachedAtsFont = null; }
        }

        private void DisposeTradeResources()
        {
            DisposeTradeBrushes();
            if (cachedTradeFont != null) { cachedTradeFont.Dispose(); cachedTradeFont = null; }
            if (cachedTradeFontBold != null) { cachedTradeFontBold.Dispose(); cachedTradeFontBold = null; }
        }
        #endregion

    }
}
