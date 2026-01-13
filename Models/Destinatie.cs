using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AgentieTurism.Models;

[Table("destinatii")]
public class Destinatie
{
    [Key]
    [Column("id_destinatie")]
    public int IdDestinatie { get; set; }

    [Required]
    [MaxLength(50)]
    [Column("tara")]
    public string Tara { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    [Column("oras")]
    public string Oras { get; set; } = string.Empty;

    [MaxLength(30)]
    [Column("continent")]
    public string? Continent { get; set; }

    [Column("descriere")]
    public string? Descriere { get; set; }

    // Navigation properties
    public ICollection<Hotel> Hoteluri { get; set; } = new List<Hotel>();
    public ICollection<Pachet> Pachete { get; set; } = new List<Pachet>();
}
