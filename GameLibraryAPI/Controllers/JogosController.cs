using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GameLibraryAPI.Data;
using GameLibraryAPI.DTOs.Requests;
using GameLibraryAPI.DTOs.Responses;
using GameLibraryAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GameLibraryAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class JogosController : ControllerBase
{
    private readonly AppDbContext _context;

    public JogosController(AppDbContext context)
    {
        _context = context;
    }
    ///////////////////////////////////////////////////////////////////////////////////
    [HttpGet]
    public async Task<ActionResult<IEnumerable<JogoResponseDTO>>> GetJogos()
    {
        var jogos = await _context.Jogos
            .AsNoTracking()
            .Include(j => j.Genero)
            .Select(j => new JogoResponseDTO
            {
                Id = j.Id,
                Nome = j.Nome,
                Preco = j.Preco,
                Genero = j.Genero!.Nome
            })
            .ToListAsync();

        return Ok(jogos);
    }
    /////////////////////////////////////////////////////////////////////////////////////
    [HttpGet("{id}")]
    public async Task<ActionResult<JogoResponseDTO>> GetJogo(int id)
    {
        var jogo = await _context.Jogos
            .AsNoTracking()
            .Include(j => j.Genero)
            .Where(j => j.Id == id)
            .Select(j => new JogoResponseDTO
            {
                Id = j.Id,
                Nome = j.Nome,
                Preco = j.Preco,
                Genero = j.Genero!.Nome
            })
            .FirstOrDefaultAsync();

        if (jogo == null)
        {
            return NotFound("Jogo não encontrado.");
        }

        return Ok(jogo);
    }
    //////////////////////////////////////////////////////////////////////////////////////
    [HttpPost]

    public async Task<ActionResult<JogoResponseDTO>> PostJogo(CriarJogoDTO dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
       
        var genero = await _context.Generos.FindAsync(dto.GeneroId);

        if (genero == null)
        {
            return BadRequest("O gênero informado não existe.");
        }



        
        var jogo = new Jogo
        {
            Nome = dto.Nome,
            Preco = dto.Preco,
            GeneroId = dto.GeneroId
        };

       
        _context.Jogos.Add(jogo);
        await _context.SaveChangesAsync();

        
        var resposta = new JogoResponseDTO
        {
            Id = jogo.Id,
            Nome = jogo.Nome,
            Preco = jogo.Preco,
            Genero = genero.Nome
        };

        return CreatedAtAction(
            nameof(GetJogo),
            new { id = jogo.Id },
            resposta);
    }
    //////////////////////////////////////////////////////////////////////////////////////
    [HttpPut("{id}")]
    public async Task<IActionResult> PutJogo(int id, AtualizarJogoDTO dto)
    {
        var jogo = await _context.Jogos.FindAsync(id);

        if (jogo == null)
        {
            return NotFound("Jogo não encontrado.");
        }

        var genero = await _context.Generos.FindAsync(dto.GeneroId);

        if (genero == null)
        {
            return BadRequest("O gênero informado não existe.");
        }

        jogo.Nome = dto.Nome;
        jogo.Preco = dto.Preco;
        jogo.GeneroId = dto.GeneroId;

        await _context.SaveChangesAsync();

        return Ok(new JogoResponseDTO
        {
            Id = jogo.Id,
            Nome = jogo.Nome,
            Preco = jogo.Preco,
            Genero = genero.Nome
        });
    }
    //////////////////////////////////////////////////////////////////////////////////////
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteJogo(int id)
    {
        var jogo = await _context.Jogos.FindAsync(id);

        if (jogo == null)
        {
            return NotFound("Jogo não encontrado.");
        }

        _context.Jogos.Remove(jogo);

        await _context.SaveChangesAsync();

        return NoContent();
    }
    ////////////////////////////////////////////////////////////////////////////////////////
    [HttpGet("buscar")]
    public async Task<ActionResult<IEnumerable<JogoResponseDTO>>> BuscarJogos(
        [FromQuery] string? nome)
    {
        var query = _context.Jogos
            .AsNoTracking()
            .Include(j => j.Genero)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(nome))
        {
            query = query.Where(j => j.Nome.Contains(nome));
        }

        var jogos = await query
            .Select(j => new JogoResponseDTO
            {
                Id = j.Id,
                Nome = j.Nome,
                Preco = j.Preco,
                Genero = j.Genero!.Nome
            })
            .ToListAsync();

        return Ok(jogos);
    }
    //////////////////////////////////////////////////////////////////////////////////////////
}
