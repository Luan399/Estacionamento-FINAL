using System.ComponentModel.DataAnnotations;

namespace Estacionamento.DTOs.Veiculo;

public class VeiculoCreateDTO
{
    [Required(ErrorMessage = "A placa é obrigatória")]
    [RegularExpression(@"^[A-Z]{3}-\d{4}$|^[A-Z]{3}-\d[A-Z]\d{2}$", ErrorMessage = "A placa deve estar no formato ABC-1234 (antiga) ou ABC-1D23 (Mercosul)")]
    public string Placa { get; set; } = string.Empty;

    [Required(ErrorMessage = "A marca é obrigatória")]
    [StringLength(50, ErrorMessage = "A marca deve ter no máximo 50 caracteres")]
    public string Marca { get; set; } = string.Empty;

    [Required(ErrorMessage = "O modelo é obrigatório")]
    [StringLength(50, ErrorMessage = "O modelo deve ter no máximo 50 caracteres")]
    public string Modelo { get; set; } = string.Empty;

    [StringLength(30, ErrorMessage = "A cor deve ter no máximo 30 caracteres")]
    public string? Cor { get; set; }

    [Range(1900, 2100, ErrorMessage = "O ano deve ser um valor válido")]
    public int? Ano { get; set; }

    [StringLength(100, ErrorMessage = "O proprietário deve ter no máximo 100 caracteres")]
    public string? Proprietario { get; set; }

    [EmailAddress(ErrorMessage = "O email deve ser válido")]
    [StringLength(100, ErrorMessage = "O email deve ter no máximo 100 caracteres")]
    public string? Email { get; set; }

    [Phone(ErrorMessage = "O telefone deve ser válido")]
    [StringLength(20, ErrorMessage = "O telefone deve ter no máximo 20 caracteres")]
    public string? Telefone { get; set; }
}
