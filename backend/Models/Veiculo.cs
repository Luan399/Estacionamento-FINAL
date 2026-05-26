using System.ComponentModel.DataAnnotations;

namespace Estacionamento.Models;

public class Veiculo
{
    public int Id { get; set; }

    [Required(ErrorMessage = "A placa é obrigatória")]
    [StringLength(8, MinimumLength = 7, ErrorMessage = "A placa deve ter entre 7 e 8 caracteres")]
    public string Placa { get; set; } = string.Empty;

    [Required(ErrorMessage = "A marca é obrigatória")]
    [StringLength(50, ErrorMessage = "A marca deve ter no máximo 50 caracteres")]
    public string Marca { get; set; } = string.Empty;

    [Required(ErrorMessage = "O modelo é obrigatório")]
    [StringLength(50, ErrorMessage = "O modelo deve ter no máximo 50 caracteres")]
    public string Modelo { get; set; } = string.Empty;

    [Required(ErrorMessage = "A cor é obrigatória")]
    [StringLength(30, ErrorMessage = "A cor deve ter no máximo 30 caracteres")]
    public string Cor { get; set; } = string.Empty;

    [Required(ErrorMessage = "O ano é obrigatório")]
    [Range(1900, 2100, ErrorMessage = "O ano deve ser um valor válido")]
    public int Ano { get; set; }

    [Required(ErrorMessage = "O proprietário é obrigatório")]
    [StringLength(100, ErrorMessage = "O proprietário deve ter no máximo 100 caracteres")]
    public string Proprietario { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "O email deve ser válido")]
    [StringLength(100, ErrorMessage = "O email deve ter no máximo 100 caracteres")]
    public string? Email { get; set; }

    [Phone(ErrorMessage = "O telefone deve ser válido")]
    [StringLength(20, ErrorMessage = "O telefone deve ter no máximo 20 caracteres")]
    public string? Telefone { get; set; }

    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
    public DateTime DataAtualizacao { get; set; } = DateTime.UtcNow;

    // Relacionamento
    public ICollection<Movimentacao>? Movimentacoes { get; set; }
}
