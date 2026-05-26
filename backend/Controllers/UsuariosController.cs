using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Estacionamento.Data;
using Estacionamento.DTOs.Usuario;
using Estacionamento.Models;
using static BCrypt.Net.BCrypt;

namespace Estacionamento.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsuariosController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<UsuariosController> _logger;

    public UsuariosController(AppDbContext context, ILogger<UsuariosController> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Obter todos os usuários
    /// </summary>
    /// <returns>Lista de usuários</returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<UsuarioDto>>> GetUsuarios()
    {
        try
        {
            var usuarios = await _context.Usuarios.ToListAsync();
            var usuariosDTO = usuarios.Select(u => MapToDTO(u)).ToList();
            return Ok(usuariosDTO);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao listar usuários");
            return StatusCode(500, new { message = "Erro interno do servidor" });
        }
    }

    /// <summary>
    /// Obter usuário por ID
    /// </summary>
    /// <param name="id">ID do usuário</param>
    /// <returns>Usuário encontrado</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UsuarioDto>> GetUsuario(int id)
    {
        try
        {
            var usuario = await _context.Usuarios.FindAsync(id);

            if (usuario == null)
                return NotFound(new { message = "Usuário não encontrado" });

            return Ok(MapToDTO(usuario));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao obter usuário");
            return StatusCode(500, new { message = "Erro interno do servidor" });
        }
    }

    /// <summary>
    /// Criar novo usuário
    /// </summary>
    /// <param name="dto">Dados do usuário</param>
    /// <returns>Usuário criado</returns>
    [HttpPost]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<UsuarioDto>> PostUsuario(UsuarioCreateDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Verificar se o login já existe
            var usuarioExistente = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Login == dto.Login);

            if (usuarioExistente != null)
                return BadRequest(new { message = "Um usuário com este login já existe" });

            var usuario = new Usuario
            {
                Login = dto.Login,
                Senha = HashPassword(dto.Senha),
                Nome = dto.Nome,
                Email = dto.Email,
                DataCriacao = DateTime.UtcNow,
                DataAtualizacao = DateTime.UtcNow
            };

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetUsuario), new { id = usuario.Id }, MapToDTO(usuario));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao criar usuário");
            return StatusCode(500, new { message = "Erro interno do servidor" });
        }
    }

    /// <summary>
    /// Atualizar usuário
    /// </summary>
    /// <param name="id">ID do usuário</param>
    /// <param name="dto">Dados atualizados</param>
    /// <returns>Usuário atualizado</returns>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<UsuarioDto>> PutUsuario(int id, UsuarioUpdateDto dto)
    {
        try
        {
            var usuario = await _context.Usuarios.FindAsync(id);

            if (usuario == null)
                return NotFound(new { message = "Usuário não encontrado" });

            if (!string.IsNullOrEmpty(dto.Nome))
                usuario.Nome = dto.Nome;

            if (dto.Email != null)
                usuario.Email = dto.Email;

            if (!string.IsNullOrEmpty(dto.Senha))
                usuario.Senha = HashPassword(dto.Senha);

            usuario.DataAtualizacao = DateTime.UtcNow;

            _context.Usuarios.Update(usuario);
            await _context.SaveChangesAsync();

            return Ok(MapToDTO(usuario));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao atualizar usuário");
            return StatusCode(500, new { message = "Erro interno do servidor" });
        }
    }

    /// <summary>
    /// Deletar usuário
    /// </summary>
    /// <param name="id">ID do usuário</param>
    /// <returns>Status da operação</returns>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteUsuario(int id)
    {
        try
        {
            var usuario = await _context.Usuarios.FindAsync(id);

            if (usuario == null)
                return NotFound(new { message = "Usuário não encontrado" });

            _context.Usuarios.Remove(usuario);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao deletar usuário");
            return StatusCode(500, new { message = "Erro interno do servidor" });
        }
    }

    private static UsuarioDto MapToDTO(Usuario usuario)
    {
        return new UsuarioDto
        {
            Id = usuario.Id,
            Login = usuario.Login,
            Nome = usuario.Nome
        };
    }
}