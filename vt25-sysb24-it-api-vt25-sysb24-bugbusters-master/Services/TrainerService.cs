using Microsoft.EntityFrameworkCore;
using Informatics.ApiStudioGainz.Dtos;
using Informatics.ApiStudioGainz.Contexts;
using Informatics.ApiStudioGainz.Extensions;
using Informatics.ApiStudioGainz.Interfaces;

namespace Informatics.ApiStudioGainz.Services;

public class TrainerService : ITrainerService
{
    private readonly StudioGainzContext _context; // Dependency-injected DbContext for accessing the database
    public TrainerService(StudioGainzContext context)
    {
        _context = context;
    }

    // Retrieves all trainers from the database and converts them to TrainerDto objects
    public async Task<IEnumerable<TrainerDto>> GetTrainersAsync()
    {
        var trainers = await _context.Trainers
        .Include(t => t.Clients) // To include the Clients information that is used in ToDto extension method
        .ToListAsync();
        return trainers.Select(t => t.ToDto()); // Convert each Trainer to a TrainerDto using the ToDto extension method
    }

    // Retrieves a single trainer from the database by trainer number and converts it to a TrainerDto object
    public async Task<TrainerDto> GetTrainerAsync(int trainerNumber)
    {
        var trainer = await _context.Trainers
        .Include(t => t.Clients)
        .FirstOrDefaultAsync(t => t.Number == trainerNumber); // Retrieve the trainer with the specified trainer number
        return trainer.ToDto(); // Converts the found trainer to a TrainerDto using the ToDto extension method
    }
}
