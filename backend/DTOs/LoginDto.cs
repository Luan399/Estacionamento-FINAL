using System.ComponentModel.DataAnnotations;

namespace Estacionamento.DTOs;

public class LoginDto
{
    [Required(ErrorMessage = "Login é obrigatório")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Login deve ter entre 3 e 50 caracteres")]
    public string Login { get; set; } = string.Empty;

    [Required(ErrorMessage = "Senha é obrigatória")]
    [StringLength(255, MinimumLength = 6, ErrorMessage = "Senha deve ter entre 6 e 255 caracteres")]
    public string Senha { get; set; } = string.Empty;
}
