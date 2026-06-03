using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Estacionamento.Models;

public class Movimentacao
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O ID da vaga é obrigatório")]
    public int VagaId { get; set; }

    [ForeignKey("VagaId")]
    public Vaga? Vaga { get; set; }

    [Required(ErrorMessage = "O ID do veículo é obrigatório")]
    public int VeiculoId { get; set; }

    [ForeignKey("VeiculoId")]
    public Veiculo? Veiculo { get; set; }

    [Required(ErrorMessage = "A data de entrada é obrigatória")]
    public DateTime DataEntrada { get; set; } = DateTime.UtcNow;

    public DateTime? DataSaida { get; set; }

    [Range(0.01, double.MaxValue, ErrorMessage = "O valor deve ser maior que 0")]
    public decimal Valor { get; set; } = 0;

    [StringLength(20, ErrorMessage = "O status deve ter no máximo 20 caracteres")]
    public string Status { get; set; } = "Ativo"; // Ativo, Finalizado, Cancelado

    [StringLength(255, ErrorMessage = "As observações devem ter no máximo 255 caracteres")]
    public string? Observacoes { get; set; }

    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
    public DateTime DataAtualizacao { get; set; } = DateTime.UtcNow;
}
