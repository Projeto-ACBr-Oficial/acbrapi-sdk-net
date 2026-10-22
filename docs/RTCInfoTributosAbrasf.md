# ACBrAPI.Sdk.Model.RTCInfoTributosAbrasf
Grupo de informações dos valores do IBS e da CBS utilizado pelos provedores municipais.    **Atenção**: Para emissões pelo Sistema Nacional NFS-e, esse campo é ignorado.

## Propriedades

Nome | Tipo | Descrição | Comentários
------------ | ------------- | ------------- | -------------
**cLocIncidIBSCBS** | **string** | Código do município de incidência do IBS/CBS (tabela do IBGE).    Caso não seja informado, é determinado pelo local da operação (LC 214/25, art. 11), conforme o indicador da operação (&#x60;cIndOp&#x60;). Não confundir com o município de incidência do ISSQN (&#x60;tribMun.cLocIncid&#x60;). | [optional] 
**vBC** | **decimal?** | Valor da base de cálculo (BC) do IBS/CBS (R$). | [optional] 
**fed** | [**RTCInfoTributosAbrasfFed**](RTCInfoTributosAbrasfFed.md) |  | [optional] 
**uf** | [**RTCInfoTributosAbrasfUF**](RTCInfoTributosAbrasfUF.md) |  | [optional] 
**mun** | [**RTCInfoTributosAbrasfMun**](RTCInfoTributosAbrasfMun.md) |  | [optional] 

[[Voltar à lista de DTOs]](../README.md#documentation-for-models) [[Voltar à lista de API]](../README.md#documentation-for-api-endpoints) [[Voltar ao README]](../README.md)

