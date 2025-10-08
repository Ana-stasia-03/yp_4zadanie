using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CleanPlanet.Data.Entities;

[Table("Состав_поставки")]
public class СоставПоставки
{
    [Key]
    [Column("ID_Товара")]
    public int Id { get; set; }

    [Column("ID_Поставки")] public int IdПоставки { get; set; }
    [ForeignKey(nameof(IdПоставки))] public Поставка Поставка { get; set; } = null!;

    [Column("ID_Материала")] public int IdМатериала { get; set; }
    [ForeignKey(nameof(IdМатериала))] public Материал Материал { get; set; } = null!;

    [Column("Количество")] public decimal? Количество { get; set; }
    [Column("Цена")] public decimal? Цена { get; set; }
}
