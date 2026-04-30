using System.Text.Json.Serialization;

namespace GreenDriveApi.Models;

public class OrdemReciclagem
{
    public int Id { get; set; }
    public int BateriaId { get; set; }
    public int EstacaoId { get; set; }
    public string Prioridade { get; set; } = string.Empty;
    public decimal CustoProcessamento { get; set; }

    [JsonIgnore]
    public Bateria? Bateria { get; set; }

    [JsonIgnore]
    public EstacaoCarga? Estacao { get; set; }
}
