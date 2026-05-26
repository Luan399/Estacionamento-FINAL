using System.ComponentModel.DataAnnotations;

namespace Estacionamento.DTOs.Usuario;

public class UsuarioUpdateDto
{
    [StringLength(100, MinimumLength = 3, ErrorMessage = "O nome deve ter entre 3 e 100 caracteres")]
    public string? Nome { get; set; }

    [EmailAddress(ErrorMessage = "O email deve ser válido")]
    [StringLength(100, ErrorMessage = "O email deve ter no máximo 100 caracteres")]
    public string? Email { get; set; }

    [StringLength(255, MinimumLength = 6, ErrorMessage = "A senha deve ter no mínimo 6 caracteres")]
    public string? Senha { get; set; }
}
