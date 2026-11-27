# ACBrAPI.Sdk.Model.MdfePedidoEvento
Pedido de registro de evento do MDF-e.    Informe o código do evento em `tipo_evento` e preencha **somente** o grupo correspondente a ele.

## Propriedades

Nome | Tipo | Descrição | Comentários
------------ | ------------- | ------------- | -------------
**tipo_evento** | **string** | Código do evento (tag &#x60;tpEvento&#x60;):  * &#x60;110116&#x60; - Pagamento da Operação de Transporte (grupo &#x60;pagamento_operacao&#x60;)  * &#x60;110118&#x60; - Alteração do Pagamento do Serviço (grupo &#x60;alteracao_pagamento&#x60;) | 
**pagamento_operacao** | [**MdfeEventoPagamentoOperacao**](MdfeEventoPagamentoOperacao.md) |  | [optional] 
**alteracao_pagamento** | [**MdfeEventoAlteracaoPagamento**](MdfeEventoAlteracaoPagamento.md) |  | [optional] 

[[Voltar à lista de DTOs]](../README.md#documentation-for-models) [[Voltar à lista de API]](../README.md#documentation-for-api-endpoints) [[Voltar ao README]](../README.md)

