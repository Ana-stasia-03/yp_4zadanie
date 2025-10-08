using System;
using System.Reflection.Metadata;
using System.Windows.Forms;
using CleanPlanet.App.Styles;
using CleanPlanet.Domain.Auth;
using CleanPlanet.Domain.Logging;

namespace CleanPlanet.App.Forms;

public partial class LoginForm : Form
{
    private readonly AuthService _auth;
    private readonly ILogWriter _log;
    private readonly UiStyle _style;

    public static string? CurrentUserLogin { get; private set; }
    public static string? CurrentUserRole { get; private set; }

    public LoginForm(AuthService auth, ILogWriter log, UiStyle style)
    {
        InitializeComponent();
        this.Icon = Properties.Resources.AppIcon; // добавьте .ico в Resources, тип Icon
        _auth = auth; _log = log; _style = style;
        _style.Apply(this);  
        Text = "Вход — Чистая планета";
    }

    private async void btnLogin_Click(object sender, EventArgs e)
    {
        try
        {
            var user = await _auth.LoginAsync(tbLogin.Text.Trim(), tbPassword.Text);
            if (user is null)
            {
                MessageBox.Show(this, "Неверный логин или пароль.", "Ошибка входа",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            CurrentUserLogin = user.Логин;
            CurrentUserRole  = user.Роль;

            await _log.WriteAsync(CurrentUserLogin!, "Login", "Пользователь вошёл");
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Не удалось войти.\n{ex.Message}", "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnCancel_Click(object? sender, EventArgs e) => Close();
}
