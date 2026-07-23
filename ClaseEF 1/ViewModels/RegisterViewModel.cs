using System.ComponentModel.DataAnnotations;

namespace ClaseEF.ViewModels;

public class RegisterViewModel
{
    [Required(ErrorMessage = "El nombre completo es requerido.")]
    [StringLength(150)]
    public string FullName { get; set; } = null!;

    [Required(ErrorMessage = "El correo es requerido.")]
    [EmailAddress(ErrorMessage = "Correo inválido.")]
    public string Email { get; set; } = null!;

    [Required(ErrorMessage = "La contraseña es requerida.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "La contraseña debe tener al menos 6 caracteres.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = null!;

    [Required(ErrorMessage = "Debe confirmar la contraseña.")]
    [DataType(DataType.Password)]
    [Compare("Password", ErrorMessage = "Las contraseñas no coinciden.")]
    public string ConfirmPassword { get; set; } = null!;

    [Required(ErrorMessage = "Debe seleccionar un rol.")]
    public string Role { get; set; } = null!;
}
