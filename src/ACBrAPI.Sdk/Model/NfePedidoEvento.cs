/*
 * ACBr API - SDK para .NET
 * https://www.acbr.api.br
 */


using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.IO;
using System.Runtime.Serialization;
using System.Text;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Linq;
using System.ComponentModel.DataAnnotations;
using FileParameter = ACBrAPI.Sdk.Client.FileParameter;
using OpenAPIDateConverter = ACBrAPI.Sdk.Client.OpenAPIDateConverter;

namespace ACBrAPI.Sdk.Model
{
    /// <summary>
    /// Pedido de registro de evento da NF-e.    Informe o código do evento em &#x60;tipo_evento&#x60; e preencha **somente** o grupo correspondente a ele.
    /// </summary>
    [DataContract(Name = "NfePedidoEvento")]
    public partial class NfePedidoEvento : IEquatable<NfePedidoEvento>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NfePedidoEvento" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected NfePedidoEvento() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="NfePedidoEvento" /> class.
        /// </summary>
        /// <param name="tipoEvento">Código do evento (tag &#x60;tpEvento&#x60;):  * &#x60;110001&#x60; - Cancelamento de Evento (grupo &#x60;cancelamento_evento&#x60;)  * &#x60;110130&#x60; - Comprovante de Entrega da NF-e (grupo &#x60;comprovante_entrega&#x60;)  * &#x60;110131&#x60; - Cancelamento do Comprovante de Entrega da NF-e (grupo &#x60;cancelamento_evento&#x60;)  * &#x60;110150&#x60; - Ator Interessado na NF-e (grupo &#x60;ator_interessado&#x60;)  * &#x60;110192&#x60; - Insucesso na Entrega da NF-e (grupo &#x60;insucesso_entrega&#x60;)  * &#x60;110193&#x60; - Cancelamento do Insucesso na Entrega da NF-e (grupo &#x60;cancelamento_evento&#x60;)  * &#x60;110300&#x60; - Vinculação de Pagamento (grupo &#x60;vinculacao_pagamento&#x60;)  * &#x60;110750&#x60; - Conciliação Financeira, ECONF (grupo &#x60;conciliacao_financeira&#x60;)  * &#x60;110751&#x60; - Cancelamento da Conciliação Financeira (grupo &#x60;cancelamento_evento&#x60;)  * &#x60;111500&#x60; - Pedido de Prorrogação do ICMS, 1º prazo (grupo &#x60;prorrogacao_icms&#x60;)  * &#x60;111501&#x60; - Pedido de Prorrogação do ICMS, 2º prazo (grupo &#x60;prorrogacao_icms&#x60;)  * &#x60;111502&#x60; - Cancelamento do Pedido de Prorrogação, 1º prazo (grupo &#x60;cancelamento_evento&#x60;)  * &#x60;111503&#x60; - Cancelamento do Pedido de Prorrogação, 2º prazo (grupo &#x60;cancelamento_evento&#x60;)  * &#x60;112110&#x60; - Informação de efetivo pagamento integral para liberar crédito presumido do adquirente (sem grupo)  * &#x60;112120&#x60; - Importação em ALC/ZFM não convertida em isenção (grupo &#x60;importacao_zfm_nao_convertida&#x60;)  * &#x60;112130&#x60; - Perecimento, perda, roubo ou furto durante o transporte contratado pelo fornecedor (grupo &#x60;perecimento_fornecedor&#x60;)  * &#x60;112140&#x60; - Fornecimento não realizado com pagamento antecipado (grupo &#x60;fornecimento_nao_realizado&#x60;)  * &#x60;112150&#x60; - Atualização da Data de Previsão de Entrega (grupo &#x60;atualizacao_previsao_entrega&#x60;) (required).</param>
        /// <param name="cancelamentoEvento">cancelamentoEvento.</param>
        /// <param name="importacaoZfmNaoConvertida">importacaoZfmNaoConvertida.</param>
        /// <param name="perecimentoFornecedor">perecimentoFornecedor.</param>
        /// <param name="fornecimentoNaoRealizado">fornecimentoNaoRealizado.</param>
        /// <param name="atualizacaoPrevisaoEntrega">atualizacaoPrevisaoEntrega.</param>
        /// <param name="insucessoEntrega">insucessoEntrega.</param>
        /// <param name="prorrogacaoIcms">prorrogacaoIcms.</param>
        /// <param name="comprovanteEntrega">comprovanteEntrega.</param>
        /// <param name="atorInteressado">atorInteressado.</param>
        /// <param name="vinculacaoPagamento">vinculacaoPagamento.</param>
        /// <param name="conciliacaoFinanceira">conciliacaoFinanceira.</param>
        public NfePedidoEvento(string tipoEvento = default(string), NfeEventoCancelamento cancelamentoEvento = default(NfeEventoCancelamento), NfeEventoItens importacaoZfmNaoConvertida = default(NfeEventoItens), NfeEventoItens perecimentoFornecedor = default(NfeEventoItens), NfeEventoItens fornecimentoNaoRealizado = default(NfeEventoItens), NfeEventoPrevisaoEntrega atualizacaoPrevisaoEntrega = default(NfeEventoPrevisaoEntrega), NfeEventoInsucessoEntrega insucessoEntrega = default(NfeEventoInsucessoEntrega), NfeEventoProrrogacao prorrogacaoIcms = default(NfeEventoProrrogacao), NfeEventoComprovanteEntrega comprovanteEntrega = default(NfeEventoComprovanteEntrega), NfeEventoAtorInteressado atorInteressado = default(NfeEventoAtorInteressado), NfeEventoVinculacaoPagamento vinculacaoPagamento = default(NfeEventoVinculacaoPagamento), NfeEventoConciliacao conciliacaoFinanceira = default(NfeEventoConciliacao))
        {
            // to ensure "tipoEvento" is required (not null)
            if (tipoEvento == null)
            {
                throw new ArgumentNullException("tipoEvento is a required property for NfePedidoEvento and cannot be null");
            }
            this.tipo_evento = tipoEvento;
            this.cancelamento_evento = cancelamentoEvento;
            this.importacao_zfm_nao_convertida = importacaoZfmNaoConvertida;
            this.perecimento_fornecedor = perecimentoFornecedor;
            this.fornecimento_nao_realizado = fornecimentoNaoRealizado;
            this.atualizacao_previsao_entrega = atualizacaoPrevisaoEntrega;
            this.insucesso_entrega = insucessoEntrega;
            this.prorrogacao_icms = prorrogacaoIcms;
            this.comprovante_entrega = comprovanteEntrega;
            this.ator_interessado = atorInteressado;
            this.vinculacao_pagamento = vinculacaoPagamento;
            this.conciliacao_financeira = conciliacaoFinanceira;
        }

        /// <summary>
        /// Código do evento (tag &#x60;tpEvento&#x60;):  * &#x60;110001&#x60; - Cancelamento de Evento (grupo &#x60;cancelamento_evento&#x60;)  * &#x60;110130&#x60; - Comprovante de Entrega da NF-e (grupo &#x60;comprovante_entrega&#x60;)  * &#x60;110131&#x60; - Cancelamento do Comprovante de Entrega da NF-e (grupo &#x60;cancelamento_evento&#x60;)  * &#x60;110150&#x60; - Ator Interessado na NF-e (grupo &#x60;ator_interessado&#x60;)  * &#x60;110192&#x60; - Insucesso na Entrega da NF-e (grupo &#x60;insucesso_entrega&#x60;)  * &#x60;110193&#x60; - Cancelamento do Insucesso na Entrega da NF-e (grupo &#x60;cancelamento_evento&#x60;)  * &#x60;110300&#x60; - Vinculação de Pagamento (grupo &#x60;vinculacao_pagamento&#x60;)  * &#x60;110750&#x60; - Conciliação Financeira, ECONF (grupo &#x60;conciliacao_financeira&#x60;)  * &#x60;110751&#x60; - Cancelamento da Conciliação Financeira (grupo &#x60;cancelamento_evento&#x60;)  * &#x60;111500&#x60; - Pedido de Prorrogação do ICMS, 1º prazo (grupo &#x60;prorrogacao_icms&#x60;)  * &#x60;111501&#x60; - Pedido de Prorrogação do ICMS, 2º prazo (grupo &#x60;prorrogacao_icms&#x60;)  * &#x60;111502&#x60; - Cancelamento do Pedido de Prorrogação, 1º prazo (grupo &#x60;cancelamento_evento&#x60;)  * &#x60;111503&#x60; - Cancelamento do Pedido de Prorrogação, 2º prazo (grupo &#x60;cancelamento_evento&#x60;)  * &#x60;112110&#x60; - Informação de efetivo pagamento integral para liberar crédito presumido do adquirente (sem grupo)  * &#x60;112120&#x60; - Importação em ALC/ZFM não convertida em isenção (grupo &#x60;importacao_zfm_nao_convertida&#x60;)  * &#x60;112130&#x60; - Perecimento, perda, roubo ou furto durante o transporte contratado pelo fornecedor (grupo &#x60;perecimento_fornecedor&#x60;)  * &#x60;112140&#x60; - Fornecimento não realizado com pagamento antecipado (grupo &#x60;fornecimento_nao_realizado&#x60;)  * &#x60;112150&#x60; - Atualização da Data de Previsão de Entrega (grupo &#x60;atualizacao_previsao_entrega&#x60;)
        /// </summary>
        /// <value>Código do evento (tag &#x60;tpEvento&#x60;):  * &#x60;110001&#x60; - Cancelamento de Evento (grupo &#x60;cancelamento_evento&#x60;)  * &#x60;110130&#x60; - Comprovante de Entrega da NF-e (grupo &#x60;comprovante_entrega&#x60;)  * &#x60;110131&#x60; - Cancelamento do Comprovante de Entrega da NF-e (grupo &#x60;cancelamento_evento&#x60;)  * &#x60;110150&#x60; - Ator Interessado na NF-e (grupo &#x60;ator_interessado&#x60;)  * &#x60;110192&#x60; - Insucesso na Entrega da NF-e (grupo &#x60;insucesso_entrega&#x60;)  * &#x60;110193&#x60; - Cancelamento do Insucesso na Entrega da NF-e (grupo &#x60;cancelamento_evento&#x60;)  * &#x60;110300&#x60; - Vinculação de Pagamento (grupo &#x60;vinculacao_pagamento&#x60;)  * &#x60;110750&#x60; - Conciliação Financeira, ECONF (grupo &#x60;conciliacao_financeira&#x60;)  * &#x60;110751&#x60; - Cancelamento da Conciliação Financeira (grupo &#x60;cancelamento_evento&#x60;)  * &#x60;111500&#x60; - Pedido de Prorrogação do ICMS, 1º prazo (grupo &#x60;prorrogacao_icms&#x60;)  * &#x60;111501&#x60; - Pedido de Prorrogação do ICMS, 2º prazo (grupo &#x60;prorrogacao_icms&#x60;)  * &#x60;111502&#x60; - Cancelamento do Pedido de Prorrogação, 1º prazo (grupo &#x60;cancelamento_evento&#x60;)  * &#x60;111503&#x60; - Cancelamento do Pedido de Prorrogação, 2º prazo (grupo &#x60;cancelamento_evento&#x60;)  * &#x60;112110&#x60; - Informação de efetivo pagamento integral para liberar crédito presumido do adquirente (sem grupo)  * &#x60;112120&#x60; - Importação em ALC/ZFM não convertida em isenção (grupo &#x60;importacao_zfm_nao_convertida&#x60;)  * &#x60;112130&#x60; - Perecimento, perda, roubo ou furto durante o transporte contratado pelo fornecedor (grupo &#x60;perecimento_fornecedor&#x60;)  * &#x60;112140&#x60; - Fornecimento não realizado com pagamento antecipado (grupo &#x60;fornecimento_nao_realizado&#x60;)  * &#x60;112150&#x60; - Atualização da Data de Previsão de Entrega (grupo &#x60;atualizacao_previsao_entrega&#x60;)</value>
        [DataMember(Name = "tipo_evento", IsRequired = true, EmitDefaultValue = true)]
        public string tipo_evento { get; set; }

        /// <summary>
        /// Gets or Sets cancelamento_evento
        /// </summary>
        [DataMember(Name = "cancelamento_evento", EmitDefaultValue = false)]
        public NfeEventoCancelamento cancelamento_evento { get; set; }

        /// <summary>
        /// Gets or Sets importacao_zfm_nao_convertida
        /// </summary>
        [DataMember(Name = "importacao_zfm_nao_convertida", EmitDefaultValue = false)]
        public NfeEventoItens importacao_zfm_nao_convertida { get; set; }

        /// <summary>
        /// Gets or Sets perecimento_fornecedor
        /// </summary>
        [DataMember(Name = "perecimento_fornecedor", EmitDefaultValue = false)]
        public NfeEventoItens perecimento_fornecedor { get; set; }

        /// <summary>
        /// Gets or Sets fornecimento_nao_realizado
        /// </summary>
        [DataMember(Name = "fornecimento_nao_realizado", EmitDefaultValue = false)]
        public NfeEventoItens fornecimento_nao_realizado { get; set; }

        /// <summary>
        /// Gets or Sets atualizacao_previsao_entrega
        /// </summary>
        [DataMember(Name = "atualizacao_previsao_entrega", EmitDefaultValue = false)]
        public NfeEventoPrevisaoEntrega atualizacao_previsao_entrega { get; set; }

        /// <summary>
        /// Gets or Sets insucesso_entrega
        /// </summary>
        [DataMember(Name = "insucesso_entrega", EmitDefaultValue = false)]
        public NfeEventoInsucessoEntrega insucesso_entrega { get; set; }

        /// <summary>
        /// Gets or Sets prorrogacao_icms
        /// </summary>
        [DataMember(Name = "prorrogacao_icms", EmitDefaultValue = false)]
        public NfeEventoProrrogacao prorrogacao_icms { get; set; }

        /// <summary>
        /// Gets or Sets comprovante_entrega
        /// </summary>
        [DataMember(Name = "comprovante_entrega", EmitDefaultValue = false)]
        public NfeEventoComprovanteEntrega comprovante_entrega { get; set; }

        /// <summary>
        /// Gets or Sets ator_interessado
        /// </summary>
        [DataMember(Name = "ator_interessado", EmitDefaultValue = false)]
        public NfeEventoAtorInteressado ator_interessado { get; set; }

        /// <summary>
        /// Gets or Sets vinculacao_pagamento
        /// </summary>
        [DataMember(Name = "vinculacao_pagamento", EmitDefaultValue = false)]
        public NfeEventoVinculacaoPagamento vinculacao_pagamento { get; set; }

        /// <summary>
        /// Gets or Sets conciliacao_financeira
        /// </summary>
        [DataMember(Name = "conciliacao_financeira", EmitDefaultValue = false)]
        public NfeEventoConciliacao conciliacao_financeira { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class NfePedidoEvento {\n");
            sb.Append("  tipo_evento: ").Append(tipo_evento).Append("\n");
            sb.Append("  cancelamento_evento: ").Append(cancelamento_evento).Append("\n");
            sb.Append("  importacao_zfm_nao_convertida: ").Append(importacao_zfm_nao_convertida).Append("\n");
            sb.Append("  perecimento_fornecedor: ").Append(perecimento_fornecedor).Append("\n");
            sb.Append("  fornecimento_nao_realizado: ").Append(fornecimento_nao_realizado).Append("\n");
            sb.Append("  atualizacao_previsao_entrega: ").Append(atualizacao_previsao_entrega).Append("\n");
            sb.Append("  insucesso_entrega: ").Append(insucesso_entrega).Append("\n");
            sb.Append("  prorrogacao_icms: ").Append(prorrogacao_icms).Append("\n");
            sb.Append("  comprovante_entrega: ").Append(comprovante_entrega).Append("\n");
            sb.Append("  ator_interessado: ").Append(ator_interessado).Append("\n");
            sb.Append("  vinculacao_pagamento: ").Append(vinculacao_pagamento).Append("\n");
            sb.Append("  conciliacao_financeira: ").Append(conciliacao_financeira).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns the JSON string presentation of the object
        /// </summary>
        /// <returns>JSON string presentation of the object</returns>
        public virtual string ToJson()
        {
            return Newtonsoft.Json.JsonConvert.SerializeObject(this, Newtonsoft.Json.Formatting.Indented);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        /// <param name="input">Object to be compared</param>
        /// <returns>Boolean</returns>
        public override bool Equals(object input)
        {
            return this.Equals(input as NfePedidoEvento);
        }

        /// <summary>
        /// Returns true if NfePedidoEvento instances are equal
        /// </summary>
        /// <param name="input">Instance of NfePedidoEvento to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(NfePedidoEvento input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    this.tipo_evento == input.tipo_evento ||
                    (this.tipo_evento != null &&
                    this.tipo_evento.Equals(input.tipo_evento))
                ) && 
                (
                    this.cancelamento_evento == input.cancelamento_evento ||
                    (this.cancelamento_evento != null &&
                    this.cancelamento_evento.Equals(input.cancelamento_evento))
                ) && 
                (
                    this.importacao_zfm_nao_convertida == input.importacao_zfm_nao_convertida ||
                    (this.importacao_zfm_nao_convertida != null &&
                    this.importacao_zfm_nao_convertida.Equals(input.importacao_zfm_nao_convertida))
                ) && 
                (
                    this.perecimento_fornecedor == input.perecimento_fornecedor ||
                    (this.perecimento_fornecedor != null &&
                    this.perecimento_fornecedor.Equals(input.perecimento_fornecedor))
                ) && 
                (
                    this.fornecimento_nao_realizado == input.fornecimento_nao_realizado ||
                    (this.fornecimento_nao_realizado != null &&
                    this.fornecimento_nao_realizado.Equals(input.fornecimento_nao_realizado))
                ) && 
                (
                    this.atualizacao_previsao_entrega == input.atualizacao_previsao_entrega ||
                    (this.atualizacao_previsao_entrega != null &&
                    this.atualizacao_previsao_entrega.Equals(input.atualizacao_previsao_entrega))
                ) && 
                (
                    this.insucesso_entrega == input.insucesso_entrega ||
                    (this.insucesso_entrega != null &&
                    this.insucesso_entrega.Equals(input.insucesso_entrega))
                ) && 
                (
                    this.prorrogacao_icms == input.prorrogacao_icms ||
                    (this.prorrogacao_icms != null &&
                    this.prorrogacao_icms.Equals(input.prorrogacao_icms))
                ) && 
                (
                    this.comprovante_entrega == input.comprovante_entrega ||
                    (this.comprovante_entrega != null &&
                    this.comprovante_entrega.Equals(input.comprovante_entrega))
                ) && 
                (
                    this.ator_interessado == input.ator_interessado ||
                    (this.ator_interessado != null &&
                    this.ator_interessado.Equals(input.ator_interessado))
                ) && 
                (
                    this.vinculacao_pagamento == input.vinculacao_pagamento ||
                    (this.vinculacao_pagamento != null &&
                    this.vinculacao_pagamento.Equals(input.vinculacao_pagamento))
                ) && 
                (
                    this.conciliacao_financeira == input.conciliacao_financeira ||
                    (this.conciliacao_financeira != null &&
                    this.conciliacao_financeira.Equals(input.conciliacao_financeira))
                );
        }

        /// <summary>
        /// Gets the hash code
        /// </summary>
        /// <returns>Hash code</returns>
        public override int GetHashCode()
        {
            unchecked // Overflow is fine, just wrap
            {
                int hashCode = 41;
                if (this.tipo_evento != null)
                {
                    hashCode = (hashCode * 59) + this.tipo_evento.GetHashCode();
                }
                if (this.cancelamento_evento != null)
                {
                    hashCode = (hashCode * 59) + this.cancelamento_evento.GetHashCode();
                }
                if (this.importacao_zfm_nao_convertida != null)
                {
                    hashCode = (hashCode * 59) + this.importacao_zfm_nao_convertida.GetHashCode();
                }
                if (this.perecimento_fornecedor != null)
                {
                    hashCode = (hashCode * 59) + this.perecimento_fornecedor.GetHashCode();
                }
                if (this.fornecimento_nao_realizado != null)
                {
                    hashCode = (hashCode * 59) + this.fornecimento_nao_realizado.GetHashCode();
                }
                if (this.atualizacao_previsao_entrega != null)
                {
                    hashCode = (hashCode * 59) + this.atualizacao_previsao_entrega.GetHashCode();
                }
                if (this.insucesso_entrega != null)
                {
                    hashCode = (hashCode * 59) + this.insucesso_entrega.GetHashCode();
                }
                if (this.prorrogacao_icms != null)
                {
                    hashCode = (hashCode * 59) + this.prorrogacao_icms.GetHashCode();
                }
                if (this.comprovante_entrega != null)
                {
                    hashCode = (hashCode * 59) + this.comprovante_entrega.GetHashCode();
                }
                if (this.ator_interessado != null)
                {
                    hashCode = (hashCode * 59) + this.ator_interessado.GetHashCode();
                }
                if (this.vinculacao_pagamento != null)
                {
                    hashCode = (hashCode * 59) + this.vinculacao_pagamento.GetHashCode();
                }
                if (this.conciliacao_financeira != null)
                {
                    hashCode = (hashCode * 59) + this.conciliacao_financeira.GetHashCode();
                }
                return hashCode;
            }
        }

        /// <summary>
        /// To validate all properties of the instance
        /// </summary>
        /// <param name="validationContext">Validation context</param>
        /// <returns>Validation Result</returns>
        public IEnumerable<System.ComponentModel.DataAnnotations.ValidationResult> Validate(ValidationContext validationContext)
        {
            yield break;
        }
    }

}
