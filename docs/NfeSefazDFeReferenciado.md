# ACBrAPI.Sdk.Model.NfeSefazDFeReferenciado
Referenciamento de item de outros DFe.  Informe como lista (até 99 itens). Por compatibilidade, um objeto único (formato anterior ao PL_010i) continua aceito e é tratado como lista de um item; esse formato está obsoleto.

## Propriedades

Nome | Tipo | Descrição | Comentários
------------ | ------------- | ------------- | -------------
**chaveAcesso** | **string** | Chave de Acesso do DFe referenciado. | 
**nItem** | **int?** | Número do item do documento referenciado. Corresponde ao atributo nItem do elemento det do documento original. | [optional] 
**indRefPerda** | **int?** | Indicador do tributo a ser estornado do DF-e referenciado:  * 1 - IBS/CBS  * 2 - ICMS  * 3 - IBS/CBS e ICMS | [optional] 

[[Voltar à lista de DTOs]](../README.md#documentation-for-models) [[Voltar à lista de API]](../README.md#documentation-for-api-endpoints) [[Voltar ao README]](../README.md)

