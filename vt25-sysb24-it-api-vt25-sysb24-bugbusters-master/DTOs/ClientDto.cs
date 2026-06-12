using System.Text.Json.Serialization;

namespace Informatics.ApiStudioGainz.Dtos;


public class ClientDto
{
    public int Number { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }

    // Internal property to store the date of birth in a formatted way, will be ignored in the JSON output
    [JsonIgnore]
    public DateTime? DateOfBirthFormatted { get; set; }
    public string DateOfBirth => DateOfBirthFormatted?.ToString("yyyy-MM-dd"); // Read-only property to return the formatted date of birth for JSON output


    public string Trainer { get; set; }
}


