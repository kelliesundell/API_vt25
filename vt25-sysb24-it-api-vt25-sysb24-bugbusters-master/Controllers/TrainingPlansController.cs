using Microsoft.AspNetCore.Mvc;
using Informatics.ApiStudioGainz.Interfaces;
using Informatics.ApiStudioGainz.Dtos;


namespace Informatics.ApiStudioGainz.Controllers;

[Route("api/trainingPlans")] // Base route for all endpoints in this controller
[ApiController] // Automatically validates requests and responses

public class TrainingPlansController : ControllerBase
{
    private readonly ITrainingPlanService _trainingPlanService;

    public TrainingPlansController(ITrainingPlanService trainingPlanService)
    {
        _trainingPlanService = trainingPlanService;
    }

    [HttpGet] // Returns all training plans with a 200 OK status code
    [ProducesResponseType(typeof(IEnumerable<TrainingPlanDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<TrainingPlanDto>>> GetTrainingPlans()
    {
        var trainingPlans = await _trainingPlanService.GetTrainingPlansAsync();
        return Ok(trainingPlans);
    }

    [HttpGet("client/{clientNumber}")] // Returns a training plan by client number with a 200 OK status code or 404 Not Found if not found
    [ProducesResponseType(typeof(TrainingPlanDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TrainingPlanDto>> GetTrainingPlanByClientId(int clientNumber)
    {
        var trainingPlan = await _trainingPlanService.GetTrainingPlanByClientNumberAsync(clientNumber);
        if (trainingPlan == null)
        {
            return NotFound();
        }
        return Ok(trainingPlan);
    }
}
