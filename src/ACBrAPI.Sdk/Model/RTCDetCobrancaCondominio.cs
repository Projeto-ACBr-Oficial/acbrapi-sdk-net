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
    /// Grupo de informações relativas ao detalhamento das cobranças.
    /// </summary>
    [DataContract(Name = "RTCDetCobrancaCondominio")]
    public partial class RTCDetCobrancaCondominio : IEquatable<RTCDetCobrancaCondominio>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RTCDetCobrancaCondominio" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected RTCDetCobrancaCondominio() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="RTCDetCobrancaCondominio" /> class.
        /// </summary>
        /// <param name="tpDetCobranca">o valor de tpDetCobranca deve ter correlação com o valor informado em tpCobranca:  * Se tpCobranca &#x3D; 01 então tpDetCobranca &#x3D; (001, 002, 003, 004, 005, 006, 018, 035, 036 ou 999). (required).</param>
        /// <param name="xTpDetCobranca">Descrição do tipo de detalhamento da cobrança.  Somente deve ser informado quando tpDetCobranca &#x3D; 999..</param>
        /// <param name="vDetCobranca">Valor detalhado da cobrança em R$ que irá compor vCobranca. (required).</param>
        public RTCDetCobrancaCondominio(string tpDetCobranca = default(string), string xTpDetCobranca = default(string), decimal? vDetCobranca = default(decimal?))
        {
            // to ensure "tpDetCobranca" is required (not null)
            if (tpDetCobranca == null)
            {
                throw new ArgumentNullException("tpDetCobranca is a required property for RTCDetCobrancaCondominio and cannot be null");
            }
            this.tpDetCobranca = tpDetCobranca;
            // to ensure "vDetCobranca" is required (not null)
            if (vDetCobranca == null)
            {
                throw new ArgumentNullException("vDetCobranca is a required property for RTCDetCobrancaCondominio and cannot be null");
            }
            this.vDetCobranca = vDetCobranca;
            this.xTpDetCobranca = xTpDetCobranca;
        }

        /// <summary>
        /// o valor de tpDetCobranca deve ter correlação com o valor informado em tpCobranca:  * Se tpCobranca &#x3D; 01 então tpDetCobranca &#x3D; (001, 002, 003, 004, 005, 006, 018, 035, 036 ou 999).
        /// </summary>
        /// <value>o valor de tpDetCobranca deve ter correlação com o valor informado em tpCobranca:  * Se tpCobranca &#x3D; 01 então tpDetCobranca &#x3D; (001, 002, 003, 004, 005, 006, 018, 035, 036 ou 999).</value>
        [DataMember(Name = "tpDetCobranca", IsRequired = true, EmitDefaultValue = true)]
        public string tpDetCobranca { get; set; }

        /// <summary>
        /// Descrição do tipo de detalhamento da cobrança.  Somente deve ser informado quando tpDetCobranca &#x3D; 999.
        /// </summary>
        /// <value>Descrição do tipo de detalhamento da cobrança.  Somente deve ser informado quando tpDetCobranca &#x3D; 999.</value>
        [DataMember(Name = "xTpDetCobranca", EmitDefaultValue = true)]
        public string xTpDetCobranca { get; set; }

        /// <summary>
        /// Valor detalhado da cobrança em R$ que irá compor vCobranca.
        /// </summary>
        /// <value>Valor detalhado da cobrança em R$ que irá compor vCobranca.</value>
        [DataMember(Name = "vDetCobranca", IsRequired = true, EmitDefaultValue = true)]
        public decimal? vDetCobranca { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class RTCDetCobrancaCondominio {\n");
            sb.Append("  tpDetCobranca: ").Append(tpDetCobranca).Append("\n");
            sb.Append("  xTpDetCobranca: ").Append(xTpDetCobranca).Append("\n");
            sb.Append("  vDetCobranca: ").Append(vDetCobranca).Append("\n");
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
            return this.Equals(input as RTCDetCobrancaCondominio);
        }

        /// <summary>
        /// Returns true if RTCDetCobrancaCondominio instances are equal
        /// </summary>
        /// <param name="input">Instance of RTCDetCobrancaCondominio to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(RTCDetCobrancaCondominio input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    this.tpDetCobranca == input.tpDetCobranca ||
                    (this.tpDetCobranca != null &&
                    this.tpDetCobranca.Equals(input.tpDetCobranca))
                ) && 
                (
                    this.xTpDetCobranca == input.xTpDetCobranca ||
                    (this.xTpDetCobranca != null &&
                    this.xTpDetCobranca.Equals(input.xTpDetCobranca))
                ) && 
                (
                    this.vDetCobranca == input.vDetCobranca ||
                    (this.vDetCobranca != null &&
                    this.vDetCobranca.Equals(input.vDetCobranca))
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
                if (this.tpDetCobranca != null)
                {
                    hashCode = (hashCode * 59) + this.tpDetCobranca.GetHashCode();
                }
                if (this.xTpDetCobranca != null)
                {
                    hashCode = (hashCode * 59) + this.xTpDetCobranca.GetHashCode();
                }
                if (this.vDetCobranca != null)
                {
                    hashCode = (hashCode * 59) + this.vDetCobranca.GetHashCode();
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
            // xTpDetCobranca (string) maxLength
            if (this.xTpDetCobranca != null && this.xTpDetCobranca.Length > 150)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for xTpDetCobranca, length must be less than 150.", new [] { "xTpDetCobranca" });
            }

            // xTpDetCobranca (string) minLength
            if (this.xTpDetCobranca != null && this.xTpDetCobranca.Length < 1)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for xTpDetCobranca, length must be greater than 1.", new [] { "xTpDetCobranca" });
            }

            // vDetCobranca (decimal?) minimum
            if (this.vDetCobranca < (decimal?)0)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for vDetCobranca, must be a value greater than or equal to 0.", new [] { "vDetCobranca" });
            }

            yield break;
        }
    }

}
