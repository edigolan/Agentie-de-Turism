using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AgentieTurism.Models;

[Table("clienti")]
public class Client
{
    [Key]
    [Column("id_client")]
    public int IdClient { get; set; }

    [Required]
    [MaxLength(50)]
    [Column("nume")]
    public string Nume { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    [Column("prenume")]
    public string Prenume { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    [Column("email")]
    public string Email { get; set; } = string.Empty;

    [MaxLength(15)]
    [Column("telefon")]
    public string? Telefon { get; set; }

    [MaxLength(13)]
    [Column("cnp")]
    public string? Cnp { get; set; }

    [Column("data_nastere")]
    public DateTime? DataNastere { get; set; }

    // Navigation property
    public ICollection<Rezervare> Rezervari { get; set; } = new List<Rezervare>();
}
