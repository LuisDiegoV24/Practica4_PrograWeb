using Practica4.DAL.Estudiante;

namespace Practica4.BLL.Estudiante;

public class EstudianteServicio : IEstudianteServicio
{
    private readonly IEstudianteRepositorio repo;

    public EstudianteServicio(IEstudianteRepositorio repo)
    {
        this.repo = repo;
    }

    public IEnumerable<DAL.Entidades.Estudiante> GetEstudiantes()
    {
        return repo.GetEstudiantes();
    }

    public DAL.Entidades.Estudiante GetEstudiante(int id)
    {
        if (id <= 0)
            throw new ArgumentException("El ID debe ser mayor a cero.");

        return repo.GetEstudiante(id);
    }

    public DAL.Entidades.Estudiante AddEstudiante(DAL.Entidades.Estudiante estudiante)
    {
        ValidarEstudianteNoNulo(estudiante);

        var identificacionNormalizada = NormalizarTextoRequerido(estudiante.Identificacion, "La identificación es requerida.");
        var nombreNormalizado = NormalizarTextoRequerido(estudiante.Nombre, "El nombre es requerido.");
        var apellidoNormalizado = NormalizarTextoRequerido(estudiante.Apellido, "El apellido es requerido.");

        var existente = repo.GetEstudiantePorIdentificacion(identificacionNormalizada);
        if (existente is not null)
            throw new InvalidOperationException("Ya existe un estudiante con esa identificación.");

        var estudianteNormalizado = new DAL.Entidades.Estudiante(
            0, // El repositorio asigna el Id
            identificacionNormalizada,
            nombreNormalizado,
            apellidoNormalizado
        );

        repo.AddEstudiante(estudianteNormalizado);

        return repo.GetEstudiantePorIdentificacion(identificacionNormalizada)!;
    }

    public void UpdateEstudiante(int id, DAL.Entidades.Estudiante estudiante)
    {
        ValidarEstudianteNoNulo(estudiante);

        if (id <= 0)
            throw new ArgumentException("El ID debe ser mayor a cero.");

        var existente = repo.GetEstudianteOrNull(id);
        if (existente is null)
            throw new KeyNotFoundException("Estudiante no encontrado.");

        var identificacionNormalizada = NormalizarTextoRequerido(estudiante.Identificacion, "La identificación es requerida.");
        var nombreNormalizado = NormalizarTextoRequerido(estudiante.Nombre, "El nombre es requerido.");
        var apellidoNormalizado = NormalizarTextoRequerido(estudiante.Apellido, "El apellido es requerido.");

        // Si la identificación cambia, validar que la nueva no exista ya
        if (!string.Equals(existente.Identificacion, identificacionNormalizada, StringComparison.OrdinalIgnoreCase))
        {
            var duplicado = repo.GetEstudiantePorIdentificacion(identificacionNormalizada);
            if (duplicado is not null)
                throw new InvalidOperationException("Ya existe un estudiante con esa identificación.");
        }

        var estudianteActualizado = new DAL.Entidades.Estudiante(
            id,
            identificacionNormalizada,
            nombreNormalizado,
            apellidoNormalizado
        );

        repo.UpdateEstudiante(id, estudianteActualizado);
    }

    public void DeleteEstudiante(int id)
    {
        if (id <= 0)
            throw new ArgumentException("El ID debe ser mayor a cero.");

        var existente = repo.GetEstudianteOrNull(id);
        if (existente is null)
            throw new KeyNotFoundException("Estudiante no encontrado.");

        repo.DeleteEstudiante(id);
    }

    private static void ValidarEstudianteNoNulo(DAL.Entidades.Estudiante estudiante)
    {
        if (estudiante is null)
            throw new ArgumentNullException(nameof(estudiante), "El estudiante es requerido.");
    }

    private static string NormalizarTextoRequerido(string valor, string mensajeError)
    {
        if (string.IsNullOrWhiteSpace(valor))
            throw new ArgumentException(mensajeError);

        return valor.Trim();
    }
}