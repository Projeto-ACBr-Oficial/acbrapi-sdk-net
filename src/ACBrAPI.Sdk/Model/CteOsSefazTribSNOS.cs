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
    /// CteOsSefazTribSNOS
    /// </summary>
    [DataContract(Name = "CteOsSefazTribSNOS")]
    public partial class CteOsSefazTribSNOS : IEquatable<CteOsSefazTribSNOS>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CteOsSefazTribSNOS" /> class.
        /// </summary>
        /// <param name="gIBSSN">gIBSSN.</param>
        /// <param name="gCBSSN">gCBSSN.</param>
        public CteOsSefazTribSNOS(CteOsSefazGIBSSNOS gIBSSN = default(CteOsSefazGIBSSNOS), CteOsSefazGCBSSNOS gCBSSN = default(CteOsSefazGCBSSNOS))
        {
            this.gIBSSN = gIBSSN;
            this.gCBSSN = gCBSSN;
        }

        /// <summary>
        /// Gets or Sets gIBSSN
        /// </summary>
        [DataMember(Name = "gIBSSN", EmitDefaultValue = false)]
        public CteOsSefazGIBSSNOS gIBSSN { get; set; }

        /// <summary>
        /// Gets or Sets gCBSSN
        /// </summary>
        [DataMember(Name = "gCBSSN", EmitDefaultValue = false)]
        public CteOsSefazGCBSSNOS gCBSSN { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class CteOsSefazTribSNOS {\n");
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
            return this.Equals(input as CteOsSefazTribSNOS);
        }

        /// <summary>
        /// Returns true if CteOsSefazTribSNOS instances are equal
        /// </summary>
        /// <param name="input">Instance of CteOsSefazTribSNOS to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CteOsSefazTribSNOS input)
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
