using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GreenDriveApi.Data;
using GreenDriveApi.Models;

namespace GreenDriveApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdemReciclagemController : ControllerBase
{
    private readonly AppDbContext _context;
    private const decimal TaxaAmbientalUltraRapida = 250.00m;

    public OrdemReciclagemController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<OrdemReciclagem>>> GetOrdens()
    {
        return await _context.OrdensReciclagem
            .Include(o => o.Bateria)
            .Include(o => o.Estacao)
            .ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<OrdemReciclagem>> GetOrdem(int id)
    {
        var ordem = await _context.OrdensReciclagem
            .Include(o => o.Bateria)
            .Include(o => o.Estacao)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (ordem == null) return NotFound();
        return ordem;
    }

    [HttpPost]
    public async Task<ActionResult<OrdemReciclagem>> PostOrdem(OrdemReciclagem ordem)
    {
        var bateria = await _context.Baterias.FindAsync(ordem.BateriaId);
        if (bateria == null)
            return NotFound(new { Mensagem = $"Bateria com Id {ordem.BateriaId} não encontrada." });

        var estacao = await _context.EstacoesCarga.FindAsync(ordem.EstacaoId);
        if (estacao == null)
            return NotFound(new { Mensagem = $"Estação de Carga com Id {ordem.EstacaoId} não encontrada." });

        if (bateria.SaudeBateria > 60)
        {
            return BadRequest(new
            {
                Mensagem = $"Bateria com saúde superior a 60% (atual: {bateria.SaudeBateria}%). " +
                           "Encaminhe para o programa de Reuso Doméstico (Second Life) em vez de reciclagem."
            });
        }

        if (estacao.TipoCarga.Equals("Ultra-Rapida", StringComparison.OrdinalIgnoreCase))
        {
            ordem.CustoProcessamento += TaxaAmbientalUltraRapida;
            Console.WriteLine($"💸 Taxa ambiental de R$ {TaxaAmbientalUltraRapida:F2} aplicada " +
                              $"(estação Ultra-Rapida: {estacao.Localizacao}).");
        }

        _context.OrdensReciclagem.Add(ordem);
        await _context.SaveChangesAsync();

        await _context.Entry(ordem).Reference(o => o.Bateria).LoadAsync();
        await _context.Entry(ordem).Reference(o => o.Estacao).LoadAsync();

        return CreatedAtAction(nameof(GetOrdem), new { id = ordem.Id }, ordem);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteOrdem(int id)
    {
        var ordem = await _context.OrdensReciclagem.FindAsync(id);
        if (ordem == null) return NotFound();
        _context.OrdensReciclagem.Remove(ordem);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
