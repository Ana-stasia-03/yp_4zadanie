using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using CleanPlanet.App.Styles;
using CleanPlanet.Data;
using Microsoft.EntityFrameworkCore;

namespace CleanPlanet.App.Forms;

public partial class MaterialsStockForm : Form
{
    private readonly UiStyle _style;
    private readonly CleanPlanetDbContext _db;

    public MaterialsStockForm(UiStyle style, CleanPlanetDbContext db)
    {
        InitializeComponent();
        this.Icon = Properties.Resources.AppIcon; // добавьте .ico в Resources, тип Icon
        _style = style; _db = db;
        _style.Apply(this);
        Text = "Склад материалов";
    }

    private async void MaterialsStockForm_Load(object sender, EventArgs e) => await ReloadAsync();

    private async Task ReloadAsync()
    {
        var data = await _db.Материалы.AsNoTracking()
            .Select(m => new { m.Id, m.Наименование, m.Тип, m.Остаток, Цена = m.Цена })
            .ToListAsync();
        grid.DataSource = data;
        grid.AutoResizeColumns();
    }

    private async void btnReceive_Click(object sender, EventArgs e)
    {
        if (grid.CurrentRow == null) return;
        var id = (int)grid.CurrentRow.Cells["Id"].Value;
        var m = await _db.Материалы.FindAsync(id);
        if (m == null) return;

        if (decimal.TryParse(tbQty.Text.Replace(',', '.'), System.Globalization.NumberStyles.Any,
            System.Globalization.CultureInfo.InvariantCulture, out var qty) && qty > 0)
        {
            m.Остаток = (m.Остаток ?? 0) + qty;
            await _db.SaveChangesAsync();
            await ReloadAsync();
        }
        else
        {
            MessageBox.Show(this, "Введите положительное число.", "Приход", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private async void btnIssue_Click(object sender, EventArgs e)
    {
        if (grid.CurrentRow == null) return;
        var id = (int)grid.CurrentRow.Cells["Id"].Value;
        var m = await _db.Материалы.FindAsync(id);
        if (m == null) return;

        if (decimal.TryParse(tbQty.Text.Replace(',', '.'), System.Globalization.NumberStyles.Any,
            System.Globalization.CultureInfo.InvariantCulture, out var qty) && qty > 0)
        {
            var newRest = (m.Остаток ?? 0) - qty;
            if (newRest < 0)
            {
                MessageBox.Show(this, "Недостаточно остатка.", "Расход", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            m.Остаток = newRest;
            await _db.SaveChangesAsync();
            await ReloadAsync();
        }
        else
        {
            MessageBox.Show(this, "Введите положительное число.", "Расход", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
