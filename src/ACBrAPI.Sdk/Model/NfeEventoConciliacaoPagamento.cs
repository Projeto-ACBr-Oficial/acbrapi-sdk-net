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
    /// Pagamento informado na conciliação financeira (grupo &#x60;detPag&#x60; do evento ECONF).
    /// </summary>
    [DataContract(Name = "NfeEventoConciliacaoPagamento")]
    public partial class NfeEventoConciliacaoPagamento : IEquatable<NfeEventoConciliacaoPagamento>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NfeEventoConciliacaoPagamento" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected NfeEventoConciliacaoPagamento() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="NfeEventoConciliacaoPagamento" /> class.
        /// </summary>
        /// <param name="indicador">Indicador da forma de pagamento (tag &#x60;indPag&#x60;):  * 0 - Pagamento à vista  * 1 - Pagamento a prazo.</param>
        /// <param name="meio">Meio de pagamento, com 2 dígitos (tag &#x60;tPag&#x60;), na mesma tabela do grupo &#x60;pag&#x60; da NF-e. (required).</param>
        /// <param name="descricao">Descrição do meio de pagamento (tag &#x60;xPag&#x60;)..</param>
        /// <param name="valor">Valor do pagamento (tag &#x60;vPag&#x60;). (required).</param>
        /// <param name="data">Data do pagamento (tag &#x60;dPag&#x60;). (required).</param>
        /// <param name="cnpjTransacional">CNPJ do estabelecimento onde o pagamento foi processado, quando diferente do emitente (tag &#x60;CNPJPag&#x60;). Informe junto com &#x60;uf_transacional&#x60;.    *Quando não informado e houver &#x60;cnpj_instituicao&#x60;, &#x60;bandeira&#x60; ou &#x60;autorizacao&#x60;, a API usa o CNPJ e a UF do emitente, como exige o leiaute do evento.*.</param>
        /// <param name="ufTransacional">UF do estabelecimento onde o pagamento foi processado (tag &#x60;UFPag&#x60;)..</param>
        /// <param name="cnpjInstituicao">CNPJ da instituição financeira, de pagamento, adquirente ou subadquirente (tag &#x60;CNPJIF&#x60;)..</param>
        /// <param name="bandeira">Bandeira da operadora de cartão, com 2 dígitos (tag &#x60;tBand&#x60;)..</param>
        /// <param name="autorizacao">Número de autorização da operação com cartão, PIX, boleto ou outro pagamento eletrônico (tag &#x60;cAut&#x60;)..</param>
        /// <param name="cnpjRecebedor">CNPJ do estabelecimento beneficiário do pagamento (tag &#x60;CNPJReceb&#x60;)..</param>
        /// <param name="ufRecebedor">UF do estabelecimento beneficiário do pagamento (tag &#x60;UFReceb&#x60;)..</param>
        public NfeEventoConciliacaoPagamento(int? indicador = default(int?), string meio = default(string), string descricao = default(string), decimal? valor = default(decimal?), DateTime? data = default(DateTime?), string cnpjTransacional = default(string), string ufTransacional = default(string), string cnpjInstituicao = default(string), string bandeira = default(string), string autorizacao = default(string), string cnpjRecebedor = default(string), string ufRecebedor = default(string))
        {
            // to ensure "meio" is required (not null)
            if (meio == null)
            {
                throw new ArgumentNullException("meio is a required property for NfeEventoConciliacaoPagamento and cannot be null");
            }
            this.meio = meio;
            // to ensure "valor" is required (not null)
            if (valor == null)
            {
                throw new ArgumentNullException("valor is a required property for NfeEventoConciliacaoPagamento and cannot be null");
            }
            this.valor = valor;
            // to ensure "data" is required (not null)
            if (data == null)
            {
                throw new ArgumentNullException("data is a required property for NfeEventoConciliacaoPagamento and cannot be null");
            }
            this.data = data;
            this.indicador = indicador;
            this.descricao = descricao;
            this.cnpj_transacional = cnpjTransacional;
            this.uf_transacional = ufTransacional;
            this.cnpj_instituicao = cnpjInstituicao;
            this.bandeira = bandeira;
            this.autorizacao = autorizacao;
            this.cnpj_recebedor = cnpjRecebedor;
            this.uf_recebedor = ufRecebedor;
        }

        /// <summary>
        /// Indicador da forma de pagamento (tag &#x60;indPag&#x60;):  * 0 - Pagamento à vista  * 1 - Pagamento a prazo
        /// </summary>
        /// <value>Indicador da forma de pagamento (tag &#x60;indPag&#x60;):  * 0 - Pagamento à vista  * 1 - Pagamento a prazo</value>
        [DataMember(Name = "indicador", EmitDefaultValue = true)]
        public int? indicador { get; set; }

        /// <summary>
        /// Meio de pagamento, com 2 dígitos (tag &#x60;tPag&#x60;), na mesma tabela do grupo &#x60;pag&#x60; da NF-e.
        /// </summary>
        /// <value>Meio de pagamento, com 2 dígitos (tag &#x60;tPag&#x60;), na mesma tabela do grupo &#x60;pag&#x60; da NF-e.</value>
        [DataMember(Name = "meio", IsRequired = true, EmitDefaultValue = true)]
        public string meio { get; set; }

        /// <summary>
        /// Descrição do meio de pagamento (tag &#x60;xPag&#x60;).
        /// </summary>
        /// <value>Descrição do meio de pagamento (tag &#x60;xPag&#x60;).</value>
        [DataMember(Name = "descricao", EmitDefaultValue = true)]
        public string descricao { get; set; }

        /// <summary>
        /// Valor do pagamento (tag &#x60;vPag&#x60;).
        /// </summary>
        /// <value>Valor do pagamento (tag &#x60;vPag&#x60;).</value>
        [DataMember(Name = "valor", IsRequired = true, EmitDefaultValue = true)]
        public decimal? valor { get; set; }

        /// <summary>
        /// Data do pagamento (tag &#x60;dPag&#x60;).
        /// </summary>
        /// <value>Data do pagamento (tag &#x60;dPag&#x60;).</value>
        [DataMember(Name = "data", IsRequired = true, EmitDefaultValue = true)]
        [JsonConverter(typeof(OpenAPIDateConverter))]
        public DateTime? data { get; set; }

        /// <summary>
        /// CNPJ do estabelecimento onde o pagamento foi processado, quando diferente do emitente (tag &#x60;CNPJPag&#x60;). Informe junto com &#x60;uf_transacional&#x60;.    *Quando não informado e houver &#x60;cnpj_instituicao&#x60;, &#x60;bandeira&#x60; ou &#x60;autorizacao&#x60;, a API usa o CNPJ e a UF do emitente, como exige o leiaute do evento.*
        /// </summary>
        /// <value>CNPJ do estabelecimento onde o pagamento foi processado, quando diferente do emitente (tag &#x60;CNPJPag&#x60;). Informe junto com &#x60;uf_transacional&#x60;.    *Quando não informado e houver &#x60;cnpj_instituicao&#x60;, &#x60;bandeira&#x60; ou &#x60;autorizacao&#x60;, a API usa o CNPJ e a UF do emitente, como exige o leiaute do evento.*</value>
        [DataMember(Name = "cnpj_transacional", EmitDefaultValue = true)]
        public string cnpj_transacional { get; set; }

        /// <summary>
        /// UF do estabelecimento onde o pagamento foi processado (tag &#x60;UFPag&#x60;).
        /// </summary>
        /// <value>UF do estabelecimento onde o pagamento foi processado (tag &#x60;UFPag&#x60;).</value>
        [DataMember(Name = "uf_transacional", EmitDefaultValue = true)]
        public string uf_transacional { get; set; }

        /// <summary>
        /// CNPJ da instituição financeira, de pagamento, adquirente ou subadquirente (tag &#x60;CNPJIF&#x60;).
        /// </summary>
        /// <value>CNPJ da instituição financeira, de pagamento, adquirente ou subadquirente (tag &#x60;CNPJIF&#x60;).</value>
        [DataMember(Name = "cnpj_instituicao", EmitDefaultValue = true)]
        public string cnpj_instituicao { get; set; }

        /// <summary>
        /// Bandeira da operadora de cartão, com 2 dígitos (tag &#x60;tBand&#x60;).
        /// </summary>
        /// <value>Bandeira da operadora de cartão, com 2 dígitos (tag &#x60;tBand&#x60;).</value>
        [DataMember(Name = "bandeira", EmitDefaultValue = true)]
        public string bandeira { get; set; }

        /// <summary>
        /// Número de autorização da operação com cartão, PIX, boleto ou outro pagamento eletrônico (tag &#x60;cAut&#x60;).
        /// </summary>
        /// <value>Número de autorização da operação com cartão, PIX, boleto ou outro pagamento eletrônico (tag &#x60;cAut&#x60;).</value>
        [DataMember(Name = "autorizacao", EmitDefaultValue = true)]
        public string autorizacao { get; set; }

        /// <summary>
        /// CNPJ do estabelecimento beneficiário do pagamento (tag &#x60;CNPJReceb&#x60;).
        /// </summary>
        /// <value>CNPJ do estabelecimento beneficiário do pagamento (tag &#x60;CNPJReceb&#x60;).</value>
        [DataMember(Name = "cnpj_recebedor", EmitDefaultValue = true)]
        public string cnpj_recebedor { get; set; }

        /// <summary>
        /// UF do estabelecimento beneficiário do pagamento (tag &#x60;UFReceb&#x60;).
        /// </summary>
        /// <value>UF do estabelecimento beneficiário do pagamento (tag &#x60;UFReceb&#x60;).</value>
        [DataMember(Name = "uf_recebedor", EmitDefaultValue = true)]
        public string uf_recebedor { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class NfeEventoConciliacaoPagamento {\n");
            sb.Append("  indicador: ").Append(indicador).Append("\n");
            sb.Append("  meio: ").Append(meio).Append("\n");
            sb.Append("  descricao: ").Append(descricao).Append("\n");
            sb.Append("  valor: ").Append(valor).Append("\n");
            sb.Append("  data: ").Append(data).Append("\n");
            sb.Append("  cnpj_transacional: ").Append(cnpj_transacional).Append("\n");
            sb.Append("  uf_transacional: ").Append(uf_transacional).Append("\n");
            sb.Append("  cnpj_instituicao: ").Append(cnpj_instituicao).Append("\n");
            sb.Append("  bandeira: ").Append(bandeira).Append("\n");
            sb.Append("  autorizacao: ").Append(autorizacao).Append("\n");
            sb.Append("  cnpj_recebedor: ").Append(cnpj_recebedor).Append("\n");
            sb.Append("  uf_recebedor: ").Append(uf_recebedor).Append("\n");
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
            return this.Equals(input as NfeEventoConciliacaoPagamento);
        }

        /// <summary>
        /// Returns true if NfeEventoConciliacaoPagamento instances are equal
        /// </summary>
        /// <param name="input">Instance of NfeEventoConciliacaoPagamento to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(NfeEventoConciliacaoPagamento input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    this.indicador == input.indicador ||
                    (this.indicador != null &&
                    this.indicador.Equals(input.indicador))
                ) && 
                (
                    this.meio == input.meio ||
                    (this.meio != null &&
                    this.meio.Equals(input.meio))
                ) && 
                (
                    this.descricao == input.descricao ||
                    (this.descricao != null &&
                    this.descricao.Equals(input.descricao))
                ) && 
                (
                    this.valor == input.valor ||
                    (this.valor != null &&
                    this.valor.Equals(input.valor))
                ) && 
                (
                    this.data == input.data ||
                    (this.data != null &&
                    this.data.Equals(input.data))
                ) && 
                (
                    this.cnpj_transacional == input.cnpj_transacional ||
                    (this.cnpj_transacional != null &&
                    this.cnpj_transacional.Equals(input.cnpj_transacional))
                ) && 
                (
                    this.uf_transacional == input.uf_transacional ||
                    (this.uf_transacional != null &&
                    this.uf_transacional.Equals(input.uf_transacional))
                ) && 
                (
                    this.cnpj_instituicao == input.cnpj_instituicao ||
                    (this.cnpj_instituicao != null &&
                    this.cnpj_instituicao.Equals(input.cnpj_instituicao))
                ) && 
                (
                    this.bandeira == input.bandeira ||
                    (this.bandeira != null &&
                    this.bandeira.Equals(input.bandeira))
                ) && 
                (
                    this.autorizacao == input.autorizacao ||
                    (this.autorizacao != null &&
                    this.autorizacao.Equals(input.autorizacao))
                ) && 
                (
                    this.cnpj_recebedor == input.cnpj_recebedor ||
                    (this.cnpj_recebedor != null &&
                    this.cnpj_recebedor.Equals(input.cnpj_recebedor))
                ) && 
                (
                    this.uf_recebedor == input.uf_recebedor ||
                    (this.uf_recebedor != null &&
                    this.uf_recebedor.Equals(input.uf_recebedor))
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
                if (this.indicador != null)
                {
                    hashCode = (hashCode * 59) + this.indicador.GetHashCode();
                }
                if (this.meio != null)
                {
                    hashCode = (hashCode * 59) + this.meio.GetHashCode();
                }
                if (this.descricao != null)
                {
                    hashCode = (hashCode * 59) + this.descricao.GetHashCode();
                }
                if (this.valor != null)
                {
                    hashCode = (hashCode * 59) + this.valor.GetHashCode();
                }
                if (this.data != null)
                {
                    hashCode = (hashCode * 59) + this.data.GetHashCode();
                }
                if (this.cnpj_transacional != null)
                {
                    hashCode = (hashCode * 59) + this.cnpj_transacional.GetHashCode();
                }
                if (this.uf_transacional != null)
                {
                    hashCode = (hashCode * 59) + this.uf_transacional.GetHashCode();
                }
                if (this.cnpj_instituicao != null)
                {
                    hashCode = (hashCode * 59) + this.cnpj_instituicao.GetHashCode();
                }
                if (this.bandeira != null)
                {
                    hashCode = (hashCode * 59) + this.bandeira.GetHashCode();
                }
                if (this.autorizacao != null)
                {
                    hashCode = (hashCode * 59) + this.autorizacao.GetHashCode();
                }
                if (this.cnpj_recebedor != null)
                {
                    hashCode = (hashCode * 59) + this.cnpj_recebedor.GetHashCode();
                }
                if (this.uf_recebedor != null)
                {
                    hashCode = (hashCode * 59) + this.uf_recebedor.GetHashCode();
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
            // descricao (string) maxLength
            if (this.descricao != null && this.descricao.Length > 60)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for descricao, length must be less than 60.", new [] { "descricao" });
            }

            // descricao (string) minLength
            if (this.descricao != null && this.descricao.Length < 2)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for descricao, length must be greater than 2.", new [] { "descricao" });
            }

            // valor (decimal?) minimum
            if (this.valor < (decimal?)0)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for valor, must be a value greater than or equal to 0.", new [] { "valor" });
            }

            // autorizacao (string) maxLength
            if (this.autorizacao != null && this.autorizacao.Length > 128)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for autorizacao, length must be less than 128.", new [] { "autorizacao" });
            }

            // autorizacao (string) minLength
            if (this.autorizacao != null && this.autorizacao.Length < 1)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for autorizacao, length must be greater than 1.", new [] { "autorizacao" });
            }

            yield break;
        }
    }

}
