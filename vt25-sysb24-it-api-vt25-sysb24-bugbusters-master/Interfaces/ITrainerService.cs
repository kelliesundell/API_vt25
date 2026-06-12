using Informatics.ApiStudioGainz.Dtos;
namespace Informatics.ApiStudioGainz.Interfaces;

public interface ITrainerService
{
    Task<IEnumerable<TrainerDto>> GetTrainersAsync();
    Task<TrainerDto> GetTrainerAsync(int trainerNumber);
}
