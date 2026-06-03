using System.ComponentModel.DataAnnotations;

namespace Estacionamento.DTOs.Vaga;

public class VagaUpdateDTO
{
    [StringLength(10, ErrorMessage = "O número da vaga deve ter no máximo 10 caracteres")]
    public string? Numero { get; set; }

    [Range(0, 100, ErrorMessage = "O andar deve ser um número entre 0 e 100")]
    public int? Andar { get; set; }

    [StringLength(20, ErrorMessage = "O status deve ter no máximo 20 caracteres")]
    public string? Status { get; set; }

    [StringLength(255, ErrorMessage = "A observação deve ter no máximo 255 caracteres")]
    public string? Observacao { get; set; }
}
