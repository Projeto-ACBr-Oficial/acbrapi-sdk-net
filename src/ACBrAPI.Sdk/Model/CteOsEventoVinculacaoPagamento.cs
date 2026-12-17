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
    /// CteOsEventoVinculacaoPagamento
    /// </summary>
    [DataContract(Name = "CteOsEventoVinculacaoPagamento")]
    public partial class CteOsEventoVinculacaoPagamento : IEquatable<CteOsEventoVinculacaoPagamento>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CteOsEventoVinculacaoPagamento" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected CteOsEventoVinculacaoPagamento() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="CteOsEventoVinculacaoPagamento" /> class.
        /// </summary>
        /// <param name="idTransacao">Identificador da transação financeira, conforme a transação de pagamento (atributo &#x60;idTransacao&#x60;). (required).</param>
        /// <param name="meioPagamento">Código do meio de pagamento, com 2 dígitos (tag &#x60;tpMeioPgto&#x60;), conforme a Tabela Nacional de Códigos de Meios de Pagamento (Informe Técnico 2026.001 dos DF-e). (required).</param>
        /// <param name="cnpjRecebedor">CNPJ completo do recebedor do pagamento (tag &#x60;CNPJReceb&#x60;). (required).</param>
        /// <param name="cnpjBasePsp">CNPJ base (8 primeiras posições) da instituição financeira ou de pagamento (tag &#x60;CNPJBasePSP&#x60;). (required).</param>
        public CteOsEventoVinculacaoPagamento(string idTransacao = default(string), string meioPagamento = default(string), string cnpjRecebedor = default(string), string cnpjBasePsp = default(string))
        {
            // to ensure "idTransacao" is required (not null)
            if (idTransacao == null)
            {
                throw new ArgumentNullException("idTransacao is a required property for CteOsEventoVinculacaoPagamento and cannot be null");
            }
            this.id_transacao = idTransacao;
            // to ensure "meioPagamento" is required (not null)
            if (meioPagamento == null)
            {
                throw new ArgumentNullException("meioPagamento is a required property for CteOsEventoVinculacaoPagamento and cannot be null");
            }
            this.meio_pagamento = meioPagamento;
            // to ensure "cnpjRecebedor" is required (not null)
            if (cnpjRecebedor == null)
            {
                throw new ArgumentNullException("cnpjRecebedor is a required property for CteOsEventoVinculacaoPagamento and cannot be null");
            }
            this.cnpj_recebedor = cnpjRecebedor;
            // to ensure "cnpjBasePsp" is required (not null)
            if (cnpjBasePsp == null)
            {
                throw new ArgumentNullException("cnpjBasePsp is a required property for CteOsEventoVinculacaoPagamento and cannot be null");
            }
            this.cnpj_base_psp = cnpjBasePsp;
        }

        /// <summary>
        /// Identificador da transação financeira, conforme a transação de pagamento (atributo &#x60;idTransacao&#x60;).
        /// </summary>
        /// <value>Identificador da transação financeira, conforme a transação de pagamento (atributo &#x60;idTransacao&#x60;).</value>
        [DataMember(Name = "id_transacao", IsRequired = true, EmitDefaultValue = true)]
        public string id_transacao { get; set; }

        /// <summary>
        /// Código do meio de pagamento, com 2 dígitos (tag &#x60;tpMeioPgto&#x60;), conforme a Tabela Nacional de Códigos de Meios de Pagamento (Informe Técnico 2026.001 dos DF-e).
        /// </summary>
        /// <value>Código do meio de pagamento, com 2 dígitos (tag &#x60;tpMeioPgto&#x60;), conforme a Tabela Nacional de Códigos de Meios de Pagamento (Informe Técnico 2026.001 dos DF-e).</value>
        [DataMember(Name = "meio_pagamento", IsRequired = true, EmitDefaultValue = true)]
        public string meio_pagamento { get; set; }

        /// <summary>
        /// CNPJ completo do recebedor do pagamento (tag &#x60;CNPJReceb&#x60;).
        /// </summary>
        /// <value>CNPJ completo do recebedor do pagamento (tag &#x60;CNPJReceb&#x60;).</value>
        [DataMember(Name = "cnpj_recebedor", IsRequired = true, EmitDefaultValue = true)]
        public string cnpj_recebedor { get; set; }

        /// <summary>
        /// CNPJ base (8 primeiras posições) da instituição financeira ou de pagamento (tag &#x60;CNPJBasePSP&#x60;).
        /// </summary>
        /// <value>CNPJ base (8 primeiras posições) da instituição financeira ou de pagamento (tag &#x60;CNPJBasePSP&#x60;).</value>
        [DataMember(Name = "cnpj_base_psp", IsRequired = true, EmitDefaultValue = true)]
        public string cnpj_base_psp { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class CteOsEventoVinculacaoPagamento {\n");
            sb.Append("  id_transacao: ").Append(id_transacao).Append("\n");
            sb.Append("  meio_pagamento: ").Append(meio_pagamento).Append("\n");
            sb.Append("  cnpj_recebedor: ").Append(cnpj_recebedor).Append("\n");
            sb.Append("  cnpj_base_psp: ").Append(cnpj_base_psp).Append("\n");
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
            return this.Equals(input as CteOsEventoVinculacaoPagamento);
        }

        /// <summary>
        /// Returns true if CteOsEventoVinculacaoPagamento instances are equal
        /// </summary>
        /// <param name="input">Instance of CteOsEventoVinculacaoPagamento to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CteOsEventoVinculacaoPagamento input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    this.id_transacao == input.id_transacao ||
                    (this.id_transacao != null &&
                    this.id_transacao.Equals(input.id_transacao))
                ) && 
                (
                    this.meio_pagamento == input.meio_pagamento ||
                    (this.meio_pagamento != null &&
                    this.meio_pagamento.Equals(input.meio_pagamento))
                ) && 
                (
                    this.cnpj_recebedor == input.cnpj_recebedor ||
                    (this.cnpj_recebedor != null &&
                    this.cnpj_recebedor.Equals(input.cnpj_recebedor))
                ) && 
                (
                    this.cnpj_base_psp == input.cnpj_base_psp ||
                    (this.cnpj_base_psp != null &&
                    this.cnpj_base_psp.Equals(input.cnpj_base_psp))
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
                if (this.id_transacao != null)
                {
                    hashCode = (hashCode * 59) + this.id_transacao.GetHashCode();
                }
                if (this.meio_pagamento != null)
                {
                    hashCode = (hashCode * 59) + this.meio_pagamento.GetHashCode();
                }
                if (this.cnpj_recebedor != null)
                {
                    hashCode = (hashCode * 59) + this.cnpj_recebedor.GetHashCode();
                }
                if (this.cnpj_base_psp != null)
                {
                    hashCode = (hashCode * 59) + this.cnpj_base_psp.GetHashCode();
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
            // id_transacao (string) maxLength
            if (this.id_transacao != null && this.id_transacao.Length > 35)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for id_transacao, length must be less than 35.", new [] { "id_transacao" });
            }

            // id_transacao (string) minLength
            if (this.id_transacao != null && this.id_transacao.Length < 2)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for id_transacao, length must be greater than 2.", new [] { "id_transacao" });
            }

            yield break;
        }
    }

}
