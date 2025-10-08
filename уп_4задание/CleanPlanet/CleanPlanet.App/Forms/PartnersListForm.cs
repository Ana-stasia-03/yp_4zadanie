using System;
using System.Linq;
using System.Reflection.Metadata;
using System.Threading.Tasks;
using System.Windows.Forms;
using CleanPlanet.App.Styles;
using CleanPlanet.Data;
using CleanPlanet.Domain.Logging;
using CleanPlanet.Domain.RBAC;
using Microsoft.EntityFrameworkCore;

namespace CleanPlanet.App.Forms;

public partial class PartnersListForm : Form
{
    private readonly CleanPlanetDbContext _db;
    private readonly ILogWriter _log;
    private readonly UiStyle _style;
    private readonly RbacService _rbac;

    public PartnersListForm(CleanPlanetDbContext db, ILogWriter log, UiStyle style, RbacService rbac)
    {
        InitializeComponent();
        this.Icon = Properties.Resources.AppIcon; // добавьте .ico в Resources, тип Icon
        _db = db; _log = log; _style = style; _rbac = rbac;
        _style.Apply(this);  
        Text = "Партнёры";
        btnAdd.Enabled = _rbac.CanAccessPartners(LoginForm.CurrentUserRole ?? "User");
    }

    private async void PartnersListForm_Load(object sender, EventArgs e) => await ReloadAsync();

    private async Task ReloadAsync()
    {
        var q = tbSearch.Text?.Trim();
        var partners = _db.Партнеры.AsNoTracking();
        if (!string.IsNullOrEmpty(q))
            partners = partners.Where(p => EF.Functions.Like(p.Наименование, $"%{q}%")
                                        || EF.Functions.Like(p.Почта!, $"%{q}%"));

        var data = await partners.Select(p => new {
            p.Id,
            p.Наименование,
            p.Тип,
            p.ЮрАдрес,
            p.ИНН,
            p.ФиоРуководителя,
            Телефон = p.Телефон,
            p.Почта,
            p.Рейтинг
        }).ToListAsync();

        grid.DataSource = data;
        grid.AutoResizeColumns();
        lblCount.Text = $"Найдено: {data.Count}";
    }

    private async void btnSearch_Click(object sender, EventArgs e) => await ReloadAsync();

    private async void btnAdd_Click(object sender, EventArgs e)
    {
        using var dlg = new PartnerEditForm(_db, _style);
        if (dlg.ShowDialog(this) == DialogResult.OK)
        {
            await _log.WriteAsync(LoginForm.CurrentUserLogin ?? "unknown", "Create Partner", dlg.CreatedOrEditedName);
            await ReloadAsync();
        }
    }

    private async void grid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        var id = (int)grid.Rows[e.RowIndex].Cells["Id"].Value;
        var entity = await _db.Партнеры.FindAsync(id);
        if (entity == null) return;

        using var dlg = new PartnerEditForm(_db, _style, entity);
        if (dlg.ShowDialog(this) == DialogResult.OK)
        {
            await _log.WriteAsync(LoginForm.CurrentUserLogin ?? "unknown", "Edit Partner", entity.Наименование);
            await ReloadAsync();
        }
    }

    private void btnHistory_Click(object sender, EventArgs e)
    {
        if (grid.CurrentRow == null) return;
        var id = (int)grid.CurrentRow.Cells["Id"].Value;
        using var dlg = new PartnerHistoryForm(_db, _style, id);
        dlg.ShowDialog(this);
    }
}
