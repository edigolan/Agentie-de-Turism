using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AgentieTurism.Models;

[Table("hoteluri")]
public class Hotel
{
    [Key]
    [Column("id_hotel")]
    public int IdHotel { get; set; }

    [Required]
    [Column("id_destinatie")]
    public int IdDestinatie { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("nume_hotel")]
    public string NumeHotel { get; set; } = string.Empty;

    [Column("nr_stele")]
    [Range(1, 5)]
    public int? NrStele { get; set; }

    [MaxLength(200)]
    [Column("adresa")]
    public string? Adresa { get; set; }

    [Required]
    [Column("pret_noapte")]
    public decimal PretNoapte { get; set; }

    // Navigation properties
    [ForeignKey("IdDestinatie")]
    public Destinatie? Destinatie { get; set; }

    public ICollection<Pachet> Pachete { get; set; } = new List<Pachet>();
}
