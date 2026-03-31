using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Practica4.DAL.Entidades;

public record Estudiante
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; init; }

    [Required(ErrorMessage = "La identificación es requerida.")]
    [StringLength(20, MinimumLength = 3, ErrorMessage = "La identificación debe tener entre 3 y 20 caracteres.")]
    public string Identificacion { get; init; }

    [Required(ErrorMessage = "El nombre es requerido.")]
    [StringLength(50, ErrorMessage = "El nombre no puede superar los 50 caracteres.")]
    public string Nombre { get; init; }

    [Required(ErrorMessage = "El apellido es requerido.")]
    [StringLength(50, ErrorMessage = "El apellido no puede superar los 50 caracteres.")]
    public string Apellido { get; init; }

    public Estudiante(int id, string identificacion, string nombre, string apellido)
    {
        Id = id;
        Identificacion = identificacion;
        Nombre = nombre;
        Apellido = apellido;
    }

    // Constructor sin parámetros requerido por EF Core
    private Estudiante()
    {
        Identificacion = string.Empty;
        Nombre = string.Empty;
        Apellido = string.Empty;
    }
}