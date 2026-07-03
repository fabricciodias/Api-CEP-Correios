using System.Text.RegularExpressions;
using CepApi.Models;
using CepApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace CepApi.Controllers
{
    [ApiController]
    [Route("api/address")]
    public class AddressController : ControllerBase
    {
        private readonly IViaCepService _viaCepService;

        public AddressController(IViaCepService viaCepService)
        {
            _viaCepService = viaCepService;
        }

        [HttpGet("{cep}")]
        public async Task<ActionResult<AddressResponse>> GetByCep(string cep)
        {
            string cepLimpo = cep.Replace("-", "").Replace(" ", "");

            bool cepValido = Regex.IsMatch(cepLimpo, @"^\d{8}$");

            if (!cepValido)
            {
                return BadRequest(new { mensagem = "CEP inválido. Informe um CEP com 8 dígitos numéricos." });
            }

            try
            {
                AddressResponse? endereco = await _viaCepService.GetAddressAsync(cepLimpo);
                return Ok(endereco);
            }
            catch (CepNaoEncontradoException)
            {
                // CEP no formato certo, mas que não existe na base do ViaCEP.
                return NotFound(new { mensagem = "CEP não encontrado, favor colocar um CEP válido!" });
            }
            catch (Exception)
            {
                // Rede de segurança: qualquer outro erro inesperado                
                return NotFound(new { mensagem = "CEP não encontrado, favor colocar um CEP válido!" });
            }
        }
    }
}