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
    /// Grupo de Tributação da CBS.
    /// </summary>
    [DataContract(Name = "NfeSefazGCBS")]
    public partial class NfeSefazGCBS : IEquatable<NfeSefazGCBS>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NfeSefazGCBS" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected NfeSefazGCBS() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="NfeSefazGCBS" /> class.
        /// </summary>
        /// <param name="pCBS">Aliquota da CBS (em percentual). (required).</param>
        /// <param name="indTransicao408">Indicador de que o fornecimento se enquadra na situação do Artigo 408 da LC 214/25 (fornecimento tributado pelo PIS e COFINS).    Informar 1 somente nesse caso; então o &#x60;pCBS&#x60; pode ser zero. Só na NF-e (modelo 55) com &#x60;finNFe&#x60; 1 (normal) ou 2 (complementar)..</param>
        /// <param name="gDif">gDif.</param>
        /// <param name="gDevTrib">gDevTrib.</param>
        /// <param name="gRed">gRed.</param>
        /// <param name="gALCZFMCBS">gALCZFMCBS.</param>
        /// <param name="vCBS">Valor da CBS. (required).</param>
        public NfeSefazGCBS(decimal? pCBS = default(decimal?), int? indTransicao408 = default(int?), NfeSefazDif gDif = default(NfeSefazDif), NfeSefazDevTrib gDevTrib = default(NfeSefazDevTrib), NfeSefazRed gRed = default(NfeSefazRed), NfeSefazALCZFMCBSNFe gALCZFMCBS = default(NfeSefazALCZFMCBSNFe), decimal? vCBS = default(decimal?))
        {
            // to ensure "pCBS" is required (not null)
            if (pCBS == null)
            {
                throw new ArgumentNullException("pCBS is a required property for NfeSefazGCBS and cannot be null");
            }
            this.pCBS = pCBS;
            // to ensure "vCBS" is required (not null)
            if (vCBS == null)
            {
                throw new ArgumentNullException("vCBS is a required property for NfeSefazGCBS and cannot be null");
            }
            this.vCBS = vCBS;
            this.indTransicao408 = indTransicao408;
            this.gDif = gDif;
            this.gDevTrib = gDevTrib;
            this.gRed = gRed;
            this.gALCZFMCBS = gALCZFMCBS;
        }

        /// <summary>
        /// Aliquota da CBS (em percentual).
        /// </summary>
        /// <value>Aliquota da CBS (em percentual).</value>
        [DataMember(Name = "pCBS", IsRequired = true, EmitDefaultValue = true)]
        public decimal? pCBS { get; set; }

        /// <summary>
        /// Indicador de que o fornecimento se enquadra na situação do Artigo 408 da LC 214/25 (fornecimento tributado pelo PIS e COFINS).    Informar 1 somente nesse caso; então o &#x60;pCBS&#x60; pode ser zero. Só na NF-e (modelo 55) com &#x60;finNFe&#x60; 1 (normal) ou 2 (complementar).
        /// </summary>
        /// <value>Indicador de que o fornecimento se enquadra na situação do Artigo 408 da LC 214/25 (fornecimento tributado pelo PIS e COFINS).    Informar 1 somente nesse caso; então o &#x60;pCBS&#x60; pode ser zero. Só na NF-e (modelo 55) com &#x60;finNFe&#x60; 1 (normal) ou 2 (complementar).</value>
        [DataMember(Name = "indTransicao408", EmitDefaultValue = true)]
        public int? indTransicao408 { get; set; }

        /// <summary>
        /// Gets or Sets gDif
        /// </summary>
        [DataMember(Name = "gDif", EmitDefaultValue = false)]
        public NfeSefazDif gDif { get; set; }

        /// <summary>
        /// Gets or Sets gDevTrib
        /// </summary>
        [DataMember(Name = "gDevTrib", EmitDefaultValue = false)]
        public NfeSefazDevTrib gDevTrib { get; set; }

        /// <summary>
        /// Gets or Sets gRed
        /// </summary>
        [DataMember(Name = "gRed", EmitDefaultValue = false)]
        public NfeSefazRed gRed { get; set; }

        /// <summary>
        /// Gets or Sets gALCZFMCBS
        /// </summary>
        [DataMember(Name = "gALCZFMCBS", EmitDefaultValue = false)]
        public NfeSefazALCZFMCBSNFe gALCZFMCBS { get; set; }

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
            sb.Append("class NfeSefazGCBS {\n");
            sb.Append("  pCBS: ").Append(pCBS).Append("\n");
            sb.Append("  indTransicao408: ").Append(indTransicao408).Append("\n");
            sb.Append("  gDif: ").Append(gDif).Append("\n");
            sb.Append("  gDevTrib: ").Append(gDevTrib).Append("\n");
            sb.Append("  gRed: ").Append(gRed).Append("\n");
            sb.Append("  gALCZFMCBS: ").Append(gALCZFMCBS).Append("\n");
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
            return this.Equals(input as NfeSefazGCBS);
        }

        /// <summary>
        /// Returns true if NfeSefazGCBS instances are equal
        /// </summary>
        /// <param name="input">Instance of NfeSefazGCBS to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(NfeSefazGCBS input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    this.pCBS == input.pCBS ||
                    (this.pCBS != null &&
                    this.pCBS.Equals(input.pCBS))
                ) && 
                (
                    this.indTransicao408 == input.indTransicao408 ||
                    (this.indTransicao408 != null &&
                    this.indTransicao408.Equals(input.indTransicao408))
                ) && 
                (
                    this.gDif == input.gDif ||
                    (this.gDif != null &&
                    this.gDif.Equals(input.gDif))
                ) && 
                (
                    this.gDevTrib == input.gDevTrib ||
                    (this.gDevTrib != null &&
                    this.gDevTrib.Equals(input.gDevTrib))
                ) && 
                (
                    this.gRed == input.gRed ||
                    (this.gRed != null &&
                    this.gRed.Equals(input.gRed))
                ) && 
                (
                    this.gALCZFMCBS == input.gALCZFMCBS ||
                    (this.gALCZFMCBS != null &&
                    this.gALCZFMCBS.Equals(input.gALCZFMCBS))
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
                if (this.pCBS != null)
                {
                    hashCode = (hashCode * 59) + this.pCBS.GetHashCode();
                }
                if (this.indTransicao408 != null)
                {
                    hashCode = (hashCode * 59) + this.indTransicao408.GetHashCode();
                }
                if (this.gDif != null)
                {
                    hashCode = (hashCode * 59) + this.gDif.GetHashCode();
                }
                if (this.gDevTrib != null)
                {
                    hashCode = (hashCode * 59) + this.gDevTrib.GetHashCode();
                }
                if (this.gRed != null)
                {
                    hashCode = (hashCode * 59) + this.gRed.GetHashCode();
                }
                if (this.gALCZFMCBS != null)
                {
                    hashCode = (hashCode * 59) + this.gALCZFMCBS.GetHashCode();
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
            // pCBS (decimal?) minimum
            if (this.pCBS < (decimal?)0)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for pCBS, must be a value greater than or equal to 0.", new [] { "pCBS" });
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
