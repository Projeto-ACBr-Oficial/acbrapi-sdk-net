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
    /// Grupo de referências de notas de antecipação de pagamento.
    /// </summary>
    [DataContract(Name = "NfeSefazGRefNFe")]
    public partial class NfeSefazGRefNFe : IEquatable<NfeSefazGRefNFe>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NfeSefazGRefNFe" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected NfeSefazGRefNFe() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="NfeSefazGRefNFe" /> class.
        /// </summary>
        /// <param name="refNFe">Chave de acesso da NF-e de antecipação de pagamento. (required).</param>
        public NfeSefazGRefNFe(string refNFe = default(string))
        {
            // to ensure "refNFe" is required (not null)
            if (refNFe == null)
            {
                throw new ArgumentNullException("refNFe is a required property for NfeSefazGRefNFe and cannot be null");
            }
            this.refNFe = refNFe;
        }

        /// <summary>
        /// Chave de acesso da NF-e de antecipação de pagamento.
        /// </summary>
        /// <value>Chave de acesso da NF-e de antecipação de pagamento.</value>
        [DataMember(Name = "refNFe", IsRequired = true, EmitDefaultValue = true)]
        public string refNFe { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class NfeSefazGRefNFe {\n");
            sb.Append("  refNFe: ").Append(refNFe).Append("\n");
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
            return this.Equals(input as NfeSefazGRefNFe);
        }

        /// <summary>
        /// Returns true if NfeSefazGRefNFe instances are equal
        /// </summary>
        /// <param name="input">Instance of NfeSefazGRefNFe to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(NfeSefazGRefNFe input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    this.refNFe == input.refNFe ||
                    (this.refNFe != null &&
                    this.refNFe.Equals(input.refNFe))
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
                if (this.refNFe != null)
                {
                    hashCode = (hashCode * 59) + this.refNFe.GetHashCode();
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
            // refNFe (string) maxLength
            if (this.refNFe != null && this.refNFe.Length > 44)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for refNFe, length must be less than 44.", new [] { "refNFe" });
            }

            yield break;
        }
    }

}
