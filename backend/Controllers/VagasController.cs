using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Estacionamento.Data;
using Estacionamento.DTOs.Vaga;
using Estacionamento.Models;

namespace Estacionamento.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class VagasController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<VagasController> _logger;

    public VagasController(AppDbContext context, ILogger<VagasController> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Obter todas as vagas
    /// </summary>
    /// <returns>Lista de vagas</returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<VagaDTO>>> GetVagas()
    {
        try
        {
            var vagas = await _context.Vagas.ToListAsync();
            var vagasDTO = vagas.Select(v => MapToDTO(v)).ToList();
            return Ok(vagasDTO);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao listar vagas");
            return StatusCode(500, new { message = "Erro interno do servidor" });
        }
    }

    /// <summary>
    /// Obter vaga por ID
    /// </summary>
    /// <param name="id">ID da vaga</param>
    /// <returns>Vaga encontrada</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<VagaDTO>> GetVaga(int id)
    {
        try
        {
            var vaga = await _context.Vagas.FindAsync(id);

            if (vaga == null)
                return NotFound(new { message = "Vaga não encontrada" });

            return Ok(MapToDTO(vaga));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao obter vaga");
            return StatusCode(500, new { message = "Erro interno do servidor" });
        }
    }

    /// <summary>
    /// Criar nova vaga
    /// </summary>
    /// <param name="dto">Dados da vaga</param>
    /// <returns>Vaga criada</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<VagaDTO>> PostVaga(VagaCreateDTO dto)
    {
        try
        {
            var vaga = new Vaga
            {
                Numero = dto.Numero,
                Andar = dto.Andar,
                Status = dto.Status,
                Observacao = dto.Observacao,
                DataCriacao = DateTime.UtcNow,
                DataAtualizacao = DateTime.UtcNow
            };

            _context.Vagas.Add(vaga);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetVaga), new { id = vaga.Id }, MapToDTO(vaga));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao criar vaga");
            return StatusCode(500, new { message = "Erro interno do servidor" });
        }
    }

    /// <summary>
    /// Atualizar vaga
    /// </summary>
    /// <param name="id">ID da vaga</param>
    /// <param name="dto">Dados atualizados</param>
    /// <returns>Vaga atualizada</returns>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<VagaDTO>> PutVaga(int id, VagaUpdateDTO dto)
    {
        try
        {
            var vaga = await _context.Vagas.FindAsync(id);

            if (vaga == null)
                return NotFound(new { message = "Vaga não encontrada" });

            if (!string.IsNullOrEmpty(dto.Numero))
                vaga.Numero = dto.Numero;
            
            if (dto.Andar.HasValue)
                vaga.Andar = dto.Andar.Value;
            
            if (!string.IsNullOrEmpty(dto.Status))
                vaga.Status = dto.Status;
            
            if (dto.Observacao != null)
                vaga.Observacao = dto.Observacao;

            vaga.DataAtualizacao = DateTime.UtcNow;

            _context.Vagas.Update(vaga);
            await _context.SaveChangesAsync();

            return Ok(MapToDTO(vaga));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao atualizar vaga");
            return StatusCode(500, new { message = "Erro interno do servidor" });
        }
    }

    /// <summary>
    /// Deletar vaga
    /// </summary>
    /// <param name="id">ID da vaga</param>
    /// <returns>Status da operação</returns>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteVaga(int id)
    {
        try
        {
            var vaga = await _context.Vagas.FindAsync(id);

            if (vaga == null)
                return NotFound(new { message = "Vaga não encontrada" });

            _context.Vagas.Remove(vaga);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao deletar vaga");
            return StatusCode(500, new { message = "Erro interno do servidor" });
        }
    }

    private static VagaDTO MapToDTO(Vaga vaga)
    {
        return new VagaDTO
        {
            Id = vaga.Id,
            Numero = vaga.Numero,
            Andar = vaga.Andar,
            Status = vaga.Status,
            Observacao = vaga.Observacao,
            DataCriacao = vaga.DataCriacao,
            DataAtualizacao = vaga.DataAtualizacao
        };
    }
}
