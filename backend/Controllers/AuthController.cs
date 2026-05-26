using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Estacionamento.Data;
using Estacionamento.DTOs;
using Estacionamento.Services;
using static BCrypt.Net.BCrypt;

namespace Estacionamento.Controllers;

[ApiController]
[Route("api/[Controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly TokenService _tokenService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(AppDbContext context, TokenService token, ILogger<AuthController> logger)
    {
        _context = context;
        _tokenService = token;
        _logger = logger;
    }

    /// <summary>
    /// Realizar login e obter token JWT
    /// </summary>
    /// <param name="dto">Credenciais de login</param>
    /// <returns>Token JWT se autenticado</returns>
    [HttpPost("login")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Login == dto.Login);

            if (usuario == null)
                return Unauthorized(new { message = "Usuário ou senha inválido" });

            if (!Verify(dto.Senha, usuario.Senha))
                return Unauthorized(new { message = "Usuário ou senha inválido" });

            var token = _tokenService.GenerateToken(usuario.Login);

            return Ok(new
            {
                token,
                nome = usuario.Nome,
                usuario = usuario.Login,
                email = usuario.Email,
                dataLogin = DateTime.UtcNow
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao fazer login");
            return StatusCode(500, new { message = "Erro interno do servidor" });
        }
    }

    /// <summary>
    /// Validar se o token JWT é válido
    /// </summary>
    /// <returns>Status da validação</returns>
    [HttpGet("validate")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult ValidateToken()
    {
        try
        {
            var userHeader = HttpContext.User.Identity?.Name;
            if (string.IsNullOrEmpty(userHeader))
                return Unauthorized(new { message = "Token inválido ou expirado" });

            return Ok(new { message = "Token válido", usuario = userHeader });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao validar token");
            return StatusCode(500, new { message = "Erro interno do servidor" });
        }
    }
}