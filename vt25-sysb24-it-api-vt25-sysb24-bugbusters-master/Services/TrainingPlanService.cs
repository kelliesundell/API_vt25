using Microsoft.EntityFrameworkCore;
using Informatics.ApiStudioGainz.Interfaces;
using Informatics.ApiStudioGainz.Dtos;
using Informatics.ApiStudioGainz.Contexts;
using Informatics.ApiStudioGainz.Extensions;

namespace Informatics.ApiStudioGainz.Services;

public class TrainingPlanService : ITrainingPlanService
{
    private readonly StudioGainzContext _context;
    public TrainingPlanService(StudioGainzContext context)
    {
        _context = context;
    }

    // Retrieves all training plans from the database and converts them to TrainingPlanDto objects
    public async Task<IEnumerable<TrainingPlanDto>> GetTrainingPlansAsync()
    {
        var trainingPlans = await _context.TrainingPlans
        .Include(c => c.Client) // To include the Client information that is used in ToDto extension method
        .ToListAsync();
        return trainingPlans.Select(tp => tp.ToDto()); // Convert each TrainingPlan to a TrainingPlanDto using the ToDto extension method
        
    }

    // Retrieves a single training plan from the database by client number and converts it to a TrainingPlanDto object
    public async Task<TrainingPlanDto?> GetTrainingPlanByClientNumberAsync(int clientNumber)
    {
        var trainingPlan = await _context.TrainingPlans
        .Include(t => t.Client)
        .FirstOrDefaultAsync(t => t.Client.Number == clientNumber); // Retrieve the training plan with the specified client number
        return trainingPlan?.ToDto(); // Converts the found training plan to a TrainingPlanDto using the ToDto extension method
    }
}
