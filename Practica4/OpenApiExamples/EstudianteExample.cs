using Practica4.DAL.Entidades;
using Swashbuckle.AspNetCore.Filters;

namespace Practica4.OpenApiExamples;

public class EstudianteExample : IExamplesProvider<Estudiante>
{
    public Estudiante GetExamples()
    {
        return new Estudiante(0, "EST100", "Ana", "Martínez");
    }
}