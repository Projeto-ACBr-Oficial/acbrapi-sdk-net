# ACBrAPI.Sdk.Model.RTCCobrancaCondominio
Grupo de informações das cobranças das taxas e demais valores condominiais cobrados do condômino.

## Propriedades

Nome | Tipo | Descrição | Comentários
------------ | ------------- | ------------- | -------------
**tpCobranca** | **string** | Tipo da cobrança:  * 01 - Condomínio Ordinário  * 02 - Condomínio Privativo  * 03 - Fundo De Promoção E Propaganda (FPP)  * 04 - Impostos e Taxas  * 05 - Fundo de Reserva  * 99 - Outra Cobrança | 
**xTpCobranca** | **string** | Descrição do tipo da cobrança.  Somente deve ser informado quando tpCobranca &#x3D; 99 (Outra Cobrança). | [optional] 
**vCobranca** | **decimal?** | Valor da cobrança em R$.  O somatório dos valores informados em vCobranca resultará no valor da operação (vServ).  vCobranca &#x3D; ? vDetCobranca (quando informado). | 
**gDetCobranca** | [**List&lt;RTCDetCobrancaCondominio&gt;**](RTCDetCobrancaCondominio.md) |  | [optional] 

[[Voltar à lista de DTOs]](../README.md#documentation-for-models) [[Voltar à lista de API]](../README.md#documentation-for-api-endpoints) [[Voltar ao README]](../README.md)

