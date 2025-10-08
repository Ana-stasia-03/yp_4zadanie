using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CleanPlanet.Data.Entities;

[Table("Услуги")]
public class Услуга
{
    [Key]
    [Column("ID_Услуги")]
    public int Id { get; set; }

    [Column("Тип")] public string? Тип { get; set; }
    [Column("Наименование")] public string Наименование { get; set; } = null!;
    [Column("Цена")] public decimal? Цена { get; set; }
    [Column("Норма_времени")] public decimal? НормаВремени { get; set; }

    public virtual ICollection<СоставЗаказа> Заказы { get; set; } = new List<СоставЗаказа>();
    public virtual ICollection<НормаМатериалов> НормыМатериалов { get; set; } = new List<НормаМатериалов>();
}
