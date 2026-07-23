using System.ComponentModel.DataAnnotations;

namespace ClaseEF.ViewModels;

public class LoginViewModel
{
    [Required(ErrorMessage = "El correo es requerido.")]
    [EmailAddress(ErrorMessage = "Correo inválido.")]
    public string Email { get; set; } = null!;

    [Required(ErrorMessage = "La contraseña es requerida.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = null!;

    [Display(Name = "Recuérdame")]
    public bool RememberMe { get; set; }
}
