# ACBrAPI.Sdk.Model.NfeSefazGPagAntecipado
`Deprecated`    **Grupo depreciado** pela NT 2025.002 v1.60 (PL_010i).    *Utilize `det[].gPagAntecipado`*, informando as notas de antecipação de pagamento no item em que são abatidas.    O grupo ainda passa no schema, mas a SEFAZ vai rejeitá-lo:  * a partir de 22/03/2027, quando informado junto com o grupo do item (regra VD01-20, rejeição 1338);  * a partir de 26/04/2027, em qualquer caso (regra BC01-10, rejeição 1290).

## Propriedades

Nome | Tipo | Descrição | Comentários
------------ | ------------- | ------------- | -------------
**refNFe** | **List&lt;string&gt;** | Chave de acesso da NF-e de antecipação de pagamento. | 

[[Voltar à lista de DTOs]](../README.md#documentation-for-models) [[Voltar à lista de API]](../README.md#documentation-for-api-endpoints) [[Voltar ao README]](../README.md)

