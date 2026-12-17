# ACBrAPI.Sdk.Model.CtePedidoEvento
Pedido de registro de evento do CT-e.    Informe o código do evento em `tipo_evento` e preencha **somente** o grupo correspondente a ele.

## Propriedades

Nome | Tipo | Descrição | Comentários
------------ | ------------- | ------------- | -------------
**tipo_evento** | **string** | Código do evento (tag &#x60;tpEvento&#x60;):  * &#x60;110160&#x60; - Registro Multimodal (grupo &#x60;registro_multimodal&#x60;)  * &#x60;110180&#x60; - Comprovante de Entrega do CT-e (grupo &#x60;comprovante_entrega&#x60;)  * &#x60;110181&#x60; - Cancelamento do Comprovante de Entrega do CT-e (grupo &#x60;cancelamento_evento&#x60;)  * &#x60;110190&#x60; - Insucesso na Entrega do CT-e (grupo &#x60;insucesso_entrega&#x60;)  * &#x60;110191&#x60; - Cancelamento do Insucesso de Entrega do CT-e (grupo &#x60;cancelamento_evento&#x60;)  * &#x60;110300&#x60; - Vinculação de Pagamento (grupo &#x60;vinculacao_pagamento&#x60;)  * &#x60;110301&#x60; - Cancelamento da Vinculação de Pagamento (grupo &#x60;cancelamento_evento&#x60;) | 
**cancelamento_evento** | [**CteEventoCancelamento**](CteEventoCancelamento.md) |  | [optional] 
**insucesso_entrega** | [**CteEventoInsucessoEntrega**](CteEventoInsucessoEntrega.md) |  | [optional] 
**comprovante_entrega** | [**CteEventoComprovanteEntrega**](CteEventoComprovanteEntrega.md) |  | [optional] 
**registro_multimodal** | [**CteEventoRegistroMultimodal**](CteEventoRegistroMultimodal.md) |  | [optional] 
**vinculacao_pagamento** | [**CteEventoVinculacaoPagamento**](CteEventoVinculacaoPagamento.md) |  | [optional] 
**prestacao_desacordo** | [**CteEventoPrestacaoDesacordo**](CteEventoPrestacaoDesacordo.md) |  | [optional] 

[[Voltar à lista de DTOs]](../README.md#documentation-for-models) [[Voltar à lista de API]](../README.md#documentation-for-api-endpoints) [[Voltar ao README]](../README.md)

