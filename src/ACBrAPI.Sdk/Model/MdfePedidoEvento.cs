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
    /// Pedido de registro de evento do MDF-e.    Informe o código do evento em &#x60;tipo_evento&#x60; e preencha **somente** o grupo correspondente a ele.
    /// </summary>
    [DataContract(Name = "MdfePedidoEvento")]
    public partial class MdfePedidoEvento : IEquatable<MdfePedidoEvento>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MdfePedidoEvento" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected MdfePedidoEvento() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="MdfePedidoEvento" /> class.
        /// </summary>
        /// <param name="tipoEvento">Código do evento (tag &#x60;tpEvento&#x60;):  * &#x60;110116&#x60; - Pagamento da Operação de Transporte (grupo &#x60;pagamento_operacao&#x60;)  * &#x60;110118&#x60; - Alteração do Pagamento do Serviço (grupo &#x60;alteracao_pagamento&#x60;) (required).</param>
        /// <param name="pagamentoOperacao">pagamentoOperacao.</param>
        /// <param name="alteracaoPagamento">alteracaoPagamento.</param>
        public MdfePedidoEvento(string tipoEvento = default(string), MdfeEventoPagamentoOperacao pagamentoOperacao = default(MdfeEventoPagamentoOperacao), MdfeEventoAlteracaoPagamento alteracaoPagamento = default(MdfeEventoAlteracaoPagamento))
        {
            // to ensure "tipoEvento" is required (not null)
            if (tipoEvento == null)
            {
                throw new ArgumentNullException("tipoEvento is a required property for MdfePedidoEvento and cannot be null");
            }
            this.tipo_evento = tipoEvento;
            this.pagamento_operacao = pagamentoOperacao;
            this.alteracao_pagamento = alteracaoPagamento;
        }

        /// <summary>
        /// Código do evento (tag &#x60;tpEvento&#x60;):  * &#x60;110116&#x60; - Pagamento da Operação de Transporte (grupo &#x60;pagamento_operacao&#x60;)  * &#x60;110118&#x60; - Alteração do Pagamento do Serviço (grupo &#x60;alteracao_pagamento&#x60;)
        /// </summary>
        /// <value>Código do evento (tag &#x60;tpEvento&#x60;):  * &#x60;110116&#x60; - Pagamento da Operação de Transporte (grupo &#x60;pagamento_operacao&#x60;)  * &#x60;110118&#x60; - Alteração do Pagamento do Serviço (grupo &#x60;alteracao_pagamento&#x60;)</value>
        [DataMember(Name = "tipo_evento", IsRequired = true, EmitDefaultValue = true)]
        public string tipo_evento { get; set; }

        /// <summary>
        /// Gets or Sets pagamento_operacao
        /// </summary>
        [DataMember(Name = "pagamento_operacao", EmitDefaultValue = false)]
        public MdfeEventoPagamentoOperacao pagamento_operacao { get; set; }

        /// <summary>
        /// Gets or Sets alteracao_pagamento
        /// </summary>
        [DataMember(Name = "alteracao_pagamento", EmitDefaultValue = false)]
        public MdfeEventoAlteracaoPagamento alteracao_pagamento { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class MdfePedidoEvento {\n");
            sb.Append("  tipo_evento: ").Append(tipo_evento).Append("\n");
            sb.Append("  pagamento_operacao: ").Append(pagamento_operacao).Append("\n");
            sb.Append("  alteracao_pagamento: ").Append(alteracao_pagamento).Append("\n");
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
            return this.Equals(input as MdfePedidoEvento);
        }

        /// <summary>
        /// Returns true if MdfePedidoEvento instances are equal
        /// </summary>
        /// <param name="input">Instance of MdfePedidoEvento to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(MdfePedidoEvento input)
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
                    this.pagamento_operacao == input.pagamento_operacao ||
                    (this.pagamento_operacao != null &&
                    this.pagamento_operacao.Equals(input.pagamento_operacao))
                ) && 
                (
                    this.alteracao_pagamento == input.alteracao_pagamento ||
                    (this.alteracao_pagamento != null &&
                    this.alteracao_pagamento.Equals(input.alteracao_pagamento))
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
                if (this.pagamento_operacao != null)
                {
                    hashCode = (hashCode * 59) + this.pagamento_operacao.GetHashCode();
                }
                if (this.alteracao_pagamento != null)
                {
                    hashCode = (hashCode * 59) + this.alteracao_pagamento.GetHashCode();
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
