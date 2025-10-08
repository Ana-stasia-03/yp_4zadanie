using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CleanPlanet.Data.Entities;

[Table("Оплата")]
public class Оплата
{
    [Key]
    [Column("ID_Оплаты")]
    public int Id { get; set; }

    [Column("ID_Поставки")] public int IdПоставки { get; set; }
    [ForeignKey(nameof(IdПоставки))] public Поставка Поставка { get; set; } = null!;

    [Column("Дата")] public DateTime? Дата { get; set; }
    [Column("Сумма")] public decimal? Сумма { get; set; }
}
