using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CleanPlanet.Data.Entities;

[Table("Заказы")]
public class Заказ
{
    [Key]
    [Column("ID_Заказа")]
    public int Id { get; set; }

    [Column("ID_Партнера")]
    public int IdПартнера { get; set; }

    [ForeignKey(nameof(IdПартнера))]
    public Партнер Партнер { get; set; } = null!;

    [Column("Дата_заказа")] public DateTime? ДатаЗаказа { get; set; }
    [Column("Статус")] public string? Статус { get; set; }

    [Column("ID_Сотрудника")]
    public int? IdСотрудника { get; set; }

    [ForeignKey(nameof(IdСотрудника))]
    public Сотрудник? Сотрудник { get; set; }

    public virtual ICollection<СоставЗаказа> Состав { get; set; } = new List<СоставЗаказа>();
}
