using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CleanPlanet.Data.Entities;

[Table("Поставки")]
public class Поставка
{
    [Key]
    [Column("ID_Поставки")]
    public int Id { get; set; }

    [Column("ID_Поставщика")] public int IdПоставщика { get; set; }
    [ForeignKey(nameof(IdПоставщика))] public Поставщик Поставщик { get; set; } = null!;

    [Column("ID_Сотрудника")] public int? IdСотрудника { get; set; }
    [ForeignKey(nameof(IdСотрудника))] public Сотрудник? Сотрудник { get; set; }

    [Column("Статус")] public string? Статус { get; set; }
    [Column("Цена")] public decimal? Цена { get; set; }
    [Column("Дата_поставки")] public DateTime? ДатаПоставки { get; set; }

    public virtual ICollection<СоставПоставки> Состав { get; set; } = new List<СоставПоставки>();
    public virtual ICollection<Оплата> Оплаты { get; set; } = new List<Оплата>();
}
