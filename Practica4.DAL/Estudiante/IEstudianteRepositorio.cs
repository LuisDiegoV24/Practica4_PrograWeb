using Practica4.DAL.Entidades;

namespace Practica4.DAL.Estudiante;

public interface IEstudianteRepositorio
{
    IEnumerable<Entidades.Estudiante> GetEstudiantes();
    Entidades.Estudiante GetEstudiante(int id);
    Entidades.Estudiante? GetEstudianteOrNull(int id);
    Entidades.Estudiante? GetEstudiantePorIdentificacion(string identificacion);
    void AddEstudiante(Entidades.Estudiante estudiante);
    void UpdateEstudiante(int id, Entidades.Estudiante estudiante);
    void DeleteEstudiante(int id);
}