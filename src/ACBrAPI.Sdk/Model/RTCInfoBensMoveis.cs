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
    /// Grupo de informações relativas aos bens móveis objetos de locação.  *Disponível a partir da NT 009 (leiaute 009.1.01).*
    /// </summary>
    [DataContract(Name = "RTCInfoBensMoveis")]
    public partial class RTCInfoBensMoveis : IEquatable<RTCInfoBensMoveis>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RTCInfoBensMoveis" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected RTCInfoBensMoveis() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="RTCInfoBensMoveis" /> class.
        /// </summary>
        /// <param name="cNCMBemMovel">Código da Nomenclatura Comum do Mercosul (NCM) do bem móvel objeto da locação. (required).</param>
        /// <param name="xNCMBemMovel">Descrição do Bem Móvel objeto da locação. (required).</param>
        /// <param name="qtdNCMBemMovel">Quantidade do Bem Móvel objeto da locação. (required).</param>
        public RTCInfoBensMoveis(string cNCMBemMovel = default(string), string xNCMBemMovel = default(string), int? qtdNCMBemMovel = default(int?))
        {
            // to ensure "cNCMBemMovel" is required (not null)
            if (cNCMBemMovel == null)
            {
                throw new ArgumentNullException("cNCMBemMovel is a required property for RTCInfoBensMoveis and cannot be null");
            }
            this.cNCMBemMovel = cNCMBemMovel;
            // to ensure "xNCMBemMovel" is required (not null)
            if (xNCMBemMovel == null)
            {
                throw new ArgumentNullException("xNCMBemMovel is a required property for RTCInfoBensMoveis and cannot be null");
            }
            this.xNCMBemMovel = xNCMBemMovel;
            // to ensure "qtdNCMBemMovel" is required (not null)
            if (qtdNCMBemMovel == null)
            {
                throw new ArgumentNullException("qtdNCMBemMovel is a required property for RTCInfoBensMoveis and cannot be null");
            }
            this.qtdNCMBemMovel = qtdNCMBemMovel;
        }

        /// <summary>
        /// Código da Nomenclatura Comum do Mercosul (NCM) do bem móvel objeto da locação.
        /// </summary>
        /// <value>Código da Nomenclatura Comum do Mercosul (NCM) do bem móvel objeto da locação.</value>
        [DataMember(Name = "cNCMBemMovel", IsRequired = true, EmitDefaultValue = true)]
        public string cNCMBemMovel { get; set; }

        /// <summary>
        /// Descrição do Bem Móvel objeto da locação.
        /// </summary>
        /// <value>Descrição do Bem Móvel objeto da locação.</value>
        [DataMember(Name = "xNCMBemMovel", IsRequired = true, EmitDefaultValue = true)]
        public string xNCMBemMovel { get; set; }

        /// <summary>
        /// Quantidade do Bem Móvel objeto da locação.
        /// </summary>
        /// <value>Quantidade do Bem Móvel objeto da locação.</value>
        [DataMember(Name = "qtdNCMBemMovel", IsRequired = true, EmitDefaultValue = true)]
        public int? qtdNCMBemMovel { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class RTCInfoBensMoveis {\n");
            sb.Append("  cNCMBemMovel: ").Append(cNCMBemMovel).Append("\n");
            sb.Append("  xNCMBemMovel: ").Append(xNCMBemMovel).Append("\n");
            sb.Append("  qtdNCMBemMovel: ").Append(qtdNCMBemMovel).Append("\n");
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
            return this.Equals(input as RTCInfoBensMoveis);
        }

        /// <summary>
        /// Returns true if RTCInfoBensMoveis instances are equal
        /// </summary>
        /// <param name="input">Instance of RTCInfoBensMoveis to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(RTCInfoBensMoveis input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    this.cNCMBemMovel == input.cNCMBemMovel ||
                    (this.cNCMBemMovel != null &&
                    this.cNCMBemMovel.Equals(input.cNCMBemMovel))
                ) && 
                (
                    this.xNCMBemMovel == input.xNCMBemMovel ||
                    (this.xNCMBemMovel != null &&
                    this.xNCMBemMovel.Equals(input.xNCMBemMovel))
                ) && 
                (
                    this.qtdNCMBemMovel == input.qtdNCMBemMovel ||
                    (this.qtdNCMBemMovel != null &&
                    this.qtdNCMBemMovel.Equals(input.qtdNCMBemMovel))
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
                if (this.cNCMBemMovel != null)
                {
                    hashCode = (hashCode * 59) + this.cNCMBemMovel.GetHashCode();
                }
                if (this.xNCMBemMovel != null)
                {
                    hashCode = (hashCode * 59) + this.xNCMBemMovel.GetHashCode();
                }
                if (this.qtdNCMBemMovel != null)
                {
                    hashCode = (hashCode * 59) + this.qtdNCMBemMovel.GetHashCode();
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
            // cNCMBemMovel (string) maxLength
            if (this.cNCMBemMovel != null && this.cNCMBemMovel.Length > 8)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for cNCMBemMovel, length must be less than 8.", new [] { "cNCMBemMovel" });
            }

            // xNCMBemMovel (string) maxLength
            if (this.xNCMBemMovel != null && this.xNCMBemMovel.Length > 150)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for xNCMBemMovel, length must be less than 150.", new [] { "xNCMBemMovel" });
            }

            // xNCMBemMovel (string) minLength
            if (this.xNCMBemMovel != null && this.xNCMBemMovel.Length < 1)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for xNCMBemMovel, length must be greater than 1.", new [] { "xNCMBemMovel" });
            }

            // qtdNCMBemMovel (int?) maximum
            if (this.qtdNCMBemMovel > (int?)999)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for qtdNCMBemMovel, must be a value less than or equal to 999.", new [] { "qtdNCMBemMovel" });
            }

            // qtdNCMBemMovel (int?) minimum
            if (this.qtdNCMBemMovel < (int?)0)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for qtdNCMBemMovel, must be a value greater than or equal to 0.", new [] { "qtdNCMBemMovel" });
            }

            yield break;
        }
    }

}
