using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using CleanPlanet.App.Styles;
using CleanPlanet.Data;
using CleanPlanet.Domain.Services.Pricing;
using Microsoft.EntityFrameworkCore;

namespace CleanPlanet.App.Forms;

public partial class ServiceCostForm : Form
{
    private readonly CleanPlanetDbContext? _db;
    private readonly UiStyle? _style;
    private readonly CostCalculator? _calc;

    // для дизайнера
    public ServiceCostForm()
    {
        InitializeComponent();
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
    }

    // рантайм
    public ServiceCostForm(CleanPlanetDbContext db, UiStyle style, CostCalculator calc)
    {
        InitializeComponent();
        _db = db; _style = style; _calc = calc;

        if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
        {
            _style.Apply(this);  
            Shown += async (_, __) => await LoadServicesAsync();
        }
    }

    private sealed class ComboItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public override string ToString() => Name;
    }

    private static int ReadIntId(object entity, params string[] candidates)
    {
        foreach (var name in candidates)
        {
            var prop = entity.GetType().GetProperty(name);
            if (prop == null) continue;
            var val = prop.GetValue(entity);
            if (val is int i) return i;
            if (val is long l) return (int)l;
            if (val is short s) return s;
        }
        throw new InvalidOperationException("Не удалось определить первичный ключ сущности услуги.");
    }

    private static string ReadString(object entity, params string[] candidates)
    {
        foreach (var name in candidates)
        {
            var prop = entity.GetType().GetProperty(name);
            if (prop == null) continue;
            var val = prop.GetValue(entity)?.ToString();
            if (!string.IsNullOrWhiteSpace(val)) return val!;
        }
        return "";
    }

    private async Task LoadServicesAsync()
    {
        var list = await _db!.Услуги.AsNoTracking().ToListAsync();

        // Пытаемся несколько вариантов имён свойств (на случай разных POCO)
        var items = new List<ComboItem>(list.Count);
        foreach (var u in list)
        {
            var id = ReadIntId(u, "ID_Услуги", "IdУслуги", "IDУслуги", "Id");
            var name = ReadString(u, "Наименование", "Название", "Name");
            items.Add(new ComboItem { Id = id, Name = name });
        }

        cbService.DisplayMember = nameof(ComboItem.Name);
        cbService.ValueMember   = nameof(ComboItem.Id);
        cbService.DataSource    = items;
    }

    private async void btnCalc_Click(object? sender, EventArgs e)
    {
        if (cbService.SelectedItem is not ComboItem it)
        {
            MessageBox.Show("Выберите услугу.", "Данные", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var result = await _calc!.CalculateServiceCostAsync(it.Id, numRate.Value);
        if (result < 0)
        {
            MessageBox.Show("Не найдены данные по услуге/нормам материалов.", "Расчёт",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        lblResult.Text = result.ToString("C2", CultureInfo.CurrentCulture);
    }
}
