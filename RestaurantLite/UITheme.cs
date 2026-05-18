using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using DevExpress.XtraGrid.Views.Grid;

namespace RestaurantLite
{
    public static class UITheme
    {
        // ══════════════════════════════════════════════════════════════
        //  COLOR PALETTE  –  Elegant Dark Restaurant Theme
        // ══════════════════════════════════════════════════════════════

        // Backgrounds
        public static readonly Color BgDark       = Color.FromArgb(15, 15, 30);
        public static readonly Color BgSurface    = Color.FromArgb(24, 24, 48);
        public static readonly Color BgCard       = Color.FromArgb(32, 32, 60);
        public static readonly Color BgInput      = Color.FromArgb(20, 20, 42);

        // Accents
        public static readonly Color AccentGold   = Color.FromArgb(255, 195, 50);
        public static readonly Color AccentOrange = Color.FromArgb(255, 130, 50);
        public static readonly Color AccentRed    = Color.FromArgb(220, 50, 50);

        // Button colours
        public static readonly Color BtnSave      = Color.FromArgb(22, 100, 38);
        public static readonly Color BtnDelete    = Color.FromArgb(170, 25, 25);
        public static readonly Color BtnPayment   = Color.FromArgb(185, 80, 0);
        public static readonly Color BtnView      = Color.FromArgb(18, 78, 158);
        public static readonly Color BtnPrint     = Color.FromArgb(80, 20, 140);
        public static readonly Color BtnClear     = Color.FromArgb(50, 60, 72);
        public static readonly Color BtnSales     = Color.FromArgb(0, 100, 88);
        public static readonly Color BtnPurchase  = Color.FromArgb(18, 90, 180);
        public static readonly Color BtnReceipt   = Color.FromArgb(175, 80, 0);
        public static readonly Color BtnReports   = Color.FromArgb(90, 20, 150);
        public static readonly Color BtnSetupDish = Color.FromArgb(130, 10, 75);
        public static readonly Color BtnSetupCust = Color.FromArgb(0, 105, 155);

        // Text
        public static readonly Color TextPrimary  = Color.White;
        public static readonly Color TextGold     = Color.FromArgb(255, 210, 100);
        public static readonly Color TextMuted    = Color.FromArgb(180, 180, 210);
        public static readonly Color TextDark     = Color.FromArgb(15, 15, 30);

        // Status colours
        public static readonly Color StatusGreen  = Color.FromArgb(30, 140, 60);
        public static readonly Color StatusRed    = Color.FromArgb(190, 30, 30);

        // ══════════════════════════════════════════════════════════════
        //  FONTS
        // ══════════════════════════════════════════════════════════════

        public static readonly Font FontTitle   = new Font("Segoe UI", 20f, FontStyle.Bold);
        public static readonly Font FontHeader  = new Font("Segoe UI", 14f, FontStyle.Bold);
        public static readonly Font FontBody    = new Font("Segoe UI", 12f, FontStyle.Bold);
        public static readonly Font FontSmall   = new Font("Segoe UI", 10f, FontStyle.Bold);
        public static readonly Font FontNumpad  = new Font("Segoe UI", 26f, FontStyle.Bold);
        public static readonly Font FontDisplay = new Font("Segoe UI", 38f, FontStyle.Bold);

        // ══════════════════════════════════════════════════════════════
        //  BUTTON STYLING
        // ══════════════════════════════════════════════════════════════

        public static void StyleButton(Button btn, Color backColor, Font font = null)
        {
            btn.BackColor  = backColor;
            btn.ForeColor  = Color.White;
            btn.FlatStyle  = FlatStyle.Flat;
            btn.FlatAppearance.BorderColor         = Lighten(backColor, 45);
            btn.FlatAppearance.BorderSize          = 1;
            btn.FlatAppearance.MouseOverBackColor  = Lighten(backColor, 35);
            btn.FlatAppearance.MouseDownBackColor  = Darken(backColor, 20);
            btn.Font                               = font ?? FontBody;
            btn.Cursor                             = Cursors.Hand;
            btn.UseVisualStyleBackColor            = false;
        }

        // ══════════════════════════════════════════════════════════════
        //  LABEL STYLING
        // ══════════════════════════════════════════════════════════════

        public static void StyleLabel(Label lbl, Color? fore = null, Font font = null)
        {
            lbl.ForeColor   = fore ?? TextGold;
            lbl.BackColor   = Color.Transparent;
            lbl.Font        = font ?? FontBody;
        }

        public static void StyleValueLabel(Label lbl, Color backColor)
        {
            lbl.BackColor   = backColor;
            lbl.ForeColor   = Color.White;
            lbl.Font        = FontHeader;
        }

        // ══════════════════════════════════════════════════════════════
        //  INPUT CONTROLS
        // ══════════════════════════════════════════════════════════════

        public static void StyleTextBox(TextBox txt, Color? back = null, Color? fore = null)
        {
            txt.BackColor   = back ?? BgInput;
            txt.ForeColor   = fore ?? TextPrimary;
            txt.BorderStyle = BorderStyle.FixedSingle;
        }

        public static void StyleNumeric(NumericUpDown num, Color? back = null, Color? fore = null)
        {
            num.BackColor = back ?? BgInput;
            num.ForeColor = fore ?? TextPrimary;
        }

        // ══════════════════════════════════════════════════════════════
        //  DEVEXPRESS GRID STYLING
        // ══════════════════════════════════════════════════════════════

        public static void StyleGrid(GridView view)
        {
            view.Appearance.Row.BackColor = BgSurface;
            view.Appearance.Row.ForeColor = TextPrimary;
            view.Appearance.Row.Font      = FontBody;
            view.Appearance.Row.Options.UseBackColor = true;
            view.Appearance.Row.Options.UseForeColor = true;
            view.Appearance.Row.Options.UseFont      = true;

            view.Appearance.FocusedRow.BackColor = BtnView;
            view.Appearance.FocusedRow.ForeColor = Color.White;
            view.Appearance.FocusedRow.Options.UseBackColor = true;
            view.Appearance.FocusedRow.Options.UseForeColor = true;

            view.Appearance.HideSelectionRow.BackColor = Lighten(BtnView, 20);
            view.Appearance.HideSelectionRow.Options.UseBackColor = true;

            view.Appearance.OddRow.BackColor = Color.FromArgb(20, 20, 44);
            view.Appearance.OddRow.Options.UseBackColor = true;

            view.Appearance.EvenRow.BackColor = BgSurface;
            view.Appearance.EvenRow.Options.UseBackColor = true;

            view.Appearance.HeaderPanel.BackColor  = Color.FromArgb(28, 28, 56);
            view.Appearance.HeaderPanel.ForeColor  = AccentGold;
            view.Appearance.HeaderPanel.Font       = new Font("Segoe UI", 11f, FontStyle.Bold);
            view.Appearance.HeaderPanel.Options.UseBackColor = true;
            view.Appearance.HeaderPanel.Options.UseForeColor = true;
            view.Appearance.HeaderPanel.Options.UseFont      = true;

            view.Appearance.FooterPanel.BackColor  = Color.FromArgb(18, 18, 40);
            view.Appearance.FooterPanel.ForeColor  = AccentGold;
            view.Appearance.FooterPanel.Font       = new Font("Segoe UI", 11f, FontStyle.Bold);
            view.Appearance.FooterPanel.Options.UseBackColor = true;
            view.Appearance.FooterPanel.Options.UseForeColor = true;
            view.Appearance.FooterPanel.Options.UseFont      = true;

            view.Appearance.Empty.BackColor = BgDark;
            view.Appearance.Empty.Options.UseBackColor = true;

            view.Appearance.GroupRow.BackColor = BgCard;
            view.Appearance.GroupRow.ForeColor = AccentGold;
            view.Appearance.GroupRow.Options.UseBackColor = true;
            view.Appearance.GroupRow.Options.UseForeColor = true;

            view.OptionsView.EnableAppearanceOddRow  = true;
            view.OptionsView.EnableAppearanceEvenRow = true;
        }

        // ══════════════════════════════════════════════════════════════
        //  LAYOUT PANEL STYLING
        // ══════════════════════════════════════════════════════════════

        public static void StyleLayout(TableLayoutPanel tlp, Color? back = null)
        {
            tlp.BackColor = back ?? BgDark;
        }

        // ══════════════════════════════════════════════════════════════
        //  GRADIENT HEADER PAINT
        //  Call from a panel/form Paint event:
        //    UITheme.PaintHeader(e.Graphics, headerPanel.ClientRectangle);
        // ══════════════════════════════════════════════════════════════

        public static void PaintHeader(Graphics g, Rectangle rect)
        {
            Color c1 = Color.FromArgb(140, 20, 20);
            Color c2 = Color.FromArgb(60, 20, 90);
            using (LinearGradientBrush b = new LinearGradientBrush(rect, c1, c2, LinearGradientMode.Horizontal))
                g.FillRectangle(b, rect);
        }

        public static void PaintGradient(Graphics g, Rectangle rect, Color c1, Color c2,
                                         LinearGradientMode mode = LinearGradientMode.Vertical)
        {
            using (LinearGradientBrush b = new LinearGradientBrush(rect, c1, c2, mode))
                g.FillRectangle(b, rect);
        }

        // ══════════════════════════════════════════════════════════════
        //  COLOUR UTILITIES
        // ══════════════════════════════════════════════════════════════

        public static Color Lighten(Color c, int amount) =>
            Color.FromArgb(Math.Min(255, c.R + amount),
                           Math.Min(255, c.G + amount),
                           Math.Min(255, c.B + amount));

        public static Color Darken(Color c, int amount) =>
            Color.FromArgb(Math.Max(0, c.R - amount),
                           Math.Max(0, c.G - amount),
                           Math.Max(0, c.B - amount));

        // ══════════════════════════════════════════════════════════════
        //  RECURSIVE FORM CONTROL STYLING
        //  Applies base colours to all labels and panels in a form.
        // ══════════════════════════════════════════════════════════════

        public static void ApplyBase(Control root)
        {
            root.BackColor = BgDark;
            root.ForeColor = TextPrimary;
            foreach (Control c in root.Controls)
                ApplyBaseRecursive(c);
        }

        private static void ApplyBaseRecursive(Control c)
        {
            if (c is TableLayoutPanel tlp)
            {
                tlp.BackColor = BgDark;
            }
            else if (c is Panel p)
            {
                p.BackColor = BgSurface;
            }
            else if (c is Label lbl)
            {
                lbl.BackColor = Color.Transparent;
                lbl.ForeColor = TextGold;
            }

            foreach (Control child in c.Controls)
                ApplyBaseRecursive(child);
        }
    }
}
