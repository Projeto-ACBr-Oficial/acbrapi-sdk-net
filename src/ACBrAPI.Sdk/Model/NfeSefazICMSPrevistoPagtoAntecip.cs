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
    /// Grupo do ICMS Previsto no Pagamento Antecipado.
    /// </summary>
    [DataContract(Name = "NfeSefazICMSPrevistoPagtoAntecip")]
    public partial class NfeSefazICMSPrevistoPagtoAntecip : IEquatable<NfeSefazICMSPrevistoPagtoAntecip>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NfeSefazICMSPrevistoPagtoAntecip" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected NfeSefazICMSPrevistoPagtoAntecip() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="NfeSefazICMSPrevistoPagtoAntecip" /> class.
        /// </summary>
        /// <param name="vICMSPrevisto">Valor do ICMS que incidirá no momento do fornecimento futuro. (required).</param>
        public NfeSefazICMSPrevistoPagtoAntecip(decimal? vICMSPrevisto = default(decimal?))
        {
            // to ensure "vICMSPrevisto" is required (not null)
            if (vICMSPrevisto == null)
            {
                throw new ArgumentNullException("vICMSPrevisto is a required property for NfeSefazICMSPrevistoPagtoAntecip and cannot be null");
            }
            this.vICMSPrevisto = vICMSPrevisto;
        }

        /// <summary>
        /// Valor do ICMS que incidirá no momento do fornecimento futuro.
        /// </summary>
        /// <value>Valor do ICMS que incidirá no momento do fornecimento futuro.</value>
        [DataMember(Name = "vICMSPrevisto", IsRequired = true, EmitDefaultValue = true)]
        public decimal? vICMSPrevisto { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class NfeSefazICMSPrevistoPagtoAntecip {\n");
            sb.Append("  vICMSPrevisto: ").Append(vICMSPrevisto).Append("\n");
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
            return this.Equals(input as NfeSefazICMSPrevistoPagtoAntecip);
        }

        /// <summary>
        /// Returns true if NfeSefazICMSPrevistoPagtoAntecip instances are equal
        /// </summary>
        /// <param name="input">Instance of NfeSefazICMSPrevistoPagtoAntecip to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(NfeSefazICMSPrevistoPagtoAntecip input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    this.vICMSPrevisto == input.vICMSPrevisto ||
                    (this.vICMSPrevisto != null &&
                    this.vICMSPrevisto.Equals(input.vICMSPrevisto))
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
                if (this.vICMSPrevisto != null)
                {
                    hashCode = (hashCode * 59) + this.vICMSPrevisto.GetHashCode();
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
            // vICMSPrevisto (decimal?) minimum
            if (this.vICMSPrevisto < (decimal?)0)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for vICMSPrevisto, must be a value greater than or equal to 0.", new [] { "vICMSPrevisto" });
            }

            yield break;
        }
    }

}
