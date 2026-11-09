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
    /// Grupo de informações relativas às operações de locação, cessão onerosa ou arrendamento de bens imóveis.  *Disponível a partir da NT 009 (leiaute 009.1.01).*
    /// </summary>
    [DataContract(Name = "RTCLocacaoImovel")]
    public partial class RTCLocacaoImovel : IEquatable<RTCLocacaoImovel>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RTCLocacaoImovel" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected RTCLocacaoImovel() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="RTCLocacaoImovel" /> class.
        /// </summary>
        /// <param name="pCopropriedade">Percentual de Copropriedade (Caso só haja um locador, cedente ou arrendador, informar o Percentual de Copropriedade de 100%%). (required).</param>
        /// <param name="vTotOper">Valor total da operação com bem imóvel (Informar o valor total da operação de locação, cessão onerosa ou arrendamento de bens imóveis, associado ao aluguel, renda ou equivalente, conforme art. 255 da LC 214/2025). Não deverá ser inserido neste campo o valor proporcional do coproprietário. (required).</param>
        /// <param name="vDescIncondTot">Valor total do Desconto Incondicionado (Informar o valor total do desconto incondicionado na operação de locação, cessão onerosa ou arrendamento de bens imóveis)..</param>
        /// <param name="vDescCondTot">Valor total do Desconto Condicionado (Informar o valor total do desconto incondicionado na operação de locação, cessão onerosa ou arrendamento de bens imóveis)..</param>
        /// <param name="dVencOrig">Data de vencimento original Ano, Mês e Dia (AAAA-MM-DD) (Informar data de vencimento original do aluguel, renda ou equivalente na operação de locação, cessão onerosa ou arrendamento de bens imóveis)..</param>
        public RTCLocacaoImovel(decimal? pCopropriedade = default(decimal?), decimal? vTotOper = default(decimal?), decimal? vDescIncondTot = default(decimal?), decimal? vDescCondTot = default(decimal?), DateTime? dVencOrig = default(DateTime?))
        {
            // to ensure "pCopropriedade" is required (not null)
            if (pCopropriedade == null)
            {
                throw new ArgumentNullException("pCopropriedade is a required property for RTCLocacaoImovel and cannot be null");
            }
            this.pCopropriedade = pCopropriedade;
            // to ensure "vTotOper" is required (not null)
            if (vTotOper == null)
            {
                throw new ArgumentNullException("vTotOper is a required property for RTCLocacaoImovel and cannot be null");
            }
            this.vTotOper = vTotOper;
            this.vDescIncondTot = vDescIncondTot;
            this.vDescCondTot = vDescCondTot;
            this.dVencOrig = dVencOrig;
        }

        /// <summary>
        /// Percentual de Copropriedade (Caso só haja um locador, cedente ou arrendador, informar o Percentual de Copropriedade de 100%%).
        /// </summary>
        /// <value>Percentual de Copropriedade (Caso só haja um locador, cedente ou arrendador, informar o Percentual de Copropriedade de 100%%).</value>
        [DataMember(Name = "pCopropriedade", IsRequired = true, EmitDefaultValue = true)]
        public decimal? pCopropriedade { get; set; }

        /// <summary>
        /// Valor total da operação com bem imóvel (Informar o valor total da operação de locação, cessão onerosa ou arrendamento de bens imóveis, associado ao aluguel, renda ou equivalente, conforme art. 255 da LC 214/2025). Não deverá ser inserido neste campo o valor proporcional do coproprietário.
        /// </summary>
        /// <value>Valor total da operação com bem imóvel (Informar o valor total da operação de locação, cessão onerosa ou arrendamento de bens imóveis, associado ao aluguel, renda ou equivalente, conforme art. 255 da LC 214/2025). Não deverá ser inserido neste campo o valor proporcional do coproprietário.</value>
        [DataMember(Name = "vTotOper", IsRequired = true, EmitDefaultValue = true)]
        public decimal? vTotOper { get; set; }

        /// <summary>
        /// Valor total do Desconto Incondicionado (Informar o valor total do desconto incondicionado na operação de locação, cessão onerosa ou arrendamento de bens imóveis).
        /// </summary>
        /// <value>Valor total do Desconto Incondicionado (Informar o valor total do desconto incondicionado na operação de locação, cessão onerosa ou arrendamento de bens imóveis).</value>
        [DataMember(Name = "vDescIncondTot", EmitDefaultValue = true)]
        public decimal? vDescIncondTot { get; set; }

        /// <summary>
        /// Valor total do Desconto Condicionado (Informar o valor total do desconto incondicionado na operação de locação, cessão onerosa ou arrendamento de bens imóveis).
        /// </summary>
        /// <value>Valor total do Desconto Condicionado (Informar o valor total do desconto incondicionado na operação de locação, cessão onerosa ou arrendamento de bens imóveis).</value>
        [DataMember(Name = "vDescCondTot", EmitDefaultValue = true)]
        public decimal? vDescCondTot { get; set; }

        /// <summary>
        /// Data de vencimento original Ano, Mês e Dia (AAAA-MM-DD) (Informar data de vencimento original do aluguel, renda ou equivalente na operação de locação, cessão onerosa ou arrendamento de bens imóveis).
        /// </summary>
        /// <value>Data de vencimento original Ano, Mês e Dia (AAAA-MM-DD) (Informar data de vencimento original do aluguel, renda ou equivalente na operação de locação, cessão onerosa ou arrendamento de bens imóveis).</value>
        [DataMember(Name = "dVencOrig", EmitDefaultValue = true)]
        [JsonConverter(typeof(OpenAPIDateConverter))]
        public DateTime? dVencOrig { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class RTCLocacaoImovel {\n");
            sb.Append("  pCopropriedade: ").Append(pCopropriedade).Append("\n");
            sb.Append("  vTotOper: ").Append(vTotOper).Append("\n");
            sb.Append("  vDescIncondTot: ").Append(vDescIncondTot).Append("\n");
            sb.Append("  vDescCondTot: ").Append(vDescCondTot).Append("\n");
            sb.Append("  dVencOrig: ").Append(dVencOrig).Append("\n");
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
            return this.Equals(input as RTCLocacaoImovel);
        }

        /// <summary>
        /// Returns true if RTCLocacaoImovel instances are equal
        /// </summary>
        /// <param name="input">Instance of RTCLocacaoImovel to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(RTCLocacaoImovel input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    this.pCopropriedade == input.pCopropriedade ||
                    (this.pCopropriedade != null &&
                    this.pCopropriedade.Equals(input.pCopropriedade))
                ) && 
                (
                    this.vTotOper == input.vTotOper ||
                    (this.vTotOper != null &&
                    this.vTotOper.Equals(input.vTotOper))
                ) && 
                (
                    this.vDescIncondTot == input.vDescIncondTot ||
                    (this.vDescIncondTot != null &&
                    this.vDescIncondTot.Equals(input.vDescIncondTot))
                ) && 
                (
                    this.vDescCondTot == input.vDescCondTot ||
                    (this.vDescCondTot != null &&
                    this.vDescCondTot.Equals(input.vDescCondTot))
                ) && 
                (
                    this.dVencOrig == input.dVencOrig ||
                    (this.dVencOrig != null &&
                    this.dVencOrig.Equals(input.dVencOrig))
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
                if (this.pCopropriedade != null)
                {
                    hashCode = (hashCode * 59) + this.pCopropriedade.GetHashCode();
                }
                if (this.vTotOper != null)
                {
                    hashCode = (hashCode * 59) + this.vTotOper.GetHashCode();
                }
                if (this.vDescIncondTot != null)
                {
                    hashCode = (hashCode * 59) + this.vDescIncondTot.GetHashCode();
                }
                if (this.vDescCondTot != null)
                {
                    hashCode = (hashCode * 59) + this.vDescCondTot.GetHashCode();
                }
                if (this.dVencOrig != null)
                {
                    hashCode = (hashCode * 59) + this.dVencOrig.GetHashCode();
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
            // pCopropriedade (decimal?) minimum
            if (this.pCopropriedade < (decimal?)0)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for pCopropriedade, must be a value greater than or equal to 0.", new [] { "pCopropriedade" });
            }

            // vTotOper (decimal?) minimum
            if (this.vTotOper < (decimal?)0)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for vTotOper, must be a value greater than or equal to 0.", new [] { "vTotOper" });
            }

            // vDescIncondTot (decimal?) minimum
            if (this.vDescIncondTot < (decimal?)0)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for vDescIncondTot, must be a value greater than or equal to 0.", new [] { "vDescIncondTot" });
            }

            // vDescCondTot (decimal?) minimum
            if (this.vDescCondTot < (decimal?)0)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for vDescCondTot, must be a value greater than or equal to 0.", new [] { "vDescCondTot" });
            }

            yield break;
        }
    }

}
