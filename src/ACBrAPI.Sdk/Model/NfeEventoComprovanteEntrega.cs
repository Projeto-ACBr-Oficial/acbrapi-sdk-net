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
    /// NfeEventoComprovanteEntrega
    /// </summary>
    [DataContract(Name = "NfeEventoComprovanteEntrega")]
    public partial class NfeEventoComprovanteEntrega : IEquatable<NfeEventoComprovanteEntrega>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NfeEventoComprovanteEntrega" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected NfeEventoComprovanteEntrega() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="NfeEventoComprovanteEntrega" /> class.
        /// </summary>
        /// <param name="dataEntrega">Data e hora do final da entrega (tag &#x60;dhEntrega&#x60;). (required).</param>
        /// <param name="documento">Número do documento de identificação da pessoa que recebeu a mercadoria e assinou o comprovante (tag &#x60;nDoc&#x60;). (required).</param>
        /// <param name="nome">Nome da pessoa que recebeu a mercadoria e assinou o comprovante (tag &#x60;xNome&#x60;). (required).</param>
        /// <param name="latitude">Latitude do ponto de entrega, em graus decimais (tag &#x60;latGPS&#x60;)..</param>
        /// <param name="longitude">Longitude do ponto de entrega, em graus decimais (tag &#x60;longGPS&#x60;)..</param>
        /// <param name="imagem">Imagem capturada na entrega (foto, assinatura etc.), em Base64.    A API calcula o hash (tag &#x60;hashComprovante&#x60;) a partir da chave de acesso e desta imagem. Informe a imagem **ou** o &#x60;hash&#x60;..</param>
        /// <param name="hash">Hash SHA-1, em Base64, da concatenação da chave de acesso com o Base64 da imagem capturada na entrega (tag &#x60;hashComprovante&#x60;).    Informe o &#x60;hash&#x60; **ou** a &#x60;imagem&#x60;..</param>
        /// <param name="dataHash">Data e hora da geração do hash (tag &#x60;dhHashComprovante&#x60;).    *Caso não seja informada, será utilizada a data e hora atual.*.</param>
        public NfeEventoComprovanteEntrega(DateTime? dataEntrega = default(DateTime?), string documento = default(string), string nome = default(string), decimal? latitude = default(decimal?), decimal? longitude = default(decimal?), string imagem = default(string), string hash = default(string), DateTime? dataHash = default(DateTime?))
        {
            // to ensure "dataEntrega" is required (not null)
            if (dataEntrega == null)
            {
                throw new ArgumentNullException("dataEntrega is a required property for NfeEventoComprovanteEntrega and cannot be null");
            }
            this.data_entrega = dataEntrega;
            // to ensure "documento" is required (not null)
            if (documento == null)
            {
                throw new ArgumentNullException("documento is a required property for NfeEventoComprovanteEntrega and cannot be null");
            }
            this.documento = documento;
            // to ensure "nome" is required (not null)
            if (nome == null)
            {
                throw new ArgumentNullException("nome is a required property for NfeEventoComprovanteEntrega and cannot be null");
            }
            this.nome = nome;
            this.latitude = latitude;
            this.longitude = longitude;
            this.imagem = imagem;
            this.hash = hash;
            this.data_hash = dataHash;
        }

        /// <summary>
        /// Data e hora do final da entrega (tag &#x60;dhEntrega&#x60;).
        /// </summary>
        /// <value>Data e hora do final da entrega (tag &#x60;dhEntrega&#x60;).</value>
        [DataMember(Name = "data_entrega", IsRequired = true, EmitDefaultValue = true)]
        public DateTime? data_entrega { get; set; }

        /// <summary>
        /// Número do documento de identificação da pessoa que recebeu a mercadoria e assinou o comprovante (tag &#x60;nDoc&#x60;).
        /// </summary>
        /// <value>Número do documento de identificação da pessoa que recebeu a mercadoria e assinou o comprovante (tag &#x60;nDoc&#x60;).</value>
        [DataMember(Name = "documento", IsRequired = true, EmitDefaultValue = true)]
        public string documento { get; set; }

        /// <summary>
        /// Nome da pessoa que recebeu a mercadoria e assinou o comprovante (tag &#x60;xNome&#x60;).
        /// </summary>
        /// <value>Nome da pessoa que recebeu a mercadoria e assinou o comprovante (tag &#x60;xNome&#x60;).</value>
        [DataMember(Name = "nome", IsRequired = true, EmitDefaultValue = true)]
        public string nome { get; set; }

        /// <summary>
        /// Latitude do ponto de entrega, em graus decimais (tag &#x60;latGPS&#x60;).
        /// </summary>
        /// <value>Latitude do ponto de entrega, em graus decimais (tag &#x60;latGPS&#x60;).</value>
        [DataMember(Name = "latitude", EmitDefaultValue = true)]
        public decimal? latitude { get; set; }

        /// <summary>
        /// Longitude do ponto de entrega, em graus decimais (tag &#x60;longGPS&#x60;).
        /// </summary>
        /// <value>Longitude do ponto de entrega, em graus decimais (tag &#x60;longGPS&#x60;).</value>
        [DataMember(Name = "longitude", EmitDefaultValue = true)]
        public decimal? longitude { get; set; }

        /// <summary>
        /// Imagem capturada na entrega (foto, assinatura etc.), em Base64.    A API calcula o hash (tag &#x60;hashComprovante&#x60;) a partir da chave de acesso e desta imagem. Informe a imagem **ou** o &#x60;hash&#x60;.
        /// </summary>
        /// <value>Imagem capturada na entrega (foto, assinatura etc.), em Base64.    A API calcula o hash (tag &#x60;hashComprovante&#x60;) a partir da chave de acesso e desta imagem. Informe a imagem **ou** o &#x60;hash&#x60;.</value>
        [DataMember(Name = "imagem", EmitDefaultValue = true)]
        public string imagem { get; set; }

        /// <summary>
        /// Hash SHA-1, em Base64, da concatenação da chave de acesso com o Base64 da imagem capturada na entrega (tag &#x60;hashComprovante&#x60;).    Informe o &#x60;hash&#x60; **ou** a &#x60;imagem&#x60;.
        /// </summary>
        /// <value>Hash SHA-1, em Base64, da concatenação da chave de acesso com o Base64 da imagem capturada na entrega (tag &#x60;hashComprovante&#x60;).    Informe o &#x60;hash&#x60; **ou** a &#x60;imagem&#x60;.</value>
        [DataMember(Name = "hash", EmitDefaultValue = true)]
        public string hash { get; set; }

        /// <summary>
        /// Data e hora da geração do hash (tag &#x60;dhHashComprovante&#x60;).    *Caso não seja informada, será utilizada a data e hora atual.*
        /// </summary>
        /// <value>Data e hora da geração do hash (tag &#x60;dhHashComprovante&#x60;).    *Caso não seja informada, será utilizada a data e hora atual.*</value>
        [DataMember(Name = "data_hash", EmitDefaultValue = true)]
        public DateTime? data_hash { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class NfeEventoComprovanteEntrega {\n");
            sb.Append("  data_entrega: ").Append(data_entrega).Append("\n");
            sb.Append("  documento: ").Append(documento).Append("\n");
            sb.Append("  nome: ").Append(nome).Append("\n");
            sb.Append("  latitude: ").Append(latitude).Append("\n");
            sb.Append("  longitude: ").Append(longitude).Append("\n");
            sb.Append("  imagem: ").Append(imagem).Append("\n");
            sb.Append("  hash: ").Append(hash).Append("\n");
            sb.Append("  data_hash: ").Append(data_hash).Append("\n");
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
            return this.Equals(input as NfeEventoComprovanteEntrega);
        }

        /// <summary>
        /// Returns true if NfeEventoComprovanteEntrega instances are equal
        /// </summary>
        /// <param name="input">Instance of NfeEventoComprovanteEntrega to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(NfeEventoComprovanteEntrega input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    this.data_entrega == input.data_entrega ||
                    (this.data_entrega != null &&
                    this.data_entrega.Equals(input.data_entrega))
                ) && 
                (
                    this.documento == input.documento ||
                    (this.documento != null &&
                    this.documento.Equals(input.documento))
                ) && 
                (
                    this.nome == input.nome ||
                    (this.nome != null &&
                    this.nome.Equals(input.nome))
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
                if (this.data_entrega != null)
                {
                    hashCode = (hashCode * 59) + this.data_entrega.GetHashCode();
                }
                if (this.documento != null)
                {
                    hashCode = (hashCode * 59) + this.documento.GetHashCode();
                }
                if (this.nome != null)
                {
                    hashCode = (hashCode * 59) + this.nome.GetHashCode();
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
            // documento (string) maxLength
            if (this.documento != null && this.documento.Length > 20)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for documento, length must be less than 20.", new [] { "documento" });
            }

            // documento (string) minLength
            if (this.documento != null && this.documento.Length < 2)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for documento, length must be greater than 2.", new [] { "documento" });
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
