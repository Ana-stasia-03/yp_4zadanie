using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using CleanPlanet.App.Styles;
using CleanPlanet.Data;
using Microsoft.EntityFrameworkCore;

namespace CleanPlanet.App.Forms;

public partial class ReportsForm : Form
{
    private readonly UiStyle _style;
    private readonly CleanPlanetDbContext _db;

    public ReportsForm(UiStyle style, CleanPlanetDbContext db)
    {
        InitializeComponent();
        this.Icon = Properties.Resources.AppIcon; // добавьте .ico в Resources, тип Icon
        _style = style; _db = db;
        _style.Apply(this);   // для главной (или false для остальных)
        Text = "Отчёты";
    }

    private async void btnPartnersReport_Click(object sender, EventArgs e)
    {
        var data = await _db.Партнеры.AsNoTracking()
            .OrderByDescending(p => p.Рейтинг).Select(p => new {
                p.Наименование,
                p.Тип,
                p.Почта,
                p.Телефон,
                p.Рейтинг
            }).ToListAsync();

        grid.DataSource = data;
        grid.AutoResizeColumns();
    }

    private void btnExportCsv_Click(object sender, EventArgs e)
    {
        if (grid.DataSource is null)
        {
            MessageBox.Show(this, "Нечего экспортировать", "Экспорт", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var sfd = new SaveFileDialog { Filter = "CSV (*.csv)|*.csv", FileName = "report.csv" };
        if (sfd.ShowDialog(this) == DialogResult.OK)
        {
            var sb = new StringBuilder();
            // простая выгрузка из DataGridView
            for (int i = 0; i<grid.Columns.Count; i++)
                sb.Append(grid.Columns[i].HeaderText).Append(i==grid.Columns.Count-1 ? '\n' : ';');
            foreach (DataGridViewRow row in grid.Rows)
            {
                if (row.IsNewRow) continue;
                for (int i = 0; i<grid.Columns.Count; i++)
                    sb.Append(row.Cells[i].Value?.ToString()?.Replace(';', ',')??"").Append(i==grid.Columns.Count-1 ? '\n' : ';');
            }
            File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
            MessageBox.Show(this, "Экспорт завершён.", "Экспорт", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
