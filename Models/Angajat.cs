using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AgentieTurism.Models;

[Table("angajati")]
public class Angajat
{
    [Key]
    [Column("id_angajat")]
    public int IdAngajat { get; set; }

    [Required]
    [MaxLength(50)]
    [Column("nume")]
    public string Nume { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    [Column("prenume")]
    public string Prenume { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    [Column("functie")]
    public string Functie { get; set; } = string.Empty;

    [Column("salariu")]
    public decimal? Salariu { get; set; }

    [Column("data_angajare")]
    public DateTime? DataAngajare { get; set; }

    // Navigation property
    public ICollection<Rezervare> Rezervari { get; set; } = new List<Rezervare>();
}
