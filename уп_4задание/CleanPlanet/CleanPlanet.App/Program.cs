using System;
using System.IO;
using System.Reflection.Metadata;
using System.Windows.Forms;
using Microsoft.Extensions.Configuration;
using CleanPlanet.App.Forms;
using CleanPlanet.App.Styles;
using CleanPlanet.Data;
using CleanPlanet.Domain.Auth;
using CleanPlanet.Domain.Logging;
using CleanPlanet.Domain.RBAC;
using CleanPlanet.Domain.Services.Materials;
using CleanPlanet.Domain.Services.Pricing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CleanPlanet.App;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        var cfg = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        var services = new ServiceCollection();
        var conn = cfg.GetConnectionString("Default")
                   ?? throw new InvalidOperationException("Не найдена ConnectionStrings:Default");

        services.AddDbContext<CleanPlanetDbContext>(opt =>
            opt.UseSqlServer(conn, o => o.EnableRetryOnFailure())
               .EnableDetailedErrors());

        services.AddSingleton<RbacService>();
        services.AddScoped<AuthService>();
        services.AddScoped<CostCalculator>();
        services.AddSingleton<MaterialRequirementCalculator>();

        // Logging
        var logMode = cfg["Logging:Mode"] ?? "File";
        if (string.Equals(logMode, "Db", StringComparison.OrdinalIgnoreCase))
            services.AddScoped<ILogWriter, DbLogWriter>();
        else
            services.AddSingleton<ILogWriter>(new FileLogWriter(cfg["Logging:FilePath"] ?? Path.Combine("logs", "app.log")));

        // UI style
        services.AddSingleton(new UiStyle(cfg));

        // Forms
        services.AddTransient<LoginForm>();
        services.AddTransient<MainForm>();
        services.AddTransient<PartnersListForm>();
        services.AddTransient<PartnerEditForm>();
        services.AddTransient<PartnerHistoryForm>();
        services.AddTransient<ReportsForm>();
        services.AddTransient<MaterialsStockForm>();
        services.AddTransient<ServiceCostForm>();
        services.AddTransient<MaterialCalcForm>();

        var sp = services.BuildServiceProvider();

        using var login = sp.GetRequiredService<LoginForm>();
        if (login.ShowDialog() == DialogResult.OK)
        {
            Application.Run(sp.GetRequiredService<MainForm>());
        }
    }
}
