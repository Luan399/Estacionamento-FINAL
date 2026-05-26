using System.ComponentModel.DataAnnotations;

namespace Estacionamento.DTOs.Veiculo;

public class VeiculoUpdateDTO
{
    [StringLength(8, MinimumLength = 7, ErrorMessage = "A placa deve ter entre 7 e 8 caracteres")]
    public string? Placa { get; set; }

    [StringLength(50, ErrorMessage = "A marca deve ter no máximo 50 caracteres")]
    public string? Marca { get; set; }

    [StringLength(50, ErrorMessage = "O modelo deve ter no máximo 50 caracteres")]
    public string? Modelo { get; set; }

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
