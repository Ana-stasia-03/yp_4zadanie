using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using CleanPlanet.App.Styles;
using CleanPlanet.Data;
using Microsoft.EntityFrameworkCore;

namespace CleanPlanet.App.Forms;

public partial class PartnerHistoryForm : Form
{
    private readonly CleanPlanetDbContext _db;
    private readonly UiStyle _style;
    private readonly int _partnerId;

    public PartnerHistoryForm(CleanPlanetDbContext db, UiStyle style, int partnerId)
    {
        InitializeComponent();
        this.Icon = Properties.Resources.AppIcon; // добавьте .ico в Resources, тип Icon
        _db = db; _style = style; _partnerId = partnerId;
        _style.Apply(this);  
        Text = "История услуг по партнёру";
    }

    private async void PartnerHistoryForm_Load(object sender, EventArgs e)
    {
        var p = await _db.Партнеры.FindAsync(_partnerId);
        lblPartner.Text = p == null ? $"ID={_partnerId}" : p.Наименование;
        await ReloadAsync();
    }

    private async Task ReloadAsync()
    {
        var fromDate = dtFrom.Value.Date;
        var toDate = dtTo.Value.Date.AddDays(1).AddTicks(-1);

        var data = await _db.Заказы.AsNoTracking()
            .Where(z => z.IdПартнера == _partnerId &&
                        z.ДатаЗаказа >= fromDate && z.ДатаЗаказа <= toDate)
            .Join(_db.Состав_заказа.AsNoTracking(),
                  z => z.Id, s => s.IdЗаказа, (z, s) => new { z, s })
            .Join(_db.Услуги.AsNoTracking(),
                  zs => zs.s.IdУслуги, u => u.Id,
                  (zs, u) => new {
                      Дата = zs.z.ДатаЗаказа,
                      Услуга = u.Наименование,
                      Количество = zs.s.Количество,
                      Цена = zs.s.Цена
                  })
            .OrderBy(x => x.Дата)
            .ToListAsync();

        grid.DataSource = data;
        grid.AutoResizeColumns();
    }

    private async void btnRefresh_Click(object sender, EventArgs e) => await ReloadAsync();
}
