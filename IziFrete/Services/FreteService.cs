using IziFrete.Models;

namespace IziFrete.Services
{
    public class FreteService
    {
        // Simulação de cálculo: R$1,20 por kg + R$0,05 por cm³ / 1000
        // E um prazo fixo de 5 dias + 1 a cada 500km
        public FreteResponse Calcular(FreteRequest request)
        {
            // Regras simples
            double volume = (request.AlturaCm * request.LarguraCm * request.ComprimentoCm) / 6000; // fator volumétrico
            double custoPeso = request.PesoKg * 1.2;
            double custoVolume = volume * 0.5;

            // simulação de distância só pelo tamanho dos CEPs
            int distanciaKm = Math.Abs(request.CepOrigem.GetHashCode() - request.CepDestino.GetHashCode()) % 2000;

            double custoDistancia = distanciaKm * 0.02;

            return new FreteResponse
            {
                CepOrigem = request.CepOrigem,
                CepDestino = request.CepDestino,
                ValorFrete = Math.Round(custoPeso + custoVolume + custoDistancia, 2),
                PrazoDias = 5 + (distanciaKm / 500)
            };
        }
    }
}
