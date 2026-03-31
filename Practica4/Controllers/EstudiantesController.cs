using Microsoft.AspNetCore.Mvc;
using Practica4.BLL.Estudiante;
using Practica4.DAL.Entidades;
using Swashbuckle.AspNetCore.Filters;

namespace Practica4.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EstudiantesController : ControllerBase
{
    private readonly IEstudianteServicio estudianteServicio;

    public EstudiantesController(IEstudianteServicio estudianteServicio)
    {
        this.estudianteServicio = estudianteServicio;
    }

    /// Retorna todos los estudiantes registrados.
  
    [HttpGet(Name = "GetEstudiantes")]
    [ProducesResponseType(typeof(IEnumerable<Estudiante>), StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<Estudiante>> GetEstudiantes()
    {
        var estudiantes = estudianteServicio.GetEstudiantes();
        return Ok(estudiantes);
    }

    /// Retorna los datos de un estudiante si existe.
    
    [HttpGet("{id}", Name = "GetEstudiante")]
    [ProducesResponseType(typeof(Estudiante), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public ActionResult<Estudiante> GetEstudiante(int id)
    {
        var estudiante = estudianteServicio.GetEstudiante(id);
        return Ok(estudiante);
    }

    /// Registra un nuevo estudiante.
    
    [HttpPost]
    [SwaggerRequestExample(typeof(Estudiante), typeof(OpenApiExamples.EstudianteExample))]
    [ProducesResponseType(typeof(Estudiante), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public ActionResult<Estudiante> PostEstudiante([FromBody] Estudiante estudiante)
    {
        var estudianteCreado = estudianteServicio.AddEstudiante(estudiante);

        return CreatedAtRoute(
            "GetEstudiante",
            new { id = estudianteCreado.Id },
            estudianteCreado
        );
    }

    /// Actualiza los datos de un estudiante existente.
    
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public ActionResult PutEstudiante(int id, [FromBody] Estudiante estudiante)
    {
        estudianteServicio.UpdateEstudiante(id, estudiante);
        return NoContent();
    }

    /// Elimina un estudiante si existe.
    
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public ActionResult DeleteEstudiante(int id)
    {
        estudianteServicio.DeleteEstudiante(id);
        return NoContent();
    }
}