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
    /// Transportador autorizado a acessar o XML da NF-e já autorizada (evento 110150, NT 2020.007).    O CNPJ/CPF precisa ser de emitente de CT-e ativo no cadastro da SEFAZ (rejeição 371), diferente do emitente e do destinatário da NF-e e ainda não autorizado na nota. O evento é aceito até 6 meses após a autorização da NF-e, com no máximo 20 registros por nota.
    /// </summary>
    [DataContract(Name = "NfeEventoAtorInteressado")]
    public partial class NfeEventoAtorInteressado : IEquatable<NfeEventoAtorInteressado>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NfeEventoAtorInteressado" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected NfeEventoAtorInteressado() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="NfeEventoAtorInteressado" /> class.
        /// </summary>
        /// <param name="cpfCnpj">CNPJ ou CPF do transportador autorizado a baixar o XML da NF-e (tag &#x60;autXML&#x60;). (required).</param>
        /// <param name="permiteAutorizarTerceiros">Permite que o transportador autorizado neste evento autorize outros transportadores (subcontratados ou redespacho) a baixar a NF-e (tag &#x60;tpAutorizacao&#x60; &#x3D; 1).    Com &#x60;true&#x60;, a API inclui o texto fixo de condição de uso (tag &#x60;xCondUso&#x60;). Padrão: &#x60;false&#x60;..</param>
        public NfeEventoAtorInteressado(string cpfCnpj = default(string), bool? permiteAutorizarTerceiros = default(bool?))
        {
            // to ensure "cpfCnpj" is required (not null)
            if (cpfCnpj == null)
            {
                throw new ArgumentNullException("cpfCnpj is a required property for NfeEventoAtorInteressado and cannot be null");
            }
            this.cpf_cnpj = cpfCnpj;
            this.permite_autorizar_terceiros = permiteAutorizarTerceiros;
        }

        /// <summary>
        /// CNPJ ou CPF do transportador autorizado a baixar o XML da NF-e (tag &#x60;autXML&#x60;).
        /// </summary>
        /// <value>CNPJ ou CPF do transportador autorizado a baixar o XML da NF-e (tag &#x60;autXML&#x60;).</value>
        [DataMember(Name = "cpf_cnpj", IsRequired = true, EmitDefaultValue = true)]
        public string cpf_cnpj { get; set; }

        /// <summary>
        /// Permite que o transportador autorizado neste evento autorize outros transportadores (subcontratados ou redespacho) a baixar a NF-e (tag &#x60;tpAutorizacao&#x60; &#x3D; 1).    Com &#x60;true&#x60;, a API inclui o texto fixo de condição de uso (tag &#x60;xCondUso&#x60;). Padrão: &#x60;false&#x60;.
        /// </summary>
        /// <value>Permite que o transportador autorizado neste evento autorize outros transportadores (subcontratados ou redespacho) a baixar a NF-e (tag &#x60;tpAutorizacao&#x60; &#x3D; 1).    Com &#x60;true&#x60;, a API inclui o texto fixo de condição de uso (tag &#x60;xCondUso&#x60;). Padrão: &#x60;false&#x60;.</value>
        [DataMember(Name = "permite_autorizar_terceiros", EmitDefaultValue = true)]
        public bool? permite_autorizar_terceiros { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class NfeEventoAtorInteressado {\n");
            sb.Append("  cpf_cnpj: ").Append(cpf_cnpj).Append("\n");
            sb.Append("  permite_autorizar_terceiros: ").Append(permite_autorizar_terceiros).Append("\n");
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
            return this.Equals(input as NfeEventoAtorInteressado);
        }

        /// <summary>
        /// Returns true if NfeEventoAtorInteressado instances are equal
        /// </summary>
        /// <param name="input">Instance of NfeEventoAtorInteressado to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(NfeEventoAtorInteressado input)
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
                    this.permite_autorizar_terceiros == input.permite_autorizar_terceiros ||
                    (this.permite_autorizar_terceiros != null &&
                    this.permite_autorizar_terceiros.Equals(input.permite_autorizar_terceiros))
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
                if (this.permite_autorizar_terceiros != null)
                {
                    hashCode = (hashCode * 59) + this.permite_autorizar_terceiros.GetHashCode();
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
