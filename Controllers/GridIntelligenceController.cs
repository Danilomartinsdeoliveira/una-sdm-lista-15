using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GreenDriveApi.Data;

namespace GreenDriveApi.Controllers;

[ApiController]
[Route("api/intelligence")]
public class GridIntelligenceController : ControllerBase
{
    private readonly AppDbContext _context;

    public GridIntelligenceController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("carbon-footprint")]
    public async Task<IActionResult> GetCarbonFootprint()
    {
        Console.WriteLine("🌐 Consultando sensores IoT distribuídos via MQTT/HTTP...");
        await Task.Delay(3000);

        var resultado = await _context.OrdensReciclagem
            .Include(o => o.Estacao)
            .GroupBy(o => o.Estacao!.Localizacao)
            .Select(g => new
            {
                Cidade = g.Key,
                CustoTotalReciclagem = g.Sum(o => o.CustoProcessamento),
                QuantidadeOrdens = g.Count()
            })
            .OrderByDescending(x => x.CustoTotalReciclagem)
            .ToListAsync();

        return Ok(new
        {
            Descricao = "Pegada de carbono agregada por cidade (custo total de reciclagem)",
            LatenciaSimulada = "3000ms (sensor IoT MQTT/HTTP)",
            Timestamp = DateTime.UtcNow,
            Dados = resultado
        });
    }
}
