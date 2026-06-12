using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Informatics.ApiStudioGainz.Models;

[Table("Trainer")]
public class Trainer
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("TrainerID")]
    public int Id { get; set; }

    [Required]
    [Column("TrainerNo")]
    public int Number { get; set; }

    [Required]
    [Column("TrainerEmail")]
    [MaxLength(100)]
    public string Email { get; set; }

    [Required]
    [Column("TrainerName")]
    [MaxLength(100)]
    public string Name { get; set; }

    // Navigation property for related Clients
    public virtual ICollection<Client> Clients { get; set; } = new List<Client>();

}

