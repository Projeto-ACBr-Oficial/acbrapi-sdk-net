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
    /// CteEventoInsucessoEntrega
    /// </summary>
    [DataContract(Name = "CteEventoInsucessoEntrega")]
    public partial class CteEventoInsucessoEntrega : IEquatable<CteEventoInsucessoEntrega>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CteEventoInsucessoEntrega" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected CteEventoInsucessoEntrega() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="CteEventoInsucessoEntrega" /> class.
        /// </summary>
        /// <param name="dataTentativa">Data e hora da tentativa de entrega (tag &#x60;dhTentativaEntrega&#x60;). (required).</param>
        /// <param name="numeroTentativa">Número da tentativa de entrega (tag &#x60;nTentativa&#x60;)..</param>
        /// <param name="motivo">Motivo do insucesso (tag &#x60;tpMotivo&#x60;):  * &#x60;1&#x60; - Recebedor não encontrado  * &#x60;2&#x60; - Recusa do recebedor  * &#x60;3&#x60; - Endereço inexistente  * &#x60;4&#x60; - Outros (exige &#x60;justificativa&#x60;) (required).</param>
        /// <param name="justificativa">Justificativa do motivo do insucesso (tag &#x60;xJustMotivo&#x60;). Obrigatória quando o &#x60;motivo&#x60; for &#x60;4&#x60;..</param>
        /// <param name="latitude">Latitude do ponto de entrega, em graus decimais. Informe junto com a &#x60;longitude&#x60;..</param>
        /// <param name="longitude">Longitude do ponto de entrega, em graus decimais. Informe junto com a &#x60;latitude&#x60;..</param>
        /// <param name="imagem">Imagem capturada na tentativa de entrega, em Base64. A API calcula o hash (tag &#x60;hashTentativaEntrega&#x60;) a partir dela.  Informe a &#x60;imagem&#x60; ou o &#x60;hash&#x60;, não os dois. Neste evento o hash é opcional..</param>
        /// <param name="hash">Hash já calculado da tentativa de entrega: SHA-1, em Base64, da chave de acesso do CT-e concatenada com o Base64 da imagem..</param>
        /// <param name="dataHash">Data e hora de geração do hash (tag &#x60;dhHashTentativaEntrega&#x60;). Se não for informada, a API usa a data e hora do envio..</param>
        /// <param name="chavesNfe">Chaves de acesso das NF-e que não foram entregues (grupo &#x60;infEntrega&#x60;)..</param>
        public CteEventoInsucessoEntrega(DateTime? dataTentativa = default(DateTime?), int? numeroTentativa = default(int?), int? motivo = default(int?), string justificativa = default(string), decimal? latitude = default(decimal?), decimal? longitude = default(decimal?), string imagem = default(string), string hash = default(string), DateTime? dataHash = default(DateTime?), List<string> chavesNfe = default(List<string>))
        {
            // to ensure "dataTentativa" is required (not null)
            if (dataTentativa == null)
            {
                throw new ArgumentNullException("dataTentativa is a required property for CteEventoInsucessoEntrega and cannot be null");
            }
            this.data_tentativa = dataTentativa;
            // to ensure "motivo" is required (not null)
            if (motivo == null)
            {
                throw new ArgumentNullException("motivo is a required property for CteEventoInsucessoEntrega and cannot be null");
            }
            this.motivo = motivo;
            this.numero_tentativa = numeroTentativa;
            this.justificativa = justificativa;
            this.latitude = latitude;
            this.longitude = longitude;
            this.imagem = imagem;
            this.hash = hash;
            this.data_hash = dataHash;
            this.chaves_nfe = chavesNfe;
        }

        /// <summary>
        /// Data e hora da tentativa de entrega (tag &#x60;dhTentativaEntrega&#x60;).
        /// </summary>
        /// <value>Data e hora da tentativa de entrega (tag &#x60;dhTentativaEntrega&#x60;).</value>
        [DataMember(Name = "data_tentativa", IsRequired = true, EmitDefaultValue = true)]
        public DateTime? data_tentativa { get; set; }

        /// <summary>
        /// Número da tentativa de entrega (tag &#x60;nTentativa&#x60;).
        /// </summary>
        /// <value>Número da tentativa de entrega (tag &#x60;nTentativa&#x60;).</value>
        [DataMember(Name = "numero_tentativa", EmitDefaultValue = true)]
        public int? numero_tentativa { get; set; }

        /// <summary>
        /// Motivo do insucesso (tag &#x60;tpMotivo&#x60;):  * &#x60;1&#x60; - Recebedor não encontrado  * &#x60;2&#x60; - Recusa do recebedor  * &#x60;3&#x60; - Endereço inexistente  * &#x60;4&#x60; - Outros (exige &#x60;justificativa&#x60;)
        /// </summary>
        /// <value>Motivo do insucesso (tag &#x60;tpMotivo&#x60;):  * &#x60;1&#x60; - Recebedor não encontrado  * &#x60;2&#x60; - Recusa do recebedor  * &#x60;3&#x60; - Endereço inexistente  * &#x60;4&#x60; - Outros (exige &#x60;justificativa&#x60;)</value>
        [DataMember(Name = "motivo", IsRequired = true, EmitDefaultValue = true)]
        public int? motivo { get; set; }

        /// <summary>
        /// Justificativa do motivo do insucesso (tag &#x60;xJustMotivo&#x60;). Obrigatória quando o &#x60;motivo&#x60; for &#x60;4&#x60;.
        /// </summary>
        /// <value>Justificativa do motivo do insucesso (tag &#x60;xJustMotivo&#x60;). Obrigatória quando o &#x60;motivo&#x60; for &#x60;4&#x60;.</value>
        [DataMember(Name = "justificativa", EmitDefaultValue = true)]
        public string justificativa { get; set; }

        /// <summary>
        /// Latitude do ponto de entrega, em graus decimais. Informe junto com a &#x60;longitude&#x60;.
        /// </summary>
        /// <value>Latitude do ponto de entrega, em graus decimais. Informe junto com a &#x60;longitude&#x60;.</value>
        [DataMember(Name = "latitude", EmitDefaultValue = true)]
        public decimal? latitude { get; set; }

        /// <summary>
        /// Longitude do ponto de entrega, em graus decimais. Informe junto com a &#x60;latitude&#x60;.
        /// </summary>
        /// <value>Longitude do ponto de entrega, em graus decimais. Informe junto com a &#x60;latitude&#x60;.</value>
        [DataMember(Name = "longitude", EmitDefaultValue = true)]
        public decimal? longitude { get; set; }

        /// <summary>
        /// Imagem capturada na tentativa de entrega, em Base64. A API calcula o hash (tag &#x60;hashTentativaEntrega&#x60;) a partir dela.  Informe a &#x60;imagem&#x60; ou o &#x60;hash&#x60;, não os dois. Neste evento o hash é opcional.
        /// </summary>
        /// <value>Imagem capturada na tentativa de entrega, em Base64. A API calcula o hash (tag &#x60;hashTentativaEntrega&#x60;) a partir dela.  Informe a &#x60;imagem&#x60; ou o &#x60;hash&#x60;, não os dois. Neste evento o hash é opcional.</value>
        [DataMember(Name = "imagem", EmitDefaultValue = true)]
        public string imagem { get; set; }

        /// <summary>
        /// Hash já calculado da tentativa de entrega: SHA-1, em Base64, da chave de acesso do CT-e concatenada com o Base64 da imagem.
        /// </summary>
        /// <value>Hash já calculado da tentativa de entrega: SHA-1, em Base64, da chave de acesso do CT-e concatenada com o Base64 da imagem.</value>
        [DataMember(Name = "hash", EmitDefaultValue = true)]
        public string hash { get; set; }

        /// <summary>
        /// Data e hora de geração do hash (tag &#x60;dhHashTentativaEntrega&#x60;). Se não for informada, a API usa a data e hora do envio.
        /// </summary>
        /// <value>Data e hora de geração do hash (tag &#x60;dhHashTentativaEntrega&#x60;). Se não for informada, a API usa a data e hora do envio.</value>
        [DataMember(Name = "data_hash", EmitDefaultValue = true)]
        public DateTime? data_hash { get; set; }

        /// <summary>
        /// Chaves de acesso das NF-e que não foram entregues (grupo &#x60;infEntrega&#x60;).
        /// </summary>
        /// <value>Chaves de acesso das NF-e que não foram entregues (grupo &#x60;infEntrega&#x60;).</value>
        [DataMember(Name = "chaves_nfe", EmitDefaultValue = false)]
        public List<string> chaves_nfe { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class CteEventoInsucessoEntrega {\n");
            sb.Append("  data_tentativa: ").Append(data_tentativa).Append("\n");
            sb.Append("  numero_tentativa: ").Append(numero_tentativa).Append("\n");
            sb.Append("  motivo: ").Append(motivo).Append("\n");
            sb.Append("  justificativa: ").Append(justificativa).Append("\n");
            sb.Append("  latitude: ").Append(latitude).Append("\n");
            sb.Append("  longitude: ").Append(longitude).Append("\n");
            sb.Append("  imagem: ").Append(imagem).Append("\n");
            sb.Append("  hash: ").Append(hash).Append("\n");
            sb.Append("  data_hash: ").Append(data_hash).Append("\n");
            sb.Append("  chaves_nfe: ").Append(chaves_nfe).Append("\n");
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
            return this.Equals(input as CteEventoInsucessoEntrega);
        }

        /// <summary>
        /// Returns true if CteEventoInsucessoEntrega instances are equal
        /// </summary>
        /// <param name="input">Instance of CteEventoInsucessoEntrega to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CteEventoInsucessoEntrega input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    this.data_tentativa == input.data_tentativa ||
                    (this.data_tentativa != null &&
                    this.data_tentativa.Equals(input.data_tentativa))
                ) && 
                (
                    this.numero_tentativa == input.numero_tentativa ||
                    (this.numero_tentativa != null &&
                    this.numero_tentativa.Equals(input.numero_tentativa))
                ) && 
                (
                    this.motivo == input.motivo ||
                    (this.motivo != null &&
                    this.motivo.Equals(input.motivo))
                ) && 
                (
                    this.justificativa == input.justificativa ||
                    (this.justificativa != null &&
                    this.justificativa.Equals(input.justificativa))
                ) && 
                (
                    this.latitude == input.latitude ||
                    (this.latitude != null &&
                    this.latitude.Equals(input.latitude))
                ) && 
                (
                    this.longitude == input.longitude ||
                    (this.longitude != null &&
                    this.longitude.Equals(input.longitude))
                ) && 
                (
                    this.imagem == input.imagem ||
                    (this.imagem != null &&
                    this.imagem.Equals(input.imagem))
                ) && 
                (
                    this.hash == input.hash ||
                    (this.hash != null &&
                    this.hash.Equals(input.hash))
                ) && 
                (
                    this.data_hash == input.data_hash ||
                    (this.data_hash != null &&
                    this.data_hash.Equals(input.data_hash))
                ) && 
                (
                    this.chaves_nfe == input.chaves_nfe ||
                    this.chaves_nfe != null &&
                    input.chaves_nfe != null &&
                    this.chaves_nfe.SequenceEqual(input.chaves_nfe)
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
                if (this.data_tentativa != null)
                {
                    hashCode = (hashCode * 59) + this.data_tentativa.GetHashCode();
                }
                if (this.numero_tentativa != null)
                {
                    hashCode = (hashCode * 59) + this.numero_tentativa.GetHashCode();
                }
                if (this.motivo != null)
                {
                    hashCode = (hashCode * 59) + this.motivo.GetHashCode();
                }
                if (this.justificativa != null)
                {
                    hashCode = (hashCode * 59) + this.justificativa.GetHashCode();
                }
                if (this.latitude != null)
                {
                    hashCode = (hashCode * 59) + this.latitude.GetHashCode();
                }
                if (this.longitude != null)
                {
                    hashCode = (hashCode * 59) + this.longitude.GetHashCode();
                }
                if (this.imagem != null)
                {
                    hashCode = (hashCode * 59) + this.imagem.GetHashCode();
                }
                if (this.hash != null)
                {
                    hashCode = (hashCode * 59) + this.hash.GetHashCode();
                }
                if (this.data_hash != null)
                {
                    hashCode = (hashCode * 59) + this.data_hash.GetHashCode();
                }
                if (this.chaves_nfe != null)
                {
                    hashCode = (hashCode * 59) + this.chaves_nfe.GetHashCode();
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
            // numero_tentativa (int?) maximum
            if (this.numero_tentativa > (int?)999)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for numero_tentativa, must be a value less than or equal to 999.", new [] { "numero_tentativa" });
            }

            // numero_tentativa (int?) minimum
            if (this.numero_tentativa < (int?)1)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for numero_tentativa, must be a value greater than or equal to 1.", new [] { "numero_tentativa" });
            }

            // justificativa (string) maxLength
            if (this.justificativa != null && this.justificativa.Length > 256)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for justificativa, length must be less than 256.", new [] { "justificativa" });
            }

            // justificativa (string) minLength
            if (this.justificativa != null && this.justificativa.Length < 15)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for justificativa, length must be greater than 15.", new [] { "justificativa" });
            }

            yield break;
        }
    }

}
