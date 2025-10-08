using System;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using CleanPlanet.App.Styles;
using CleanPlanet.Data;
using CleanPlanet.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace CleanPlanet.App.Forms;

public partial class PartnerEditForm : Form
{
    private readonly CleanPlanetDbContext _db;
    private readonly UiStyle _style;
    private readonly Партнер? _entity;
    public string CreatedOrEditedName { get; private set; } = "";

    public PartnerEditForm(CleanPlanetDbContext db, UiStyle style, Партнер? entity = null)
    {
        InitializeComponent();
        this.Icon = Properties.Resources.AppIcon; // добавьте .ico в Resources, тип Icon
        _db = db; _style = style; _entity = entity;
        _style.Apply(this);  

        Text = entity == null ? "Добавление партнёра" : "Редактирование партнёра";
    }

    private async void PartnerEditForm_Load(object sender, EventArgs e)
    {
        cbType.Items.AddRange(new object[] { "Компания", "ИП" });
        if (_entity != null)
        {
            tbName.Text = _entity.Наименование;
            cbType.SelectedItem = _entity.Тип ?? "Компания";
            numRating.Value = decimal.TryParse((_entity.Рейтинг ?? 0).ToString(), out var x) ? Math.Clamp(x, 0, 10) : 0;
            tbAddress.Text = _entity.ЮрАдрес;
            tbINN.Text = _entity.ИНН;
            tbHead.Text = _entity.ФиоРуководителя;
            tbPhone.Text = _entity.Телефон;
            tbEmail.Text = _entity.Почта;
            tbLogo.Text = _entity.Логотип;
        }
        else
        {
            cbType.SelectedIndex = 0;
        }
    }

    private async void btnSave_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(tbName.Text))
        {
            MessageBox.Show(this, "Наименование обязательно.", "Валидация", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (numRating.Value < 0)
        {
            MessageBox.Show(this, "Рейтинг не может быть отрицательным.", "Валидация", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            if (_entity == null)
            {
                var ent = new Партнер
                {
                    Наименование = tbName.Text.Trim(),
                    Тип = cbType.SelectedItem?.ToString(),
                    Рейтинг = numRating.Value,
                    ЮрАдрес = tbAddress.Text.Trim(),
                    ИНН = tbINN.Text.Trim(),
                    ФиоРуководителя = tbHead.Text.Trim(),
                    Телефон = tbPhone.Text.Trim(),
                    Почта = tbEmail.Text.Trim(),
                    Логотип = tbLogo.Text.Trim()
                };
                await _db.Партнеры.AddAsync(ent);
            }
            else
            {
                _entity.Наименование = tbName.Text.Trim();
                _entity.Тип = cbType.SelectedItem?.ToString();
                _entity.Рейтинг = numRating.Value;
                _entity.ЮрАдрес = tbAddress.Text.Trim();
                _entity.ИНН = tbINN.Text.Trim();
                _entity.ФиоРуководителя = tbHead.Text.Trim();
                _entity.Телефон = tbPhone.Text.Trim();
                _entity.Почта = tbEmail.Text.Trim();
                _entity.Логотип = tbLogo.Text.Trim();
                _db.Партнеры.Update(_entity);
            }

            await _db.SaveChangesAsync();
            CreatedOrEditedName = tbName.Text.Trim();
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (DbUpdateException ex)
        {
            MessageBox.Show(this, $"Ошибка сохранения в БД.\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Не удалось сохранить.\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnCancel_Click(object sender, EventArgs e) => Close();
}
