namespace SustentavelApi.Models
{
    public class AcaoSustentavel
    {
        public int Id { get; set; }
        public string NomeEmpresa { get; set; } = string.Empty;
        public string DescricaoAcao { get; set; } = string.Empty;
        public decimal EconomiaGerada { get; set; } // KM/h ou Litros
        public DateTime DataRegistro { get; set; } = DateTime.Now;
    }
}