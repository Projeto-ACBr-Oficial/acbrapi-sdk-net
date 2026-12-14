# ACBrAPI.Sdk.Model.NfeSefazIdentProd
Identificação do Produto.  Alternativa aos grupos `veicProd`, `med`, `arma`, `comb` e `nRECOPI`: informe apenas um deles no item.

## Propriedades

Nome | Tipo | Descrição | Comentários
------------ | ------------- | ------------- | -------------
**tpIdentProd** | **string** | Tipo da Identificação do Produto:  * 01 - RENAVAM  * 02 - TIE / PRPM (Embarcações)  * 03 - RAB (Aeronaves)  * 04 - IMEI (Celulares / Dispositivos móveis)  * 05 - Número de Série / NS (Máquinas, equipamentos, eletrônicos)  * 90 - Numeração ou sistema de rastreamento fornecido por fabricante, órgão público ou entidade reconhecida  * 91 - Outra forma de comprovação  * 99 - Sem controle de identificação    Obrigatório quando &#x60;cCredPres&#x60; &#x3D; 04 (aquisição de bens móveis de pessoa física não contribuinte para revenda). Para o NCM 85171300, informar 04 (IMEI). | [optional] 
**cIdentProd** | **string** | Código de Identificação do Produto.    Obrigatório quando &#x60;tpIdentProd&#x60; for diferente de 91 e de 99. | [optional] 
**indAutomotor** | **int?** | Identificador de Veículo Automotor:  * 0 - Não é veículo automotor  * 1 - Veículo automotor    Obrigatório para os NCM 8602.90.00, 8901.90.00, 8903.19.00, 8903.21.00, 8903.22.00, 8903.23.00, 8903.93.00, 8903.99.00, 8906.90.00 e 8711.60.00. | [optional] 

[[Voltar à lista de DTOs]](../README.md#documentation-for-models) [[Voltar à lista de API]](../README.md#documentation-for-api-endpoints) [[Voltar ao README]](../README.md)

