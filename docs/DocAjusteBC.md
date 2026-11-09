# ACBrAPI.Sdk.Model.DocAjusteBC
Grupo de informações de documento utilizado para ajuste dos valores de base de cálculo (ISSQN e/ou IBS/CBS).

## Propriedades

Nome | Tipo | Descrição | Comentários
------------ | ------------- | ------------- | -------------
**tpAjusteBC** | **int?** | Tipo de Ajuste. | 
**xTpAjusteBC** | **string** | Descrição do ajuste quando o tipo informado exige detalhamento. | [optional] 
**vTotDoc** | **decimal?** | Valor monetário total do documento informado (R$). | 
**vAjusteAplic** | **decimal?** | Valor monetário efetivamente utilizado para ajuste de base(s) de cálculo do valor do serviço da NFS-e que está sendo emitida (R$). | 
**dtEmiDoc** | **DateTime?** | Data da emissão do documento dedutível. Ano, mês e dia (AAAA-MM-DD). | [optional] 
**dtCompDoc** | **DateTime?** | Data da competência do documento dedutível. Ano, mês e dia (AAAA-MM-DD). | [optional] 
**dFeNacional** | [**RTCListaDocDFe**](RTCListaDocDFe.md) |  | [optional] 
**docFiscalOutro** | [**RTCListaDocFiscalOutro**](RTCListaDocFiscalOutro.md) |  | [optional] 
**docOutro** | [**RTCListaDocOutro**](RTCListaDocOutro.md) |  | [optional] 
**fornec** | [**InfoFornecDocDedRed**](InfoFornecDocDedRed.md) |  | [optional] 

[[Voltar à lista de DTOs]](../README.md#documentation-for-models) [[Voltar à lista de API]](../README.md#documentation-for-api-endpoints) [[Voltar ao README]](../README.md)

