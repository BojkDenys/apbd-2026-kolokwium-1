using Kolokwium1.DTO;

namespace Kolokwium1.Services;

public interface IDbService
{
    Task<GetProjectDto>  GetProjectAsync(string abbreviation);
}