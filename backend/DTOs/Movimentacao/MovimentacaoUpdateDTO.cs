using System.ComponentModel.DataAnnotations;

namespace Estacionamento.DTOs.Movimentacao;

public class MovimentacaoUpdateDTO
{
    [Range(0.01, double.MaxValue, ErrorMessage = "O valor deve ser maior que 0")]
    public decimal? Valor { get; set; }

    [StringLength(20, ErrorMessage = "O status deve ter no máximo 20 caracteres")]
    public string? Status { get; set; }

    [StringLength(255, ErrorMessage = "As observações devem ter no máximo 255 caracteres")]
    public string? Observacoes { get; set; }
}
