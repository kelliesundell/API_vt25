using Microsoft.EntityFrameworkCore;
using Informatics.ApiStudioGainz.Dtos;
using Informatics.ApiStudioGainz.Interfaces;
using Informatics.ApiStudioGainz.Extensions;
using Informatics.ApiStudioGainz.Contexts;

namespace Informatics.ApiStudioGainz.Services;

public class ClientService : IClientService
{
    private readonly StudioGainzContext _context; // Dependency-injected DbContext for accessing the database
    public ClientService(StudioGainzContext context)
    {
        _context = context;
    }

    // Retrieves all clients from the database and converts them to ClientDto objects
    public async Task<IEnumerable<ClientDto>> GetClientsAsync()
    {
        var clients = await _context.Clients
        .Include(c => c.Trainer) // To include the Trainer information that is used in ToDto extension method
        .ToListAsync();
        return clients.Select(c => c.ToDto()); // Convert each Client to a ClientDto using the ToDto extension method

    }

    // Retrieves a single client from the database by client number and converts it to a ClientDto object
    public async Task<ClientDto> GetClientAsync(int clientNumber)
    {
        var client = await _context.Clients
        .Include(c => c.Trainer)
        .FirstOrDefaultAsync(c => c.Number == clientNumber); // Retrieve the client with the specified client number
        return client.ToDto(); // Converts the found client to a ClientDto using the ToDto extension method
    }
}
