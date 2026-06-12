using Microsoft.AspNetCore.Mvc;
using Informatics.ApiStudioGainz.Interfaces;
using Informatics.ApiStudioGainz.Dtos;

namespace Informatics.ApiStudioGainz.Controllers;

[Route("api/trainers")] // Sets the base URL path
[ApiController] // Enables automatic validation and binding
public class TrainersController : ControllerBase
{
    private readonly ITrainerService _trainerService;
    public TrainersController(ITrainerService trainerService)
    {
        _trainerService = trainerService;
    }

    [HttpGet] // Returns a list of trainers with a 200 OK response
    [ProducesResponseType(typeof(IEnumerable<TrainerDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<TrainerDto>>> GetClients()
    {
        var trainers = await _trainerService.GetTrainersAsync();
        return Ok(trainers);
    }

    [HttpGet("{trainerNumber}")] // Returns a single trainer or 404 if not found
    [ProducesResponseType(typeof(TrainerDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TrainerDto>> GetTrainer(int trainerNumber)
    {
        var trainer = await _trainerService.GetTrainerAsync(trainerNumber);
        if (trainer == null)
        {
            return NotFound(); // Returns a 404 Not Found response
        }
        return Ok(trainer); // Returns a 200 OK response with the trainer object
    }
}

