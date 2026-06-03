using System.ComponentModel.DataAnnotations;

namespace Estacionamento.DTOs.Movimentacao;

public class MovimentacaoCreateDTO
{
    [Required(ErrorMessage = "O ID da vaga é obrigatório")]
    public int VagaId { get; set; }

    [Required(ErrorMessage = "O ID do veículo é obrigatório")]
    public int VeiculoId { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "O valor não pode ser negativo")]
    public decimal Valor { get; set; } = 0;

    [StringLength(255, ErrorMessage = "As observações devem ter no máximo 255 caracteres")]
    public string? Observacoes { get; set; }
}
