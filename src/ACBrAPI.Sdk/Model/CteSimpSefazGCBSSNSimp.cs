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
    /// Tributação SN do CBS.
    /// </summary>
    [DataContract(Name = "CteSimpSefazGCBSSNSimp")]
    public partial class CteSimpSefazGCBSSNSimp : IEquatable<CteSimpSefazGCBSSNSimp>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CteSimpSefazGCBSSNSimp" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected CteSimpSefazGCBSSNSimp() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="CteSimpSefazGCBSSNSimp" /> class.
        /// </summary>
        /// <param name="pCBSSN">Aliquota do CBS SN. (required).</param>
        /// <param name="vCBSSN">Valor do CBS SN. (required).</param>
        public CteSimpSefazGCBSSNSimp(decimal? pCBSSN = default(decimal?), decimal? vCBSSN = default(decimal?))
        {
            // to ensure "pCBSSN" is required (not null)
            if (pCBSSN == null)
            {
                throw new ArgumentNullException("pCBSSN is a required property for CteSimpSefazGCBSSNSimp and cannot be null");
            }
            this.pCBSSN = pCBSSN;
            // to ensure "vCBSSN" is required (not null)
            if (vCBSSN == null)
            {
                throw new ArgumentNullException("vCBSSN is a required property for CteSimpSefazGCBSSNSimp and cannot be null");
            }
            this.vCBSSN = vCBSSN;
        }

        /// <summary>
        /// Aliquota do CBS SN.
        /// </summary>
        /// <value>Aliquota do CBS SN.</value>
        [DataMember(Name = "pCBSSN", IsRequired = true, EmitDefaultValue = true)]
        public decimal? pCBSSN { get; set; }

        /// <summary>
        /// Valor do CBS SN.
        /// </summary>
        /// <value>Valor do CBS SN.</value>
        [DataMember(Name = "vCBSSN", IsRequired = true, EmitDefaultValue = true)]
        public decimal? vCBSSN { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class CteSimpSefazGCBSSNSimp {\n");
            sb.Append("  pCBSSN: ").Append(pCBSSN).Append("\n");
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
            return this.Equals(input as CteSimpSefazGCBSSNSimp);
        }

        /// <summary>
        /// Returns true if CteSimpSefazGCBSSNSimp instances are equal
        /// </summary>
        /// <param name="input">Instance of CteSimpSefazGCBSSNSimp to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CteSimpSefazGCBSSNSimp input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    this.pCBSSN == input.pCBSSN ||
                    (this.pCBSSN != null &&
                    this.pCBSSN.Equals(input.pCBSSN))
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
                if (this.pCBSSN != null)
                {
                    hashCode = (hashCode * 59) + this.pCBSSN.GetHashCode();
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
            // pCBSSN (decimal?) minimum
            if (this.pCBSSN < (decimal?)0)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for pCBSSN, must be a value greater than or equal to 0.", new [] { "pCBSSN" });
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
