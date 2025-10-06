namespace IziFrete.Models
{
    public class FreteRequest
    {
        public string CepOrigem { get; set; } = string.Empty;
        public string CepDestino { get; set; } = string.Empty;
        public double PesoKg { get; set; }
        public double AlturaCm { get; set; }
        public double LarguraCm { get; set; }
        public double ComprimentoCm { get; set; }
    }
}
