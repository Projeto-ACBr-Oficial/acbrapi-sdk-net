# ACBrAPI.Sdk.Model.CteOsPedidoEventoTomador
Pedido de registro de evento do tomador do CT-e OS.    Informe o código do evento em `tipo_evento` e preencha **somente** o grupo correspondente a ele.

## Propriedades

Nome | Tipo | Descrição | Comentários
------------ | ------------- | ------------- | -------------
**cpf_cnpj** | **string** | CPF ou CNPJ do tomador do serviço, autor do evento. A empresa precisa estar cadastrada, com certificado digital. | 
**chave_acesso** | **string** | Chave de acesso do CT-e OS em que o tomador registra o evento. | 
**tipo_evento** | **string** | Código do evento (tag &#x60;tpEvento&#x60;):  * &#x60;610110&#x60; - Prestação do Serviço em Desacordo (grupo &#x60;prestacao_desacordo&#x60;)  * &#x60;610111&#x60; - Cancelamento da Prestação do Serviço em Desacordo (grupo &#x60;cancelamento_evento&#x60;) | 
**prestacao_desacordo** | [**CteOsEventoPrestacaoDesacordo**](CteOsEventoPrestacaoDesacordo.md) |  | [optional] 
**cancelamento_evento** | [**CteOsEventoCancelamento**](CteOsEventoCancelamento.md) |  | [optional] 

[[Voltar à lista de DTOs]](../README.md#documentation-for-models) [[Voltar à lista de API]](../README.md#documentation-for-api-endpoints) [[Voltar ao README]](../README.md)

