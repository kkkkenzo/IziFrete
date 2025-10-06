namespace IziFrete.Models
{
    public class FreteResponse
    {
        public string CepOrigem { get; set; } = string.Empty;
        public string CepDestino { get; set; } = string.Empty;
        public double ValorFrete { get; set; }
        public int PrazoDias { get; set; }
    }
}
