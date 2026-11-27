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
    /// Grupo de informações de multa e juros.
    /// </summary>
    [DataContract(Name = "CteSimpSefazGMultaJurosSimp")]
    public partial class CteSimpSefazGMultaJurosSimp : IEquatable<CteSimpSefazGMultaJurosSimp>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CteSimpSefazGMultaJurosSimp" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected CteSimpSefazGMultaJurosSimp() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="CteSimpSefazGMultaJurosSimp" /> class.
        /// </summary>
        /// <param name="chCTeRef">Chave de acesso do CTe Referenciado para cobrar multa e juros. (required).</param>
        public CteSimpSefazGMultaJurosSimp(string chCTeRef = default(string))
        {
            // to ensure "chCTeRef" is required (not null)
            if (chCTeRef == null)
            {
                throw new ArgumentNullException("chCTeRef is a required property for CteSimpSefazGMultaJurosSimp and cannot be null");
            }
            this.chCTeRef = chCTeRef;
        }

        /// <summary>
        /// Chave de acesso do CTe Referenciado para cobrar multa e juros.
        /// </summary>
        /// <value>Chave de acesso do CTe Referenciado para cobrar multa e juros.</value>
        [DataMember(Name = "chCTeRef", IsRequired = true, EmitDefaultValue = true)]
        public string chCTeRef { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class CteSimpSefazGMultaJurosSimp {\n");
            sb.Append("  chCTeRef: ").Append(chCTeRef).Append("\n");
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
            return this.Equals(input as CteSimpSefazGMultaJurosSimp);
        }

        /// <summary>
        /// Returns true if CteSimpSefazGMultaJurosSimp instances are equal
        /// </summary>
        /// <param name="input">Instance of CteSimpSefazGMultaJurosSimp to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CteSimpSefazGMultaJurosSimp input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    this.chCTeRef == input.chCTeRef ||
                    (this.chCTeRef != null &&
                    this.chCTeRef.Equals(input.chCTeRef))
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
                if (this.chCTeRef != null)
                {
                    hashCode = (hashCode * 59) + this.chCTeRef.GetHashCode();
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
            // chCTeRef (string) maxLength
            if (this.chCTeRef != null && this.chCTeRef.Length > 44)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for chCTeRef, length must be less than 44.", new [] { "chCTeRef" });
            }

            yield break;
        }
    }

}
