using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CleanPlanet.Data.Entities;

[Table("Состав_заказа")]
public class СоставЗаказа
{
    [Key]
    [Column("ID_Позиции")]
    public int Id { get; set; }

    [Column("ID_Заказа")] public int IdЗаказа { get; set; }
    [ForeignKey(nameof(IdЗаказа))] public Заказ Заказ { get; set; } = null!;

    [Column("ID_Услуги")] public int IdУслуги { get; set; }
    [ForeignKey(nameof(IdУслуги))] public Услуга Услуга { get; set; } = null!;

    [Column("Цена")] public decimal? Цена { get; set; }
    [Column("Количество")] public int? Количество { get; set; }
}
