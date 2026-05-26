using System.ComponentModel.DataAnnotations;

namespace Estacionamento.Models;

public class Vaga
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O número da vaga é obrigatório")]
    [StringLength(10, ErrorMessage = "O número da vaga deve ter no máximo 10 caracteres")]
    public string Numero { get; set; } = string.Empty;

    [Required(ErrorMessage = "O andar é obrigatório")]
    [Range(0, 100, ErrorMessage = "O andar deve ser um número entre 0 e 100")]
    public int Andar { get; set; }

    [Required(ErrorMessage = "O status é obrigatório")]
    [StringLength(20, ErrorMessage = "O status deve ter no máximo 20 caracteres")]
    public string Status { get; set; } = "Disponível"; // Disponível, Ocupada, Manutenção

    [StringLength(255, ErrorMessage = "A observação deve ter no máximo 255 caracteres")]
    public string? Observacao { get; set; }

    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
    public DateTime DataAtualizacao { get; set; } = DateTime.UtcNow;

    // Relacionamento
    public ICollection<Movimentacao>? Movimentacoes { get; set; }
}
