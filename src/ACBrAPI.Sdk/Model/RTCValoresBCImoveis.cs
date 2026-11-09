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
    /// Grupo de informações relativas a valores de ajuste (dedução/redução) da Base de Cálculo do IBS e da CBS referentes às operações de locação, cessão onerosa ou arrendamento de bens imóveis.
    /// </summary>
    [DataContract(Name = "RTCValoresBCImoveis")]
    public partial class RTCValoresBCImoveis : IEquatable<RTCValoresBCImoveis>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RTCValoresBCImoveis" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected RTCValoresBCImoveis() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="RTCValoresBCImoveis" /> class.
        /// </summary>
        /// <param name="tpAjusteBCLocImoveis">Tipo de parcela não integrante da base de cálculo do IBS e da CBS  * 01 - Tributos inclusos no aluguel ou equivalente (Ex.: IPTU, Contribuição de melhoria) - apenas para NBS 1.1002.10.00 ou 1.1002.20.00  * 02 - Emolumento incluso no aluguel ou equivalente - apenas para NBS 1.1002.10.00 ou 1.1002.20.00  * 03 - Condomínio incluso no aluguel ou equivalente - apenas para NBS 1.1002.10.00 ou 1.1002.20.00  * 04 - Redutor Social - apenas para a NBS 1.1002.10.00  * 99 - Outras parcelas inclusas no aluguel ou equivalente (required).</param>
        /// <param name="xTpAjusteBCLocImoveis">Descrição do tipo de parcela não integrante da base de cálculo do IBS e da CBS quando a opção for \&quot;99  &#x3D; Outras parcelas inclusas no aluguel ou equivalente\&quot;..</param>
        /// <param name="vAjusteBCLocImoveis">Valor monetário utilizado para não inclusão na base de cálculo do IBS e da CBS da NFS-e que está sendo emitida (R$). (Informar o valor total da parcela não integrante da base de cálculo - IPTU, Condomínio, Redutor social, etc. -, não devendo ser inserido o valor proporcional do coproprietário). (required).</param>
        public RTCValoresBCImoveis(string tpAjusteBCLocImoveis = default(string), string xTpAjusteBCLocImoveis = default(string), decimal? vAjusteBCLocImoveis = default(decimal?))
        {
            // to ensure "tpAjusteBCLocImoveis" is required (not null)
            if (tpAjusteBCLocImoveis == null)
            {
                throw new ArgumentNullException("tpAjusteBCLocImoveis is a required property for RTCValoresBCImoveis and cannot be null");
            }
            this.tpAjusteBCLocImoveis = tpAjusteBCLocImoveis;
            // to ensure "vAjusteBCLocImoveis" is required (not null)
            if (vAjusteBCLocImoveis == null)
            {
                throw new ArgumentNullException("vAjusteBCLocImoveis is a required property for RTCValoresBCImoveis and cannot be null");
            }
            this.vAjusteBCLocImoveis = vAjusteBCLocImoveis;
            this.xTpAjusteBCLocImoveis = xTpAjusteBCLocImoveis;
        }

        /// <summary>
        /// Tipo de parcela não integrante da base de cálculo do IBS e da CBS  * 01 - Tributos inclusos no aluguel ou equivalente (Ex.: IPTU, Contribuição de melhoria) - apenas para NBS 1.1002.10.00 ou 1.1002.20.00  * 02 - Emolumento incluso no aluguel ou equivalente - apenas para NBS 1.1002.10.00 ou 1.1002.20.00  * 03 - Condomínio incluso no aluguel ou equivalente - apenas para NBS 1.1002.10.00 ou 1.1002.20.00  * 04 - Redutor Social - apenas para a NBS 1.1002.10.00  * 99 - Outras parcelas inclusas no aluguel ou equivalente
        /// </summary>
        /// <value>Tipo de parcela não integrante da base de cálculo do IBS e da CBS  * 01 - Tributos inclusos no aluguel ou equivalente (Ex.: IPTU, Contribuição de melhoria) - apenas para NBS 1.1002.10.00 ou 1.1002.20.00  * 02 - Emolumento incluso no aluguel ou equivalente - apenas para NBS 1.1002.10.00 ou 1.1002.20.00  * 03 - Condomínio incluso no aluguel ou equivalente - apenas para NBS 1.1002.10.00 ou 1.1002.20.00  * 04 - Redutor Social - apenas para a NBS 1.1002.10.00  * 99 - Outras parcelas inclusas no aluguel ou equivalente</value>
        [DataMember(Name = "tpAjusteBCLocImoveis", IsRequired = true, EmitDefaultValue = true)]
        public string tpAjusteBCLocImoveis { get; set; }

        /// <summary>
        /// Descrição do tipo de parcela não integrante da base de cálculo do IBS e da CBS quando a opção for \&quot;99  &#x3D; Outras parcelas inclusas no aluguel ou equivalente\&quot;.
        /// </summary>
        /// <value>Descrição do tipo de parcela não integrante da base de cálculo do IBS e da CBS quando a opção for \&quot;99  &#x3D; Outras parcelas inclusas no aluguel ou equivalente\&quot;.</value>
        [DataMember(Name = "xTpAjusteBCLocImoveis", EmitDefaultValue = true)]
        public string xTpAjusteBCLocImoveis { get; set; }

        /// <summary>
        /// Valor monetário utilizado para não inclusão na base de cálculo do IBS e da CBS da NFS-e que está sendo emitida (R$). (Informar o valor total da parcela não integrante da base de cálculo - IPTU, Condomínio, Redutor social, etc. -, não devendo ser inserido o valor proporcional do coproprietário).
        /// </summary>
        /// <value>Valor monetário utilizado para não inclusão na base de cálculo do IBS e da CBS da NFS-e que está sendo emitida (R$). (Informar o valor total da parcela não integrante da base de cálculo - IPTU, Condomínio, Redutor social, etc. -, não devendo ser inserido o valor proporcional do coproprietário).</value>
        [DataMember(Name = "vAjusteBCLocImoveis", IsRequired = true, EmitDefaultValue = true)]
        public decimal? vAjusteBCLocImoveis { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class RTCValoresBCImoveis {\n");
            sb.Append("  tpAjusteBCLocImoveis: ").Append(tpAjusteBCLocImoveis).Append("\n");
            sb.Append("  xTpAjusteBCLocImoveis: ").Append(xTpAjusteBCLocImoveis).Append("\n");
            sb.Append("  vAjusteBCLocImoveis: ").Append(vAjusteBCLocImoveis).Append("\n");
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
            return this.Equals(input as RTCValoresBCImoveis);
        }

        /// <summary>
        /// Returns true if RTCValoresBCImoveis instances are equal
        /// </summary>
        /// <param name="input">Instance of RTCValoresBCImoveis to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(RTCValoresBCImoveis input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    this.tpAjusteBCLocImoveis == input.tpAjusteBCLocImoveis ||
                    (this.tpAjusteBCLocImoveis != null &&
                    this.tpAjusteBCLocImoveis.Equals(input.tpAjusteBCLocImoveis))
                ) && 
                (
                    this.xTpAjusteBCLocImoveis == input.xTpAjusteBCLocImoveis ||
                    (this.xTpAjusteBCLocImoveis != null &&
                    this.xTpAjusteBCLocImoveis.Equals(input.xTpAjusteBCLocImoveis))
                ) && 
                (
                    this.vAjusteBCLocImoveis == input.vAjusteBCLocImoveis ||
                    (this.vAjusteBCLocImoveis != null &&
                    this.vAjusteBCLocImoveis.Equals(input.vAjusteBCLocImoveis))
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
                if (this.tpAjusteBCLocImoveis != null)
                {
                    hashCode = (hashCode * 59) + this.tpAjusteBCLocImoveis.GetHashCode();
                }
                if (this.xTpAjusteBCLocImoveis != null)
                {
                    hashCode = (hashCode * 59) + this.xTpAjusteBCLocImoveis.GetHashCode();
                }
                if (this.vAjusteBCLocImoveis != null)
                {
                    hashCode = (hashCode * 59) + this.vAjusteBCLocImoveis.GetHashCode();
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
            // xTpAjusteBCLocImoveis (string) maxLength
            if (this.xTpAjusteBCLocImoveis != null && this.xTpAjusteBCLocImoveis.Length > 150)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for xTpAjusteBCLocImoveis, length must be less than 150.", new [] { "xTpAjusteBCLocImoveis" });
            }

            // xTpAjusteBCLocImoveis (string) minLength
            if (this.xTpAjusteBCLocImoveis != null && this.xTpAjusteBCLocImoveis.Length < 1)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for xTpAjusteBCLocImoveis, length must be greater than 1.", new [] { "xTpAjusteBCLocImoveis" });
            }

            // vAjusteBCLocImoveis (decimal?) minimum
            if (this.vAjusteBCLocImoveis < (decimal?)0)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for vAjusteBCLocImoveis, must be a value greater than or equal to 0.", new [] { "vAjusteBCLocImoveis" });
            }

            yield break;
        }
    }

}
