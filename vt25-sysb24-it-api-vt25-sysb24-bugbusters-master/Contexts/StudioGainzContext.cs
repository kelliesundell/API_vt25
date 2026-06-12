using Informatics.ApiStudioGainz.Models;
using Microsoft.EntityFrameworkCore;

namespace Informatics.ApiStudioGainz.Contexts;

// The custom context class inherits from EntityFrameworkCore's DbContext class
public class StudioGainzContext : DbContext
{
    public DbSet<Client> Clients { get; set; }
    public DbSet<Trainer> Trainers { get; set; }
    public DbSet<TrainingPlan> TrainingPlans { get; set; }

    // Constructor that allows configuration of the DbContext (e.g connection string, database provider)
    public StudioGainzContext(DbContextOptions<StudioGainzContext> options) : base(options)
    {
    }
}
