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
    /// Grupo de informações das cobranças das taxas e demais valores condominiais cobrados do condômino.
    /// </summary>
    [DataContract(Name = "RTCCobrancaCondominio")]
    public partial class RTCCobrancaCondominio : IEquatable<RTCCobrancaCondominio>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RTCCobrancaCondominio" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected RTCCobrancaCondominio() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="RTCCobrancaCondominio" /> class.
        /// </summary>
        /// <param name="tpCobranca">Tipo da cobrança:  * 01 - Condomínio Ordinário  * 02 - Condomínio Privativo  * 03 - Fundo De Promoção E Propaganda (FPP)  * 04 - Impostos e Taxas  * 05 - Fundo de Reserva  * 99 - Outra Cobrança (required).</param>
        /// <param name="xTpCobranca">Descrição do tipo da cobrança.  Somente deve ser informado quando tpCobranca &#x3D; 99 (Outra Cobrança)..</param>
        /// <param name="vCobranca">Valor da cobrança em R$.  O somatório dos valores informados em vCobranca resultará no valor da operação (vServ).  vCobranca &#x3D; ? vDetCobranca (quando informado). (required).</param>
        /// <param name="gDetCobranca">gDetCobranca.</param>
        public RTCCobrancaCondominio(string tpCobranca = default(string), string xTpCobranca = default(string), decimal? vCobranca = default(decimal?), List<RTCDetCobrancaCondominio> gDetCobranca = default(List<RTCDetCobrancaCondominio>))
        {
            // to ensure "tpCobranca" is required (not null)
            if (tpCobranca == null)
            {
                throw new ArgumentNullException("tpCobranca is a required property for RTCCobrancaCondominio and cannot be null");
            }
            this.tpCobranca = tpCobranca;
            // to ensure "vCobranca" is required (not null)
            if (vCobranca == null)
            {
                throw new ArgumentNullException("vCobranca is a required property for RTCCobrancaCondominio and cannot be null");
            }
            this.vCobranca = vCobranca;
            this.xTpCobranca = xTpCobranca;
            this.gDetCobranca = gDetCobranca;
        }

        /// <summary>
        /// Tipo da cobrança:  * 01 - Condomínio Ordinário  * 02 - Condomínio Privativo  * 03 - Fundo De Promoção E Propaganda (FPP)  * 04 - Impostos e Taxas  * 05 - Fundo de Reserva  * 99 - Outra Cobrança
        /// </summary>
        /// <value>Tipo da cobrança:  * 01 - Condomínio Ordinário  * 02 - Condomínio Privativo  * 03 - Fundo De Promoção E Propaganda (FPP)  * 04 - Impostos e Taxas  * 05 - Fundo de Reserva  * 99 - Outra Cobrança</value>
        [DataMember(Name = "tpCobranca", IsRequired = true, EmitDefaultValue = true)]
        public string tpCobranca { get; set; }

        /// <summary>
        /// Descrição do tipo da cobrança.  Somente deve ser informado quando tpCobranca &#x3D; 99 (Outra Cobrança).
        /// </summary>
        /// <value>Descrição do tipo da cobrança.  Somente deve ser informado quando tpCobranca &#x3D; 99 (Outra Cobrança).</value>
        [DataMember(Name = "xTpCobranca", EmitDefaultValue = true)]
        public string xTpCobranca { get; set; }

        /// <summary>
        /// Valor da cobrança em R$.  O somatório dos valores informados em vCobranca resultará no valor da operação (vServ).  vCobranca &#x3D; ? vDetCobranca (quando informado).
        /// </summary>
        /// <value>Valor da cobrança em R$.  O somatório dos valores informados em vCobranca resultará no valor da operação (vServ).  vCobranca &#x3D; ? vDetCobranca (quando informado).</value>
        [DataMember(Name = "vCobranca", IsRequired = true, EmitDefaultValue = true)]
        public decimal? vCobranca { get; set; }

        /// <summary>
        /// Gets or Sets gDetCobranca
        /// </summary>
        [DataMember(Name = "gDetCobranca", EmitDefaultValue = false)]
        public List<RTCDetCobrancaCondominio> gDetCobranca { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class RTCCobrancaCondominio {\n");
            sb.Append("  tpCobranca: ").Append(tpCobranca).Append("\n");
            sb.Append("  xTpCobranca: ").Append(xTpCobranca).Append("\n");
            sb.Append("  vCobranca: ").Append(vCobranca).Append("\n");
            sb.Append("  gDetCobranca: ").Append(gDetCobranca).Append("\n");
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
            return this.Equals(input as RTCCobrancaCondominio);
        }

        /// <summary>
        /// Returns true if RTCCobrancaCondominio instances are equal
        /// </summary>
        /// <param name="input">Instance of RTCCobrancaCondominio to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(RTCCobrancaCondominio input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    this.tpCobranca == input.tpCobranca ||
                    (this.tpCobranca != null &&
                    this.tpCobranca.Equals(input.tpCobranca))
                ) && 
                (
                    this.xTpCobranca == input.xTpCobranca ||
                    (this.xTpCobranca != null &&
                    this.xTpCobranca.Equals(input.xTpCobranca))
                ) && 
                (
                    this.vCobranca == input.vCobranca ||
                    (this.vCobranca != null &&
                    this.vCobranca.Equals(input.vCobranca))
                ) && 
                (
                    this.gDetCobranca == input.gDetCobranca ||
                    this.gDetCobranca != null &&
                    input.gDetCobranca != null &&
                    this.gDetCobranca.SequenceEqual(input.gDetCobranca)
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
                if (this.tpCobranca != null)
                {
                    hashCode = (hashCode * 59) + this.tpCobranca.GetHashCode();
                }
                if (this.xTpCobranca != null)
                {
                    hashCode = (hashCode * 59) + this.xTpCobranca.GetHashCode();
                }
                if (this.vCobranca != null)
                {
                    hashCode = (hashCode * 59) + this.vCobranca.GetHashCode();
                }
                if (this.gDetCobranca != null)
                {
                    hashCode = (hashCode * 59) + this.gDetCobranca.GetHashCode();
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
            // xTpCobranca (string) maxLength
            if (this.xTpCobranca != null && this.xTpCobranca.Length > 150)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for xTpCobranca, length must be less than 150.", new [] { "xTpCobranca" });
            }

            // xTpCobranca (string) minLength
            if (this.xTpCobranca != null && this.xTpCobranca.Length < 1)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for xTpCobranca, length must be greater than 1.", new [] { "xTpCobranca" });
            }

            // vCobranca (decimal?) minimum
            if (this.vCobranca < (decimal?)0)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for vCobranca, must be a value greater than or equal to 0.", new [] { "vCobranca" });
            }

            yield break;
        }
    }

}
