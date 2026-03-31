using System.ComponentModel.DataAnnotations;

namespace Practica4.Web.Models;

public class EstudianteViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "La identificación es requerida.")]
    [StringLength(20, MinimumLength = 3, ErrorMessage = "La identificación debe tener entre 3 y 20 caracteres.")]
    [Display(Name = "Identificación")]
    public string Identificacion { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre es requerido.")]
    [StringLength(50, ErrorMessage = "El nombre no puede superar los 50 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El apellido es requerido.")]
    [StringLength(50, ErrorMessage = "El apellido no puede superar los 50 caracteres.")]
    public string Apellido { get; set; } = string.Empty;
}