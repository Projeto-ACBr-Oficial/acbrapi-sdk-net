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
    /// Pagamento da operação de transporte (evento 110116, NT 2020.001).
    /// </summary>
    [DataContract(Name = "MdfeEventoPagamentoOperacao")]
    public partial class MdfeEventoPagamentoOperacao : IEquatable<MdfeEventoPagamentoOperacao>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MdfeEventoPagamentoOperacao" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected MdfeEventoPagamentoOperacao() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="MdfeEventoPagamentoOperacao" /> class.
        /// </summary>
        /// <param name="qtdViagens">Quantidade total de viagens realizadas com o pagamento do frete (tag &#x60;qtdViagens&#x60;). (required).</param>
        /// <param name="nroViagem">Número de referência da viagem do MDF-e referenciado (tag &#x60;nroViagem&#x60;). (required).</param>
        /// <param name="pagamentos">Informações do pagamento do frete (tag &#x60;infPag&#x60;), no mesmo formato do grupo &#x60;infPag&#x60; da emissão do MDF-e rodoviário. O campo &#x60;indAltoDesemp&#x60; não é utilizado no evento. (required).</param>
        public MdfeEventoPagamentoOperacao(int? qtdViagens = default(int?), int? nroViagem = default(int?), List<MdfeSefazInfPag> pagamentos = default(List<MdfeSefazInfPag>))
        {
            // to ensure "qtdViagens" is required (not null)
            if (qtdViagens == null)
            {
                throw new ArgumentNullException("qtdViagens is a required property for MdfeEventoPagamentoOperacao and cannot be null");
            }
            this.qtd_viagens = qtdViagens;
            // to ensure "nroViagem" is required (not null)
            if (nroViagem == null)
            {
                throw new ArgumentNullException("nroViagem is a required property for MdfeEventoPagamentoOperacao and cannot be null");
            }
            this.nro_viagem = nroViagem;
            // to ensure "pagamentos" is required (not null)
            if (pagamentos == null)
            {
                throw new ArgumentNullException("pagamentos is a required property for MdfeEventoPagamentoOperacao and cannot be null");
            }
            this.pagamentos = pagamentos;
        }

        /// <summary>
        /// Quantidade total de viagens realizadas com o pagamento do frete (tag &#x60;qtdViagens&#x60;).
        /// </summary>
        /// <value>Quantidade total de viagens realizadas com o pagamento do frete (tag &#x60;qtdViagens&#x60;).</value>
        [DataMember(Name = "qtd_viagens", IsRequired = true, EmitDefaultValue = true)]
        public int? qtd_viagens { get; set; }

        /// <summary>
        /// Número de referência da viagem do MDF-e referenciado (tag &#x60;nroViagem&#x60;).
        /// </summary>
        /// <value>Número de referência da viagem do MDF-e referenciado (tag &#x60;nroViagem&#x60;).</value>
        [DataMember(Name = "nro_viagem", IsRequired = true, EmitDefaultValue = true)]
        public int? nro_viagem { get; set; }

        /// <summary>
        /// Informações do pagamento do frete (tag &#x60;infPag&#x60;), no mesmo formato do grupo &#x60;infPag&#x60; da emissão do MDF-e rodoviário. O campo &#x60;indAltoDesemp&#x60; não é utilizado no evento.
        /// </summary>
        /// <value>Informações do pagamento do frete (tag &#x60;infPag&#x60;), no mesmo formato do grupo &#x60;infPag&#x60; da emissão do MDF-e rodoviário. O campo &#x60;indAltoDesemp&#x60; não é utilizado no evento.</value>
        [DataMember(Name = "pagamentos", IsRequired = true, EmitDefaultValue = true)]
        public List<MdfeSefazInfPag> pagamentos { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class MdfeEventoPagamentoOperacao {\n");
            sb.Append("  qtd_viagens: ").Append(qtd_viagens).Append("\n");
            sb.Append("  nro_viagem: ").Append(nro_viagem).Append("\n");
            sb.Append("  pagamentos: ").Append(pagamentos).Append("\n");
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
            return this.Equals(input as MdfeEventoPagamentoOperacao);
        }

        /// <summary>
        /// Returns true if MdfeEventoPagamentoOperacao instances are equal
        /// </summary>
        /// <param name="input">Instance of MdfeEventoPagamentoOperacao to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(MdfeEventoPagamentoOperacao input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    this.qtd_viagens == input.qtd_viagens ||
                    (this.qtd_viagens != null &&
                    this.qtd_viagens.Equals(input.qtd_viagens))
                ) && 
                (
                    this.nro_viagem == input.nro_viagem ||
                    (this.nro_viagem != null &&
                    this.nro_viagem.Equals(input.nro_viagem))
                ) && 
                (
                    this.pagamentos == input.pagamentos ||
                    this.pagamentos != null &&
                    input.pagamentos != null &&
                    this.pagamentos.SequenceEqual(input.pagamentos)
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
                if (this.qtd_viagens != null)
                {
                    hashCode = (hashCode * 59) + this.qtd_viagens.GetHashCode();
                }
                if (this.nro_viagem != null)
                {
                    hashCode = (hashCode * 59) + this.nro_viagem.GetHashCode();
                }
                if (this.pagamentos != null)
                {
                    hashCode = (hashCode * 59) + this.pagamentos.GetHashCode();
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
            // qtd_viagens (int?) maximum
            if (this.qtd_viagens > (int?)99999)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for qtd_viagens, must be a value less than or equal to 99999.", new [] { "qtd_viagens" });
            }

            // qtd_viagens (int?) minimum
            if (this.qtd_viagens < (int?)1)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for qtd_viagens, must be a value greater than or equal to 1.", new [] { "qtd_viagens" });
            }

            // nro_viagem (int?) maximum
            if (this.nro_viagem > (int?)99999)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for nro_viagem, must be a value less than or equal to 99999.", new [] { "nro_viagem" });
            }

            // nro_viagem (int?) minimum
            if (this.nro_viagem < (int?)1)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for nro_viagem, must be a value greater than or equal to 1.", new [] { "nro_viagem" });
            }

            yield break;
        }
    }

}
