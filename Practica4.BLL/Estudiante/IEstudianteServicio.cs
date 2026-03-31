using Practica4.DAL.Entidades;

namespace Practica4.BLL.Estudiante;

public interface IEstudianteServicio
{
    IEnumerable<DAL.Entidades.Estudiante> GetEstudiantes();
    DAL.Entidades.Estudiante GetEstudiante(int id);
    DAL.Entidades.Estudiante AddEstudiante(DAL.Entidades.Estudiante estudiante);
    void UpdateEstudiante(int id, DAL.Entidades.Estudiante estudiante);
    void DeleteEstudiante(int id);
}