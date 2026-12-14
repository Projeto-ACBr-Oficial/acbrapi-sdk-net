# ACBrAPI.Sdk.Model.NfeSefazCredPresOper
Crédito Presumido da Operação. Informado conforme indicador no cClassTrib.

## Propriedades

Nome | Tipo | Descrição | Comentários
------------ | ------------- | ------------- | -------------
**vBCCredPres** | **decimal?** | Valor da Base de Cálculo do Crédito Presumido da Operação. | 
**cCredPres** | **string** | Código de Classificação do Crédito Presumido do IBS e da CBS. | 
**xDecPag** | **string** | Declaração de Pagamento ao Fornecedor. Preencher quando exigido pelo indicador &#x60;indDecPag&#x60; da tabela &#x60;cCredPres&#x60; (Anexo IV da NT 2025.002).    Só são aceitos os dois textos abaixo, exatamente como estão (com ou sem acentuação):  * \&quot;Declaro, para fins de apropriação do crédito presumido solicitado, relativo à operação registrada no documento fiscal eletrônico: I - já ter efetuado o pagamento integral do valor da operação ao fornecedor, nos termos do art. 126, § 5º, II, da Lei Complementar nº 214, de 16 de janeiro de 2025; II - estar ciente de que a prestação de declaração falsa sujeita-me às penalidades administrativas e sanções penais previstas na legislação, sem prejuízo do estorno do crédito indevidamente apropriado com os acréscimos legais.\&quot;  * \&quot;Declaro, para fins de apropriacao do credito presumido solicitado, relativo a operacao registrada no documento fiscal eletronico: I - ja ter efetuado o pagamento integral do valor da operacao ao fornecedor, nos termos do art. 126, paragrafo 5o, II, da Lei Complementar no 214, de 16 de janeiro de 2025; II - estar ciente de que a prestacao de declaracao falsa sujeita-me as penalidades administrativas e sancoes penais previstas na legislacao, sem prejuizo do estorno do credito indevidamente apropriado com os acrescimos legais.\&quot; | [optional] 
**gIBSCredPres** | [**NfeSefazCredPres**](NfeSefazCredPres.md) |  | [optional] 
**gCBSCredPres** | [**NfeSefazCredPres**](NfeSefazCredPres.md) |  | [optional] 

[[Voltar à lista de DTOs]](../README.md#documentation-for-models) [[Voltar à lista de API]](../README.md#documentation-for-api-endpoints) [[Voltar ao README]](../README.md)

