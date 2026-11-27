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
    /// Grupo de informações da composição do valor do IBS para o Simples Nacional.
    /// </summary>
    [DataContract(Name = "NfeSefazGIBSSN")]
    public partial class NfeSefazGIBSSN : IEquatable<NfeSefazGIBSSN>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NfeSefazGIBSSN" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected NfeSefazGIBSSN() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="NfeSefazGIBSSN" /> class.
        /// </summary>
        /// <param name="pIBSSN">Alíquota efetiva do IBS para os Optantes do Simples. (required).</param>
        /// <param name="vIBSSN">Valor do IBS para os Optantes do Simples Nacional. (required).</param>
        public NfeSefazGIBSSN(decimal? pIBSSN = default(decimal?), decimal? vIBSSN = default(decimal?))
        {
            // to ensure "pIBSSN" is required (not null)
            if (pIBSSN == null)
            {
                throw new ArgumentNullException("pIBSSN is a required property for NfeSefazGIBSSN and cannot be null");
            }
            this.pIBSSN = pIBSSN;
            // to ensure "vIBSSN" is required (not null)
            if (vIBSSN == null)
            {
                throw new ArgumentNullException("vIBSSN is a required property for NfeSefazGIBSSN and cannot be null");
            }
            this.vIBSSN = vIBSSN;
        }

        /// <summary>
        /// Alíquota efetiva do IBS para os Optantes do Simples.
        /// </summary>
        /// <value>Alíquota efetiva do IBS para os Optantes do Simples.</value>
        [DataMember(Name = "pIBSSN", IsRequired = true, EmitDefaultValue = true)]
        public decimal? pIBSSN { get; set; }

        /// <summary>
        /// Valor do IBS para os Optantes do Simples Nacional.
        /// </summary>
        /// <value>Valor do IBS para os Optantes do Simples Nacional.</value>
        [DataMember(Name = "vIBSSN", IsRequired = true, EmitDefaultValue = true)]
        public decimal? vIBSSN { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class NfeSefazGIBSSN {\n");
            sb.Append("  pIBSSN: ").Append(pIBSSN).Append("\n");
            sb.Append("  vIBSSN: ").Append(vIBSSN).Append("\n");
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
            return this.Equals(input as NfeSefazGIBSSN);
        }

        /// <summary>
        /// Returns true if NfeSefazGIBSSN instances are equal
        /// </summary>
        /// <param name="input">Instance of NfeSefazGIBSSN to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(NfeSefazGIBSSN input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    this.pIBSSN == input.pIBSSN ||
                    (this.pIBSSN != null &&
                    this.pIBSSN.Equals(input.pIBSSN))
                ) && 
                (
                    this.vIBSSN == input.vIBSSN ||
                    (this.vIBSSN != null &&
                    this.vIBSSN.Equals(input.vIBSSN))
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
                if (this.pIBSSN != null)
                {
                    hashCode = (hashCode * 59) + this.pIBSSN.GetHashCode();
                }
                if (this.vIBSSN != null)
                {
                    hashCode = (hashCode * 59) + this.vIBSSN.GetHashCode();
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
            // pIBSSN (decimal?) minimum
            if (this.pIBSSN < (decimal?)0)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for pIBSSN, must be a value greater than or equal to 0.", new [] { "pIBSSN" });
            }

            // vIBSSN (decimal?) minimum
            if (this.vIBSSN < (decimal?)0)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for vIBSSN, must be a value greater than or equal to 0.", new [] { "vIBSSN" });
            }

            yield break;
        }
    }

}
