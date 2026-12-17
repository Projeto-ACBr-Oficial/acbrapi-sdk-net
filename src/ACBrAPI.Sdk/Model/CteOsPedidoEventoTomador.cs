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
    /// Pedido de registro de evento do tomador do CT-e OS.    Informe o código do evento em &#x60;tipo_evento&#x60; e preencha **somente** o grupo correspondente a ele.
    /// </summary>
    [DataContract(Name = "CteOsPedidoEventoTomador")]
    public partial class CteOsPedidoEventoTomador : IEquatable<CteOsPedidoEventoTomador>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CteOsPedidoEventoTomador" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected CteOsPedidoEventoTomador() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="CteOsPedidoEventoTomador" /> class.
        /// </summary>
        /// <param name="cpfCnpj">CPF ou CNPJ do tomador do serviço, autor do evento. A empresa precisa estar cadastrada, com certificado digital. (required).</param>
        /// <param name="chaveAcesso">Chave de acesso do CT-e OS em que o tomador registra o evento. (required).</param>
        /// <param name="tipoEvento">Código do evento (tag &#x60;tpEvento&#x60;):  * &#x60;610110&#x60; - Prestação do Serviço em Desacordo (grupo &#x60;prestacao_desacordo&#x60;)  * &#x60;610111&#x60; - Cancelamento da Prestação do Serviço em Desacordo (grupo &#x60;cancelamento_evento&#x60;) (required).</param>
        /// <param name="prestacaoDesacordo">prestacaoDesacordo.</param>
        /// <param name="cancelamentoEvento">cancelamentoEvento.</param>
        public CteOsPedidoEventoTomador(string cpfCnpj = default(string), string chaveAcesso = default(string), string tipoEvento = default(string), CteOsEventoPrestacaoDesacordo prestacaoDesacordo = default(CteOsEventoPrestacaoDesacordo), CteOsEventoCancelamento cancelamentoEvento = default(CteOsEventoCancelamento))
        {
            // to ensure "cpfCnpj" is required (not null)
            if (cpfCnpj == null)
            {
                throw new ArgumentNullException("cpfCnpj is a required property for CteOsPedidoEventoTomador and cannot be null");
            }
            this.cpf_cnpj = cpfCnpj;
            // to ensure "chaveAcesso" is required (not null)
            if (chaveAcesso == null)
            {
                throw new ArgumentNullException("chaveAcesso is a required property for CteOsPedidoEventoTomador and cannot be null");
            }
            this.chave_acesso = chaveAcesso;
            // to ensure "tipoEvento" is required (not null)
            if (tipoEvento == null)
            {
                throw new ArgumentNullException("tipoEvento is a required property for CteOsPedidoEventoTomador and cannot be null");
            }
            this.tipo_evento = tipoEvento;
            this.prestacao_desacordo = prestacaoDesacordo;
            this.cancelamento_evento = cancelamentoEvento;
        }

        /// <summary>
        /// CPF ou CNPJ do tomador do serviço, autor do evento. A empresa precisa estar cadastrada, com certificado digital.
        /// </summary>
        /// <value>CPF ou CNPJ do tomador do serviço, autor do evento. A empresa precisa estar cadastrada, com certificado digital.</value>
        [DataMember(Name = "cpf_cnpj", IsRequired = true, EmitDefaultValue = true)]
        public string cpf_cnpj { get; set; }

        /// <summary>
        /// Chave de acesso do CT-e OS em que o tomador registra o evento.
        /// </summary>
        /// <value>Chave de acesso do CT-e OS em que o tomador registra o evento.</value>
        [DataMember(Name = "chave_acesso", IsRequired = true, EmitDefaultValue = true)]
        public string chave_acesso { get; set; }

        /// <summary>
        /// Código do evento (tag &#x60;tpEvento&#x60;):  * &#x60;610110&#x60; - Prestação do Serviço em Desacordo (grupo &#x60;prestacao_desacordo&#x60;)  * &#x60;610111&#x60; - Cancelamento da Prestação do Serviço em Desacordo (grupo &#x60;cancelamento_evento&#x60;)
        /// </summary>
        /// <value>Código do evento (tag &#x60;tpEvento&#x60;):  * &#x60;610110&#x60; - Prestação do Serviço em Desacordo (grupo &#x60;prestacao_desacordo&#x60;)  * &#x60;610111&#x60; - Cancelamento da Prestação do Serviço em Desacordo (grupo &#x60;cancelamento_evento&#x60;)</value>
        [DataMember(Name = "tipo_evento", IsRequired = true, EmitDefaultValue = true)]
        public string tipo_evento { get; set; }

        /// <summary>
        /// Gets or Sets prestacao_desacordo
        /// </summary>
        [DataMember(Name = "prestacao_desacordo", EmitDefaultValue = false)]
        public CteOsEventoPrestacaoDesacordo prestacao_desacordo { get; set; }

        /// <summary>
        /// Gets or Sets cancelamento_evento
        /// </summary>
        [DataMember(Name = "cancelamento_evento", EmitDefaultValue = false)]
        public CteOsEventoCancelamento cancelamento_evento { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class CteOsPedidoEventoTomador {\n");
            sb.Append("  cpf_cnpj: ").Append(cpf_cnpj).Append("\n");
            sb.Append("  chave_acesso: ").Append(chave_acesso).Append("\n");
            sb.Append("  tipo_evento: ").Append(tipo_evento).Append("\n");
            sb.Append("  prestacao_desacordo: ").Append(prestacao_desacordo).Append("\n");
            sb.Append("  cancelamento_evento: ").Append(cancelamento_evento).Append("\n");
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
            return this.Equals(input as CteOsPedidoEventoTomador);
        }

        /// <summary>
        /// Returns true if CteOsPedidoEventoTomador instances are equal
        /// </summary>
        /// <param name="input">Instance of CteOsPedidoEventoTomador to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CteOsPedidoEventoTomador input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    this.cpf_cnpj == input.cpf_cnpj ||
                    (this.cpf_cnpj != null &&
                    this.cpf_cnpj.Equals(input.cpf_cnpj))
                ) && 
                (
                    this.chave_acesso == input.chave_acesso ||
                    (this.chave_acesso != null &&
                    this.chave_acesso.Equals(input.chave_acesso))
                ) && 
                (
                    this.tipo_evento == input.tipo_evento ||
                    (this.tipo_evento != null &&
                    this.tipo_evento.Equals(input.tipo_evento))
                ) && 
                (
                    this.prestacao_desacordo == input.prestacao_desacordo ||
                    (this.prestacao_desacordo != null &&
                    this.prestacao_desacordo.Equals(input.prestacao_desacordo))
                ) && 
                (
                    this.cancelamento_evento == input.cancelamento_evento ||
                    (this.cancelamento_evento != null &&
                    this.cancelamento_evento.Equals(input.cancelamento_evento))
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
                if (this.cpf_cnpj != null)
                {
                    hashCode = (hashCode * 59) + this.cpf_cnpj.GetHashCode();
                }
                if (this.chave_acesso != null)
                {
                    hashCode = (hashCode * 59) + this.chave_acesso.GetHashCode();
                }
                if (this.tipo_evento != null)
                {
                    hashCode = (hashCode * 59) + this.tipo_evento.GetHashCode();
                }
                if (this.prestacao_desacordo != null)
                {
                    hashCode = (hashCode * 59) + this.prestacao_desacordo.GetHashCode();
                }
                if (this.cancelamento_evento != null)
                {
                    hashCode = (hashCode * 59) + this.cancelamento_evento.GetHashCode();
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
            yield break;
        }
    }

}
