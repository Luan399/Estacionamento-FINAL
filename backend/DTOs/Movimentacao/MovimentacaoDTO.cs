using System.ComponentModel.DataAnnotations;

namespace Estacionamento.DTOs.Movimentacao;

public class MovimentacaoDTO
{
    public int Id { get; set; }
    public int VagaId { get; set; }
    public int VeiculoId { get; set; }
    public string? VeiculoPlaca { get; set; }
    public string? VeiculoModelo { get; set; }
    public DateTime DataEntrada { get; set; }
    public DateTime? DataSaida { get; set; }
    public decimal Valor { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Observacoes { get; set; }
    public DateTime DataCriacao { get; set; }
    public DateTime DataAtualizacao { get; set; }
}
