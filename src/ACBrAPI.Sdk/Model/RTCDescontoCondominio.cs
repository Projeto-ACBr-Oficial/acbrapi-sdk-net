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
    /// Grupo de informações dos descontos concedidos nas taxas e demais valores condominiais cobrados do condômino.
    /// </summary>
    [DataContract(Name = "RTCDescontoCondominio")]
    public partial class RTCDescontoCondominio : IEquatable<RTCDescontoCondominio>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RTCDescontoCondominio" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected RTCDescontoCondominio() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="RTCDescontoCondominio" /> class.
        /// </summary>
        /// <param name="tpDesconto">Tipo do desconto:  * 1 - Desconto Incondicionado  * 2 - Desconto Condicionado (required).</param>
        /// <param name="xTpDesconto">Descrição do tipo do desconto aplicado pelo Condomínio. (required).</param>
        /// <param name="vDesconto">Valor do desconto em R$.  Os valores informados em vDesconto devem corresponder aos valores de vDescIncond e vDescCond, conforme o tipo de desconto (tpDesconto) informado. (required).</param>
        public RTCDescontoCondominio(int? tpDesconto = default(int?), string xTpDesconto = default(string), decimal? vDesconto = default(decimal?))
        {
            // to ensure "tpDesconto" is required (not null)
            if (tpDesconto == null)
            {
                throw new ArgumentNullException("tpDesconto is a required property for RTCDescontoCondominio and cannot be null");
            }
            this.tpDesconto = tpDesconto;
            // to ensure "xTpDesconto" is required (not null)
            if (xTpDesconto == null)
            {
                throw new ArgumentNullException("xTpDesconto is a required property for RTCDescontoCondominio and cannot be null");
            }
            this.xTpDesconto = xTpDesconto;
            // to ensure "vDesconto" is required (not null)
            if (vDesconto == null)
            {
                throw new ArgumentNullException("vDesconto is a required property for RTCDescontoCondominio and cannot be null");
            }
            this.vDesconto = vDesconto;
        }

        /// <summary>
        /// Tipo do desconto:  * 1 - Desconto Incondicionado  * 2 - Desconto Condicionado
        /// </summary>
        /// <value>Tipo do desconto:  * 1 - Desconto Incondicionado  * 2 - Desconto Condicionado</value>
        [DataMember(Name = "tpDesconto", IsRequired = true, EmitDefaultValue = true)]
        public int? tpDesconto { get; set; }

        /// <summary>
        /// Descrição do tipo do desconto aplicado pelo Condomínio.
        /// </summary>
        /// <value>Descrição do tipo do desconto aplicado pelo Condomínio.</value>
        [DataMember(Name = "xTpDesconto", IsRequired = true, EmitDefaultValue = true)]
        public string xTpDesconto { get; set; }

        /// <summary>
        /// Valor do desconto em R$.  Os valores informados em vDesconto devem corresponder aos valores de vDescIncond e vDescCond, conforme o tipo de desconto (tpDesconto) informado.
        /// </summary>
        /// <value>Valor do desconto em R$.  Os valores informados em vDesconto devem corresponder aos valores de vDescIncond e vDescCond, conforme o tipo de desconto (tpDesconto) informado.</value>
        [DataMember(Name = "vDesconto", IsRequired = true, EmitDefaultValue = true)]
        public decimal? vDesconto { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class RTCDescontoCondominio {\n");
            sb.Append("  tpDesconto: ").Append(tpDesconto).Append("\n");
            sb.Append("  xTpDesconto: ").Append(xTpDesconto).Append("\n");
            sb.Append("  vDesconto: ").Append(vDesconto).Append("\n");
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
            return this.Equals(input as RTCDescontoCondominio);
        }

        /// <summary>
        /// Returns true if RTCDescontoCondominio instances are equal
        /// </summary>
        /// <param name="input">Instance of RTCDescontoCondominio to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(RTCDescontoCondominio input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    this.tpDesconto == input.tpDesconto ||
                    (this.tpDesconto != null &&
                    this.tpDesconto.Equals(input.tpDesconto))
                ) && 
                (
                    this.xTpDesconto == input.xTpDesconto ||
                    (this.xTpDesconto != null &&
                    this.xTpDesconto.Equals(input.xTpDesconto))
                ) && 
                (
                    this.vDesconto == input.vDesconto ||
                    (this.vDesconto != null &&
                    this.vDesconto.Equals(input.vDesconto))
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
                if (this.tpDesconto != null)
                {
                    hashCode = (hashCode * 59) + this.tpDesconto.GetHashCode();
                }
                if (this.xTpDesconto != null)
                {
                    hashCode = (hashCode * 59) + this.xTpDesconto.GetHashCode();
                }
                if (this.vDesconto != null)
                {
                    hashCode = (hashCode * 59) + this.vDesconto.GetHashCode();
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
            // xTpDesconto (string) maxLength
            if (this.xTpDesconto != null && this.xTpDesconto.Length > 150)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for xTpDesconto, length must be less than 150.", new [] { "xTpDesconto" });
            }

            // xTpDesconto (string) minLength
            if (this.xTpDesconto != null && this.xTpDesconto.Length < 1)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for xTpDesconto, length must be greater than 1.", new [] { "xTpDesconto" });
            }

            // vDesconto (decimal?) minimum
            if (this.vDesconto < (decimal?)0)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for vDesconto, must be a value greater than or equal to 0.", new [] { "vDesconto" });
            }

            yield break;
        }
    }

}
