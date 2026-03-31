using Microsoft.EntityFrameworkCore;
using Practica4.DAL.Data;
using Practica4.DAL.Entidades;

namespace Practica4.DAL.Estudiante;

public class EstudianteRepositorio : IEstudianteRepositorio
{
    private readonly AppDbContext context;

    public EstudianteRepositorio(AppDbContext context)
    {
        this.context = context;
    }

    public IEnumerable<Entidades.Estudiante> GetEstudiantes()
    {
        return context.Estudiantes.AsNoTracking().ToList();
    }

    public Entidades.Estudiante GetEstudiante(int id)
    {
        var estudiante = GetEstudianteOrNull(id);

        if (estudiante is null)
            throw new KeyNotFoundException("Estudiante no encontrado.");

        return estudiante;
    }

    public Entidades.Estudiante? GetEstudianteOrNull(int id)
    {
        return context.Estudiantes.AsNoTracking().FirstOrDefault(e => e.Id == id);
    }

    public Entidades.Estudiante? GetEstudiantePorIdentificacion(string identificacion)
    {
        return context.Estudiantes.AsNoTracking()
            .FirstOrDefault(e => e.Identificacion == identificacion);
    }

    public void AddEstudiante(Entidades.Estudiante estudiante)
    {
        if (estudiante is null)
            throw new ArgumentNullException(nameof(estudiante), "El estudiante es requerido.");

        context.Estudiantes.Add(estudiante);
        context.SaveChanges();
    }

    public void UpdateEstudiante(int id, Entidades.Estudiante estudiante)
    {
        if (estudiante is null)
            throw new ArgumentNullException(nameof(estudiante), "El estudiante es requerido.");

        var existente = context.Estudiantes.Find(id);

        if (existente is null)
            throw new KeyNotFoundException("Estudiante no encontrado.");

        context.Entry(existente).CurrentValues.SetValues(new
        {
            estudiante.Identificacion,
            estudiante.Nombre,
            estudiante.Apellido
        });

        context.SaveChanges();
    }

    public void DeleteEstudiante(int id)
    {
        var estudiante = context.Estudiantes.Find(id);

        if (estudiante is null)
            throw new KeyNotFoundException("Estudiante no encontrado.");

        context.Estudiantes.Remove(estudiante);
        context.SaveChanges();
    }
}




