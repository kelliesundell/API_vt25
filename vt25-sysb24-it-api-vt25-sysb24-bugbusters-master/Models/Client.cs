using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Informatics.ApiStudioGainz.Models;

[Table("Client")]
public class Client
{
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ClientID")]
        public int Id { get; set; }

        [Required]
        [Column("ClientNo")]
        public int Number { get; set; }

        [Required]
        [Column("ClientName")]
        [MaxLength(100)]
        public string Name { get; set; }

        [Required]
        [Column("ClientEmail")]
        [MaxLength(100)]
        public string Email { get; set; }

        [Column("DateOfBirth")]
        [Required]
        public DateTime? DateOfBirth { get; set; }

        [Required]
        [Column("TrainerID")]
        public int TrainerID { get; set; }

        [ForeignKey("TrainerID")]
        public virtual Trainer Trainer { get; set; }

        // Navigation property for related TrainingPlan
        public virtual TrainingPlan? TrainingPlan { get; set; }


    }


