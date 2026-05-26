using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Estacionamento.Data;
using Estacionamento.DTOs.Veiculo;
using Estacionamento.Models;

namespace Estacionamento.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class VeiculosController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<VeiculosController> _logger;

    public VeiculosController(AppDbContext context, ILogger<VeiculosController> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Obter todos os veículos
    /// </summary>
    /// <returns>Lista de veículos</returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<VeiculoDTO>>> GetVeiculos()
    {
        try
        {
            var veiculos = await _context.Veiculos.ToListAsync();
            var veiculosDTO = veiculos.Select(v => MapToDTO(v)).ToList();
            return Ok(veiculosDTO);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao listar veículos");
            return StatusCode(500, new { message = "Erro interno do servidor" });
        }
    }

    /// <summary>
    /// Obter veículo por ID
    /// </summary>
    /// <param name="id">ID do veículo</param>
    /// <returns>Veículo encontrado</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<VeiculoDTO>> GetVeiculo(int id)
    {
        try
        {
            var veiculo = await _context.Veiculos.FindAsync(id);

            if (veiculo == null)
                return NotFound(new { message = "Veículo não encontrado" });

            return Ok(MapToDTO(veiculo));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao obter veículo");
            return StatusCode(500, new { message = "Erro interno do servidor" });
        }
    }

    /// <summary>
    /// Obter veículo pela placa
    /// </summary>
    /// <param name="placa">Placa do veículo</param>
    /// <returns>Veículo encontrado</returns>
    [HttpGet("placa/{placa}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<VeiculoDTO>> GetVeiculoByPlaca(string placa)
    {
        try
        {
            var veiculo = await _context.Veiculos.FirstOrDefaultAsync(v => v.Placa == placa);

            if (veiculo == null)
                return NotFound(new { message = "Veículo não encontrado" });

            return Ok(MapToDTO(veiculo));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao obter veículo");
            return StatusCode(500, new { message = "Erro interno do servidor" });
        }
    }

    /// <summary>
    /// Criar novo veículo
    /// </summary>
    /// <param name="dto">Dados do veículo</param>
    /// <returns>Veículo criado</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<VeiculoDTO>> PostVeiculo(VeiculoCreateDTO dto)
    {
        try
        {
            // Verificar se a placa já existe
            var veiculoExistente = await _context.Veiculos.FirstOrDefaultAsync(v => v.Placa == dto.Placa);
            if (veiculoExistente != null)
                return BadRequest(new { message = "Um veículo com esta placa já existe" });

            var veiculo = new Veiculo
            {
                Placa = dto.Placa,
                Marca = dto.Marca,
                Modelo = dto.Modelo,
                Cor = dto.Cor,
                Ano = dto.Ano,
                Proprietario = dto.Proprietario,
                Email = dto.Email,
                Telefone = dto.Telefone,
                DataCriacao = DateTime.UtcNow,
                DataAtualizacao = DateTime.UtcNow
            };

            _context.Veiculos.Add(veiculo);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetVeiculo), new { id = veiculo.Id }, MapToDTO(veiculo));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao criar veículo");
            return StatusCode(500, new { message = "Erro interno do servidor" });
        }
    }

    /// <summary>
    /// Atualizar veículo
    /// </summary>
    /// <param name="id">ID do veículo</param>
    /// <param name="dto">Dados atualizados</param>
    /// <returns>Veículo atualizado</returns>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<VeiculoDTO>> PutVeiculo(int id, VeiculoUpdateDTO dto)
    {
        try
        {
            var veiculo = await _context.Veiculos.FindAsync(id);

            if (veiculo == null)
                return NotFound(new { message = "Veículo não encontrado" });

            // Verificar se a nova placa já existe
            if (!string.IsNullOrEmpty(dto.Placa) && dto.Placa != veiculo.Placa)
            {
                var veiculoExistente = await _context.Veiculos.FirstOrDefaultAsync(v => v.Placa == dto.Placa);
                if (veiculoExistente != null)
                    return BadRequest(new { message = "Um veículo com esta placa já existe" });
            }

            if (!string.IsNullOrEmpty(dto.Placa))
                veiculo.Placa = dto.Placa;
            
            if (!string.IsNullOrEmpty(dto.Marca))
                veiculo.Marca = dto.Marca;
            
            if (!string.IsNullOrEmpty(dto.Modelo))
                veiculo.Modelo = dto.Modelo;
            
            if (!string.IsNullOrEmpty(dto.Cor))
                veiculo.Cor = dto.Cor;
            
            if (dto.Ano.HasValue)
                veiculo.Ano = dto.Ano.Value;
            
            if (!string.IsNullOrEmpty(dto.Proprietario))
                veiculo.Proprietario = dto.Proprietario;
            
            if (dto.Email != null)
                veiculo.Email = dto.Email;
            
            if (dto.Telefone != null)
                veiculo.Telefone = dto.Telefone;

            veiculo.DataAtualizacao = DateTime.UtcNow;

            _context.Veiculos.Update(veiculo);
            await _context.SaveChangesAsync();

            return Ok(MapToDTO(veiculo));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao atualizar veículo");
            return StatusCode(500, new { message = "Erro interno do servidor" });
        }
    }

    /// <summary>
    /// Deletar veículo
    /// </summary>
    /// <param name="id">ID do veículo</param>
    /// <returns>Status da operação</returns>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteVeiculo(int id)
    {
        try
        {
            var veiculo = await _context.Veiculos.FindAsync(id);

            if (veiculo == null)
                return NotFound(new { message = "Veículo não encontrado" });

            _context.Veiculos.Remove(veiculo);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao deletar veículo");
            return StatusCode(500, new { message = "Erro interno do servidor" });
        }
    }

    private static VeiculoDTO MapToDTO(Veiculo veiculo)
    {
        return new VeiculoDTO
        {
            Id = veiculo.Id,
            Placa = veiculo.Placa,
            Marca = veiculo.Marca,
            Modelo = veiculo.Modelo,
            Cor = veiculo.Cor,
            Ano = veiculo.Ano,
            Proprietario = veiculo.Proprietario,
            Email = veiculo.Email,
            Telefone = veiculo.Telefone,
            DataCriacao = veiculo.DataCriacao,
            DataAtualizacao = veiculo.DataAtualizacao
        };
    }
}
