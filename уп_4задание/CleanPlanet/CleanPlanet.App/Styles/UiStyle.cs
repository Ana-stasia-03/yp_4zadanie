// CleanPlanet.App/Styles/UiStyle.cs
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Extensions.Configuration;

namespace CleanPlanet.App.Styles;

public class UiStyle
{
    public Font PrimaryFont { get; }
    public Color Background { get; }
    public Color AltBackground { get; }
    public Color Accent { get; }

    private readonly bool _highlightAllButtons;

    public UiStyle(IConfiguration cfg)
    {
        var requested = cfg["UI:PrimaryFont"] ?? "Franklin Gothic Medium";
        try
        {
            using var probe = new Font(requested, 10f, FontStyle.Regular, GraphicsUnit.Point);
            PrimaryFont = string.Equals(probe.Name, requested, System.StringComparison.OrdinalIgnoreCase)
                ? new Font(requested, 10f, FontStyle.Regular, GraphicsUnit.Point)
                : new Font("Segoe UI", 10f, FontStyle.Regular, GraphicsUnit.Point);
        }
        catch
        {
            PrimaryFont = new Font("Segoe UI", 10f);
        }

        Background    = Color.White;
        AltBackground = ColorTranslator.FromHtml(cfg["UI:AltBackground"] ?? "#E0FFFF");
        Accent        = ColorTranslator.FromHtml(cfg["UI:Accent"]        ?? "#00CED1");

        _highlightAllButtons = bool.TryParse(cfg["UI:HighlightAllButtons"], out var b) ? b : true;
    }

    public void Apply(Form f, bool useAltBackground = false)
    {
        if (f == null) return;
        f.Font = PrimaryFont;
        f.BackColor = useAltBackground ? AltBackground : Background;
        StyleTree(f.Controls, f.BackColor);
    }

    private void StyleTree(Control.ControlCollection controls, Color parentBack)
    {
        foreach (Control c in controls)
        {
            c.Font = PrimaryFont;

            switch (c)
            {
                case Button b:
                    StyleButtonPrimary(b);
                    break;
                case DataGridView dgv:
                    StyleGrid(dgv, parentBack);
                    break;
                case Panel or GroupBox or TabControl or TabPage:
                    c.BackColor = parentBack;
                    break;
                default:
                    if (c is not TextBoxBase and not ComboBox and not ListBox and not CheckedListBox)
                        c.BackColor = parentBack;
                    break;
            }

            if (c.HasChildren) StyleTree(c.Controls, parentBack);
        }
    }

    private void StyleButtonPrimary(Button b)
    {
        if (!_highlightAllButtons)
        {
            b.UseVisualStyleBackColor = true;
            b.FlatStyle = FlatStyle.Standard;
            b.ForeColor = SystemColors.ControlText;
        }
        else
        {
            b.UseVisualStyleBackColor = false;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.BackColor = Accent;
            b.ForeColor = Color.White;
            b.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(Accent, .06f);
            b.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(Accent, .12f);
        }
        if (b.Height < 36) b.Height = 36;
        b.TextAlign = ContentAlignment.MiddleCenter;
        b.Padding = new Padding(10, 6, 10, 6);
    }

    private void StyleGrid(DataGridView dgv, Color parentBack)
    {
        dgv.EnableHeadersVisualStyles = false;
        dgv.BackgroundColor = parentBack;
        dgv.BorderStyle = BorderStyle.None;
        dgv.ColumnHeadersDefaultCellStyle.Font = new Font(PrimaryFont, FontStyle.Bold);
        dgv.ColumnHeadersDefaultCellStyle.BackColor = AltBackground;
        dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
        dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dgv.DefaultCellStyle.Font = PrimaryFont;
        dgv.DefaultCellStyle.SelectionBackColor = Accent;
        dgv.DefaultCellStyle.SelectionForeColor = Color.White;
        dgv.RowHeadersVisible = false;
        dgv.GridColor = Color.Gainsboro;
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
    }
}
