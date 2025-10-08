using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CleanPlanet.Data.Entities;

[Table("Партнеры")]
public class Партнер
{
    [Key]
    [Column("ID_Партнера")]
    public int Id { get; set; }

    [Column("Тип")] public string? Тип { get; set; }
    [Column("Наименование")] public string Наименование { get; set; } = null!;
    [Column("Юр_адрес")] public string? ЮрАдрес { get; set; }
    [Column("ИНН")] public string? ИНН { get; set; }
    [Column("ФИО_руководителя")] public string? ФиоРуководителя { get; set; }
    [Column("Номер_телефона")] public string? Телефон { get; set; }
    [Column("Почта")] public string? Почта { get; set; }
    [Column("Логотип")] public string? Логотип { get; set; }
    [Column("Рейтинг")] public decimal? Рейтинг { get; set; }

    public virtual ICollection<Заказ> Заказы { get; set; } = new List<Заказ>();
}
