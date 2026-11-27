# ACBrAPI.Sdk.Model.NfeEventoAtorInteressado
Transportador autorizado a acessar o XML da NF-e já autorizada (evento 110150, NT 2020.007).    O CNPJ/CPF precisa ser de emitente de CT-e ativo no cadastro da SEFAZ (rejeição 371), diferente do emitente e do destinatário da NF-e e ainda não autorizado na nota. O evento é aceito até 6 meses após a autorização da NF-e, com no máximo 20 registros por nota.

## Propriedades

Nome | Tipo | Descrição | Comentários
------------ | ------------- | ------------- | -------------
**cpf_cnpj** | **string** | CNPJ ou CPF do transportador autorizado a baixar o XML da NF-e (tag &#x60;autXML&#x60;). | 
**permite_autorizar_terceiros** | **bool?** | Permite que o transportador autorizado neste evento autorize outros transportadores (subcontratados ou redespacho) a baixar a NF-e (tag &#x60;tpAutorizacao&#x60; &#x3D; 1).    Com &#x60;true&#x60;, a API inclui o texto fixo de condição de uso (tag &#x60;xCondUso&#x60;). Padrão: &#x60;false&#x60;. | [optional] 

[[Voltar à lista de DTOs]](../README.md#documentation-for-models) [[Voltar à lista de API]](../README.md#documentation-for-api-endpoints) [[Voltar ao README]](../README.md)

