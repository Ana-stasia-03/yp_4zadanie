using CleanPlanet.Data.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace CleanPlanet.Data;

public class CleanPlanetDbContext : DbContext
{
    public CleanPlanetDbContext(DbContextOptions<CleanPlanetDbContext> options) : base(options) { }

    public DbSet<Партнер> Партнеры => Set<Партнер>();
    public DbSet<Сотрудник> Сотрудники => Set<Сотрудник>();
    public DbSet<Заказ> Заказы => Set<Заказ>();
    public DbSet<СоставЗаказа> Состав_заказа => Set<СоставЗаказа>();
    public DbSet<Услуга> Услуги => Set<Услуга>();
    public DbSet<Материал> Материалы => Set<Материал>();
    public DbSet<НормаМатериалов> Нормы_материалов => Set<НормаМатериалов>();
    public DbSet<Поставщик> Поставщики => Set<Поставщик>();
    public DbSet<Поставка> Поставки => Set<Поставка>();
    public DbSet<СоставПоставки> Состав_поставки => Set<СоставПоставки>();
    public DbSet<Оплата> Оплата => Set<Оплата>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Каскады и связи без переименований
        modelBuilder.Entity<СоставЗаказа>()
            .HasOne(x => x.Заказ)
            .WithMany(z => z.Состав)
            .HasForeignKey(x => x.IdЗаказа)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<СоставЗаказа>()
            .HasOne(x => x.Услуга)
            .WithMany(u => u.Заказы)
            .HasForeignKey(x => x.IdУслуги)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<НормаМатериалов>()
            .HasOne(n => n.Услуга)
            .WithMany(u => u.НормыМатериалов)
            .HasForeignKey(n => n.IdУслуги)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<НормаМатериалов>()
            .HasOne(n => n.Материал)
            .WithMany(m => m.НормыМатериалов)
            .HasForeignKey(n => n.IdМатериала)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<СоставПоставки>()
            .HasOne(s => s.Поставка)
            .WithMany(p => p.Состав)
            .HasForeignKey(s => s.IdПоставки)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<СоставПоставки>()
            .HasOne(s => s.Материал)
            .WithMany()
            .HasForeignKey(s => s.IdМатериала)
            .OnDelete(DeleteBehavior.Restrict);

        base.OnModelCreating(modelBuilder);
    }
}
