using Informatics.ApiStudioGainz.Dtos;

namespace Informatics.ApiStudioGainz.Interfaces;

public interface ITrainingPlanService
{
    Task<IEnumerable<TrainingPlanDto>> GetTrainingPlansAsync();
    Task<TrainingPlanDto?> GetTrainingPlanByClientNumberAsync(int clientNumber);
}
