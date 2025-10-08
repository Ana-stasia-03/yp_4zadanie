using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using CleanPlanet.App.Styles;
using CleanPlanet.Data;
using CleanPlanet.Domain.Services.Materials;
using Microsoft.EntityFrameworkCore;

namespace CleanPlanet.App.Forms;

public partial class MaterialCalcForm : Form
{
    private readonly CleanPlanetDbContext? _db;
    private readonly UiStyle? _style;
    private readonly MaterialRequirementCalculator? _calc;

    public MaterialCalcForm()
    {
        InitializeComponent();
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
    }

    public MaterialCalcForm(CleanPlanetDbContext db, UiStyle style, MaterialRequirementCalculator calc)
    {
        InitializeComponent();
        _db = db; _style = style; _calc = calc;

        if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
        {
            _style.Apply(this); 
            Text = "Расчёт материала";
            Shown += async (_, __) => await LoadRefsAsync();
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
        throw new InvalidOperationException("Не удалось определить первичный ключ сущности.");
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

    private async Task LoadRefsAsync() 
    {
        var services = await _db!.Услуги.AsNoTracking().ToListAsync();
        var materials = await _db.Материалы.AsNoTracking().ToListAsync();

        var svcItems = new List<ComboItem>(services.Count);
        foreach (var u in services)
        {
            var id = ReadIntId(u, "ID_Услуги", "IdУслуги", "IDУслуги", "Id");
            var name = ReadString(u, "Наименование", "Название", "Name");
            svcItems.Add(new ComboItem { Id = id, Name = name });
        }
        cbService.DisplayMember = nameof(ComboItem.Name);
        cbService.ValueMember   = nameof(ComboItem.Id);
        cbService.DataSource    = svcItems;

        var matItems = new List<ComboItem>(materials.Count);
        foreach (var m in materials)
        {
            var id = ReadIntId(m, "ID_Материала", "IdМатериала", "IDМатериала", "Id");
            var name = ReadString(m, "Наименование", "Название", "Name");
            matItems.Add(new ComboItem { Id = id, Name = name });
        }
        cbMaterial.DisplayMember = nameof(ComboItem.Name);
        cbMaterial.ValueMember   = nameof(ComboItem.Id);
        cbMaterial.DataSource    = matItems;
    }

    private void btnCalc_Click(object? sender, EventArgs e)
    {
        if (cbService.SelectedItem is not ComboItem svc)
        {
            MessageBox.Show("Выберите услугу.", "Данные", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (cbMaterial.SelectedItem is not ComboItem mat)
        {
            MessageBox.Show("Выберите материал.", "Данные", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var count = (int)numCount.Value;
        var coef = (double)numCoef.Value;
        var over = (double)numOveruse.Value;

        var pars = new List<double>();
        if (double.TryParse(tbP1.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out var p1) && p1 > 0) pars.Add(p1);
        if (double.TryParse(tbP2.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out var p2) && p2 > 0) pars.Add(p2);
        if (double.TryParse(tbP3.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out var p3) && p3 > 0) pars.Add(p3);

        if (pars.Count == 0)
        {
            MessageBox.Show("Введите хотя бы один параметр услуги (> 0).", "Данные", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var result = _calc!.CalculateRequiredMaterialExplicit(svc.Id, mat.Id, count, coef, over, pars.ToArray());
        if (result < 0)
        {
            MessageBox.Show("Проверьте корректность вводимых данных.", "Расчёт",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        lblResult.Text = result.ToString(CultureInfo.InvariantCulture);
    }
}
