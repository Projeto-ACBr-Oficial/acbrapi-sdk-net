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
    /// Pedido de registro de evento da NFCom.    Informe o código do evento em &#x60;tipo_evento&#x60; e preencha **somente** o grupo correspondente a ele.
    /// </summary>
    [DataContract(Name = "NfcomPedidoEvento")]
    public partial class NfcomPedidoEvento : IEquatable<NfcomPedidoEvento>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NfcomPedidoEvento" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected NfcomPedidoEvento() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="NfcomPedidoEvento" /> class.
        /// </summary>
        /// <param name="tipoEvento">Código do evento (tag &#x60;tpEvento&#x60;):  * &#x60;110300&#x60; - Vinculação do Pagamento (grupo &#x60;vinculacao_pagamento&#x60;)  * &#x60;110301&#x60; - Cancelamento da Vinculação do Pagamento (grupo &#x60;cancelamento_evento&#x60;) (required).</param>
        /// <param name="vinculacaoPagamento">vinculacaoPagamento.</param>
        /// <param name="cancelamentoEvento">cancelamentoEvento.</param>
        public NfcomPedidoEvento(string tipoEvento = default(string), NfcomEventoVinculacaoPagamento vinculacaoPagamento = default(NfcomEventoVinculacaoPagamento), NfcomEventoCancelamento cancelamentoEvento = default(NfcomEventoCancelamento))
        {
            // to ensure "tipoEvento" is required (not null)
            if (tipoEvento == null)
            {
                throw new ArgumentNullException("tipoEvento is a required property for NfcomPedidoEvento and cannot be null");
            }
            this.tipo_evento = tipoEvento;
            this.vinculacao_pagamento = vinculacaoPagamento;
            this.cancelamento_evento = cancelamentoEvento;
        }

        /// <summary>
        /// Código do evento (tag &#x60;tpEvento&#x60;):  * &#x60;110300&#x60; - Vinculação do Pagamento (grupo &#x60;vinculacao_pagamento&#x60;)  * &#x60;110301&#x60; - Cancelamento da Vinculação do Pagamento (grupo &#x60;cancelamento_evento&#x60;)
        /// </summary>
        /// <value>Código do evento (tag &#x60;tpEvento&#x60;):  * &#x60;110300&#x60; - Vinculação do Pagamento (grupo &#x60;vinculacao_pagamento&#x60;)  * &#x60;110301&#x60; - Cancelamento da Vinculação do Pagamento (grupo &#x60;cancelamento_evento&#x60;)</value>
        [DataMember(Name = "tipo_evento", IsRequired = true, EmitDefaultValue = true)]
        public string tipo_evento { get; set; }

        /// <summary>
        /// Gets or Sets vinculacao_pagamento
        /// </summary>
        [DataMember(Name = "vinculacao_pagamento", EmitDefaultValue = false)]
        public NfcomEventoVinculacaoPagamento vinculacao_pagamento { get; set; }

        /// <summary>
        /// Gets or Sets cancelamento_evento
        /// </summary>
        [DataMember(Name = "cancelamento_evento", EmitDefaultValue = false)]
        public NfcomEventoCancelamento cancelamento_evento { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class NfcomPedidoEvento {\n");
            sb.Append("  tipo_evento: ").Append(tipo_evento).Append("\n");
            sb.Append("  vinculacao_pagamento: ").Append(vinculacao_pagamento).Append("\n");
            sb.Append("  cancelamento_evento: ").Append(cancelamento_evento).Append("\n");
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
            return this.Equals(input as NfcomPedidoEvento);
        }

        /// <summary>
        /// Returns true if NfcomPedidoEvento instances are equal
        /// </summary>
        /// <param name="input">Instance of NfcomPedidoEvento to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(NfcomPedidoEvento input)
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
                    this.vinculacao_pagamento == input.vinculacao_pagamento ||
                    (this.vinculacao_pagamento != null &&
                    this.vinculacao_pagamento.Equals(input.vinculacao_pagamento))
                ) && 
                (
                    this.cancelamento_evento == input.cancelamento_evento ||
                    (this.cancelamento_evento != null &&
                    this.cancelamento_evento.Equals(input.cancelamento_evento))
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
                if (this.vinculacao_pagamento != null)
                {
                    hashCode = (hashCode * 59) + this.vinculacao_pagamento.GetHashCode();
                }
                if (this.cancelamento_evento != null)
                {
                    hashCode = (hashCode * 59) + this.cancelamento_evento.GetHashCode();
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
