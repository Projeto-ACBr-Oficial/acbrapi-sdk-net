# ACBrAPI.Sdk.Model.CteOsPedidoEvento
Pedido de registro de evento do CT-e OS.    Informe o código do evento em `tipo_evento` e preencha **somente** o grupo correspondente a ele.

## Propriedades

Nome | Tipo | Descrição | Comentários
------------ | ------------- | ------------- | -------------
**tipo_evento** | **string** | Código do evento (tag &#x60;tpEvento&#x60;):  * &#x60;110170&#x60; - Informações da GTV (grupo &#x60;gtv&#x60;)  * &#x60;110300&#x60; - Vinculação de Pagamento (grupo &#x60;vinculacao_pagamento&#x60;)  * &#x60;110301&#x60; - Cancelamento da Vinculação de Pagamento (grupo &#x60;cancelamento_evento&#x60;) | 
**gtv** | [**CteOsEventoGtv**](CteOsEventoGtv.md) |  | [optional] 
**cancelamento_evento** | [**CteOsEventoCancelamento**](CteOsEventoCancelamento.md) |  | [optional] 
**vinculacao_pagamento** | [**CteOsEventoVinculacaoPagamento**](CteOsEventoVinculacaoPagamento.md) |  | [optional] 
**prestacao_desacordo** | [**CteOsEventoPrestacaoDesacordo**](CteOsEventoPrestacaoDesacordo.md) |  | [optional] 

[[Voltar à lista de DTOs]](../README.md#documentation-for-models) [[Voltar à lista de API]](../README.md#documentation-for-api-endpoints) [[Voltar ao README]](../README.md)

