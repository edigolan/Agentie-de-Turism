using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AgentieTurism.Models;

[Table("transport")]
public class Transport
{
    [Key]
    [Column("id_transport")]
    public int IdTransport { get; set; }

    [Required]
    [MaxLength(30)]
    [Column("tip_transport")]
    public string TipTransport { get; set; } = string.Empty;

    [MaxLength(100)]
    [Column("companie")]
    public string? Companie { get; set; }

    [Column("capacitate")]
    public int? Capacitate { get; set; }

    [Required]
    [Column("pret")]
    public decimal Pret { get; set; }

    // Navigation property
    public ICollection<Pachet> Pachete { get; set; } = new List<Pachet>();
}
