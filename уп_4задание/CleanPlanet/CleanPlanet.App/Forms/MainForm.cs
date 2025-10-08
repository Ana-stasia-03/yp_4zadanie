using System;
using System.ComponentModel;
using System.Windows.Forms;
using CleanPlanet.App.Styles;
using CleanPlanet.Domain.Auth;              // тип AuthService берём отсюда
using Microsoft.Extensions.DependencyInjection;

namespace CleanPlanet.App.Forms
{
    public partial class MainForm : Form
    {
        private readonly UiStyle? _style;
        private readonly IServiceProvider? _sp;

        // Для дизайнера — без DI
        public MainForm()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
        }

        // Боевой конструктор
        public MainForm(UiStyle style, IServiceProvider sp)
        {
            InitializeComponent();
            _style = style;
            _sp = sp;

            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                _style.Apply(this, useAltBackground: true);
                ApplyRoleUi();
            }
        }

        /// <summary>
        /// Администратор: Склад, Расчёт материалов, Выход.
        /// Менеджер: Партнёры, Отчёты, Себестоимость, Выход.
        /// </summary>
        private void ApplyRoleUi()
        {
            string? role = null;
            try
            {
                var auth = _sp?.GetService<AuthService>();
                role = RoleResolver.ResolveRoleName(auth); // "Admin"/"Manager"/"Администратор"/"Менеджер" и т.п.
            }
            catch { /* игнорируем — покажем минимум */ }

            // Сначала скрыть всё кроме Выход
            btnPartners.Visible = false;
            btnReports.Visible = false;
            btnStock.Visible = false;
            btnCost.Visible = false;
            btnMat.Visible = false;
            btnLogout.Visible = true;

            var r = (role ?? string.Empty).Trim().ToLowerInvariant();
            if (r == "admin" || r == "админ" || r == "администратор")
            {
                btnStock.Visible = true; // Склад
                btnMat.Visible = true; // Расчёт материалов
            }
            else if (r == "manager" || r == "менеджер")
            {
                btnPartners.Visible = true;
                btnReports.Visible = true;
                btnCost.Visible = true;
            }
            // Иначе неизвестная роль — только Выход



            // Чтобы Tab не уходил на скрытые
            foreach (Control c in new Control[] { btnPartners, btnReports, btnStock, btnCost, btnMat })
                c.TabStop = c.Visible;
        }

        // ==== Обработчики кнопок (без изменений) ====
        
        private void btnPartners_Click(object? sender, EventArgs e)
        {
            if (_sp == null || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            using var f = _sp.GetRequiredService<PartnersListForm>();
            f.ShowDialog(this);
        }

        private void btnReports_Click(object? sender, EventArgs e)
        {
            if (_sp == null || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            using var f = _sp.GetRequiredService<ReportsForm>();
            f.ShowDialog(this);
        }

        private void btnStock_Click(object? sender, EventArgs e)
        {
            if (_sp == null || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            using var f = _sp.GetRequiredService<MaterialsStockForm>();
            f.ShowDialog(this);
        }

        private void btnLogout_Click(object? sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            Close();
        }

        private void btnCost_Click(object? sender, EventArgs e)
        {
            if (_sp == null || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            using var f = _sp.GetRequiredService<ServiceCostForm>();
            f.ShowDialog(this);
        }


        private void btnMat_Click(object? sender, EventArgs e)
        {
            if (_sp == null || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            using var f = _sp.GetRequiredService<MaterialCalcForm>();
            f.ShowDialog(this);
        }
    }

    /// <summary>
    /// Универсальный извлекатель роли из AuthService (строкой или кодом), без жёстких зависимостей.
    /// </summary>
    internal static class RoleResolver
    {
        public static string? ResolveRoleName(object? authService)
        {
            if (authService == null) return null;

            // 1) Пытаемся добраться до объекта пользователя (CurrentUser/User/Пользователь)
            var userObj = GetProp(authService, "CurrentUser")
                       ?? GetProp(authService, "User")
                       ?? GetProp(authService, "Пользователь")
                       ?? authService;

            // 2) Прямо строковая роль
            var roleStr = (GetProp(userObj, "Role") as string)
                       ?? (GetProp(userObj, "Роль") as string)
                       ?? (GetProp(authService, "Role") as string)
                       ?? (GetProp(authService, "Роль") as string);
            if (!string.IsNullOrWhiteSpace(roleStr))
                return roleStr;

            // 3) Числовой код роли → маппим
            var num = ToNullableInt(GetProp(userObj, "RoleId"))
                   ?? ToNullableInt(GetProp(userObj, "RoleCode"))
                   ?? ToNullableInt(GetProp(userObj, "РольId"))
                   ?? ToNullableInt(GetProp(authService, "RoleId"))
                   ?? ToNullableInt(GetProp(authService, "RoleCode"));
            if (num.HasValue)
            {
                return num.Value switch
                {
                    1 => "Admin",
                    2 => "Manager",
                    _ => "User"
                };
            }

            return null;
        }

        private static object? GetProp(object? obj, string name)
        {
            if (obj == null) return null;
            var p = obj.GetType().GetProperty(name);
            return p?.GetValue(obj);
        }

        private static int? ToNullableInt(object? v)
        {
            if (v == null) return null;
            if (v is int i) return i;
            if (v is long l) return (int)l;
            if (v is short s) return s;
            return int.TryParse(v.ToString(), out var parsed) ? parsed : null;
        }
    }
}
