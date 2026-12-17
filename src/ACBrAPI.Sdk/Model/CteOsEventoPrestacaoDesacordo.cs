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
    /// CteOsEventoPrestacaoDesacordo
    /// </summary>
    [DataContract(Name = "CteOsEventoPrestacaoDesacordo")]
    public partial class CteOsEventoPrestacaoDesacordo : IEquatable<CteOsEventoPrestacaoDesacordo>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CteOsEventoPrestacaoDesacordo" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected CteOsEventoPrestacaoDesacordo() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="CteOsEventoPrestacaoDesacordo" /> class.
        /// </summary>
        /// <param name="observacao">Observações do tomador sobre o desacordo (tag &#x60;xObs&#x60;). (required).</param>
        public CteOsEventoPrestacaoDesacordo(string observacao = default(string))
        {
            // to ensure "observacao" is required (not null)
            if (observacao == null)
            {
                throw new ArgumentNullException("observacao is a required property for CteOsEventoPrestacaoDesacordo and cannot be null");
            }
            this.observacao = observacao;
        }

        /// <summary>
        /// Observações do tomador sobre o desacordo (tag &#x60;xObs&#x60;).
        /// </summary>
        /// <value>Observações do tomador sobre o desacordo (tag &#x60;xObs&#x60;).</value>
        [DataMember(Name = "observacao", IsRequired = true, EmitDefaultValue = true)]
        public string observacao { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class CteOsEventoPrestacaoDesacordo {\n");
            sb.Append("  observacao: ").Append(observacao).Append("\n");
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
            return this.Equals(input as CteOsEventoPrestacaoDesacordo);
        }

        /// <summary>
        /// Returns true if CteOsEventoPrestacaoDesacordo instances are equal
        /// </summary>
        /// <param name="input">Instance of CteOsEventoPrestacaoDesacordo to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CteOsEventoPrestacaoDesacordo input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    this.observacao == input.observacao ||
                    (this.observacao != null &&
                    this.observacao.Equals(input.observacao))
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
                if (this.observacao != null)
                {
                    hashCode = (hashCode * 59) + this.observacao.GetHashCode();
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
            // observacao (string) maxLength
            if (this.observacao != null && this.observacao.Length > 255)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for observacao, length must be less than 255.", new [] { "observacao" });
            }

            // observacao (string) minLength
            if (this.observacao != null && this.observacao.Length < 15)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for observacao, length must be greater than 15.", new [] { "observacao" });
            }

            yield break;
        }
    }

}
