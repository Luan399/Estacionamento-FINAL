using System.ComponentModel.DataAnnotations;

namespace Estacionamento.Models;


public class Usuario
{
        public int Id { get; set; }

    
    [Required(ErrorMessage = "O login é obrigatório")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "O login deve ter entre 3 e 50 caracteres")]
    public string Login { get; set; } = string.Empty;

    
    [Required(ErrorMessage = "A senha é obrigatória")]
    [StringLength(255, MinimumLength = 6, ErrorMessage = "A senha deve ter no mínimo 6 caracteres")]
    public string Senha { get; set; } = string.Empty;

    
    [Required(ErrorMessage = "O nome é obrigatório")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "O nome deve ter entre 3 e 100 caracteres")]
    public string Nome { get; set; } = string.Empty;

    
    [EmailAddress(ErrorMessage = "O email deve ser válido")]
    [StringLength(100, ErrorMessage = "O email deve ter no máximo 100 caracteres")]
    public string? Email { get; set; }

    
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;

    
    public DateTime DataAtualizacao { get; set; } = DateTime.UtcNow;
}