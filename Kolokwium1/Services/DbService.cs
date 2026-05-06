using Kolokwium1.DTO;
using Microsoft.Data.SqlClient;

namespace Kolokwium1.Services;

public class DbService : IDbService
{
    private readonly string _connectionString;

    public DbService(IConfiguration config)
    {
        _connectionString = config.GetConnectionString("DefaultConnection") ?? string.Empty;
    }
    public async Task<GetProjectDto> GetProjectAsync(string abbreviation)
    {
        var query = """
                    SELECT
                    p.Id AS 'projectId',
                    p.Name AS 'projectName',
                    p.Description AS 'description',
                    tp.Id AS 'id',
                    tp.Name AS 'name',
                    c.Id AS 'id',
                    c.Name AS 'name',
                    c.Abbreviation AS 'abbreviation',
                    e.Id AS 'id',
                    e.FirstName AS 'firstName',
                    e.LastName AS 'lastName',
                    e.Email As 'email',
                    pe.AssignmentDate AS 'assignmentDate',
                    pe.assignmentRemovalDate AS 'assignmentRemovalDate'
                    FROM Projects p
                    JOIN ProjectTypes tp ON p.ProjectTypeId = tp.Id
                    JOIN Clients c ON p.ClientId = c.Id
                    JOIN ProjectEmployee pe ON p.Id = pe.ProjectId
                    JOIN Employees e ON pe.EmployeeId = e.Id
                    WHERE c.Abbreviation LIKE '@abbreviation'
                    """;
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();
        await using var command = new SqlCommand();
        command.Connection = connection;
        command.CommandText = query;
        command.Parameters.AddWithValue("@abbreviation", abbreviation);
        await using var reader = await command.ExecuteReaderAsync();
        GetProjectDto? getProjectDto = null;
        var ordinalProjectId = reader.GetOrdinal("projectId");
        var ordinalProjectName = reader.GetOrdinal("projectName");
        var ordinalProjectDescription = reader.GetOrdinal("description");
        
        var ordinalProjectTypeId = reader.GetOrdinal("id");
        var ordinalProjectTypeName = reader.GetOrdinal("name");
        
        
    }
}