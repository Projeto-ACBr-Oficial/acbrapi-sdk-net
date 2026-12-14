# ACBrAPI.Sdk.Model.NfeSefazGCBS
Grupo de Tributação da CBS.

## Propriedades

Nome | Tipo | Descrição | Comentários
------------ | ------------- | ------------- | -------------
**pCBS** | **decimal?** | Aliquota da CBS (em percentual). | 
**indTransicao408** | **int?** | Indicador de que o fornecimento se enquadra na situação do Artigo 408 da LC 214/25 (fornecimento tributado pelo PIS e COFINS).    Informar 1 somente nesse caso; então o &#x60;pCBS&#x60; pode ser zero. Só na NF-e (modelo 55) com &#x60;finNFe&#x60; 1 (normal) ou 2 (complementar). | [optional] 
**gDif** | [**NfeSefazDif**](NfeSefazDif.md) |  | [optional] 
**gDevTrib** | [**NfeSefazDevTrib**](NfeSefazDevTrib.md) |  | [optional] 
**gRed** | [**NfeSefazRed**](NfeSefazRed.md) |  | [optional] 
**gALCZFMCBS** | [**NfeSefazALCZFMCBSNFe**](NfeSefazALCZFMCBSNFe.md) |  | [optional] 
**vCBS** | **decimal?** | Valor da CBS. | 

[[Voltar à lista de DTOs]](../README.md#documentation-for-models) [[Voltar à lista de API]](../README.md#documentation-for-api-endpoints) [[Voltar ao README]](../README.md)

