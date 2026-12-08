using CatalogoB2B.Application.DTOs.Enderecos;
using CatalogoB2B.Application.Interfaces;

namespace CatalogoB2B.Infrastructure.ExternalServices
{
    public class CepService : ICepService
    {
        private HttpClient _httpClient;
        public CepService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<CepResponseDto?> ConsultarCepAsync(string cep)
        {
            string cepLimpo = string.Concat(cep.Where(char.IsDigit));
            if (cepLimpo.Length == 8)
            {
                return await _httpClient.GetFromJsonAsync<CepResponseDto>($"https://viacep.com.br/ws/{cepLimpo}/json/");
            }
            else
            {
                return null;
            }
        }
    }
}