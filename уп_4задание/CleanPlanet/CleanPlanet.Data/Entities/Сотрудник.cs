using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CleanPlanet.Data.Entities;

[Table("Сотрудники")]
public class Сотрудник
{
    [Key]
    [Column("ID_Сотрудника")]
    public int Id { get; set; }

    [Column("Логин")] public string Логин { get; set; } = null!;
    [Column("Пароль")] public byte[] Пароль { get; set; } = null!;
    [Column("Роль")] public string Роль { get; set; } = "User";
    [Column("ФИО")] public string? ФИО { get; set; }
    [Column("Номер_телефона")] public string? Телефон { get; set; }
    [Column("Почта")] public string? Почта { get; set; }
    [Column("Дата_рождения")] public DateTime? ДатаРождения { get; set; }
    [Column("Паспорт")] public string? Паспорт { get; set; }
    [Column("Допуск_к_химии")] public bool? ДопускКХимии { get; set; }

    public virtual ICollection<Заказ>? Заказы { get; set; }
}
