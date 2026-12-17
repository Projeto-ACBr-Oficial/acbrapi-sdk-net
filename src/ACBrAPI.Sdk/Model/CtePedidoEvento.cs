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
    /// Pedido de registro de evento do CT-e.    Informe o código do evento em &#x60;tipo_evento&#x60; e preencha **somente** o grupo correspondente a ele.
    /// </summary>
    [DataContract(Name = "CtePedidoEvento")]
    public partial class CtePedidoEvento : IEquatable<CtePedidoEvento>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CtePedidoEvento" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected CtePedidoEvento() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="CtePedidoEvento" /> class.
        /// </summary>
        /// <param name="tipoEvento">Código do evento (tag &#x60;tpEvento&#x60;):  * &#x60;110160&#x60; - Registro Multimodal (grupo &#x60;registro_multimodal&#x60;)  * &#x60;110180&#x60; - Comprovante de Entrega do CT-e (grupo &#x60;comprovante_entrega&#x60;)  * &#x60;110181&#x60; - Cancelamento do Comprovante de Entrega do CT-e (grupo &#x60;cancelamento_evento&#x60;)  * &#x60;110190&#x60; - Insucesso na Entrega do CT-e (grupo &#x60;insucesso_entrega&#x60;)  * &#x60;110191&#x60; - Cancelamento do Insucesso de Entrega do CT-e (grupo &#x60;cancelamento_evento&#x60;)  * &#x60;110300&#x60; - Vinculação de Pagamento (grupo &#x60;vinculacao_pagamento&#x60;)  * &#x60;110301&#x60; - Cancelamento da Vinculação de Pagamento (grupo &#x60;cancelamento_evento&#x60;) (required).</param>
        /// <param name="cancelamentoEvento">cancelamentoEvento.</param>
        /// <param name="insucessoEntrega">insucessoEntrega.</param>
        /// <param name="comprovanteEntrega">comprovanteEntrega.</param>
        /// <param name="registroMultimodal">registroMultimodal.</param>
        /// <param name="vinculacaoPagamento">vinculacaoPagamento.</param>
        /// <param name="prestacaoDesacordo">prestacaoDesacordo.</param>
        public CtePedidoEvento(string tipoEvento = default(string), CteEventoCancelamento cancelamentoEvento = default(CteEventoCancelamento), CteEventoInsucessoEntrega insucessoEntrega = default(CteEventoInsucessoEntrega), CteEventoComprovanteEntrega comprovanteEntrega = default(CteEventoComprovanteEntrega), CteEventoRegistroMultimodal registroMultimodal = default(CteEventoRegistroMultimodal), CteEventoVinculacaoPagamento vinculacaoPagamento = default(CteEventoVinculacaoPagamento), CteEventoPrestacaoDesacordo prestacaoDesacordo = default(CteEventoPrestacaoDesacordo))
        {
            // to ensure "tipoEvento" is required (not null)
            if (tipoEvento == null)
            {
                throw new ArgumentNullException("tipoEvento is a required property for CtePedidoEvento and cannot be null");
            }
            this.tipo_evento = tipoEvento;
            this.cancelamento_evento = cancelamentoEvento;
            this.insucesso_entrega = insucessoEntrega;
            this.comprovante_entrega = comprovanteEntrega;
            this.registro_multimodal = registroMultimodal;
            this.vinculacao_pagamento = vinculacaoPagamento;
            this.prestacao_desacordo = prestacaoDesacordo;
        }

        /// <summary>
        /// Código do evento (tag &#x60;tpEvento&#x60;):  * &#x60;110160&#x60; - Registro Multimodal (grupo &#x60;registro_multimodal&#x60;)  * &#x60;110180&#x60; - Comprovante de Entrega do CT-e (grupo &#x60;comprovante_entrega&#x60;)  * &#x60;110181&#x60; - Cancelamento do Comprovante de Entrega do CT-e (grupo &#x60;cancelamento_evento&#x60;)  * &#x60;110190&#x60; - Insucesso na Entrega do CT-e (grupo &#x60;insucesso_entrega&#x60;)  * &#x60;110191&#x60; - Cancelamento do Insucesso de Entrega do CT-e (grupo &#x60;cancelamento_evento&#x60;)  * &#x60;110300&#x60; - Vinculação de Pagamento (grupo &#x60;vinculacao_pagamento&#x60;)  * &#x60;110301&#x60; - Cancelamento da Vinculação de Pagamento (grupo &#x60;cancelamento_evento&#x60;)
        /// </summary>
        /// <value>Código do evento (tag &#x60;tpEvento&#x60;):  * &#x60;110160&#x60; - Registro Multimodal (grupo &#x60;registro_multimodal&#x60;)  * &#x60;110180&#x60; - Comprovante de Entrega do CT-e (grupo &#x60;comprovante_entrega&#x60;)  * &#x60;110181&#x60; - Cancelamento do Comprovante de Entrega do CT-e (grupo &#x60;cancelamento_evento&#x60;)  * &#x60;110190&#x60; - Insucesso na Entrega do CT-e (grupo &#x60;insucesso_entrega&#x60;)  * &#x60;110191&#x60; - Cancelamento do Insucesso de Entrega do CT-e (grupo &#x60;cancelamento_evento&#x60;)  * &#x60;110300&#x60; - Vinculação de Pagamento (grupo &#x60;vinculacao_pagamento&#x60;)  * &#x60;110301&#x60; - Cancelamento da Vinculação de Pagamento (grupo &#x60;cancelamento_evento&#x60;)</value>
        [DataMember(Name = "tipo_evento", IsRequired = true, EmitDefaultValue = true)]
        public string tipo_evento { get; set; }

        /// <summary>
        /// Gets or Sets cancelamento_evento
        /// </summary>
        [DataMember(Name = "cancelamento_evento", EmitDefaultValue = false)]
        public CteEventoCancelamento cancelamento_evento { get; set; }

        /// <summary>
        /// Gets or Sets insucesso_entrega
        /// </summary>
        [DataMember(Name = "insucesso_entrega", EmitDefaultValue = false)]
        public CteEventoInsucessoEntrega insucesso_entrega { get; set; }

        /// <summary>
        /// Gets or Sets comprovante_entrega
        /// </summary>
        [DataMember(Name = "comprovante_entrega", EmitDefaultValue = false)]
        public CteEventoComprovanteEntrega comprovante_entrega { get; set; }

        /// <summary>
        /// Gets or Sets registro_multimodal
        /// </summary>
        [DataMember(Name = "registro_multimodal", EmitDefaultValue = false)]
        public CteEventoRegistroMultimodal registro_multimodal { get; set; }

        /// <summary>
        /// Gets or Sets vinculacao_pagamento
        /// </summary>
        [DataMember(Name = "vinculacao_pagamento", EmitDefaultValue = false)]
        public CteEventoVinculacaoPagamento vinculacao_pagamento { get; set; }

        /// <summary>
        /// Gets or Sets prestacao_desacordo
        /// </summary>
        [DataMember(Name = "prestacao_desacordo", EmitDefaultValue = false)]
        public CteEventoPrestacaoDesacordo prestacao_desacordo { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class CtePedidoEvento {\n");
            sb.Append("  tipo_evento: ").Append(tipo_evento).Append("\n");
            sb.Append("  cancelamento_evento: ").Append(cancelamento_evento).Append("\n");
            sb.Append("  insucesso_entrega: ").Append(insucesso_entrega).Append("\n");
            sb.Append("  comprovante_entrega: ").Append(comprovante_entrega).Append("\n");
            sb.Append("  registro_multimodal: ").Append(registro_multimodal).Append("\n");
            sb.Append("  vinculacao_pagamento: ").Append(vinculacao_pagamento).Append("\n");
            sb.Append("  prestacao_desacordo: ").Append(prestacao_desacordo).Append("\n");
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
            return this.Equals(input as CtePedidoEvento);
        }

        /// <summary>
        /// Returns true if CtePedidoEvento instances are equal
        /// </summary>
        /// <param name="input">Instance of CtePedidoEvento to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CtePedidoEvento input)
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
                    this.insucesso_entrega == input.insucesso_entrega ||
                    (this.insucesso_entrega != null &&
                    this.insucesso_entrega.Equals(input.insucesso_entrega))
                ) && 
                (
                    this.comprovante_entrega == input.comprovante_entrega ||
                    (this.comprovante_entrega != null &&
                    this.comprovante_entrega.Equals(input.comprovante_entrega))
                ) && 
                (
                    this.registro_multimodal == input.registro_multimodal ||
                    (this.registro_multimodal != null &&
                    this.registro_multimodal.Equals(input.registro_multimodal))
                ) && 
                (
                    this.vinculacao_pagamento == input.vinculacao_pagamento ||
                    (this.vinculacao_pagamento != null &&
                    this.vinculacao_pagamento.Equals(input.vinculacao_pagamento))
                ) && 
                (
                    this.prestacao_desacordo == input.prestacao_desacordo ||
                    (this.prestacao_desacordo != null &&
                    this.prestacao_desacordo.Equals(input.prestacao_desacordo))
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
                if (this.insucesso_entrega != null)
                {
                    hashCode = (hashCode * 59) + this.insucesso_entrega.GetHashCode();
                }
                if (this.comprovante_entrega != null)
                {
                    hashCode = (hashCode * 59) + this.comprovante_entrega.GetHashCode();
                }
                if (this.registro_multimodal != null)
                {
                    hashCode = (hashCode * 59) + this.registro_multimodal.GetHashCode();
                }
                if (this.vinculacao_pagamento != null)
                {
                    hashCode = (hashCode * 59) + this.vinculacao_pagamento.GetHashCode();
                }
                if (this.prestacao_desacordo != null)
                {
                    hashCode = (hashCode * 59) + this.prestacao_desacordo.GetHashCode();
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
