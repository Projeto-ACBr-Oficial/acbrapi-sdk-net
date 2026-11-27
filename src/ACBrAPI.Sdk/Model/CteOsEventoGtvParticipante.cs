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
    /// CteOsEventoGtvParticipante
    /// </summary>
    [DataContract(Name = "CteOsEventoGtvParticipante")]
    public partial class CteOsEventoGtvParticipante : IEquatable<CteOsEventoGtvParticipante>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CteOsEventoGtvParticipante" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected CteOsEventoGtvParticipante() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="CteOsEventoGtvParticipante" /> class.
        /// </summary>
        /// <param name="cpfCnpj">CPF ou CNPJ (somente números). Para empresa não estabelecida no Brasil, informe o CNPJ com zeros. (required).</param>
        /// <param name="inscricaoEstadual">Inscrição estadual, ou &#x60;ISENTO&#x60;. Não informe se não for contribuinte do ICMS..</param>
        /// <param name="uf">Sigla da UF. Informe &#x60;EX&#x60; para operações com o exterior. (required).</param>
        /// <param name="nome">Razão social ou nome. (required).</param>
        public CteOsEventoGtvParticipante(string cpfCnpj = default(string), string inscricaoEstadual = default(string), string uf = default(string), string nome = default(string))
        {
            // to ensure "cpfCnpj" is required (not null)
            if (cpfCnpj == null)
            {
                throw new ArgumentNullException("cpfCnpj is a required property for CteOsEventoGtvParticipante and cannot be null");
            }
            this.cpf_cnpj = cpfCnpj;
            // to ensure "uf" is required (not null)
            if (uf == null)
            {
                throw new ArgumentNullException("uf is a required property for CteOsEventoGtvParticipante and cannot be null");
            }
            this.uf = uf;
            // to ensure "nome" is required (not null)
            if (nome == null)
            {
                throw new ArgumentNullException("nome is a required property for CteOsEventoGtvParticipante and cannot be null");
            }
            this.nome = nome;
            this.inscricao_estadual = inscricaoEstadual;
        }

        /// <summary>
        /// CPF ou CNPJ (somente números). Para empresa não estabelecida no Brasil, informe o CNPJ com zeros.
        /// </summary>
        /// <value>CPF ou CNPJ (somente números). Para empresa não estabelecida no Brasil, informe o CNPJ com zeros.</value>
        [DataMember(Name = "cpf_cnpj", IsRequired = true, EmitDefaultValue = true)]
        public string cpf_cnpj { get; set; }

        /// <summary>
        /// Inscrição estadual, ou &#x60;ISENTO&#x60;. Não informe se não for contribuinte do ICMS.
        /// </summary>
        /// <value>Inscrição estadual, ou &#x60;ISENTO&#x60;. Não informe se não for contribuinte do ICMS.</value>
        [DataMember(Name = "inscricao_estadual", EmitDefaultValue = true)]
        public string inscricao_estadual { get; set; }

        /// <summary>
        /// Sigla da UF. Informe &#x60;EX&#x60; para operações com o exterior.
        /// </summary>
        /// <value>Sigla da UF. Informe &#x60;EX&#x60; para operações com o exterior.</value>
        [DataMember(Name = "uf", IsRequired = true, EmitDefaultValue = true)]
        public string uf { get; set; }

        /// <summary>
        /// Razão social ou nome.
        /// </summary>
        /// <value>Razão social ou nome.</value>
        [DataMember(Name = "nome", IsRequired = true, EmitDefaultValue = true)]
        public string nome { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class CteOsEventoGtvParticipante {\n");
            sb.Append("  cpf_cnpj: ").Append(cpf_cnpj).Append("\n");
            sb.Append("  inscricao_estadual: ").Append(inscricao_estadual).Append("\n");
            sb.Append("  uf: ").Append(uf).Append("\n");
            sb.Append("  nome: ").Append(nome).Append("\n");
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
            return this.Equals(input as CteOsEventoGtvParticipante);
        }

        /// <summary>
        /// Returns true if CteOsEventoGtvParticipante instances are equal
        /// </summary>
        /// <param name="input">Instance of CteOsEventoGtvParticipante to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CteOsEventoGtvParticipante input)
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
                    this.inscricao_estadual == input.inscricao_estadual ||
                    (this.inscricao_estadual != null &&
                    this.inscricao_estadual.Equals(input.inscricao_estadual))
                ) && 
                (
                    this.uf == input.uf ||
                    (this.uf != null &&
                    this.uf.Equals(input.uf))
                ) && 
                (
                    this.nome == input.nome ||
                    (this.nome != null &&
                    this.nome.Equals(input.nome))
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
                if (this.inscricao_estadual != null)
                {
                    hashCode = (hashCode * 59) + this.inscricao_estadual.GetHashCode();
                }
                if (this.uf != null)
                {
                    hashCode = (hashCode * 59) + this.uf.GetHashCode();
                }
                if (this.nome != null)
                {
                    hashCode = (hashCode * 59) + this.nome.GetHashCode();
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
            // inscricao_estadual (string) maxLength
            if (this.inscricao_estadual != null && this.inscricao_estadual.Length > 14)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for inscricao_estadual, length must be less than 14.", new [] { "inscricao_estadual" });
            }

            // uf (string) maxLength
            if (this.uf != null && this.uf.Length > 2)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for uf, length must be less than 2.", new [] { "uf" });
            }

            // uf (string) minLength
            if (this.uf != null && this.uf.Length < 2)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for uf, length must be greater than 2.", new [] { "uf" });
            }

            // nome (string) maxLength
            if (this.nome != null && this.nome.Length > 60)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for nome, length must be less than 60.", new [] { "nome" });
            }

            // nome (string) minLength
            if (this.nome != null && this.nome.Length < 2)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for nome, length must be greater than 2.", new [] { "nome" });
            }

            yield break;
        }
    }

}
