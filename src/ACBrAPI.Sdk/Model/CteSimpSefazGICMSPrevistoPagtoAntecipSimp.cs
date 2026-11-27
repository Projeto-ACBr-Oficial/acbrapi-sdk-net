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
    /// Grupo utilizado exclusivamente na determinação da BC de IBS e CBS em cenários específicos de pagamento antecipado.  informar nas hipóteses:  * tpPagAnt &#x3D; 1 - Pagamento Antecipado.
    /// </summary>
    [DataContract(Name = "CteSimpSefazGICMSPrevistoPagtoAntecipSimp")]
    public partial class CteSimpSefazGICMSPrevistoPagtoAntecipSimp : IEquatable<CteSimpSefazGICMSPrevistoPagtoAntecipSimp>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CteSimpSefazGICMSPrevistoPagtoAntecipSimp" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected CteSimpSefazGICMSPrevistoPagtoAntecipSimp() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="CteSimpSefazGICMSPrevistoPagtoAntecipSimp" /> class.
        /// </summary>
        /// <param name="vICMSPrevisto">Valor do ICMS a incidir no momento do fornecimento futuro.  Observação: Em cenários onde não há valor de ICMS devido, informar 0. (required).</param>
        public CteSimpSefazGICMSPrevistoPagtoAntecipSimp(decimal? vICMSPrevisto = default(decimal?))
        {
            // to ensure "vICMSPrevisto" is required (not null)
            if (vICMSPrevisto == null)
            {
                throw new ArgumentNullException("vICMSPrevisto is a required property for CteSimpSefazGICMSPrevistoPagtoAntecipSimp and cannot be null");
            }
            this.vICMSPrevisto = vICMSPrevisto;
        }

        /// <summary>
        /// Valor do ICMS a incidir no momento do fornecimento futuro.  Observação: Em cenários onde não há valor de ICMS devido, informar 0.
        /// </summary>
        /// <value>Valor do ICMS a incidir no momento do fornecimento futuro.  Observação: Em cenários onde não há valor de ICMS devido, informar 0.</value>
        [DataMember(Name = "vICMSPrevisto", IsRequired = true, EmitDefaultValue = true)]
        public decimal? vICMSPrevisto { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class CteSimpSefazGICMSPrevistoPagtoAntecipSimp {\n");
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
            return this.Equals(input as CteSimpSefazGICMSPrevistoPagtoAntecipSimp);
        }

        /// <summary>
        /// Returns true if CteSimpSefazGICMSPrevistoPagtoAntecipSimp instances are equal
        /// </summary>
        /// <param name="input">Instance of CteSimpSefazGICMSPrevistoPagtoAntecipSimp to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CteSimpSefazGICMSPrevistoPagtoAntecipSimp input)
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
