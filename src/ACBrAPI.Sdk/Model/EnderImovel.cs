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
    /// Grupo de informações do endereço do imóvel.
    /// </summary>
    [DataContract(Name = "EnderImovel")]
    public partial class EnderImovel : IEquatable<EnderImovel>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="EnderImovel" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected EnderImovel() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="EnderImovel" /> class.
        /// </summary>
        /// <param name="cEP">Código numérico do Endereçamento Postal nacional (CEP) do endereço do imóvel. (required).</param>
        /// <param name="xLgr">Tipo e nome do logradouro do endereço do imóvel. (required).</param>
        /// <param name="tpLgr">Tipo do Logradouro.    **Atenção**: Para emissões pelo Sistema Nacional NFS-e, esse campo é ignorado..</param>
        /// <param name="nro">Número no logradouro do endereço do imóvel. (required).</param>
        /// <param name="xCpl">Complemento do endereço do imóvel..</param>
        /// <param name="xBairro">Bairro do endereço do imóvel..</param>
        public EnderImovel(string cEP = default(string), string xLgr = default(string), string tpLgr = default(string), string nro = default(string), string xCpl = default(string), string xBairro = default(string))
        {
            // to ensure "cEP" is required (not null)
            if (cEP == null)
            {
                throw new ArgumentNullException("cEP is a required property for EnderImovel and cannot be null");
            }
            this.CEP = cEP;
            // to ensure "xLgr" is required (not null)
            if (xLgr == null)
            {
                throw new ArgumentNullException("xLgr is a required property for EnderImovel and cannot be null");
            }
            this.xLgr = xLgr;
            // to ensure "nro" is required (not null)
            if (nro == null)
            {
                throw new ArgumentNullException("nro is a required property for EnderImovel and cannot be null");
            }
            this.nro = nro;
            this.tpLgr = tpLgr;
            this.xCpl = xCpl;
            this.xBairro = xBairro;
        }

        /// <summary>
        /// Código numérico do Endereçamento Postal nacional (CEP) do endereço do imóvel.
        /// </summary>
        /// <value>Código numérico do Endereçamento Postal nacional (CEP) do endereço do imóvel.</value>
        [DataMember(Name = "CEP", IsRequired = true, EmitDefaultValue = true)]
        public string CEP { get; set; }

        /// <summary>
        /// Tipo e nome do logradouro do endereço do imóvel.
        /// </summary>
        /// <value>Tipo e nome do logradouro do endereço do imóvel.</value>
        [DataMember(Name = "xLgr", IsRequired = true, EmitDefaultValue = true)]
        public string xLgr { get; set; }

        /// <summary>
        /// Tipo do Logradouro.    **Atenção**: Para emissões pelo Sistema Nacional NFS-e, esse campo é ignorado.
        /// </summary>
        /// <value>Tipo do Logradouro.    **Atenção**: Para emissões pelo Sistema Nacional NFS-e, esse campo é ignorado.</value>
        [DataMember(Name = "tpLgr", EmitDefaultValue = true)]
        public string tpLgr { get; set; }

        /// <summary>
        /// Número no logradouro do endereço do imóvel.
        /// </summary>
        /// <value>Número no logradouro do endereço do imóvel.</value>
        [DataMember(Name = "nro", IsRequired = true, EmitDefaultValue = true)]
        public string nro { get; set; }

        /// <summary>
        /// Complemento do endereço do imóvel.
        /// </summary>
        /// <value>Complemento do endereço do imóvel.</value>
        [DataMember(Name = "xCpl", EmitDefaultValue = true)]
        public string xCpl { get; set; }

        /// <summary>
        /// Bairro do endereço do imóvel.
        /// </summary>
        /// <value>Bairro do endereço do imóvel.</value>
        [DataMember(Name = "xBairro", EmitDefaultValue = true)]
        public string xBairro { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class EnderImovel {\n");
            sb.Append("  CEP: ").Append(CEP).Append("\n");
            sb.Append("  xLgr: ").Append(xLgr).Append("\n");
            sb.Append("  tpLgr: ").Append(tpLgr).Append("\n");
            sb.Append("  nro: ").Append(nro).Append("\n");
            sb.Append("  xCpl: ").Append(xCpl).Append("\n");
            sb.Append("  xBairro: ").Append(xBairro).Append("\n");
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
            return this.Equals(input as EnderImovel);
        }

        /// <summary>
        /// Returns true if EnderImovel instances are equal
        /// </summary>
        /// <param name="input">Instance of EnderImovel to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(EnderImovel input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    this.CEP == input.CEP ||
                    (this.CEP != null &&
                    this.CEP.Equals(input.CEP))
                ) && 
                (
                    this.xLgr == input.xLgr ||
                    (this.xLgr != null &&
                    this.xLgr.Equals(input.xLgr))
                ) && 
                (
                    this.tpLgr == input.tpLgr ||
                    (this.tpLgr != null &&
                    this.tpLgr.Equals(input.tpLgr))
                ) && 
                (
                    this.nro == input.nro ||
                    (this.nro != null &&
                    this.nro.Equals(input.nro))
                ) && 
                (
                    this.xCpl == input.xCpl ||
                    (this.xCpl != null &&
                    this.xCpl.Equals(input.xCpl))
                ) && 
                (
                    this.xBairro == input.xBairro ||
                    (this.xBairro != null &&
                    this.xBairro.Equals(input.xBairro))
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
                if (this.CEP != null)
                {
                    hashCode = (hashCode * 59) + this.CEP.GetHashCode();
                }
                if (this.xLgr != null)
                {
                    hashCode = (hashCode * 59) + this.xLgr.GetHashCode();
                }
                if (this.tpLgr != null)
                {
                    hashCode = (hashCode * 59) + this.tpLgr.GetHashCode();
                }
                if (this.nro != null)
                {
                    hashCode = (hashCode * 59) + this.nro.GetHashCode();
                }
                if (this.xCpl != null)
                {
                    hashCode = (hashCode * 59) + this.xCpl.GetHashCode();
                }
                if (this.xBairro != null)
                {
                    hashCode = (hashCode * 59) + this.xBairro.GetHashCode();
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
            // xLgr (string) maxLength
            if (this.xLgr != null && this.xLgr.Length > 255)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for xLgr, length must be less than 255.", new [] { "xLgr" });
            }

            // xLgr (string) minLength
            if (this.xLgr != null && this.xLgr.Length < 1)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for xLgr, length must be greater than 1.", new [] { "xLgr" });
            }

            // nro (string) maxLength
            if (this.nro != null && this.nro.Length > 60)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for nro, length must be less than 60.", new [] { "nro" });
            }

            // nro (string) minLength
            if (this.nro != null && this.nro.Length < 1)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for nro, length must be greater than 1.", new [] { "nro" });
            }

            // xCpl (string) maxLength
            if (this.xCpl != null && this.xCpl.Length > 156)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for xCpl, length must be less than 156.", new [] { "xCpl" });
            }

            // xCpl (string) minLength
            if (this.xCpl != null && this.xCpl.Length < 1)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for xCpl, length must be greater than 1.", new [] { "xCpl" });
            }

            // xBairro (string) maxLength
            if (this.xBairro != null && this.xBairro.Length > 60)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for xBairro, length must be less than 60.", new [] { "xBairro" });
            }

            // xBairro (string) minLength
            if (this.xBairro != null && this.xBairro.Length < 1)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for xBairro, length must be greater than 1.", new [] { "xBairro" });
            }

            yield break;
        }
    }

}
