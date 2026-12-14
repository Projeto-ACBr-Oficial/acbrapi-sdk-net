# ACBrAPI.Sdk.Model.NfeSefazDetGPagAntecipado
Notas de antecipação de pagamento abatidas neste item, conforme Art. 10, § 4º. Substitui o `ide.gPagAntecipado` a partir do PL_010i (NT 2025.002 v1.60).    Regras da SEFAZ (produção em 22/03/2027):  * só na NF-e (modelo 55); na NFC-e é rejeitado (VD01-10);  * não informar junto com `ide.gPagAntecipado` (VD01-20);  * cada chave só uma vez no item, válida, de modelo 55 e diferente da chave da própria nota (VD03-05 a VD03-30);  * a nota referenciada precisa existir e não estar cancelada (11VD03-10), salvo se for de outra UF ou em contingência.

## Propriedades

Nome | Tipo | Descrição | Comentários
------------ | ------------- | ------------- | -------------
**gRefNFe** | [**List&lt;NfeSefazGRefNFe&gt;**](NfeSefazGRefNFe.md) |  | 

[[Voltar à lista de DTOs]](../README.md#documentation-for-models) [[Voltar à lista de API]](../README.md#documentation-for-api-endpoints) [[Voltar ao README]](../README.md)

