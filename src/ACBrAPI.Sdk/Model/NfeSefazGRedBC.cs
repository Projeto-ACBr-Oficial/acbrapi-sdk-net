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
    /// Grupo de Redução da Base de Cálculo. Preenchimento conforme definido nos artigos 406 e 407 da LC 214/25. Observação: preenchimento permitido se:  * indBemMovelUsado &#x3D; 2-Venda de Bens de Capital.  Informe ao menos um entre &#x60;vRedBCIBS&#x60; e &#x60;vRedBCCBS&#x60;. O grupo é obrigatório quando &#x60;indBemMovelUsado&#x60; for 2 ou 3 e houver &#x60;gIBSCBS&#x60;.
    /// </summary>
    [DataContract(Name = "NfeSefazGRedBC")]
    public partial class NfeSefazGRedBC : IEquatable<NfeSefazGRedBC>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NfeSefazGRedBC" /> class.
        /// </summary>
        /// <param name="vRedBCIBS">Valor da Redução da base de cálculo do IBS.    Conforme os artigos 406 e 407 da LC 214/25. Não pode ser maior que o &#x60;vBC&#x60;..</param>
        /// <param name="vRedBCCBS">Valor da Redução da base de cálculo da CBS.    Conforme os artigos 406 e 407 da LC 214/25. Não pode ser maior que o &#x60;vBC&#x60;..</param>
        public NfeSefazGRedBC(decimal? vRedBCIBS = default(decimal?), decimal? vRedBCCBS = default(decimal?))
        {
            this.vRedBCIBS = vRedBCIBS;
            this.vRedBCCBS = vRedBCCBS;
        }

        /// <summary>
        /// Valor da Redução da base de cálculo do IBS.    Conforme os artigos 406 e 407 da LC 214/25. Não pode ser maior que o &#x60;vBC&#x60;.
        /// </summary>
        /// <value>Valor da Redução da base de cálculo do IBS.    Conforme os artigos 406 e 407 da LC 214/25. Não pode ser maior que o &#x60;vBC&#x60;.</value>
        [DataMember(Name = "vRedBCIBS", EmitDefaultValue = true)]
        public decimal? vRedBCIBS { get; set; }

        /// <summary>
        /// Valor da Redução da base de cálculo da CBS.    Conforme os artigos 406 e 407 da LC 214/25. Não pode ser maior que o &#x60;vBC&#x60;.
        /// </summary>
        /// <value>Valor da Redução da base de cálculo da CBS.    Conforme os artigos 406 e 407 da LC 214/25. Não pode ser maior que o &#x60;vBC&#x60;.</value>
        [DataMember(Name = "vRedBCCBS", EmitDefaultValue = true)]
        public decimal? vRedBCCBS { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class NfeSefazGRedBC {\n");
            sb.Append("  vRedBCIBS: ").Append(vRedBCIBS).Append("\n");
            sb.Append("  vRedBCCBS: ").Append(vRedBCCBS).Append("\n");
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
            return this.Equals(input as NfeSefazGRedBC);
        }

        /// <summary>
        /// Returns true if NfeSefazGRedBC instances are equal
        /// </summary>
        /// <param name="input">Instance of NfeSefazGRedBC to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(NfeSefazGRedBC input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    this.vRedBCIBS == input.vRedBCIBS ||
                    (this.vRedBCIBS != null &&
                    this.vRedBCIBS.Equals(input.vRedBCIBS))
                ) && 
                (
                    this.vRedBCCBS == input.vRedBCCBS ||
                    (this.vRedBCCBS != null &&
                    this.vRedBCCBS.Equals(input.vRedBCCBS))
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
                if (this.vRedBCIBS != null)
                {
                    hashCode = (hashCode * 59) + this.vRedBCIBS.GetHashCode();
                }
                if (this.vRedBCCBS != null)
                {
                    hashCode = (hashCode * 59) + this.vRedBCCBS.GetHashCode();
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
            // vRedBCIBS (decimal?) minimum
            if (this.vRedBCIBS < (decimal?)0)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for vRedBCIBS, must be a value greater than or equal to 0.", new [] { "vRedBCIBS" });
            }

            // vRedBCCBS (decimal?) minimum
            if (this.vRedBCCBS < (decimal?)0)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for vRedBCCBS, must be a value greater than or equal to 0.", new [] { "vRedBCCBS" });
            }

            yield break;
        }
    }

}
