using Microsoft.AspNetCore.Mvc;
using Practica4.Web.Models;
using Practica4.Web.Services;

namespace Practica4.Web.Controllers;

public class EstudiantesController : Controller
{
    private readonly IEstudianteApiService apiService;

    public EstudiantesController(IEstudianteApiService apiService)
    {
        this.apiService = apiService;
    }

    public async Task<IActionResult> Index()
    {
        var estudiantes = await apiService.GetEstudiantesAsync();
        return View(estudiantes);
    }

    public async Task<IActionResult> Details(int id)
    {
        var estudiante = await apiService.GetEstudianteAsync(id);
        if (estudiante is null)
            return NotFound();

        return View(estudiante);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(EstudianteViewModel estudiante)
    {
        if (!ModelState.IsValid)
            return View(estudiante);

        var creado = await apiService.CreateEstudianteAsync(estudiante);
        if (creado is null)
        {
            ModelState.AddModelError(string.Empty, "Error al crear el estudiante. Verifique que la identificación no esté duplicada.");
            return View(estudiante);
        }

        TempData["Mensaje"] = "Estudiante creado exitosamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var estudiante = await apiService.GetEstudianteAsync(id);
        if (estudiante is null)
            return NotFound();

        return View(estudiante);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, EstudianteViewModel estudiante)
    {
        if (!ModelState.IsValid)
            return View(estudiante);

        var resultado = await apiService.UpdateEstudianteAsync(id, estudiante);
        if (!resultado)
        {
            ModelState.AddModelError(string.Empty, "Error al actualizar el estudiante.");
            return View(estudiante);
        }

        TempData["Mensaje"] = "Estudiante actualizado exitosamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var estudiante = await apiService.GetEstudianteAsync(id);
        if (estudiante is null)
            return NotFound();

        return View(estudiante);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var resultado = await apiService.DeleteEstudianteAsync(id);
        if (!resultado)
        {
            TempData["Error"] = "Error al eliminar el estudiante.";
            return RedirectToAction(nameof(Delete), new { id });
        }

        TempData["Mensaje"] = "Estudiante eliminado exitosamente.";
        return RedirectToAction(nameof(Index));
    }
}