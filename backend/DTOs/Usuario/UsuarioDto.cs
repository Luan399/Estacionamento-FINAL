namespace Estacionamento.DTOs.Usuario;

public class UsuarioDto {
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;   
    public string Login { get; set; } = string.Empty;
    public string? Email { get; set; }
}