using System.ComponentModel.DataAnnotations;

namespace Estacionamento.DTOs.Vaga;

public class VagaDTO
{
    public int Id { get; set; }
    public string Numero { get; set; } = string.Empty;
    public int Andar { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Observacao { get; set; }
    public DateTime DataCriacao { get; set; }
    public DateTime DataAtualizacao { get; set; }
}
