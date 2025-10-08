using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CleanPlanet.Data.Entities;

[Table("Нормы_материалов")]
public class НормаМатериалов
{
    [Key]
    [Column("ID_Нормы")]
    public int Id { get; set; }

    [Column("ID_Услуги")] public int IdУслуги { get; set; }
    [ForeignKey(nameof(IdУслуги))] public Услуга Услуга { get; set; } = null!;

    [Column("ID_Материала")] public int IdМатериала { get; set; }
    [ForeignKey(nameof(IdМатериала))] public Материал Материал { get; set; } = null!;

    [Column("Норма")] public decimal? Норма { get; set; }
}
