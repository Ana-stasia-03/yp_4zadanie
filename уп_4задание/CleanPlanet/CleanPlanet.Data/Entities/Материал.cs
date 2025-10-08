using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CleanPlanet.Data.Entities;

[Table("Материалы")]
public class Материал
{
    [Key]
    [Column("ID_Материала")]
    public int Id { get; set; }

    [Column("Тип")] public string? Тип { get; set; }
    [Column("Наименование")] public string Наименование { get; set; } = null!;
    [Column("Количество")] public decimal? Количество { get; set; }
    [Column("Цена")] public decimal? Цена { get; set; }
    [Column("Остаток")] public decimal? Остаток { get; set; }

    public virtual ICollection<НормаМатериалов> НормыМатериалов { get; set; } = new List<НормаМатериалов>();
}
