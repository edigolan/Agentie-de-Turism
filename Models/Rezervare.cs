using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AgentieTurism.Models;

[Table("rezervari")]
public class Rezervare
{
    [Key]
    [Column("id_rezervare")]
    public int IdRezervare { get; set; }

    [Required]
    [Column("id_client")]
    public int IdClient { get; set; }

    [Required]
    [Column("id_pachet")]
    public int IdPachet { get; set; }

    [Required]
    [Column("id_angajat")]
    public int IdAngajat { get; set; }

    [Column("data_rezervare")]
    public DateTime DataRezervare { get; set; } = DateTime.UtcNow;

    [Required]
    [Column("data_start")]
    public DateTime DataStart { get; set; }

    [Required]
    [Column("nr_persoane")]
    public int NrPersoane { get; set; } = 1;

    [MaxLength(30)]
    [Column("status")]
    public string Status { get; set; } = "In asteptare";

    // Navigation properties
    [ForeignKey("IdClient")]
    public Client? Client { get; set; }

    [ForeignKey("IdPachet")]
    public Pachet? Pachet { get; set; }

    [ForeignKey("IdAngajat")]
    public Angajat? Angajat { get; set; }

    public ICollection<Plata> Plati { get; set; } = new List<Plata>();
}
