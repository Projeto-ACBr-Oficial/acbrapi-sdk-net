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
    /// Grupo de Identificação Adicional.
    /// </summary>
    [DataContract(Name = "NfeSefazIdentificacaoAdicional")]
    public partial class NfeSefazIdentificacaoAdicional : IEquatable<NfeSefazIdentificacaoAdicional>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NfeSefazIdentificacaoAdicional" /> class.
        /// </summary>
        /// <param name="cPFAdicional">CPF adicional da mesma pessoa.    Informe &#x60;CPFAdicional&#x60; ou &#x60;CNPJAdicional&#x60;, nunca os dois..</param>
        /// <param name="cNPJAdicional">CNPJ adicional da mesma pessoa.    Informe &#x60;CPFAdicional&#x60; ou &#x60;CNPJAdicional&#x60;, nunca os dois..</param>
        public NfeSefazIdentificacaoAdicional(string cPFAdicional = default(string), string cNPJAdicional = default(string))
        {
            this.CPFAdicional = cPFAdicional;
            this.CNPJAdicional = cNPJAdicional;
        }

        /// <summary>
        /// CPF adicional da mesma pessoa.    Informe &#x60;CPFAdicional&#x60; ou &#x60;CNPJAdicional&#x60;, nunca os dois.
        /// </summary>
        /// <value>CPF adicional da mesma pessoa.    Informe &#x60;CPFAdicional&#x60; ou &#x60;CNPJAdicional&#x60;, nunca os dois.</value>
        [DataMember(Name = "CPFAdicional", EmitDefaultValue = true)]
        public string CPFAdicional { get; set; }

        /// <summary>
        /// CNPJ adicional da mesma pessoa.    Informe &#x60;CPFAdicional&#x60; ou &#x60;CNPJAdicional&#x60;, nunca os dois.
        /// </summary>
        /// <value>CNPJ adicional da mesma pessoa.    Informe &#x60;CPFAdicional&#x60; ou &#x60;CNPJAdicional&#x60;, nunca os dois.</value>
        [DataMember(Name = "CNPJAdicional", EmitDefaultValue = true)]
        public string CNPJAdicional { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class NfeSefazIdentificacaoAdicional {\n");
            sb.Append("  CPFAdicional: ").Append(CPFAdicional).Append("\n");
            sb.Append("  CNPJAdicional: ").Append(CNPJAdicional).Append("\n");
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
            return this.Equals(input as NfeSefazIdentificacaoAdicional);
        }

        /// <summary>
        /// Returns true if NfeSefazIdentificacaoAdicional instances are equal
        /// </summary>
        /// <param name="input">Instance of NfeSefazIdentificacaoAdicional to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(NfeSefazIdentificacaoAdicional input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    this.CPFAdicional == input.CPFAdicional ||
                    (this.CPFAdicional != null &&
                    this.CPFAdicional.Equals(input.CPFAdicional))
                ) && 
                (
                    this.CNPJAdicional == input.CNPJAdicional ||
                    (this.CNPJAdicional != null &&
                    this.CNPJAdicional.Equals(input.CNPJAdicional))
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
                if (this.CPFAdicional != null)
                {
                    hashCode = (hashCode * 59) + this.CPFAdicional.GetHashCode();
                }
                if (this.CNPJAdicional != null)
                {
                    hashCode = (hashCode * 59) + this.CNPJAdicional.GetHashCode();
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
            // CPFAdicional (string) maxLength
            if (this.CPFAdicional != null && this.CPFAdicional.Length > 11)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for CPFAdicional, length must be less than 11.", new [] { "CPFAdicional" });
            }

            // CNPJAdicional (string) maxLength
            if (this.CNPJAdicional != null && this.CNPJAdicional.Length > 14)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for CNPJAdicional, length must be less than 14.", new [] { "CNPJAdicional" });
            }

            yield break;
        }
    }

}
