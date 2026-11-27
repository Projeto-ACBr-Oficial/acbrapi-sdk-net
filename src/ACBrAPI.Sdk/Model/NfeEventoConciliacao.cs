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
    /// NfeEventoConciliacao
    /// </summary>
    [DataContract(Name = "NfeEventoConciliacao")]
    public partial class NfeEventoConciliacao : IEquatable<NfeEventoConciliacao>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NfeEventoConciliacao" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected NfeEventoConciliacao() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="NfeEventoConciliacao" /> class.
        /// </summary>
        /// <param name="pagamentos">pagamentos (required).</param>
        public NfeEventoConciliacao(List<NfeEventoConciliacaoPagamento> pagamentos = default(List<NfeEventoConciliacaoPagamento>))
        {
            // to ensure "pagamentos" is required (not null)
            if (pagamentos == null)
            {
                throw new ArgumentNullException("pagamentos is a required property for NfeEventoConciliacao and cannot be null");
            }
            this.pagamentos = pagamentos;
        }

        /// <summary>
        /// Gets or Sets pagamentos
        /// </summary>
        [DataMember(Name = "pagamentos", IsRequired = true, EmitDefaultValue = true)]
        public List<NfeEventoConciliacaoPagamento> pagamentos { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class NfeEventoConciliacao {\n");
            sb.Append("  pagamentos: ").Append(pagamentos).Append("\n");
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
            return this.Equals(input as NfeEventoConciliacao);
        }

        /// <summary>
        /// Returns true if NfeEventoConciliacao instances are equal
        /// </summary>
        /// <param name="input">Instance of NfeEventoConciliacao to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(NfeEventoConciliacao input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    this.pagamentos == input.pagamentos ||
                    this.pagamentos != null &&
                    input.pagamentos != null &&
                    this.pagamentos.SequenceEqual(input.pagamentos)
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
                if (this.pagamentos != null)
                {
                    hashCode = (hashCode * 59) + this.pagamentos.GetHashCode();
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
