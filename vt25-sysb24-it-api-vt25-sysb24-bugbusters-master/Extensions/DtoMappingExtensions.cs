using Informatics.ApiStudioGainz.Dtos;
using Informatics.ApiStudioGainz.Models;

namespace Informatics.ApiStudioGainz.Extensions;

// A helper class to map the domain models to DTOs
// e.g convert Trainer to TrainerDto with methods that can be used directly on the objects
public static class DtoMappingExtensions
{
    public static TrainerDto ToDto(this Trainer trainer) // Extension method that converts a Trainer entity to a TrainerDto
    {
        return new TrainerDto
        {
            Number = trainer.Number,
            Email = trainer.Email,
            Name = trainer.Name,
            Clients = trainer.Clients.Select(c => c.ToDto()).ToList() // Convert the clients of the trainer to a list of ClientDto
        };
    }

    public static ClientDto ToDto(this Client client) // Extension method that converts a Client entity to a ClientDto
    {
        return new ClientDto
        {
            Number = client.Number,
            Email = client.Email,
            Name = client.Name,
            DateOfBirthFormatted = client.DateOfBirth,
            Trainer = client.Trainer.Name ?? string.Empty // Get the name of the trainer or an empty string if a client has no trainer
        };
    }

    public static TrainingPlanDto ToDto(this TrainingPlan trainingPlan) // Extension method that converts a TrainingPlan entity to a TrainingPlanDto
    {
        return new TrainingPlanDto
        {
            ClientInfo = $"{trainingPlan.Client.Name} : ClientNo {trainingPlan.Client.Number}", // Combines client name and number into a single string for display in the UI
            PlanName = trainingPlan.PlanName,
            Goal = trainingPlan.Goal,
            StartDate = trainingPlan.StartDate,
            EndDate = trainingPlan.EndDate
        };
    }

}