namespace Kolokwium1.DTO;

public class GetProjectDto
{
    public int ProjectId { get; set; }
    public string ProjectName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public GetProjectTypeDto ProjectType { get; set; } =  new GetProjectTypeDto();
    public GetClientDto client { get; set; }
    public List<GetEmployeesDto> Employees { get; set; } = [];
}