using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AgentieTurism.Models;

[Table("pachete")]
public class Pachet
{
    [Key]
    [Column("id_pachet")]
    public int IdPachet { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("nume_pachet")]
    public string NumePachet { get; set; } = string.Empty;

    [Required]
    [Column("id_destinatie")]
    public int IdDestinatie { get; set; }

    [Required]
    [Column("id_hotel")]
    public int IdHotel { get; set; }

    [Required]
    [Column("id_transport")]
    public int IdTransport { get; set; }

    [Required]
    [Column("pret_total")]
    public decimal PretTotal { get; set; }

    [Required]
    [Column("durata_zile")]
    public int DurataZile { get; set; }

    [MaxLength(50)]
    [Column("tip_pachet")]
    public string? TipPachet { get; set; }

    // Navigation properties
    [ForeignKey("IdDestinatie")]
    public Destinatie? Destinatie { get; set; }

    [ForeignKey("IdHotel")]
    public Hotel? Hotel { get; set; }

    [ForeignKey("IdTransport")]
    public Transport? Transport { get; set; }

    public ICollection<Rezervare> Rezervari { get; set; } = new List<Rezervare>();
}
