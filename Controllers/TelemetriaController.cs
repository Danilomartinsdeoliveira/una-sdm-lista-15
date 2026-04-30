using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GreenDriveApi.Data;
using GreenDriveApi.Models;

namespace GreenDriveApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TelemetriaController : ControllerBase
{
    private readonly AppDbContext _context;

    public TelemetriaController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<RegistroTelemetria>>> GetTelemetrias()
    {
        return await _context.RegistrosTelemetria
            .Include(t => t.Bateria)
            .ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<RegistroTelemetria>> GetTelemetria(int id)
    {
        var telemetria = await _context.RegistrosTelemetria
            .Include(t => t.Bateria)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (telemetria == null) return NotFound();
        return telemetria;
    }

    [HttpPost]
    public async Task<ActionResult<RegistroTelemetria>> PostTelemetria(RegistroTelemetria telemetria)
    {
        var bateria = await _context.Baterias.FindAsync(telemetria.BateriaId);
        if (bateria == null)
            return NotFound(new { Mensagem = $"Bateria com Id {telemetria.BateriaId} não encontrada." });

        if (telemetria.Temperatura > 85)
        {
            Console.WriteLine($"⚠️  ALERTA DE SEGURANÇA: Risco térmico detectado na bateria {bateria.NumeroSerie}! " +
                              "Registro bloqueado para investigação.");

            return BadRequest(new
            {
                Mensagem = $"ALERTA DE SEGURANÇA: Risco térmico detectado na bateria {bateria.NumeroSerie}! " +
                           "Registro bloqueado para investigação."
            });
        }

        telemetria.DataLeitura = telemetria.DataLeitura == default
            ? DateTime.UtcNow
            : telemetria.DataLeitura;

        _context.RegistrosTelemetria.Add(telemetria);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetTelemetria), new { id = telemetria.Id }, telemetria);
    }
}
