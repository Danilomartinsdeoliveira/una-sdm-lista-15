using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GreenDriveApi.Data;
using GreenDriveApi.Models;

namespace GreenDriveApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EstacaoCargaController : ControllerBase
{
    private readonly AppDbContext _context;

    public EstacaoCargaController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<EstacaoCarga>>> GetEstacoes()
    {
        return await _context.EstacoesCarga.ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<EstacaoCarga>> GetEstacao(int id)
    {
        var estacao = await _context.EstacoesCarga.FindAsync(id);
        if (estacao == null) return NotFound();
        return estacao;
    }

    [HttpPost]
    public async Task<ActionResult<EstacaoCarga>> PostEstacao(EstacaoCarga estacao)
    {
        _context.EstacoesCarga.Add(estacao);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetEstacao), new { id = estacao.Id }, estacao);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutEstacao(int id, EstacaoCarga estacao)
    {
        if (id != estacao.Id) return BadRequest();
        _context.Entry(estacao).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteEstacao(int id)
    {
        var estacao = await _context.EstacoesCarga.FindAsync(id);
        if (estacao == null) return NotFound();
        _context.EstacoesCarga.Remove(estacao);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
