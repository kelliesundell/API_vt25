using Microsoft.AspNetCore.Mvc;
using Informatics.ApiStudioGainz.Interfaces;
using Informatics.ApiStudioGainz.Dtos;

namespace Informatics.ApiStudioGainz.Controllers;

[Route("api/clients")] // Sets the base URL path
[ApiController] // Enables automatic validation and binding
public class ClientsController : ControllerBase
{
    private readonly IClientService _clientService;
    public ClientsController(IClientService clientService)
    {
        _clientService = clientService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ClientDto>), StatusCodes.Status200OK)] // Returns a 200 OK response with a list of ClientDto objects
    public async Task<ActionResult<IEnumerable<ClientDto>>> GetClients()
    {
        var clients = await _clientService.GetClientsAsync();
        return Ok(clients);
    }

    [HttpGet("{clientNumber}")] //Returns a single client or 404 if not found
    [ProducesResponseType(typeof(ClientDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]

    public async Task<ActionResult<ClientDto>> GetClient(int clientNumber)
    {
        var client = await _clientService.GetClientAsync(clientNumber);
        if (client == null)
        {
            return NotFound(); // Returns a 404 Not Found response
        }
        return Ok(client); // Returns a 200 OK response with the client object
    }
}

