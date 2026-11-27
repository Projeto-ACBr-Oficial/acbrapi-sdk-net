# ACBrAPI.Sdk.Model.InfDPS
Grupo de informações da DPS relativas ao serviço prestado.

## Propriedades

Nome | Tipo | Descrição | Comentários
------------ | ------------- | ------------- | -------------
**tpAmb** | **int?** | Identificação do Ambiente:  * 1 - Produção  * 2 - Homologação | [optional] 
**dhEmi** | **DateTime?** | Data e hora da emissão do DPS. Data e hora no formato UTC (Universal Coordinated Time): AAAA-MM-DDThh:mm:ssTZD. | 
**verAplic** | **string** | Versão do aplicativo que gerou o DPS. | [optional] 
**serie** | **string** | Número do equipamento emissor do DPS ou série do DPS.    Informar apenas quando a numeracao automatica estiver desabilitada na configuracao da empresa. | [optional] 
**nDPS** | **string** | Número do DPS.    Informar apenas quando a numeracao automatica estiver desabilitada na configuracao da empresa. | [optional] 
**dCompet** | **DateTime?** | Data em que se iniciou a prestação do serviço: Dia, mês e ano (AAAAMMDD). (AAAA-MM-DDThh:mm:ssTZD).      *Geramos automaticamente quando nenhum valor é informado.* | [optional] 
**cMotivoEmisTI** | **int?** | Motivo da Emissão da DPS pelo Tomador/Intermediário:  * 1 - Importação de Serviço  * 2 - Tomador/Intermediário obrigado a emitir NFS-e por legislação municipal  * 3 - Tomador/Intermediário emitindo NFS-e por recusa de emissão pelo prestador  * 4 - Tomador/Intermediário emitindo por rejeitar a NFS-e emitida pelo prestador | [optional] 
**finNFSe** | **int?** | Indicador da finalidade da emissão de NFS-e:  * 0 - NFS-e regular.    Caso não seja informado, será utilizado o valor de &#x60;IBSCBS.finNFSe&#x60; ou, na ausência dele, &#x60;0&#x60;.  *Disponível a partir da NT 009 (leiaute 009.1.01).* | [optional] 
**chNFSeRej** | **string** | Chave de Acesso da NFS-e rejeitada pelo Tomador/Intermediário. | [optional] 
**subst** | [**Substituicao**](Substituicao.md) |  | [optional] 
**prest** | [**InfoPrestador**](InfoPrestador.md) |  | 
**toma** | [**InfoTomador**](InfoTomador.md) |  | [optional] 
**indDest** | **int?** | A respeito do Destinatário dos serviços.  *Disponível a partir da NT 009 (leiaute 009.1.01).* | [optional] 
**dest** | [**RTCInfoDest**](RTCInfoDest.md) |  | [optional] 
**interm** | [**InfoIntermediario**](InfoIntermediario.md) |  | [optional] 
**serv** | [**Serv**](Serv.md) |  | 
**valores** | [**InfoValores**](InfoValores.md) |  | 
**IBSCBS** | [**RTCInfoIBSCBS**](RTCInfoIBSCBS.md) |  | [optional] 

[[Voltar à lista de DTOs]](../README.md#documentation-for-models) [[Voltar à lista de API]](../README.md#documentation-for-api-endpoints) [[Voltar ao README]](../README.md)

