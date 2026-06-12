using Informatics.ApiStudioGainz.Dtos;

namespace Informatics.ApiStudioGainz.Interfaces;

public interface IClientService
{
    Task<IEnumerable<ClientDto>> GetClientsAsync();
    Task <ClientDto> GetClientAsync(int clientNumber);
}