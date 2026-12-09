# ACBrAPI.Sdk.Api.NfseApi

Todas as URIs relativas a *https://prod.acbr.api.br*

| Método | Endpoint | Descrição |
|--------|--------------|-------------|
| [**BaixarPdfNfse**](NfseApi.md#baixarpdfnfse) | **GET** /nfse/{id}/pdf | Baixar PDF do DANFSE |
| [**BaixarXmlCancelamentoNfse**](NfseApi.md#baixarxmlcancelamentonfse) | **GET** /nfse/{id}/cancelamento/xml | Baixar XML do evento de cancelamento |
| [**BaixarXmlDps**](NfseApi.md#baixarxmldps) | **GET** /nfse/{id}/xml/dps | Baixar XML da DPS |
| [**BaixarXmlNfse**](NfseApi.md#baixarxmlnfse) | **GET** /nfse/{id}/xml | Baixar XML da NFS-e processada |
| [**CancelarNfse**](NfseApi.md#cancelarnfse) | **POST** /nfse/{id}/cancelamento | Cancelar uma NFS-e autorizada |
| [**CidadesAtendidas**](NfseApi.md#cidadesatendidas) | **GET** /nfse/cidades | Cidades atendidas |
| [**ConsultarCancelamentoNfse**](NfseApi.md#consultarcancelamentonfse) | **GET** /nfse/{id}/cancelamento | Consultar o cancelamento da NFS-e |
| [**ConsultarLoteNfse**](NfseApi.md#consultarlotenfse) | **GET** /nfse/lotes/{id} | Consultar lote de NFS-e |
| [**ConsultarMetadados**](NfseApi.md#consultarmetadados) | **GET** /nfse/cidades/{codigo_ibge} | Consultar metadados |
| [**ConsultarNfse**](NfseApi.md#consultarnfse) | **GET** /nfse/{id} | Consultar NFS-e |
| [**EmitirLoteNfseDps**](NfseApi.md#emitirlotenfsedps) | **POST** /nfse/dps/lotes | Emitir lote de NFS-e |
| [**EmitirNfseDps**](NfseApi.md#emitirnfsedps) | **POST** /nfse/dps | Emitir NFS-e |
| [**EnviarEmailNfse**](NfseApi.md#enviaremailnfse) | **POST** /nfse/{id}/email | Enviar e-mail |
| [**ListarEventosNfse**](NfseApi.md#listareventosnfse) | **GET** /nfse/{id}/eventos | Listar eventos da NFS-e |
| [**ListarLotesNfse**](NfseApi.md#listarlotesnfse) | **GET** /nfse/lotes | Listar lotes de NFS-e |
| [**ListarNfse**](NfseApi.md#listarnfse) | **GET** /nfse | Listar NFS-e |
| [**SincronizarNfse**](NfseApi.md#sincronizarnfse) | **POST** /nfse/{id}/sincronizar | Sincroniza dados na NFS-e a partir da Prefeitura |
| [**SolicitarAnaliseFiscalCancelamentoNfse**](NfseApi.md#solicitaranalisefiscalcancelamentonfse) | **POST** /nfse/{id}/cancelamento/analise-fiscal | Solicitar análise fiscal para cancelamento da NFS-e |

<a name="baixarpdfnfse"></a>
# **BaixarPdfNfse**
> FileParameter BaixarPdfNfse (string id, bool? logotipo = null, string mensagemRodape = null)

Baixar PDF do DANFSE

**Informações adicionais**:  - Consumo: Primeira requisição isenta, posteriores 0,1 unidade por requisição.

### Exemplo
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using ACBrAPI.Sdk.Api;
using ACBrAPI.Sdk.Client;
using ACBrAPI.Sdk.Model;

namespace Example
{
    public class BaixarPdfNfseExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://prod.acbr.api.br";
            // Configure OAuth2 access token for authorization: oauth2
            config.AccessToken = "YOUR_ACCESS_TOKEN";

            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new NfseApi(httpClient, config, httpClientHandler);
            var id = "id_example";  // string | ID único da NFS-e gerado pela API.
            var logotipo = false;  // bool? | Imprime o documento com logotipo, desde que esteja cadastrado na empresa. (optional)  (default to false)
            var mensagemRodape = "mensagemRodape_example";  // string | Imprime mensagem no rodapé do documento.    O caractere `|` (pipe) poderá ser utilizado para definir a quantidade e o alinhamento das mensagens.    **Exemplos de Uso:**  * `\"esquerda\"`  * `\"esquerda|centro\"`  * `\"esquerda|centro|direita\"`  * `\"|centro\"`, `\"|centro|\"`  * `\"|centro|direita\"`  * `\"||direita\"`  * `\"esquerda||direita\"`    Default: `\"\"` (optional) 

            try
            {
                // Baixar PDF do DANFSE
                FileParameter result = apiInstance.BaixarPdfNfse(id, logotipo, mensagemRodape);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling NfseApi.BaixarPdfNfse: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Usando a variante BaixarPdfNfseWithHttpInfo
Esses métodos retornam um objeto ApiResponse que contêm os dados da resposta, o código de status e os headers HTTP.

```csharp
try
{
    // Baixar PDF do DANFSE
    ApiResponse<FileParameter> response = apiInstance.BaixarPdfNfseWithHttpInfo(id, logotipo, mensagemRodape);
    Debug.Write("Código de status: " + response.StatusCode);
    Debug.Write("Headers da resposta: " + response.Headers);
    Debug.Write("Conteúdo da resposta: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exceção ao chamar NfseApi.BaixarPdfNfseWithHttpInfo: " + e.Message);
    Debug.Print("Código de status: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parâmetros

| Nome | Tipo | Descrição | Comentários |
|------|------|-------------|-------|
| **id** | **string** | ID único da NFS-e gerado pela API. |  |
| **logotipo** | **bool?** | Imprime o documento com logotipo, desde que esteja cadastrado na empresa. | [optional] [default to false] |
| **mensagemRodape** | **string** | Imprime mensagem no rodapé do documento.    O caractere &#x60;|&#x60; (pipe) poderá ser utilizado para definir a quantidade e o alinhamento das mensagens.    **Exemplos de Uso:**  * &#x60;\&quot;esquerda\&quot;&#x60;  * &#x60;\&quot;esquerda|centro\&quot;&#x60;  * &#x60;\&quot;esquerda|centro|direita\&quot;&#x60;  * &#x60;\&quot;|centro\&quot;&#x60;, &#x60;\&quot;|centro|\&quot;&#x60;  * &#x60;\&quot;|centro|direita\&quot;&#x60;  * &#x60;\&quot;||direita\&quot;&#x60;  * &#x60;\&quot;esquerda||direita\&quot;&#x60;    Default: &#x60;\&quot;\&quot;&#x60; | [optional]  |

### Tipo de retorno

[**FileParameter**](FileParameter.md)

### Autorização

[oauth2](../README.md#oauth2)

### Headers da requisição HTTP

 - **Content-Type**: Não especificado
 - **Accept**: */*


### Detalhes da resposta HTTP
| Código status | Descrição | Headers da resposta |
|-------------|-------------|------------------|
| **200** | Successful response |  -  |

[[Voltar ao topo]](#) [[Voltar à listagem da API]](../README.md#documentation-for-api-endpoints) [[Voltar à lista de DTOs]](../README.md#documentation-for-models) [[Voltar ao README]](../README.md)

<a name="baixarxmlcancelamentonfse"></a>
# **BaixarXmlCancelamentoNfse**
> FileParameter BaixarXmlCancelamentoNfse (string id)

Baixar XML do evento de cancelamento

**Informações adicionais**:  - Consumo: Primeira requisição isenta, posteriores 1 unidade por requisição.

### Exemplo
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using ACBrAPI.Sdk.Api;
using ACBrAPI.Sdk.Client;
using ACBrAPI.Sdk.Model;

namespace Example
{
    public class BaixarXmlCancelamentoNfseExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://prod.acbr.api.br";
            // Configure OAuth2 access token for authorization: oauth2
            config.AccessToken = "YOUR_ACCESS_TOKEN";

            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new NfseApi(httpClient, config, httpClientHandler);
            var id = "id_example";  // string | ID único da NFS-e gerado pela API.

            try
            {
                // Baixar XML do evento de cancelamento
                FileParameter result = apiInstance.BaixarXmlCancelamentoNfse(id);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling NfseApi.BaixarXmlCancelamentoNfse: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Usando a variante BaixarXmlCancelamentoNfseWithHttpInfo
Esses métodos retornam um objeto ApiResponse que contêm os dados da resposta, o código de status e os headers HTTP.

```csharp
try
{
    // Baixar XML do evento de cancelamento
    ApiResponse<FileParameter> response = apiInstance.BaixarXmlCancelamentoNfseWithHttpInfo(id);
    Debug.Write("Código de status: " + response.StatusCode);
    Debug.Write("Headers da resposta: " + response.Headers);
    Debug.Write("Conteúdo da resposta: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exceção ao chamar NfseApi.BaixarXmlCancelamentoNfseWithHttpInfo: " + e.Message);
    Debug.Print("Código de status: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parâmetros

| Nome | Tipo | Descrição | Comentários |
|------|------|-------------|-------|
| **id** | **string** | ID único da NFS-e gerado pela API. |  |

### Tipo de retorno

[**FileParameter**](FileParameter.md)

### Autorização

[oauth2](../README.md#oauth2)

### Headers da requisição HTTP

 - **Content-Type**: Não especificado
 - **Accept**: */*


### Detalhes da resposta HTTP
| Código status | Descrição | Headers da resposta |
|-------------|-------------|------------------|
| **200** | Successful response |  -  |

[[Voltar ao topo]](#) [[Voltar à listagem da API]](../README.md#documentation-for-api-endpoints) [[Voltar à lista de DTOs]](../README.md#documentation-for-models) [[Voltar ao README]](../README.md)

<a name="baixarxmldps"></a>
# **BaixarXmlDps**
> FileParameter BaixarXmlDps (string id)

Baixar XML da DPS

**Informações adicionais**:  - Consumo: Primeira requisição isenta, posteriores 1 unidade por requisição.

### Exemplo
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using ACBrAPI.Sdk.Api;
using ACBrAPI.Sdk.Client;
using ACBrAPI.Sdk.Model;

namespace Example
{
    public class BaixarXmlDpsExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://prod.acbr.api.br";
            // Configure OAuth2 access token for authorization: oauth2
            config.AccessToken = "YOUR_ACCESS_TOKEN";

            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new NfseApi(httpClient, config, httpClientHandler);
            var id = "id_example";  // string | ID único da NFS-e gerado pela API.

            try
            {
                // Baixar XML da DPS
                FileParameter result = apiInstance.BaixarXmlDps(id);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling NfseApi.BaixarXmlDps: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Usando a variante BaixarXmlDpsWithHttpInfo
Esses métodos retornam um objeto ApiResponse que contêm os dados da resposta, o código de status e os headers HTTP.

```csharp
try
{
    // Baixar XML da DPS
    ApiResponse<FileParameter> response = apiInstance.BaixarXmlDpsWithHttpInfo(id);
    Debug.Write("Código de status: " + response.StatusCode);
    Debug.Write("Headers da resposta: " + response.Headers);
    Debug.Write("Conteúdo da resposta: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exceção ao chamar NfseApi.BaixarXmlDpsWithHttpInfo: " + e.Message);
    Debug.Print("Código de status: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parâmetros

| Nome | Tipo | Descrição | Comentários |
|------|------|-------------|-------|
| **id** | **string** | ID único da NFS-e gerado pela API. |  |

### Tipo de retorno

[**FileParameter**](FileParameter.md)

### Autorização

[oauth2](../README.md#oauth2)

### Headers da requisição HTTP

 - **Content-Type**: Não especificado
 - **Accept**: */*


### Detalhes da resposta HTTP
| Código status | Descrição | Headers da resposta |
|-------------|-------------|------------------|
| **200** | Successful response |  -  |

[[Voltar ao topo]](#) [[Voltar à listagem da API]](../README.md#documentation-for-api-endpoints) [[Voltar à lista de DTOs]](../README.md#documentation-for-models) [[Voltar ao README]](../README.md)

<a name="baixarxmlnfse"></a>
# **BaixarXmlNfse**
> FileParameter BaixarXmlNfse (string id)

Baixar XML da NFS-e processada

**Informações adicionais**:  - Consumo: Primeira requisição isenta, posteriores 1 unidade por requisição.

### Exemplo
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using ACBrAPI.Sdk.Api;
using ACBrAPI.Sdk.Client;
using ACBrAPI.Sdk.Model;

namespace Example
{
    public class BaixarXmlNfseExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://prod.acbr.api.br";
            // Configure OAuth2 access token for authorization: oauth2
            config.AccessToken = "YOUR_ACCESS_TOKEN";

            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new NfseApi(httpClient, config, httpClientHandler);
            var id = "id_example";  // string | ID único da NFS-e gerado pela API.

            try
            {
                // Baixar XML da NFS-e processada
                FileParameter result = apiInstance.BaixarXmlNfse(id);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling NfseApi.BaixarXmlNfse: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Usando a variante BaixarXmlNfseWithHttpInfo
Esses métodos retornam um objeto ApiResponse que contêm os dados da resposta, o código de status e os headers HTTP.

```csharp
try
{
    // Baixar XML da NFS-e processada
    ApiResponse<FileParameter> response = apiInstance.BaixarXmlNfseWithHttpInfo(id);
    Debug.Write("Código de status: " + response.StatusCode);
    Debug.Write("Headers da resposta: " + response.Headers);
    Debug.Write("Conteúdo da resposta: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exceção ao chamar NfseApi.BaixarXmlNfseWithHttpInfo: " + e.Message);
    Debug.Print("Código de status: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parâmetros

| Nome | Tipo | Descrição | Comentários |
|------|------|-------------|-------|
| **id** | **string** | ID único da NFS-e gerado pela API. |  |

### Tipo de retorno

[**FileParameter**](FileParameter.md)

### Autorização

[oauth2](../README.md#oauth2)

### Headers da requisição HTTP

 - **Content-Type**: Não especificado
 - **Accept**: */*


### Detalhes da resposta HTTP
| Código status | Descrição | Headers da resposta |
|-------------|-------------|------------------|
| **200** | Successful response |  -  |

[[Voltar ao topo]](#) [[Voltar à listagem da API]](../README.md#documentation-for-api-endpoints) [[Voltar à lista de DTOs]](../README.md#documentation-for-models) [[Voltar ao README]](../README.md)

<a name="cancelarnfse"></a>
# **CancelarNfse**
> NfseCancelamento CancelarNfse (string id, NfsePedidoCancelamento body = null)

Cancelar uma NFS-e autorizada

**Informações adicionais**:  - Consumo: 1 unidade por requisição.

### Exemplo
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using ACBrAPI.Sdk.Api;
using ACBrAPI.Sdk.Client;
using ACBrAPI.Sdk.Model;

namespace Example
{
    public class CancelarNfseExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://prod.acbr.api.br";
            // Configure OAuth2 access token for authorization: oauth2
            config.AccessToken = "YOUR_ACCESS_TOKEN";

            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new NfseApi(httpClient, config, httpClientHandler);
            var id = "id_example";  // string | ID único da NFS-e gerado pela API.
            var body = new NfsePedidoCancelamento(); // NfsePedidoCancelamento |  (optional) 

            try
            {
                // Cancelar uma NFS-e autorizada
                NfseCancelamento result = apiInstance.CancelarNfse(id, body);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling NfseApi.CancelarNfse: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Usando a variante CancelarNfseWithHttpInfo
Esses métodos retornam um objeto ApiResponse que contêm os dados da resposta, o código de status e os headers HTTP.

```csharp
try
{
    // Cancelar uma NFS-e autorizada
    ApiResponse<NfseCancelamento> response = apiInstance.CancelarNfseWithHttpInfo(id, body);
    Debug.Write("Código de status: " + response.StatusCode);
    Debug.Write("Headers da resposta: " + response.Headers);
    Debug.Write("Conteúdo da resposta: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exceção ao chamar NfseApi.CancelarNfseWithHttpInfo: " + e.Message);
    Debug.Print("Código de status: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parâmetros

| Nome | Tipo | Descrição | Comentários |
|------|------|-------------|-------|
| **id** | **string** | ID único da NFS-e gerado pela API. |  |
| **body** | [**NfsePedidoCancelamento**](NfsePedidoCancelamento.md) |  | [optional]  |

### Tipo de retorno

[**NfseCancelamento**](NfseCancelamento.md)

### Autorização

[oauth2](../README.md#oauth2)

### Headers da requisição HTTP

 - **Content-Type**: application/json
 - **Accept**: application/json


### Detalhes da resposta HTTP
| Código status | Descrição | Headers da resposta |
|-------------|-------------|------------------|
| **200** | Successful response |  -  |

[[Voltar ao topo]](#) [[Voltar à listagem da API]](../README.md#documentation-for-api-endpoints) [[Voltar à lista de DTOs]](../README.md#documentation-for-models) [[Voltar ao README]](../README.md)

<a name="cidadesatendidas"></a>
# **CidadesAtendidas**
> NfseCidadesAtendidas CidadesAtendidas ()

Cidades atendidas

Fornece uma relação completa de todos os municípios atendidos pela API.

### Exemplo
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using ACBrAPI.Sdk.Api;
using ACBrAPI.Sdk.Client;
using ACBrAPI.Sdk.Model;

namespace Example
{
    public class CidadesAtendidasExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://prod.acbr.api.br";
            // Configure OAuth2 access token for authorization: oauth2
            config.AccessToken = "YOUR_ACCESS_TOKEN";

            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new NfseApi(httpClient, config, httpClientHandler);

            try
            {
                // Cidades atendidas
                NfseCidadesAtendidas result = apiInstance.CidadesAtendidas();
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling NfseApi.CidadesAtendidas: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Usando a variante CidadesAtendidasWithHttpInfo
Esses métodos retornam um objeto ApiResponse que contêm os dados da resposta, o código de status e os headers HTTP.

```csharp
try
{
    // Cidades atendidas
    ApiResponse<NfseCidadesAtendidas> response = apiInstance.CidadesAtendidasWithHttpInfo();
    Debug.Write("Código de status: " + response.StatusCode);
    Debug.Write("Headers da resposta: " + response.Headers);
    Debug.Write("Conteúdo da resposta: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exceção ao chamar NfseApi.CidadesAtendidasWithHttpInfo: " + e.Message);
    Debug.Print("Código de status: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parâmetros
Este endpoint não recebe nenhum parâmetro.
### Tipo de retorno

[**NfseCidadesAtendidas**](NfseCidadesAtendidas.md)

### Autorização

[oauth2](../README.md#oauth2)

### Headers da requisição HTTP

 - **Content-Type**: Não especificado
 - **Accept**: application/json


### Detalhes da resposta HTTP
| Código status | Descrição | Headers da resposta |
|-------------|-------------|------------------|
| **200** | Successful response |  -  |

[[Voltar ao topo]](#) [[Voltar à listagem da API]](../README.md#documentation-for-api-endpoints) [[Voltar à lista de DTOs]](../README.md#documentation-for-models) [[Voltar ao README]](../README.md)

<a name="consultarcancelamentonfse"></a>
# **ConsultarCancelamentoNfse**
> NfseCancelamento ConsultarCancelamentoNfse (string id)

Consultar o cancelamento da NFS-e

### Exemplo
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using ACBrAPI.Sdk.Api;
using ACBrAPI.Sdk.Client;
using ACBrAPI.Sdk.Model;

namespace Example
{
    public class ConsultarCancelamentoNfseExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://prod.acbr.api.br";
            // Configure OAuth2 access token for authorization: oauth2
            config.AccessToken = "YOUR_ACCESS_TOKEN";

            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new NfseApi(httpClient, config, httpClientHandler);
            var id = "id_example";  // string | ID único da NFS-e gerado pela API.

            try
            {
                // Consultar o cancelamento da NFS-e
                NfseCancelamento result = apiInstance.ConsultarCancelamentoNfse(id);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling NfseApi.ConsultarCancelamentoNfse: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Usando a variante ConsultarCancelamentoNfseWithHttpInfo
Esses métodos retornam um objeto ApiResponse que contêm os dados da resposta, o código de status e os headers HTTP.

```csharp
try
{
    // Consultar o cancelamento da NFS-e
    ApiResponse<NfseCancelamento> response = apiInstance.ConsultarCancelamentoNfseWithHttpInfo(id);
    Debug.Write("Código de status: " + response.StatusCode);
    Debug.Write("Headers da resposta: " + response.Headers);
    Debug.Write("Conteúdo da resposta: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exceção ao chamar NfseApi.ConsultarCancelamentoNfseWithHttpInfo: " + e.Message);
    Debug.Print("Código de status: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parâmetros

| Nome | Tipo | Descrição | Comentários |
|------|------|-------------|-------|
| **id** | **string** | ID único da NFS-e gerado pela API. |  |

### Tipo de retorno

[**NfseCancelamento**](NfseCancelamento.md)

### Autorização

[oauth2](../README.md#oauth2)

### Headers da requisição HTTP

 - **Content-Type**: Não especificado
 - **Accept**: application/json


### Detalhes da resposta HTTP
| Código status | Descrição | Headers da resposta |
|-------------|-------------|------------------|
| **200** | Successful response |  -  |

[[Voltar ao topo]](#) [[Voltar à listagem da API]](../README.md#documentation-for-api-endpoints) [[Voltar à lista de DTOs]](../README.md#documentation-for-models) [[Voltar ao README]](../README.md)

<a name="consultarlotenfse"></a>
# **ConsultarLoteNfse**
> RpsLote ConsultarLoteNfse (string id)

Consultar lote de NFS-e

Consulta os detalhes de um lote já existente. Forneça o ID único obtido de uma requisição de emissão ou de listagem de lotes e a API irá retornar as informações do lote correspondente.

### Exemplo
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using ACBrAPI.Sdk.Api;
using ACBrAPI.Sdk.Client;
using ACBrAPI.Sdk.Model;

namespace Example
{
    public class ConsultarLoteNfseExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://prod.acbr.api.br";
            // Configure OAuth2 access token for authorization: oauth2
            config.AccessToken = "YOUR_ACCESS_TOKEN";

            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new NfseApi(httpClient, config, httpClientHandler);
            var id = "id_example";  // string | ID único do lote gerado pela API.

            try
            {
                // Consultar lote de NFS-e
                RpsLote result = apiInstance.ConsultarLoteNfse(id);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling NfseApi.ConsultarLoteNfse: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Usando a variante ConsultarLoteNfseWithHttpInfo
Esses métodos retornam um objeto ApiResponse que contêm os dados da resposta, o código de status e os headers HTTP.

```csharp
try
{
    // Consultar lote de NFS-e
    ApiResponse<RpsLote> response = apiInstance.ConsultarLoteNfseWithHttpInfo(id);
    Debug.Write("Código de status: " + response.StatusCode);
    Debug.Write("Headers da resposta: " + response.Headers);
    Debug.Write("Conteúdo da resposta: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exceção ao chamar NfseApi.ConsultarLoteNfseWithHttpInfo: " + e.Message);
    Debug.Print("Código de status: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parâmetros

| Nome | Tipo | Descrição | Comentários |
|------|------|-------------|-------|
| **id** | **string** | ID único do lote gerado pela API. |  |

### Tipo de retorno

[**RpsLote**](RpsLote.md)

### Autorização

[oauth2](../README.md#oauth2)

### Headers da requisição HTTP

 - **Content-Type**: Não especificado
 - **Accept**: application/json


### Detalhes da resposta HTTP
| Código status | Descrição | Headers da resposta |
|-------------|-------------|------------------|
| **200** | Successful response |  -  |

[[Voltar ao topo]](#) [[Voltar à listagem da API]](../README.md#documentation-for-api-endpoints) [[Voltar à lista de DTOs]](../README.md#documentation-for-models) [[Voltar ao README]](../README.md)

<a name="consultarmetadados"></a>
# **ConsultarMetadados**
> NfseCidadeMetadados ConsultarMetadados (string codigoIbge)

Consultar metadados

Consulta a disponibilidade de emissão e alguns metadados de um município.

### Exemplo
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using ACBrAPI.Sdk.Api;
using ACBrAPI.Sdk.Client;
using ACBrAPI.Sdk.Model;

namespace Example
{
    public class ConsultarMetadadosExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://prod.acbr.api.br";
            // Configure OAuth2 access token for authorization: oauth2
            config.AccessToken = "YOUR_ACCESS_TOKEN";

            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new NfseApi(httpClient, config, httpClientHandler);
            var codigoIbge = "codigoIbge_example";  // string | Código IBGE do município.

            try
            {
                // Consultar metadados
                NfseCidadeMetadados result = apiInstance.ConsultarMetadados(codigoIbge);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling NfseApi.ConsultarMetadados: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Usando a variante ConsultarMetadadosWithHttpInfo
Esses métodos retornam um objeto ApiResponse que contêm os dados da resposta, o código de status e os headers HTTP.

```csharp
try
{
    // Consultar metadados
    ApiResponse<NfseCidadeMetadados> response = apiInstance.ConsultarMetadadosWithHttpInfo(codigoIbge);
    Debug.Write("Código de status: " + response.StatusCode);
    Debug.Write("Headers da resposta: " + response.Headers);
    Debug.Write("Conteúdo da resposta: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exceção ao chamar NfseApi.ConsultarMetadadosWithHttpInfo: " + e.Message);
    Debug.Print("Código de status: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parâmetros

| Nome | Tipo | Descrição | Comentários |
|------|------|-------------|-------|
| **codigoIbge** | **string** | Código IBGE do município. |  |

### Tipo de retorno

[**NfseCidadeMetadados**](NfseCidadeMetadados.md)

### Autorização

[oauth2](../README.md#oauth2)

### Headers da requisição HTTP

 - **Content-Type**: Não especificado
 - **Accept**: application/json


### Detalhes da resposta HTTP
| Código status | Descrição | Headers da resposta |
|-------------|-------------|------------------|
| **200** | Successful response |  -  |

[[Voltar ao topo]](#) [[Voltar à listagem da API]](../README.md#documentation-for-api-endpoints) [[Voltar à lista de DTOs]](../README.md#documentation-for-models) [[Voltar ao README]](../README.md)

<a name="consultarnfse"></a>
# **ConsultarNfse**
> Nfse ConsultarNfse (string id)

Consultar NFS-e

Consulta os detalhes de uma NFS-e já existente. Forneça o ID único obtido de uma requisição de criação ou de listagem de notas e a API irá retornar as informações da nota correspondente.

### Exemplo
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using ACBrAPI.Sdk.Api;
using ACBrAPI.Sdk.Client;
using ACBrAPI.Sdk.Model;

namespace Example
{
    public class ConsultarNfseExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://prod.acbr.api.br";
            // Configure OAuth2 access token for authorization: oauth2
            config.AccessToken = "YOUR_ACCESS_TOKEN";

            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new NfseApi(httpClient, config, httpClientHandler);
            var id = "id_example";  // string | ID único da NFS-e gerado pela API.

            try
            {
                // Consultar NFS-e
                Nfse result = apiInstance.ConsultarNfse(id);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling NfseApi.ConsultarNfse: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Usando a variante ConsultarNfseWithHttpInfo
Esses métodos retornam um objeto ApiResponse que contêm os dados da resposta, o código de status e os headers HTTP.

```csharp
try
{
    // Consultar NFS-e
    ApiResponse<Nfse> response = apiInstance.ConsultarNfseWithHttpInfo(id);
    Debug.Write("Código de status: " + response.StatusCode);
    Debug.Write("Headers da resposta: " + response.Headers);
    Debug.Write("Conteúdo da resposta: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exceção ao chamar NfseApi.ConsultarNfseWithHttpInfo: " + e.Message);
    Debug.Print("Código de status: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parâmetros

| Nome | Tipo | Descrição | Comentários |
|------|------|-------------|-------|
| **id** | **string** | ID único da NFS-e gerado pela API. |  |

### Tipo de retorno

[**Nfse**](Nfse.md)

### Autorização

[oauth2](../README.md#oauth2)

### Headers da requisição HTTP

 - **Content-Type**: Não especificado
 - **Accept**: application/json


### Detalhes da resposta HTTP
| Código status | Descrição | Headers da resposta |
|-------------|-------------|------------------|
| **200** | Successful response |  -  |

[[Voltar ao topo]](#) [[Voltar à listagem da API]](../README.md#documentation-for-api-endpoints) [[Voltar à lista de DTOs]](../README.md#documentation-for-models) [[Voltar ao README]](../README.md)

<a name="emitirlotenfsedps"></a>
# **EmitirLoteNfseDps**
> RpsLote EmitirLoteNfseDps (NfseLoteDpsPedidoEmissao body)

Emitir lote de NFS-e

**Informações adicionais**:  - Consumo: 1 unidade por NFS-e.

### Exemplo
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using ACBrAPI.Sdk.Api;
using ACBrAPI.Sdk.Client;
using ACBrAPI.Sdk.Model;

namespace Example
{
    public class EmitirLoteNfseDpsExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://prod.acbr.api.br";
            // Configure OAuth2 access token for authorization: oauth2
            config.AccessToken = "YOUR_ACCESS_TOKEN";

            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new NfseApi(httpClient, config, httpClientHandler);
            var body = new NfseLoteDpsPedidoEmissao(); // NfseLoteDpsPedidoEmissao | 

            try
            {
                // Emitir lote de NFS-e
                RpsLote result = apiInstance.EmitirLoteNfseDps(body);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling NfseApi.EmitirLoteNfseDps: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Usando a variante EmitirLoteNfseDpsWithHttpInfo
Esses métodos retornam um objeto ApiResponse que contêm os dados da resposta, o código de status e os headers HTTP.

```csharp
try
{
    // Emitir lote de NFS-e
    ApiResponse<RpsLote> response = apiInstance.EmitirLoteNfseDpsWithHttpInfo(body);
    Debug.Write("Código de status: " + response.StatusCode);
    Debug.Write("Headers da resposta: " + response.Headers);
    Debug.Write("Conteúdo da resposta: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exceção ao chamar NfseApi.EmitirLoteNfseDpsWithHttpInfo: " + e.Message);
    Debug.Print("Código de status: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parâmetros

| Nome | Tipo | Descrição | Comentários |
|------|------|-------------|-------|
| **body** | [**NfseLoteDpsPedidoEmissao**](NfseLoteDpsPedidoEmissao.md) |  |  |

### Tipo de retorno

[**RpsLote**](RpsLote.md)

### Autorização

[oauth2](../README.md#oauth2)

### Headers da requisição HTTP

 - **Content-Type**: application/json
 - **Accept**: application/json


### Detalhes da resposta HTTP
| Código status | Descrição | Headers da resposta |
|-------------|-------------|------------------|
| **200** | Successful response |  -  |

[[Voltar ao topo]](#) [[Voltar à listagem da API]](../README.md#documentation-for-api-endpoints) [[Voltar à lista de DTOs]](../README.md#documentation-for-models) [[Voltar ao README]](../README.md)

<a name="emitirnfsedps"></a>
# **EmitirNfseDps**
> Nfse EmitirNfseDps (NfseDpsPedidoEmissao body)

Emitir NFS-e

**Informações adicionais**:  - Consumo: 1 unidade por requisição.

### Exemplo
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using ACBrAPI.Sdk.Api;
using ACBrAPI.Sdk.Client;
using ACBrAPI.Sdk.Model;

namespace Example
{
    public class EmitirNfseDpsExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://prod.acbr.api.br";
            // Configure OAuth2 access token for authorization: oauth2
            config.AccessToken = "YOUR_ACCESS_TOKEN";

            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new NfseApi(httpClient, config, httpClientHandler);
            var body = new NfseDpsPedidoEmissao(); // NfseDpsPedidoEmissao | 

            try
            {
                // Emitir NFS-e
                Nfse result = apiInstance.EmitirNfseDps(body);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling NfseApi.EmitirNfseDps: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Usando a variante EmitirNfseDpsWithHttpInfo
Esses métodos retornam um objeto ApiResponse que contêm os dados da resposta, o código de status e os headers HTTP.

```csharp
try
{
    // Emitir NFS-e
    ApiResponse<Nfse> response = apiInstance.EmitirNfseDpsWithHttpInfo(body);
    Debug.Write("Código de status: " + response.StatusCode);
    Debug.Write("Headers da resposta: " + response.Headers);
    Debug.Write("Conteúdo da resposta: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exceção ao chamar NfseApi.EmitirNfseDpsWithHttpInfo: " + e.Message);
    Debug.Print("Código de status: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parâmetros

| Nome | Tipo | Descrição | Comentários |
|------|------|-------------|-------|
| **body** | [**NfseDpsPedidoEmissao**](NfseDpsPedidoEmissao.md) |  |  |

### Tipo de retorno

[**Nfse**](Nfse.md)

### Autorização

[oauth2](../README.md#oauth2)

### Headers da requisição HTTP

 - **Content-Type**: application/json
 - **Accept**: application/json


### Detalhes da resposta HTTP
| Código status | Descrição | Headers da resposta |
|-------------|-------------|------------------|
| **200** | Successful response |  -  |

[[Voltar ao topo]](#) [[Voltar à listagem da API]](../README.md#documentation-for-api-endpoints) [[Voltar à lista de DTOs]](../README.md#documentation-for-models) [[Voltar ao README]](../README.md)

<a name="enviaremailnfse"></a>
# **EnviarEmailNfse**
> EmailStatusResponse EnviarEmailNfse (string id, bool? logotipo = null, string mensagemRodape = null, DfePedidoEnvioEmail body = null)

Enviar e-mail

Envia o XML e PDF da nota via email.    **Informações adicionais**:  - Consumo: 1 unidade por requisição.

### Exemplo
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using ACBrAPI.Sdk.Api;
using ACBrAPI.Sdk.Client;
using ACBrAPI.Sdk.Model;

namespace Example
{
    public class EnviarEmailNfseExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://prod.acbr.api.br";
            // Configure OAuth2 access token for authorization: oauth2
            config.AccessToken = "YOUR_ACCESS_TOKEN";

            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new NfseApi(httpClient, config, httpClientHandler);
            var id = "id_example";  // string | ID único da NFS-e gerado pela API.
            var logotipo = false;  // bool? | Imprime o documento com logotipo, desde que esteja cadastrado na empresa. (optional)  (default to false)
            var mensagemRodape = "mensagemRodape_example";  // string | Imprime mensagem no rodapé do documento.    O caractere `|` (pipe) poderá ser utilizado para definir a quantidade e o alinhamento das mensagens.    **Exemplos de Uso:**  * `\"esquerda\"`  * `\"esquerda|centro\"`  * `\"esquerda|centro|direita\"`  * `\"|centro\"`, `\"|centro|\"`  * `\"|centro|direita\"`  * `\"||direita\"`  * `\"esquerda||direita\"`    Default: `\"\"` (optional) 
            var body = new DfePedidoEnvioEmail(); // DfePedidoEnvioEmail |  (optional) 

            try
            {
                // Enviar e-mail
                EmailStatusResponse result = apiInstance.EnviarEmailNfse(id, logotipo, mensagemRodape, body);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling NfseApi.EnviarEmailNfse: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Usando a variante EnviarEmailNfseWithHttpInfo
Esses métodos retornam um objeto ApiResponse que contêm os dados da resposta, o código de status e os headers HTTP.

```csharp
try
{
    // Enviar e-mail
    ApiResponse<EmailStatusResponse> response = apiInstance.EnviarEmailNfseWithHttpInfo(id, logotipo, mensagemRodape, body);
    Debug.Write("Código de status: " + response.StatusCode);
    Debug.Write("Headers da resposta: " + response.Headers);
    Debug.Write("Conteúdo da resposta: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exceção ao chamar NfseApi.EnviarEmailNfseWithHttpInfo: " + e.Message);
    Debug.Print("Código de status: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parâmetros

| Nome | Tipo | Descrição | Comentários |
|------|------|-------------|-------|
| **id** | **string** | ID único da NFS-e gerado pela API. |  |
| **logotipo** | **bool?** | Imprime o documento com logotipo, desde que esteja cadastrado na empresa. | [optional] [default to false] |
| **mensagemRodape** | **string** | Imprime mensagem no rodapé do documento.    O caractere &#x60;|&#x60; (pipe) poderá ser utilizado para definir a quantidade e o alinhamento das mensagens.    **Exemplos de Uso:**  * &#x60;\&quot;esquerda\&quot;&#x60;  * &#x60;\&quot;esquerda|centro\&quot;&#x60;  * &#x60;\&quot;esquerda|centro|direita\&quot;&#x60;  * &#x60;\&quot;|centro\&quot;&#x60;, &#x60;\&quot;|centro|\&quot;&#x60;  * &#x60;\&quot;|centro|direita\&quot;&#x60;  * &#x60;\&quot;||direita\&quot;&#x60;  * &#x60;\&quot;esquerda||direita\&quot;&#x60;    Default: &#x60;\&quot;\&quot;&#x60; | [optional]  |
| **body** | [**DfePedidoEnvioEmail**](DfePedidoEnvioEmail.md) |  | [optional]  |

### Tipo de retorno

[**EmailStatusResponse**](EmailStatusResponse.md)

### Autorização

[oauth2](../README.md#oauth2)

### Headers da requisição HTTP

 - **Content-Type**: application/json
 - **Accept**: application/json


### Detalhes da resposta HTTP
| Código status | Descrição | Headers da resposta |
|-------------|-------------|------------------|
| **200** | Successful response |  -  |

[[Voltar ao topo]](#) [[Voltar à listagem da API]](../README.md#documentation-for-api-endpoints) [[Voltar à lista de DTOs]](../README.md#documentation-for-models) [[Voltar ao README]](../README.md)

<a name="listareventosnfse"></a>
# **ListarEventosNfse**
> NfseEventoListagem ListarEventosNfse (string id)

Listar eventos da NFS-e

Consulta, no Sistema Nacional NFS-e, todos os eventos registrados para a  nota: os do emitente (como o cancelamento e a solicitação de análise  fiscal) e os de terceiros e do Fisco (substituição, deferimento ou  indeferimento da análise fiscal, manifestações, cancelamento ou bloqueio  por ofício).    Disponível apenas para a NFS-e Nacional (provedor `nacional`).    A consulta não altera a situação da nota na API; para isso, use a  [sincronização](#tag/Nfse/operation/SincronizarNfse).    **Informações adicionais**:  - Consumo: 1 unidade por requisição enviada ao Sistema Nacional NFS-e.

### Exemplo
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using ACBrAPI.Sdk.Api;
using ACBrAPI.Sdk.Client;
using ACBrAPI.Sdk.Model;

namespace Example
{
    public class ListarEventosNfseExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://prod.acbr.api.br";
            // Configure OAuth2 access token for authorization: oauth2
            config.AccessToken = "YOUR_ACCESS_TOKEN";

            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new NfseApi(httpClient, config, httpClientHandler);
            var id = "id_example";  // string | ID único da NFS-e gerado pela API.

            try
            {
                // Listar eventos da NFS-e
                NfseEventoListagem result = apiInstance.ListarEventosNfse(id);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling NfseApi.ListarEventosNfse: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Usando a variante ListarEventosNfseWithHttpInfo
Esses métodos retornam um objeto ApiResponse que contêm os dados da resposta, o código de status e os headers HTTP.

```csharp
try
{
    // Listar eventos da NFS-e
    ApiResponse<NfseEventoListagem> response = apiInstance.ListarEventosNfseWithHttpInfo(id);
    Debug.Write("Código de status: " + response.StatusCode);
    Debug.Write("Headers da resposta: " + response.Headers);
    Debug.Write("Conteúdo da resposta: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exceção ao chamar NfseApi.ListarEventosNfseWithHttpInfo: " + e.Message);
    Debug.Print("Código de status: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parâmetros

| Nome | Tipo | Descrição | Comentários |
|------|------|-------------|-------|
| **id** | **string** | ID único da NFS-e gerado pela API. |  |

### Tipo de retorno

[**NfseEventoListagem**](NfseEventoListagem.md)

### Autorização

[oauth2](../README.md#oauth2)

### Headers da requisição HTTP

 - **Content-Type**: Não especificado
 - **Accept**: application/json


### Detalhes da resposta HTTP
| Código status | Descrição | Headers da resposta |
|-------------|-------------|------------------|
| **200** | Successful response |  -  |

[[Voltar ao topo]](#) [[Voltar à listagem da API]](../README.md#documentation-for-api-endpoints) [[Voltar à lista de DTOs]](../README.md#documentation-for-models) [[Voltar ao README]](../README.md)

<a name="listarlotesnfse"></a>
# **ListarLotesNfse**
> RpsLoteListagem ListarLotesNfse (string cpfCnpj, string ambiente, int? top = null, int? skip = null, bool? inlinecount = null, string referencia = null)

Listar lotes de NFS-e

Retorna a lista dos lotes de acordo com os critérios de busca utilizados. Os lotes são retornados ordenados pela data da criação, com os mais recentes aparecendo primeiro.

### Exemplo
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using ACBrAPI.Sdk.Api;
using ACBrAPI.Sdk.Client;
using ACBrAPI.Sdk.Model;

namespace Example
{
    public class ListarLotesNfseExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://prod.acbr.api.br";
            // Configure OAuth2 access token for authorization: oauth2
            config.AccessToken = "YOUR_ACCESS_TOKEN";

            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new NfseApi(httpClient, config, httpClientHandler);
            var cpfCnpj = "cpfCnpj_example";  // string | Filtrar pelo CPF ou CNPJ do emitente.  Utilize o valor sem máscara.
            var ambiente = "ambiente_example";  // string | Identificação do Ambiente.    Valores aceitos: homologacao, producao
            var top = 10;  // int? | Limite no número de objetos a serem retornados pela API, entre 1 e 100. (optional)  (default to 10)
            var skip = 0;  // int? | Quantidade de objetos que serão ignorados antes da lista começar a ser retornada. (optional)  (default to 0)
            var inlinecount = false;  // bool? | Inclui no JSON de resposta, na propriedade `@count`, o número total de registros que o filtro retornaria, independente dos filtros de paginação. (optional)  (default to false)
            var referencia = "referencia_example";  // string |  (optional) 

            try
            {
                // Listar lotes de NFS-e
                RpsLoteListagem result = apiInstance.ListarLotesNfse(cpfCnpj, ambiente, top, skip, inlinecount, referencia);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling NfseApi.ListarLotesNfse: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Usando a variante ListarLotesNfseWithHttpInfo
Esses métodos retornam um objeto ApiResponse que contêm os dados da resposta, o código de status e os headers HTTP.

```csharp
try
{
    // Listar lotes de NFS-e
    ApiResponse<RpsLoteListagem> response = apiInstance.ListarLotesNfseWithHttpInfo(cpfCnpj, ambiente, top, skip, inlinecount, referencia);
    Debug.Write("Código de status: " + response.StatusCode);
    Debug.Write("Headers da resposta: " + response.Headers);
    Debug.Write("Conteúdo da resposta: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exceção ao chamar NfseApi.ListarLotesNfseWithHttpInfo: " + e.Message);
    Debug.Print("Código de status: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parâmetros

| Nome | Tipo | Descrição | Comentários |
|------|------|-------------|-------|
| **cpfCnpj** | **string** | Filtrar pelo CPF ou CNPJ do emitente.  Utilize o valor sem máscara. |  |
| **ambiente** | **string** | Identificação do Ambiente.    Valores aceitos: homologacao, producao |  |
| **top** | **int?** | Limite no número de objetos a serem retornados pela API, entre 1 e 100. | [optional] [default to 10] |
| **skip** | **int?** | Quantidade de objetos que serão ignorados antes da lista começar a ser retornada. | [optional] [default to 0] |
| **inlinecount** | **bool?** | Inclui no JSON de resposta, na propriedade &#x60;@count&#x60;, o número total de registros que o filtro retornaria, independente dos filtros de paginação. | [optional] [default to false] |
| **referencia** | **string** |  | [optional]  |

### Tipo de retorno

[**RpsLoteListagem**](RpsLoteListagem.md)

### Autorização

[oauth2](../README.md#oauth2)

### Headers da requisição HTTP

 - **Content-Type**: Não especificado
 - **Accept**: application/json


### Detalhes da resposta HTTP
| Código status | Descrição | Headers da resposta |
|-------------|-------------|------------------|
| **200** | Successful response |  -  |

[[Voltar ao topo]](#) [[Voltar à listagem da API]](../README.md#documentation-for-api-endpoints) [[Voltar à lista de DTOs]](../README.md#documentation-for-models) [[Voltar ao README]](../README.md)

<a name="listarnfse"></a>
# **ListarNfse**
> NfseListagem ListarNfse (string cpfCnpj, string ambiente, int? top = null, int? skip = null, bool? inlinecount = null, string referencia = null, string chave = null, string serie = null)

Listar NFS-e

Retorna a lista de notas de acordo com os critérios de busca utilizados. As notas são retornadas ordenadas pela data da criação, com as mais recentes aparecendo primeiro.

### Exemplo
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using ACBrAPI.Sdk.Api;
using ACBrAPI.Sdk.Client;
using ACBrAPI.Sdk.Model;

namespace Example
{
    public class ListarNfseExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://prod.acbr.api.br";
            // Configure OAuth2 access token for authorization: oauth2
            config.AccessToken = "YOUR_ACCESS_TOKEN";

            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new NfseApi(httpClient, config, httpClientHandler);
            var cpfCnpj = "cpfCnpj_example";  // string | Filtrar pelo CPF ou CNPJ do emitente.    Utilize o valor sem máscara.
            var ambiente = "ambiente_example";  // string | Identificação do Ambiente.    Valores aceitos: homologacao, producao
            var top = 10;  // int? | Limite no número de objetos a serem retornados pela API, entre 1 e 100. (optional)  (default to 10)
            var skip = 0;  // int? | Quantidade de objetos que serão ignorados antes da lista começar a ser retornada. (optional)  (default to 0)
            var inlinecount = false;  // bool? | Inclui no JSON de resposta, na propriedade `@count`, o número total de registros que o filtro retornaria, independente dos filtros de paginação. (optional)  (default to false)
            var referencia = "referencia_example";  // string | Seu identificador único para o documento. (optional) 
            var chave = "chave_example";  // string | Chave de acesso do DF-e. (optional) 
            var serie = "serie_example";  // string | Série do DF-e. (optional) 

            try
            {
                // Listar NFS-e
                NfseListagem result = apiInstance.ListarNfse(cpfCnpj, ambiente, top, skip, inlinecount, referencia, chave, serie);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling NfseApi.ListarNfse: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Usando a variante ListarNfseWithHttpInfo
Esses métodos retornam um objeto ApiResponse que contêm os dados da resposta, o código de status e os headers HTTP.

```csharp
try
{
    // Listar NFS-e
    ApiResponse<NfseListagem> response = apiInstance.ListarNfseWithHttpInfo(cpfCnpj, ambiente, top, skip, inlinecount, referencia, chave, serie);
    Debug.Write("Código de status: " + response.StatusCode);
    Debug.Write("Headers da resposta: " + response.Headers);
    Debug.Write("Conteúdo da resposta: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exceção ao chamar NfseApi.ListarNfseWithHttpInfo: " + e.Message);
    Debug.Print("Código de status: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parâmetros

| Nome | Tipo | Descrição | Comentários |
|------|------|-------------|-------|
| **cpfCnpj** | **string** | Filtrar pelo CPF ou CNPJ do emitente.    Utilize o valor sem máscara. |  |
| **ambiente** | **string** | Identificação do Ambiente.    Valores aceitos: homologacao, producao |  |
| **top** | **int?** | Limite no número de objetos a serem retornados pela API, entre 1 e 100. | [optional] [default to 10] |
| **skip** | **int?** | Quantidade de objetos que serão ignorados antes da lista começar a ser retornada. | [optional] [default to 0] |
| **inlinecount** | **bool?** | Inclui no JSON de resposta, na propriedade &#x60;@count&#x60;, o número total de registros que o filtro retornaria, independente dos filtros de paginação. | [optional] [default to false] |
| **referencia** | **string** | Seu identificador único para o documento. | [optional]  |
| **chave** | **string** | Chave de acesso do DF-e. | [optional]  |
| **serie** | **string** | Série do DF-e. | [optional]  |

### Tipo de retorno

[**NfseListagem**](NfseListagem.md)

### Autorização

[oauth2](../README.md#oauth2)

### Headers da requisição HTTP

 - **Content-Type**: Não especificado
 - **Accept**: application/json


### Detalhes da resposta HTTP
| Código status | Descrição | Headers da resposta |
|-------------|-------------|------------------|
| **200** | Successful response |  -  |

[[Voltar ao topo]](#) [[Voltar à listagem da API]](../README.md#documentation-for-api-endpoints) [[Voltar à lista de DTOs]](../README.md#documentation-for-models) [[Voltar ao README]](../README.md)

<a name="sincronizarnfse"></a>
# **SincronizarNfse**
> NfseSincronizacao SincronizarNfse (string id, NfsePedidoSincronizacao body = null)

Sincroniza dados na NFS-e a partir da Prefeitura

Realiza a sincronização dos dados a partir da consulta da situação atual da NFS-e na prefeitura.    **Cenários de uso**:  * Sincronizar uma nota que se encontra com o status `processando` na API, mas está autorizada na prefeitura;  * Sincronizar uma nota que se encontra com o status `erro` na API, mas está autorizada na prefeitura (útil em casos de erros de transmissão, como instabilidades e timeouts);  * Sincronizar uma nota que se encontra com o status `autorizada`na API, mas está cancelada na prefeitura.    **Informações adicionais**:  - Consumo: 1 unidade por evento sincronizado ou requisição.

### Exemplo
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using ACBrAPI.Sdk.Api;
using ACBrAPI.Sdk.Client;
using ACBrAPI.Sdk.Model;

namespace Example
{
    public class SincronizarNfseExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://prod.acbr.api.br";
            // Configure OAuth2 access token for authorization: oauth2
            config.AccessToken = "YOUR_ACCESS_TOKEN";

            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new NfseApi(httpClient, config, httpClientHandler);
            var id = "id_example";  // string | ID único da NFS-e gerado pela API.
            var body = new NfsePedidoSincronizacao(); // NfsePedidoSincronizacao |  (optional) 

            try
            {
                // Sincroniza dados na NFS-e a partir da Prefeitura
                NfseSincronizacao result = apiInstance.SincronizarNfse(id, body);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling NfseApi.SincronizarNfse: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Usando a variante SincronizarNfseWithHttpInfo
Esses métodos retornam um objeto ApiResponse que contêm os dados da resposta, o código de status e os headers HTTP.

```csharp
try
{
    // Sincroniza dados na NFS-e a partir da Prefeitura
    ApiResponse<NfseSincronizacao> response = apiInstance.SincronizarNfseWithHttpInfo(id, body);
    Debug.Write("Código de status: " + response.StatusCode);
    Debug.Write("Headers da resposta: " + response.Headers);
    Debug.Write("Conteúdo da resposta: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exceção ao chamar NfseApi.SincronizarNfseWithHttpInfo: " + e.Message);
    Debug.Print("Código de status: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parâmetros

| Nome | Tipo | Descrição | Comentários |
|------|------|-------------|-------|
| **id** | **string** | ID único da NFS-e gerado pela API. |  |
| **body** | [**NfsePedidoSincronizacao**](NfsePedidoSincronizacao.md) |  | [optional]  |

### Tipo de retorno

[**NfseSincronizacao**](NfseSincronizacao.md)

### Autorização

[oauth2](../README.md#oauth2)

### Headers da requisição HTTP

 - **Content-Type**: application/json
 - **Accept**: application/json


### Detalhes da resposta HTTP
| Código status | Descrição | Headers da resposta |
|-------------|-------------|------------------|
| **200** | Successful response |  -  |

[[Voltar ao topo]](#) [[Voltar à listagem da API]](../README.md#documentation-for-api-endpoints) [[Voltar à lista de DTOs]](../README.md#documentation-for-models) [[Voltar ao README]](../README.md)

<a name="solicitaranalisefiscalcancelamentonfse"></a>
# **SolicitarAnaliseFiscalCancelamentoNfse**
> NfseAnaliseFiscal SolicitarAnaliseFiscalCancelamentoNfse (string id, NfsePedidoAnaliseFiscal body = null)

Solicitar análise fiscal para cancelamento da NFS-e

Registra o evento `101103` (Solicitação de Análise Fiscal para Cancelamento  de NFS-e) no Sistema Nacional NFS-e. É o caminho para cancelar uma nota  autorizada quando o prazo de cancelamento pelo emitente já expirou: o  pedido é analisado pelo município.    Disponível apenas para a NFS-e Nacional (provedor `nacional`).    Com o evento registrado, a solicitação fica `em_analise` e a nota continua  `autorizada`. O resultado chega como um novo evento da nota, visível em  [listar eventos](#tag/Nfse/operation/ListarEventosNfse):  * `105104` - Cancelamento deferido por análise fiscal: a nota passa a    `cancelada` na próxima [sincronização](#tag/Nfse/operation/SincronizarNfse);  * `105105` - Cancelamento indeferido por análise fiscal: a nota continua    `autorizada`.    **Informações adicionais**:  - Consumo: 1 unidade por requisição enviada ao Sistema Nacional NFS-e.

### Exemplo
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using ACBrAPI.Sdk.Api;
using ACBrAPI.Sdk.Client;
using ACBrAPI.Sdk.Model;

namespace Example
{
    public class SolicitarAnaliseFiscalCancelamentoNfseExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://prod.acbr.api.br";
            // Configure OAuth2 access token for authorization: oauth2
            config.AccessToken = "YOUR_ACCESS_TOKEN";

            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new NfseApi(httpClient, config, httpClientHandler);
            var id = "id_example";  // string | ID único da NFS-e gerado pela API.
            var body = new NfsePedidoAnaliseFiscal(); // NfsePedidoAnaliseFiscal |  (optional) 

            try
            {
                // Solicitar análise fiscal para cancelamento da NFS-e
                NfseAnaliseFiscal result = apiInstance.SolicitarAnaliseFiscalCancelamentoNfse(id, body);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling NfseApi.SolicitarAnaliseFiscalCancelamentoNfse: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Usando a variante SolicitarAnaliseFiscalCancelamentoNfseWithHttpInfo
Esses métodos retornam um objeto ApiResponse que contêm os dados da resposta, o código de status e os headers HTTP.

```csharp
try
{
    // Solicitar análise fiscal para cancelamento da NFS-e
    ApiResponse<NfseAnaliseFiscal> response = apiInstance.SolicitarAnaliseFiscalCancelamentoNfseWithHttpInfo(id, body);
    Debug.Write("Código de status: " + response.StatusCode);
    Debug.Write("Headers da resposta: " + response.Headers);
    Debug.Write("Conteúdo da resposta: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exceção ao chamar NfseApi.SolicitarAnaliseFiscalCancelamentoNfseWithHttpInfo: " + e.Message);
    Debug.Print("Código de status: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parâmetros

| Nome | Tipo | Descrição | Comentários |
|------|------|-------------|-------|
| **id** | **string** | ID único da NFS-e gerado pela API. |  |
| **body** | [**NfsePedidoAnaliseFiscal**](NfsePedidoAnaliseFiscal.md) |  | [optional]  |

### Tipo de retorno

[**NfseAnaliseFiscal**](NfseAnaliseFiscal.md)

### Autorização

[oauth2](../README.md#oauth2)

### Headers da requisição HTTP

 - **Content-Type**: application/json
 - **Accept**: application/json


### Detalhes da resposta HTTP
| Código status | Descrição | Headers da resposta |
|-------------|-------------|------------------|
| **200** | Successful response |  -  |

[[Voltar ao topo]](#) [[Voltar à listagem da API]](../README.md#documentation-for-api-endpoints) [[Voltar à lista de DTOs]](../README.md#documentation-for-models) [[Voltar ao README]](../README.md)

