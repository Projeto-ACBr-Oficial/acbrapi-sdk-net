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
    /// Grupo de totais da composição do valor do IBS e da CBS para o Simples Nacional.
    /// </summary>
    [DataContract(Name = "NfeSefazGTribSN")]
    public partial class NfeSefazGTribSN : IEquatable<NfeSefazGTribSN>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NfeSefazGTribSN" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected NfeSefazGTribSN() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="NfeSefazGTribSN" /> class.
        /// </summary>
        /// <param name="vIBSSN">Valor Total do IBS para os Optantes do Simples Nacional. (required).</param>
        /// <param name="vCBSSN">Valor Total da CBS para os Optantes do Simples Nacional. (required).</param>
        public NfeSefazGTribSN(decimal? vIBSSN = default(decimal?), decimal? vCBSSN = default(decimal?))
        {
            // to ensure "vIBSSN" is required (not null)
            if (vIBSSN == null)
            {
                throw new ArgumentNullException("vIBSSN is a required property for NfeSefazGTribSN and cannot be null");
            }
            this.vIBSSN = vIBSSN;
            // to ensure "vCBSSN" is required (not null)
            if (vCBSSN == null)
            {
                throw new ArgumentNullException("vCBSSN is a required property for NfeSefazGTribSN and cannot be null");
            }
            this.vCBSSN = vCBSSN;
        }

        /// <summary>
        /// Valor Total do IBS para os Optantes do Simples Nacional.
        /// </summary>
        /// <value>Valor Total do IBS para os Optantes do Simples Nacional.</value>
        [DataMember(Name = "vIBSSN", IsRequired = true, EmitDefaultValue = true)]
        public decimal? vIBSSN { get; set; }

        /// <summary>
        /// Valor Total da CBS para os Optantes do Simples Nacional.
        /// </summary>
        /// <value>Valor Total da CBS para os Optantes do Simples Nacional.</value>
        [DataMember(Name = "vCBSSN", IsRequired = true, EmitDefaultValue = true)]
        public decimal? vCBSSN { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class NfeSefazGTribSN {\n");
            sb.Append("  vIBSSN: ").Append(vIBSSN).Append("\n");
            sb.Append("  vCBSSN: ").Append(vCBSSN).Append("\n");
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
            return this.Equals(input as NfeSefazGTribSN);
        }

        /// <summary>
        /// Returns true if NfeSefazGTribSN instances are equal
        /// </summary>
        /// <param name="input">Instance of NfeSefazGTribSN to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(NfeSefazGTribSN input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    this.vIBSSN == input.vIBSSN ||
                    (this.vIBSSN != null &&
                    this.vIBSSN.Equals(input.vIBSSN))
                ) && 
                (
                    this.vCBSSN == input.vCBSSN ||
                    (this.vCBSSN != null &&
                    this.vCBSSN.Equals(input.vCBSSN))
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
                if (this.vIBSSN != null)
                {
                    hashCode = (hashCode * 59) + this.vIBSSN.GetHashCode();
                }
                if (this.vCBSSN != null)
                {
                    hashCode = (hashCode * 59) + this.vCBSSN.GetHashCode();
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
            // vIBSSN (decimal?) minimum
            if (this.vIBSSN < (decimal?)0)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for vIBSSN, must be a value greater than or equal to 0.", new [] { "vIBSSN" });
            }

            // vCBSSN (decimal?) minimum
            if (this.vCBSSN < (decimal?)0)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for vCBSSN, must be a value greater than or equal to 0.", new [] { "vCBSSN" });
            }

            yield break;
        }
    }

}
