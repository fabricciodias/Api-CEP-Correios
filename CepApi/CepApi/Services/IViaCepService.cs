using CepApi.Models;

namespace CepApi.Services
{
    public interface IViaCepService
    {
        Task<AddressResponse?> GetAddressAsync(string cep);
    }
}