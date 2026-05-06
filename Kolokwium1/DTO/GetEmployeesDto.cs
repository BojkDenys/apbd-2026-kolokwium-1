namespace Kolokwium1.DTO;

public class GetEmployeesDto
{
    public int EmployeeId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime AssigmentDate { get; set; }
    public DateTime? AssignmentRemovalDate { get; set; }
    

}