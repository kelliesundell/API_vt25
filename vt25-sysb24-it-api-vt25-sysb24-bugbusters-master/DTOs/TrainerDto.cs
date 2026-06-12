namespace Informatics.ApiStudioGainz.Dtos;

public class TrainerDto
{
    public int Number { get; set; }
    public string Email { get; set; }
    public string Name { get; set; }
    public List<ClientDto> Clients { get; set; }
}
