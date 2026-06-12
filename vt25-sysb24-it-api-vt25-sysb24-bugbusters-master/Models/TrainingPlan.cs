using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Informatics.ApiStudioGainz.Models;

[Table("TrainingPlan")]
public class TrainingPlan
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("TrainingPlanID")]
    public int Id { get; set; }

    [Required]
    [Column("PlanName")]
    [MaxLength(100)]
    public string PlanName { get; set; } = string.Empty;

    [Column("Goal")]
    [MaxLength(255)]
    public string Goal { get; set; }

    [Column("StartDate")]
    public DateTime? StartDate { get; set; }

    [Column("EndDate")]
    public DateTime? EndDate { get; set; }

    [Required]
    [Column("ClientID")]
    public int ClientId { get; set; }

    // Navigation property for related Client
    public virtual Client? Client { get; set; }

}
