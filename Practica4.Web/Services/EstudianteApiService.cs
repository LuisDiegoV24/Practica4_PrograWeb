using System.Net.Http.Json;
using Practica4.Web.Models;

namespace Practica4.Web.Services;

public class EstudianteApiService : IEstudianteApiService
{
    private readonly HttpClient httpClient;

    public EstudianteApiService(HttpClient httpClient)
    {
        this.httpClient = httpClient;
    }

    public async Task<IEnumerable<EstudianteViewModel>> GetEstudiantesAsync()
    {
        var resultado = await httpClient.GetFromJsonAsync<IEnumerable<EstudianteViewModel>>("api/Estudiantes");
        return resultado ?? [];
    }

    public async Task<EstudianteViewModel?> GetEstudianteAsync(int id)
    {
        var response = await httpClient.GetAsync($"api/Estudiantes/{id}");
        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content.ReadFromJsonAsync<EstudianteViewModel>();
    }

    public async Task<EstudianteViewModel?> CreateEstudianteAsync(EstudianteViewModel estudiante)
    {
        var response = await httpClient.PostAsJsonAsync("api/Estudiantes", estudiante);
        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content.ReadFromJsonAsync<EstudianteViewModel>();
    }

    public async Task<bool> UpdateEstudianteAsync(int id, EstudianteViewModel estudiante)
    {
        var response = await httpClient.PutAsJsonAsync($"api/Estudiantes/{id}", estudiante);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteEstudianteAsync(int id)
    {
        var response = await httpClient.DeleteAsync($"api/Estudiantes/{id}");
        return response.IsSuccessStatusCode;
    }
}