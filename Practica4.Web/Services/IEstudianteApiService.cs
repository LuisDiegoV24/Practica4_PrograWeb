using Practica4.Web.Models;

namespace Practica4.Web.Services;

public interface IEstudianteApiService
{
    Task<IEnumerable<EstudianteViewModel>> GetEstudiantesAsync();
    Task<EstudianteViewModel?> GetEstudianteAsync(int id);
    Task<EstudianteViewModel?> CreateEstudianteAsync(EstudianteViewModel estudiante);
    Task<bool> UpdateEstudianteAsync(int id, EstudianteViewModel estudiante);
    Task<bool> DeleteEstudianteAsync(int id);
}