using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AgentieTurism.Models;

[Table("plati")]
public class Plata
{
    [Key]
    [Column("id_plata")]
    public int IdPlata { get; set; }

    [Required]
    [Column("id_rezervare")]
    public int IdRezervare { get; set; }

    [Required]
    [Column("suma")]
    public decimal Suma { get; set; }

    [Column("data_plata")]
    public DateTime DataPlata { get; set; } = DateTime.UtcNow;

    [Required]
    [MaxLength(30)]
    [Column("metoda_plata")]
    public string MetodaPlata { get; set; } = string.Empty;

    // Navigation property
    [ForeignKey("IdRezervare")]
    public Rezervare? Rezervare { get; set; }
}
