using System.Text.Json.Serialization;

namespace GreenDriveApi.Models;

public class Bateria
{
    public int Id { get; set; }
    public string NumeroSerie { get; set; } = string.Empty;
    public double CapacidadeKWh { get; set; }
    public int SaudeBateria { get; set; }

    [JsonIgnore]
    public ICollection<RegistroTelemetria> Telemetrias { get; set; } = new List<RegistroTelemetria>();

    [JsonIgnore]
    public ICollection<OrdemReciclagem> OrdensReciclagem { get; set; } = new List<OrdemReciclagem>();
}
