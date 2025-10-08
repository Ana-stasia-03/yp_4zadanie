using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CleanPlanet.Data.Entities;

[Table("Поставщики")]
public class Поставщик
{
    [Key]
    [Column("ID_Поставщика")]
    public int Id { get; set; }

    [Column("Тип")] public string? Тип { get; set; }
    [Column("Наименование")] public string Наименование { get; set; } = null!;
    [Column("ИНН")] public string? ИНН { get; set; }

    public virtual ICollection<Поставка> Поставки { get; set; } = new List<Поставка>();
}
