# CepApi

API em **ASP.NET Core (.NET 8)** para consulta de endereços a partir do CEP, integrando com o serviço [ViaCEP](https://viacep.com.br/) através de um `HttpClient` tipado (`IViaCepService` / `ViaCepService`).

## Tecnologias

- .NET 8 (`Microsoft.NET.Sdk.Web`)
- ASP.NET Core Web API (Controllers)
- Swagger / OpenAPI (`Swashbuckle.AspNetCore`) para documentação e testes interativos
- `HttpClientFactory` para consumir a API externa do ViaCEP
- `System.Text.Json` com conversor customizado (`FlexibleBooleanConverter`) para lidar com inconsistências no campo `erro` retornado pelo ViaCEP (às vezes vem como booleano, às vezes como string)

## Pré-requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) instalado
- Uma IDE ou editor de sua preferência (Visual Studio, Rider ou VS Code com a extensão C#)

## Como rodar

1. Clone o repositório e acesse a pasta do projeto:
   \`\`\`bash
   git clone <url-do-repositorio>
   cd CepApi
   \`\`\`

2. Restaure as dependências:
   \`\`\`bash
   dotnet restore
   \`\`\`

3. Execute a aplicação:
   \`\`\`bash
   dotnet run
   \`\`\`

4. A API sobe nos seguintes endereços (definidos em \`launchSettings.json\`):
   - HTTP: \`http://localhost:5259\`
   - HTTPS: \`https://localhost:7133\`

   O navegador abre automaticamente o Swagger UI em \`/swagger\`, onde é possível testar o endpoint interativamente.

## Endpoint

### Consultar endereço por CEP

\`\`\`
GET /api/address/{cep}
\`\`\`

O \`{cep}\` pode ser enviado com ou sem formatação (\`01001000\` ou \`01001-000\`) — traços e espaços são removidos automaticamente antes da validação.

**Exemplo de requisição:**
\`\`\`
GET http://localhost:5259/api/address/01001000
\`\`\`

**Resposta de sucesso — 200 OK:**
\`\`\`json
{
  "cep": "01001-000",
  "logradouro": "Praça da Sé",
  "bairro": "Sé",
  "cidade": "São Paulo",
  "estado": "SP"
}
\`\`\`

**Resposta de erro — 400 Bad Request** (CEP fora do formato esperado, ou seja, diferente de 8 dígitos numéricos):
\`\`\`json
{
  "mensagem": "CEP inválido. Informe um CEP com 8 dígitos numéricos."
}
\`\`\`

**Resposta de erro — 404 Not Found** (CEP no formato certo, mas inexistente na base do ViaCEP):
\`\`\`json
{
  "mensagem": "CEP não encontrado, favor colocar um CEP válido!"
}
\`\`\`

### Testando pelo arquivo \`.http\`

O projeto inclui \`CepApi.http\`, que pode ser executado diretamente no VS Code (extensão REST Client) ou no Visual Studio:

\`\`\`http
@CepApi_HostAddress = http://localhost:5259

GET {{CepApi_HostAddress}}/api/address/01001000
Accept: application/json
\`\`\`

## Configuração

As configurações da aplicação ficam em:

- \`appsettings.json\` — configurações padrão (produção)
- \`appsettings.Development.json\` — configurações usadas em ambiente de desenvolvimento

Nenhuma variável de ambiente ou chave de API é necessária, já que o ViaCEP é um serviço público e gratuito.

## Estrutura do projeto

\`\`\`
CepApi/
├── Program.cs                        # Configuração e inicialização da aplicação
├── Controllers/
│   └── AddressController.cs          # Endpoint GET /api/address/{cep} com validação de CEP
├── Services/
│   ├── IViaCepService.cs             # Contrato do serviço de consulta de CEP
│   ├── ViaCepService.cs              # Implementação: consome a API pública do ViaCEP
│   └── CepNaoEncontradoException.cs  # Exceção customizada para CEP não encontrado
├── Models/
│   ├── ViaCepResponse.cs             # DTO que espelha o retorno bruto do ViaCEP
│   ├── AddressResponse.cs            # DTO retornado pela API (endereço já tratado)
│   └── FlexibleBooleanConverter.cs   # Converter para lidar com o campo "erro" do ViaCEP
├── appsettings.json
├── appsettings.Development.json
├── CepApi.http                       # Requisições de exemplo para testar a API
└── CepApi.csproj
\`\`\`

## Tratamento de erros

- CEP em formato inválido → \`400 Bad Request\`
- CEP válido mas não encontrado no ViaCEP → \`404 Not Found\`
- Qualquer outro erro inesperado (ex: falha de rede ao chamar o ViaCEP) também retorna \`404 Not Found\`, como uma rede de segurança, evitando expor detalhes internos da aplicação.

## Licença

Projeto de estudo/demonstração, livre para uso e modificação.
