using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Estacionamento.Data;
using Estacionamento.DTOs.Movimentacao;
using Estacionamento.Models;

namespace Estacionamento.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MovimentacoesController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<MovimentacoesController> _logger;

    public MovimentacoesController(AppDbContext context, ILogger<MovimentacoesController> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Obter todas as movimentações
    /// </summary>
    /// <returns>Lista de movimentações</returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<MovimentacaoDTO>>> GetMovimentacoes()
    {
        try
        {
            var movimentacoes = await _context.Movimentacoes
                .Include(m => m.Vaga)
                .Include(m => m.Veiculo)
                .ToListAsync();
            
            var movimentacoesDTO = movimentacoes.Select(m => MapToDTO(m)).ToList();
            return Ok(movimentacoesDTO);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao listar movimentações");
            return StatusCode(500, new { message = "Erro interno do servidor" });
        }
    }

    /// <summary>
    /// Obter movimentação por ID
    /// </summary>
    /// <param name="id">ID da movimentação</param>
    /// <returns>Movimentação encontrada</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MovimentacaoDTO>> GetMovimentacao(int id)
    {
        try
        {
            var movimentacao = await _context.Movimentacoes
                .Include(m => m.Vaga)
                .Include(m => m.Veiculo)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movimentacao == null)
                return NotFound(new { message = "Movimentação não encontrada" });

            return Ok(MapToDTO(movimentacao));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao obter movimentação");
            return StatusCode(500, new { message = "Erro interno do servidor" });
        }
    }

    /// <summary>
    /// Obter movimentações ativas (sem saída)
    /// </summary>
    /// <returns>Lista de movimentações ativas</returns>
    [HttpGet("ativas")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<MovimentacaoDTO>>> GetMovimentacoesAtivas()
    {
        try
        {
            var movimentacoes = await _context.Movimentacoes
                .Include(m => m.Vaga)
                .Include(m => m.Veiculo)
                .Where(m => m.DataSaida == null && m.Status == "Ativo")
                .ToListAsync();
            
            var movimentacoesDTO = movimentacoes.Select(m => MapToDTO(m)).ToList();
            return Ok(movimentacoesDTO);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao listar movimentações ativas");
            return StatusCode(500, new { message = "Erro interno do servidor" });
        }
    }

    /// <summary>
    /// Obter movimentações por veículo
    /// </summary>
    /// <param name="veiculoId">ID do veículo</param>
    /// <returns>Lista de movimentações do veículo</returns>
    [HttpGet("veiculo/{veiculoId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<MovimentacaoDTO>>> GetMovimentacoesByVeiculo(int veiculoId)
    {
        try
        {
            var movimentacoes = await _context.Movimentacoes
                .Include(m => m.Vaga)
                .Include(m => m.Veiculo)
                .Where(m => m.VeiculoId == veiculoId)
                .ToListAsync();
            
            var movimentacoesDTO = movimentacoes.Select(m => MapToDTO(m)).ToList();
            return Ok(movimentacoesDTO);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao listar movimentações");
            return StatusCode(500, new { message = "Erro interno do servidor" });
        }
    }

    /// <summary>
    /// Criar nova movimentação (entrada de veículo)
    /// </summary>
    /// <param name="dto">Dados da movimentação</param>
    /// <returns>Movimentação criada</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<MovimentacaoDTO>> PostMovimentacao(MovimentacaoCreateDTO dto)
    {
        try
        {
            // Validar vaga
            var vaga = await _context.Vagas.FindAsync(dto.VagaId);
            if (vaga == null)
                return BadRequest(new { message = "Vaga não encontrada" });

            // Validar veículo
            var veiculo = await _context.Veiculos.FindAsync(dto.VeiculoId);
            if (veiculo == null)
                return BadRequest(new { message = "Veículo não encontrado" });

            // Verificar se vaga está disponível
            if (vaga.Status != "Disponível")
                return BadRequest(new { message = "Vaga não está disponível" });

            var movimentacao = new Movimentacao
            {
                VagaId = dto.VagaId,
                VeiculoId = dto.VeiculoId,
                DataEntrada = DateTime.UtcNow,
                Valor = dto.Valor,
                Status = "Ativo",
                Observacoes = dto.Observacoes,
                DataCriacao = DateTime.UtcNow,
                DataAtualizacao = DateTime.UtcNow
            };

            // Atualizar status da vaga
            vaga.Status = "Ocupada";
            vaga.DataAtualizacao = DateTime.UtcNow;

            _context.Movimentacoes.Add(movimentacao);
            _context.Vagas.Update(vaga);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetMovimentacao), new { id = movimentacao.Id }, MapToDTO(movimentacao));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao criar movimentação");
            return StatusCode(500, new { message = "Erro interno do servidor" });
        }
    }

    /// <summary>
    /// Atualizar movimentação (registrar saída)
    /// </summary>
    /// <param name="id">ID da movimentação</param>
    /// <param name="dto">Dados atualizados</param>
    /// <returns>Movimentação atualizada</returns>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<MovimentacaoDTO>> PutMovimentacao(int id, MovimentacaoUpdateDTO dto)
    {
        try
        {
            var movimentacao = await _context.Movimentacoes
                .Include(m => m.Vaga)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movimentacao == null)
                return NotFound(new { message = "Movimentação não encontrada" });

            if (dto.Valor.HasValue)
                movimentacao.Valor = dto.Valor.Value;
            
            if (!string.IsNullOrEmpty(dto.Status))
                movimentacao.Status = dto.Status;
            
            if (dto.Observacoes != null)
                movimentacao.Observacoes = dto.Observacoes;

            // Se o status está sendo alterado para Finalizado, registrar saída
            if (dto.Status == "Finalizado" && movimentacao.DataSaida == null)
            {
                movimentacao.DataSaida = DateTime.UtcNow;
                
                // Liberar a vaga
                if (movimentacao.Vaga != null)
                {
                    movimentacao.Vaga.Status = "Disponível";
                    movimentacao.Vaga.DataAtualizacao = DateTime.UtcNow;
                    _context.Vagas.Update(movimentacao.Vaga);
                }
            }

            movimentacao.DataAtualizacao = DateTime.UtcNow;

            _context.Movimentacoes.Update(movimentacao);
            await _context.SaveChangesAsync();

            await _context.Entry(movimentacao).ReloadAsync();
            await _context.Entry(movimentacao).Reference(m => m.Vaga).LoadAsync();
            await _context.Entry(movimentacao).Reference(m => m.Veiculo).LoadAsync();

            return Ok(MapToDTO(movimentacao));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao atualizar movimentação");
            return StatusCode(500, new { message = "Erro interno do servidor" });
        }
    }

    /// <summary>
    /// Deletar movimentação
    /// </summary>
    /// <param name="id">ID da movimentação</param>
    /// <returns>Status da operação</returns>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteMovimentacao(int id)
    {
        try
        {
            var movimentacao = await _context.Movimentacoes
                .Include(m => m.Vaga)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movimentacao == null)
                return NotFound(new { message = "Movimentação não encontrada" });

            // Se a movimentação está ativa, liberar a vaga
            if (movimentacao.DataSaida == null && movimentacao.Vaga != null)
            {
                movimentacao.Vaga.Status = "Disponível";
                movimentacao.Vaga.DataAtualizacao = DateTime.UtcNow;
                _context.Vagas.Update(movimentacao.Vaga);
            }

            _context.Movimentacoes.Remove(movimentacao);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao deletar movimentação");
            return StatusCode(500, new { message = "Erro interno do servidor" });
        }
    }

    private static MovimentacaoDTO MapToDTO(Movimentacao movimentacao)
    {
        return new MovimentacaoDTO
        {
            Id = movimentacao.Id,
            VagaId = movimentacao.VagaId,
            VeiculoId = movimentacao.VeiculoId,
            DataEntrada = movimentacao.DataEntrada,
            DataSaida = movimentacao.DataSaida,
            Valor = movimentacao.Valor,
            Status = movimentacao.Status,
            Observacoes = movimentacao.Observacoes,
            DataCriacao = movimentacao.DataCriacao,
            DataAtualizacao = movimentacao.DataAtualizacao
        };
    }
}
