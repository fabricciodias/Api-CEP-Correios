using System.Text.Json;
using CepApi.Models;

namespace CepApi.Services
{
    public class ViaCepService : IViaCepService
    {
        private readonly HttpClient _httpClient;

        public ViaCepService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<AddressResponse?> GetAddressAsync(string cep)
        {
            var url = $"https://viacep.com.br/ws/{cep}/json/";

            HttpResponseMessage response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                throw new CepNaoEncontradoException("XXXXXXX");
            }

            string json = await response.Content.ReadAsStringAsync();

            var viaCepData = JsonSerializer.Deserialize<ViaCepResponse>(json);

            if (viaCepData is null || viaCepData.Erro)
            {
                throw new CepNaoEncontradoException("CEP não encontrado, favor colocar um CEP válido!");
            }

            return new AddressResponse
            {
                Cep = viaCepData.Cep ?? string.Empty,
                Logradouro = viaCepData.Logradouro ?? string.Empty,
                Bairro = viaCepData.Bairro ?? string.Empty,
                Cidade = viaCepData.Localidade ?? string.Empty,
                Estado = viaCepData.Uf ?? string.Empty
            };
        }
    }
}