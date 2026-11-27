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
    /// Grupo de informações da composição do valor do IBS e da CBS para o Simples Nacional.
    /// </summary>
    [DataContract(Name = "NfeSefazTribSN")]
    public partial class NfeSefazTribSN : IEquatable<NfeSefazTribSN>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NfeSefazTribSN" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected NfeSefazTribSN() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="NfeSefazTribSN" /> class.
        /// </summary>
        /// <param name="gIBSSN">gIBSSN.</param>
        /// <param name="gCBSSN">gCBSSN (required).</param>
        public NfeSefazTribSN(NfeSefazGIBSSN gIBSSN = default(NfeSefazGIBSSN), NfeSefazGCBSSN gCBSSN = default(NfeSefazGCBSSN))
        {
            // to ensure "gCBSSN" is required (not null)
            if (gCBSSN == null)
            {
                throw new ArgumentNullException("gCBSSN is a required property for NfeSefazTribSN and cannot be null");
            }
            this.gCBSSN = gCBSSN;
            this.gIBSSN = gIBSSN;
        }

        /// <summary>
        /// Gets or Sets gIBSSN
        /// </summary>
        [DataMember(Name = "gIBSSN", EmitDefaultValue = false)]
        public NfeSefazGIBSSN gIBSSN { get; set; }

        /// <summary>
        /// Gets or Sets gCBSSN
        /// </summary>
        [DataMember(Name = "gCBSSN", IsRequired = true, EmitDefaultValue = true)]
        public NfeSefazGCBSSN gCBSSN { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class NfeSefazTribSN {\n");
            sb.Append("  gIBSSN: ").Append(gIBSSN).Append("\n");
            sb.Append("  gCBSSN: ").Append(gCBSSN).Append("\n");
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
            return this.Equals(input as NfeSefazTribSN);
        }

        /// <summary>
        /// Returns true if NfeSefazTribSN instances are equal
        /// </summary>
        /// <param name="input">Instance of NfeSefazTribSN to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(NfeSefazTribSN input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    this.gIBSSN == input.gIBSSN ||
                    (this.gIBSSN != null &&
                    this.gIBSSN.Equals(input.gIBSSN))
                ) && 
                (
                    this.gCBSSN == input.gCBSSN ||
                    (this.gCBSSN != null &&
                    this.gCBSSN.Equals(input.gCBSSN))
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
                if (this.gIBSSN != null)
                {
                    hashCode = (hashCode * 59) + this.gIBSSN.GetHashCode();
                }
                if (this.gCBSSN != null)
                {
                    hashCode = (hashCode * 59) + this.gCBSSN.GetHashCode();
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
