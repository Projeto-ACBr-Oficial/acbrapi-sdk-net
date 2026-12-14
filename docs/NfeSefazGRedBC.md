# ACBrAPI.Sdk.Model.NfeSefazGRedBC
Grupo de Redução da Base de Cálculo. Preenchimento conforme definido nos artigos 406 e 407 da LC 214/25. Observação: preenchimento permitido se:  * indBemMovelUsado = 2-Venda de Bens de Capital.  Informe ao menos um entre `vRedBCIBS` e `vRedBCCBS`. O grupo é obrigatório quando `indBemMovelUsado` for 2 ou 3 e houver `gIBSCBS`.

## Propriedades

Nome | Tipo | Descrição | Comentários
------------ | ------------- | ------------- | -------------
**vRedBCIBS** | **decimal?** | Valor da Redução da base de cálculo do IBS.    Conforme os artigos 406 e 407 da LC 214/25. Não pode ser maior que o &#x60;vBC&#x60;. | [optional] 
**vRedBCCBS** | **decimal?** | Valor da Redução da base de cálculo da CBS.    Conforme os artigos 406 e 407 da LC 214/25. Não pode ser maior que o &#x60;vBC&#x60;. | [optional] 

[[Voltar à lista de DTOs]](../README.md#documentation-for-models) [[Voltar à lista de API]](../README.md#documentation-for-api-endpoints) [[Voltar ao README]](../README.md)

