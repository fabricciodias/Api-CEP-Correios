namespace CepApi.Services
{
    // Exceção customizada para representar "CEP não encontrado".
    public class CepNaoEncontradoException : Exception
    {
        public CepNaoEncontradoException(string message) : base(message)
        {
        }
    }
}