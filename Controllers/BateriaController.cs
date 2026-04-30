using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GreenDriveApi.Data;
using GreenDriveApi.Models;

namespace GreenDriveApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BateriaController : ControllerBase
{
    private readonly AppDbContext _context;

    public BateriaController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Bateria>>> GetBaterias()
    {
        return await _context.Baterias.ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Bateria>> GetBateria(int id)
    {
        var bateria = await _context.Baterias.FindAsync(id);
        if (bateria == null) return NotFound();
        return bateria;
    }

    [HttpPost]
    public async Task<ActionResult<Bateria>> PostBateria(Bateria bateria)
    {
        _context.Baterias.Add(bateria);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetBateria), new { id = bateria.Id }, bateria);
    }

    [HttpPatch("{id}/saude")]
    public async Task<IActionResult> PatchSaudeBateria(int id, [FromBody] int novaSaude)
    {
        var bateria = await _context.Baterias.FindAsync(id);
        if (bateria == null) return NotFound();

        if (bateria.SaudeBateria <= 10 && novaSaude > bateria.SaudeBateria)
        {
            return Conflict(new
            {
                Mensagem = $"Bateria '{bateria.NumeroSerie}' está INATIVA (SoH = {bateria.SaudeBateria}%). " +
                           "Tentativa de atualização para valor superior foi bloqueada. Possível fraude de dados."
            });
        }

        bateria.SaudeBateria = novaSaude;
        await _context.SaveChangesAsync();
        return Ok(bateria);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBateria(int id)
    {
        var bateria = await _context.Baterias.FindAsync(id);
        if (bateria == null) return NotFound();
        _context.Baterias.Remove(bateria);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
