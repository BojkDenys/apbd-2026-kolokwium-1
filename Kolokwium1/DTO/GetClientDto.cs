namespace Kolokwium1.DTO;

public class GetClientDto
{
    public int ClientId { get; set; }
    public string ClientName { get; set; } =  string.Empty;
    public string Abbreviation { get; set; } =  string.Empty;
}