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
    /// Grupo de informações do IBS e CBS a serem considerados sem a aplicação do processo judicial.
    /// </summary>
    [DataContract(Name = "NfcomSefazGIBSCBS")]
    public partial class NfcomSefazGIBSCBS : IEquatable<NfcomSefazGIBSCBS>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NfcomSefazGIBSCBS" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected NfcomSefazGIBSCBS() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="NfcomSefazGIBSCBS" /> class.
        /// </summary>
        /// <param name="vBC">Valor do BC. (required).</param>
        /// <param name="vIBSUF">Valor do IBS de competência das UF. (required).</param>
        /// <param name="vIBSMun">Valor do IBS Municipal. (required).</param>
        /// <param name="vCBS">Valor da CBS. (required).</param>
        public NfcomSefazGIBSCBS(decimal? vBC = default(decimal?), decimal? vIBSUF = default(decimal?), decimal? vIBSMun = default(decimal?), decimal? vCBS = default(decimal?))
        {
            // to ensure "vBC" is required (not null)
            if (vBC == null)
            {
                throw new ArgumentNullException("vBC is a required property for NfcomSefazGIBSCBS and cannot be null");
            }
            this.vBC = vBC;
            // to ensure "vIBSUF" is required (not null)
            if (vIBSUF == null)
            {
                throw new ArgumentNullException("vIBSUF is a required property for NfcomSefazGIBSCBS and cannot be null");
            }
            this.vIBSUF = vIBSUF;
            // to ensure "vIBSMun" is required (not null)
            if (vIBSMun == null)
            {
                throw new ArgumentNullException("vIBSMun is a required property for NfcomSefazGIBSCBS and cannot be null");
            }
            this.vIBSMun = vIBSMun;
            // to ensure "vCBS" is required (not null)
            if (vCBS == null)
            {
                throw new ArgumentNullException("vCBS is a required property for NfcomSefazGIBSCBS and cannot be null");
            }
            this.vCBS = vCBS;
        }

        /// <summary>
        /// Valor do BC.
        /// </summary>
        /// <value>Valor do BC.</value>
        [DataMember(Name = "vBC", IsRequired = true, EmitDefaultValue = true)]
        public decimal? vBC { get; set; }

        /// <summary>
        /// Valor do IBS de competência das UF.
        /// </summary>
        /// <value>Valor do IBS de competência das UF.</value>
        [DataMember(Name = "vIBSUF", IsRequired = true, EmitDefaultValue = true)]
        public decimal? vIBSUF { get; set; }

        /// <summary>
        /// Valor do IBS Municipal.
        /// </summary>
        /// <value>Valor do IBS Municipal.</value>
        [DataMember(Name = "vIBSMun", IsRequired = true, EmitDefaultValue = true)]
        public decimal? vIBSMun { get; set; }

        /// <summary>
        /// Valor da CBS.
        /// </summary>
        /// <value>Valor da CBS.</value>
        [DataMember(Name = "vCBS", IsRequired = true, EmitDefaultValue = true)]
        public decimal? vCBS { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class NfcomSefazGIBSCBS {\n");
            sb.Append("  vBC: ").Append(vBC).Append("\n");
            sb.Append("  vIBSUF: ").Append(vIBSUF).Append("\n");
            sb.Append("  vIBSMun: ").Append(vIBSMun).Append("\n");
            sb.Append("  vCBS: ").Append(vCBS).Append("\n");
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
            return this.Equals(input as NfcomSefazGIBSCBS);
        }

        /// <summary>
        /// Returns true if NfcomSefazGIBSCBS instances are equal
        /// </summary>
        /// <param name="input">Instance of NfcomSefazGIBSCBS to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(NfcomSefazGIBSCBS input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    this.vBC == input.vBC ||
                    (this.vBC != null &&
                    this.vBC.Equals(input.vBC))
                ) && 
                (
                    this.vIBSUF == input.vIBSUF ||
                    (this.vIBSUF != null &&
                    this.vIBSUF.Equals(input.vIBSUF))
                ) && 
                (
                    this.vIBSMun == input.vIBSMun ||
                    (this.vIBSMun != null &&
                    this.vIBSMun.Equals(input.vIBSMun))
                ) && 
                (
                    this.vCBS == input.vCBS ||
                    (this.vCBS != null &&
                    this.vCBS.Equals(input.vCBS))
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
                if (this.vBC != null)
                {
                    hashCode = (hashCode * 59) + this.vBC.GetHashCode();
                }
                if (this.vIBSUF != null)
                {
                    hashCode = (hashCode * 59) + this.vIBSUF.GetHashCode();
                }
                if (this.vIBSMun != null)
                {
                    hashCode = (hashCode * 59) + this.vIBSMun.GetHashCode();
                }
                if (this.vCBS != null)
                {
                    hashCode = (hashCode * 59) + this.vCBS.GetHashCode();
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
            // vBC (decimal?) minimum
            if (this.vBC < (decimal?)0)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for vBC, must be a value greater than or equal to 0.", new [] { "vBC" });
            }

            // vIBSUF (decimal?) minimum
            if (this.vIBSUF < (decimal?)0)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for vIBSUF, must be a value greater than or equal to 0.", new [] { "vIBSUF" });
            }

            // vIBSMun (decimal?) minimum
            if (this.vIBSMun < (decimal?)0)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for vIBSMun, must be a value greater than or equal to 0.", new [] { "vIBSMun" });
            }

            // vCBS (decimal?) minimum
            if (this.vCBS < (decimal?)0)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for vCBS, must be a value greater than or equal to 0.", new [] { "vCBS" });
            }

            yield break;
        }
    }

}
