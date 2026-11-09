# ACBrAPI.Sdk.Model.RTCInfoImovel
Grupo de informações de operações relacionadas a bens imóveis, exceto obras.

## Propriedades

Nome | Tipo | Descrição | Comentários
------------ | ------------- | ------------- | -------------
**cMun** | **string** | Código do município do endereço do imóvel (Tabela do IBGE).  *Disponível a partir da NT 009 (leiaute 009.1.01).* | [optional] 
**gLocacao** | [**RTCLocacaoImovel**](RTCLocacaoImovel.md) |  | [optional] 
**gUnidImob** | [**List&lt;RTCUnidadesImobiliarias&gt;**](RTCUnidadesImobiliarias.md) |  | [optional] 
**inscImobFisc** | **string** | &#x60;Deprecated&#x60;    **Propriedade depreciada** a partir da NT 009 (leiaute 009.1.01).    *Utilize &#x60;IBSCBS.imovel.gUnidImob[].inscImobFisc&#x60;*.  Inscrição imobiliária fiscal (código fornecido pela Prefeitura Municipal para a identificação da obra ou para fins de recolhimento do IPTU). | [optional] 
**cCIB** | **string** | &#x60;Deprecated&#x60;    **Propriedade depreciada** a partir da NT 009 (leiaute 009.1.01).    *Utilize &#x60;IBSCBS.imovel.gUnidImob[].cCIB&#x60;*.  Código do Cadastro Imobiliário Brasileiro - CIB. | [optional] 
**end** | [**EnderObraEvento**](EnderObraEvento.md) |  | [optional] 

[[Voltar à lista de DTOs]](../README.md#documentation-for-models) [[Voltar à lista de API]](../README.md#documentation-for-api-endpoints) [[Voltar ao README]](../README.md)

