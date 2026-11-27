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
    /// CteOsEventoGtvDocumento
    /// </summary>
    [DataContract(Name = "CteOsEventoGtvDocumento")]
    public partial class CteOsEventoGtvDocumento : IEquatable<CteOsEventoGtvDocumento>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CteOsEventoGtvDocumento" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected CteOsEventoGtvDocumento() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="CteOsEventoGtvDocumento" /> class.
        /// </summary>
        /// <param name="numero">Número da GTV (tag &#x60;nDoc&#x60;). (required).</param>
        /// <param name="id">Identificador para diferenciar GTV de mesmo número: número da AIDF ou identificador interno da empresa (tag &#x60;id&#x60;). (required).</param>
        /// <param name="serie">Série (tag &#x60;serie&#x60;)..</param>
        /// <param name="subserie">Subsérie (tag &#x60;subserie&#x60;)..</param>
        /// <param name="dataEmissao">Data de emissão (tag &#x60;dEmi&#x60;). (required).</param>
        /// <param name="digitoVerificador">Dígito verificador (tag &#x60;nDV&#x60;). (required).</param>
        /// <param name="quantidadeVolumes">Quantidade de volumes ou malotes (tag &#x60;qCarga&#x60;). (required).</param>
        /// <param name="especies">Espécies transportadas (grupo &#x60;infEspecie&#x60;). (required).</param>
        /// <param name="remetente">remetente (required).</param>
        /// <param name="destinatario">destinatario (required).</param>
        /// <param name="placa">Placa do veículo (tag &#x60;placa&#x60;)..</param>
        /// <param name="ufVeiculo">UF em que o veículo está licenciado (tag &#x60;UF&#x60;)..</param>
        /// <param name="rntrc">RNTRC do transportador: 8 dígitos ou &#x60;ISENTO&#x60; (tag &#x60;RNTRC&#x60;)..</param>
        public CteOsEventoGtvDocumento(string numero = default(string), string id = default(string), string serie = default(string), string subserie = default(string), DateTime? dataEmissao = default(DateTime?), string digitoVerificador = default(string), decimal? quantidadeVolumes = default(decimal?), List<CteOsEventoGtvEspecie> especies = default(List<CteOsEventoGtvEspecie>), CteOsEventoGtvParticipante remetente = default(CteOsEventoGtvParticipante), CteOsEventoGtvParticipante destinatario = default(CteOsEventoGtvParticipante), string placa = default(string), string ufVeiculo = default(string), string rntrc = default(string))
        {
            // to ensure "numero" is required (not null)
            if (numero == null)
            {
                throw new ArgumentNullException("numero is a required property for CteOsEventoGtvDocumento and cannot be null");
            }
            this.numero = numero;
            // to ensure "id" is required (not null)
            if (id == null)
            {
                throw new ArgumentNullException("id is a required property for CteOsEventoGtvDocumento and cannot be null");
            }
            this.id = id;
            // to ensure "dataEmissao" is required (not null)
            if (dataEmissao == null)
            {
                throw new ArgumentNullException("dataEmissao is a required property for CteOsEventoGtvDocumento and cannot be null");
            }
            this.data_emissao = dataEmissao;
            // to ensure "digitoVerificador" is required (not null)
            if (digitoVerificador == null)
            {
                throw new ArgumentNullException("digitoVerificador is a required property for CteOsEventoGtvDocumento and cannot be null");
            }
            this.digito_verificador = digitoVerificador;
            // to ensure "quantidadeVolumes" is required (not null)
            if (quantidadeVolumes == null)
            {
                throw new ArgumentNullException("quantidadeVolumes is a required property for CteOsEventoGtvDocumento and cannot be null");
            }
            this.quantidade_volumes = quantidadeVolumes;
            // to ensure "especies" is required (not null)
            if (especies == null)
            {
                throw new ArgumentNullException("especies is a required property for CteOsEventoGtvDocumento and cannot be null");
            }
            this.especies = especies;
            // to ensure "remetente" is required (not null)
            if (remetente == null)
            {
                throw new ArgumentNullException("remetente is a required property for CteOsEventoGtvDocumento and cannot be null");
            }
            this.remetente = remetente;
            // to ensure "destinatario" is required (not null)
            if (destinatario == null)
            {
                throw new ArgumentNullException("destinatario is a required property for CteOsEventoGtvDocumento and cannot be null");
            }
            this.destinatario = destinatario;
            this.serie = serie;
            this.subserie = subserie;
            this.placa = placa;
            this.uf_veiculo = ufVeiculo;
            this.rntrc = rntrc;
        }

        /// <summary>
        /// Número da GTV (tag &#x60;nDoc&#x60;).
        /// </summary>
        /// <value>Número da GTV (tag &#x60;nDoc&#x60;).</value>
        [DataMember(Name = "numero", IsRequired = true, EmitDefaultValue = true)]
        public string numero { get; set; }

        /// <summary>
        /// Identificador para diferenciar GTV de mesmo número: número da AIDF ou identificador interno da empresa (tag &#x60;id&#x60;).
        /// </summary>
        /// <value>Identificador para diferenciar GTV de mesmo número: número da AIDF ou identificador interno da empresa (tag &#x60;id&#x60;).</value>
        [DataMember(Name = "id", IsRequired = true, EmitDefaultValue = true)]
        public string id { get; set; }

        /// <summary>
        /// Série (tag &#x60;serie&#x60;).
        /// </summary>
        /// <value>Série (tag &#x60;serie&#x60;).</value>
        [DataMember(Name = "serie", EmitDefaultValue = true)]
        public string serie { get; set; }

        /// <summary>
        /// Subsérie (tag &#x60;subserie&#x60;).
        /// </summary>
        /// <value>Subsérie (tag &#x60;subserie&#x60;).</value>
        [DataMember(Name = "subserie", EmitDefaultValue = true)]
        public string subserie { get; set; }

        /// <summary>
        /// Data de emissão (tag &#x60;dEmi&#x60;).
        /// </summary>
        /// <value>Data de emissão (tag &#x60;dEmi&#x60;).</value>
        [DataMember(Name = "data_emissao", IsRequired = true, EmitDefaultValue = true)]
        [JsonConverter(typeof(OpenAPIDateConverter))]
        public DateTime? data_emissao { get; set; }

        /// <summary>
        /// Dígito verificador (tag &#x60;nDV&#x60;).
        /// </summary>
        /// <value>Dígito verificador (tag &#x60;nDV&#x60;).</value>
        [DataMember(Name = "digito_verificador", IsRequired = true, EmitDefaultValue = true)]
        public string digito_verificador { get; set; }

        /// <summary>
        /// Quantidade de volumes ou malotes (tag &#x60;qCarga&#x60;).
        /// </summary>
        /// <value>Quantidade de volumes ou malotes (tag &#x60;qCarga&#x60;).</value>
        [DataMember(Name = "quantidade_volumes", IsRequired = true, EmitDefaultValue = true)]
        public decimal? quantidade_volumes { get; set; }

        /// <summary>
        /// Espécies transportadas (grupo &#x60;infEspecie&#x60;).
        /// </summary>
        /// <value>Espécies transportadas (grupo &#x60;infEspecie&#x60;).</value>
        [DataMember(Name = "especies", IsRequired = true, EmitDefaultValue = true)]
        public List<CteOsEventoGtvEspecie> especies { get; set; }

        /// <summary>
        /// Gets or Sets remetente
        /// </summary>
        [DataMember(Name = "remetente", IsRequired = true, EmitDefaultValue = true)]
        public CteOsEventoGtvParticipante remetente { get; set; }

        /// <summary>
        /// Gets or Sets destinatario
        /// </summary>
        [DataMember(Name = "destinatario", IsRequired = true, EmitDefaultValue = true)]
        public CteOsEventoGtvParticipante destinatario { get; set; }

        /// <summary>
        /// Placa do veículo (tag &#x60;placa&#x60;).
        /// </summary>
        /// <value>Placa do veículo (tag &#x60;placa&#x60;).</value>
        [DataMember(Name = "placa", EmitDefaultValue = true)]
        public string placa { get; set; }

        /// <summary>
        /// UF em que o veículo está licenciado (tag &#x60;UF&#x60;).
        /// </summary>
        /// <value>UF em que o veículo está licenciado (tag &#x60;UF&#x60;).</value>
        [DataMember(Name = "uf_veiculo", EmitDefaultValue = true)]
        public string uf_veiculo { get; set; }

        /// <summary>
        /// RNTRC do transportador: 8 dígitos ou &#x60;ISENTO&#x60; (tag &#x60;RNTRC&#x60;).
        /// </summary>
        /// <value>RNTRC do transportador: 8 dígitos ou &#x60;ISENTO&#x60; (tag &#x60;RNTRC&#x60;).</value>
        [DataMember(Name = "rntrc", EmitDefaultValue = true)]
        public string rntrc { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class CteOsEventoGtvDocumento {\n");
            sb.Append("  numero: ").Append(numero).Append("\n");
            sb.Append("  id: ").Append(id).Append("\n");
            sb.Append("  serie: ").Append(serie).Append("\n");
            sb.Append("  subserie: ").Append(subserie).Append("\n");
            sb.Append("  data_emissao: ").Append(data_emissao).Append("\n");
            sb.Append("  digito_verificador: ").Append(digito_verificador).Append("\n");
            sb.Append("  quantidade_volumes: ").Append(quantidade_volumes).Append("\n");
            sb.Append("  especies: ").Append(especies).Append("\n");
            sb.Append("  remetente: ").Append(remetente).Append("\n");
            sb.Append("  destinatario: ").Append(destinatario).Append("\n");
            sb.Append("  placa: ").Append(placa).Append("\n");
            sb.Append("  uf_veiculo: ").Append(uf_veiculo).Append("\n");
            sb.Append("  rntrc: ").Append(rntrc).Append("\n");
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
            return this.Equals(input as CteOsEventoGtvDocumento);
        }

        /// <summary>
        /// Returns true if CteOsEventoGtvDocumento instances are equal
        /// </summary>
        /// <param name="input">Instance of CteOsEventoGtvDocumento to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CteOsEventoGtvDocumento input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    this.numero == input.numero ||
                    (this.numero != null &&
                    this.numero.Equals(input.numero))
                ) && 
                (
                    this.id == input.id ||
                    (this.id != null &&
                    this.id.Equals(input.id))
                ) && 
                (
                    this.serie == input.serie ||
                    (this.serie != null &&
                    this.serie.Equals(input.serie))
                ) && 
                (
                    this.subserie == input.subserie ||
                    (this.subserie != null &&
                    this.subserie.Equals(input.subserie))
                ) && 
                (
                    this.data_emissao == input.data_emissao ||
                    (this.data_emissao != null &&
                    this.data_emissao.Equals(input.data_emissao))
                ) && 
                (
                    this.digito_verificador == input.digito_verificador ||
                    (this.digito_verificador != null &&
                    this.digito_verificador.Equals(input.digito_verificador))
                ) && 
                (
                    this.quantidade_volumes == input.quantidade_volumes ||
                    (this.quantidade_volumes != null &&
                    this.quantidade_volumes.Equals(input.quantidade_volumes))
                ) && 
                (
                    this.especies == input.especies ||
                    this.especies != null &&
                    input.especies != null &&
                    this.especies.SequenceEqual(input.especies)
                ) && 
                (
                    this.remetente == input.remetente ||
                    (this.remetente != null &&
                    this.remetente.Equals(input.remetente))
                ) && 
                (
                    this.destinatario == input.destinatario ||
                    (this.destinatario != null &&
                    this.destinatario.Equals(input.destinatario))
                ) && 
                (
                    this.placa == input.placa ||
                    (this.placa != null &&
                    this.placa.Equals(input.placa))
                ) && 
                (
                    this.uf_veiculo == input.uf_veiculo ||
                    (this.uf_veiculo != null &&
                    this.uf_veiculo.Equals(input.uf_veiculo))
                ) && 
                (
                    this.rntrc == input.rntrc ||
                    (this.rntrc != null &&
                    this.rntrc.Equals(input.rntrc))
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
                if (this.numero != null)
                {
                    hashCode = (hashCode * 59) + this.numero.GetHashCode();
                }
                if (this.id != null)
                {
                    hashCode = (hashCode * 59) + this.id.GetHashCode();
                }
                if (this.serie != null)
                {
                    hashCode = (hashCode * 59) + this.serie.GetHashCode();
                }
                if (this.subserie != null)
                {
                    hashCode = (hashCode * 59) + this.subserie.GetHashCode();
                }
                if (this.data_emissao != null)
                {
                    hashCode = (hashCode * 59) + this.data_emissao.GetHashCode();
                }
                if (this.digito_verificador != null)
                {
                    hashCode = (hashCode * 59) + this.digito_verificador.GetHashCode();
                }
                if (this.quantidade_volumes != null)
                {
                    hashCode = (hashCode * 59) + this.quantidade_volumes.GetHashCode();
                }
                if (this.especies != null)
                {
                    hashCode = (hashCode * 59) + this.especies.GetHashCode();
                }
                if (this.remetente != null)
                {
                    hashCode = (hashCode * 59) + this.remetente.GetHashCode();
                }
                if (this.destinatario != null)
                {
                    hashCode = (hashCode * 59) + this.destinatario.GetHashCode();
                }
                if (this.placa != null)
                {
                    hashCode = (hashCode * 59) + this.placa.GetHashCode();
                }
                if (this.uf_veiculo != null)
                {
                    hashCode = (hashCode * 59) + this.uf_veiculo.GetHashCode();
                }
                if (this.rntrc != null)
                {
                    hashCode = (hashCode * 59) + this.rntrc.GetHashCode();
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
            // numero (string) maxLength
            if (this.numero != null && this.numero.Length > 20)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for numero, length must be less than 20.", new [] { "numero" });
            }

            // numero (string) minLength
            if (this.numero != null && this.numero.Length < 1)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for numero, length must be greater than 1.", new [] { "numero" });
            }

            // id (string) maxLength
            if (this.id != null && this.id.Length > 20)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for id, length must be less than 20.", new [] { "id" });
            }

            // id (string) minLength
            if (this.id != null && this.id.Length < 1)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for id, length must be greater than 1.", new [] { "id" });
            }

            // serie (string) maxLength
            if (this.serie != null && this.serie.Length > 3)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for serie, length must be less than 3.", new [] { "serie" });
            }

            // serie (string) minLength
            if (this.serie != null && this.serie.Length < 1)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for serie, length must be greater than 1.", new [] { "serie" });
            }

            // subserie (string) maxLength
            if (this.subserie != null && this.subserie.Length > 3)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for subserie, length must be less than 3.", new [] { "subserie" });
            }

            // subserie (string) minLength
            if (this.subserie != null && this.subserie.Length < 1)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for subserie, length must be greater than 1.", new [] { "subserie" });
            }

            // digito_verificador (string) maxLength
            if (this.digito_verificador != null && this.digito_verificador.Length > 1)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for digito_verificador, length must be less than 1.", new [] { "digito_verificador" });
            }

            // digito_verificador (string) minLength
            if (this.digito_verificador != null && this.digito_verificador.Length < 1)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for digito_verificador, length must be greater than 1.", new [] { "digito_verificador" });
            }

            // quantidade_volumes (decimal?) minimum
            if (this.quantidade_volumes < (decimal?)0)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for quantidade_volumes, must be a value greater than or equal to 0.", new [] { "quantidade_volumes" });
            }

            // placa (string) maxLength
            if (this.placa != null && this.placa.Length > 7)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for placa, length must be less than 7.", new [] { "placa" });
            }

            // uf_veiculo (string) maxLength
            if (this.uf_veiculo != null && this.uf_veiculo.Length > 2)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for uf_veiculo, length must be less than 2.", new [] { "uf_veiculo" });
            }

            // uf_veiculo (string) minLength
            if (this.uf_veiculo != null && this.uf_veiculo.Length < 2)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for uf_veiculo, length must be greater than 2.", new [] { "uf_veiculo" });
            }

            yield break;
        }
    }

}
