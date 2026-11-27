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
    /// Totalização do estorno de crédito.
    /// </summary>
    [DataContract(Name = "CteSimpSefazGEstornoCredSimp")]
    public partial class CteSimpSefazGEstornoCredSimp : IEquatable<CteSimpSefazGEstornoCredSimp>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CteSimpSefazGEstornoCredSimp" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected CteSimpSefazGEstornoCredSimp() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="CteSimpSefazGEstornoCredSimp" /> class.
        /// </summary>
        /// <param name="vIBSEstCred">Valor total do IBS estornado. (required).</param>
        /// <param name="vCBSEstCred">Valor total da CBS estornada. (required).</param>
        public CteSimpSefazGEstornoCredSimp(decimal? vIBSEstCred = default(decimal?), decimal? vCBSEstCred = default(decimal?))
        {
            // to ensure "vIBSEstCred" is required (not null)
            if (vIBSEstCred == null)
            {
                throw new ArgumentNullException("vIBSEstCred is a required property for CteSimpSefazGEstornoCredSimp and cannot be null");
            }
            this.vIBSEstCred = vIBSEstCred;
            // to ensure "vCBSEstCred" is required (not null)
            if (vCBSEstCred == null)
            {
                throw new ArgumentNullException("vCBSEstCred is a required property for CteSimpSefazGEstornoCredSimp and cannot be null");
            }
            this.vCBSEstCred = vCBSEstCred;
        }

        /// <summary>
        /// Valor total do IBS estornado.
        /// </summary>
        /// <value>Valor total do IBS estornado.</value>
        [DataMember(Name = "vIBSEstCred", IsRequired = true, EmitDefaultValue = true)]
        public decimal? vIBSEstCred { get; set; }

        /// <summary>
        /// Valor total da CBS estornada.
        /// </summary>
        /// <value>Valor total da CBS estornada.</value>
        [DataMember(Name = "vCBSEstCred", IsRequired = true, EmitDefaultValue = true)]
        public decimal? vCBSEstCred { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class CteSimpSefazGEstornoCredSimp {\n");
            sb.Append("  vIBSEstCred: ").Append(vIBSEstCred).Append("\n");
            sb.Append("  vCBSEstCred: ").Append(vCBSEstCred).Append("\n");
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
            return this.Equals(input as CteSimpSefazGEstornoCredSimp);
        }

        /// <summary>
        /// Returns true if CteSimpSefazGEstornoCredSimp instances are equal
        /// </summary>
        /// <param name="input">Instance of CteSimpSefazGEstornoCredSimp to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CteSimpSefazGEstornoCredSimp input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    this.vIBSEstCred == input.vIBSEstCred ||
                    (this.vIBSEstCred != null &&
                    this.vIBSEstCred.Equals(input.vIBSEstCred))
                ) && 
                (
                    this.vCBSEstCred == input.vCBSEstCred ||
                    (this.vCBSEstCred != null &&
                    this.vCBSEstCred.Equals(input.vCBSEstCred))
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
                if (this.vIBSEstCred != null)
                {
                    hashCode = (hashCode * 59) + this.vIBSEstCred.GetHashCode();
                }
                if (this.vCBSEstCred != null)
                {
                    hashCode = (hashCode * 59) + this.vCBSEstCred.GetHashCode();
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
            // vIBSEstCred (decimal?) minimum
            if (this.vIBSEstCred < (decimal?)0)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for vIBSEstCred, must be a value greater than or equal to 0.", new [] { "vIBSEstCred" });
            }

            // vCBSEstCred (decimal?) minimum
            if (this.vCBSEstCred < (decimal?)0)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for vCBSEstCred, must be a value greater than or equal to 0.", new [] { "vCBSEstCred" });
            }

            yield break;
        }
    }

}
