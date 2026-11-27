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
    /// CteEventoComprovanteEntrega
    /// </summary>
    [DataContract(Name = "CteEventoComprovanteEntrega")]
    public partial class CteEventoComprovanteEntrega : IEquatable<CteEventoComprovanteEntrega>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CteEventoComprovanteEntrega" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected CteEventoComprovanteEntrega() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="CteEventoComprovanteEntrega" /> class.
        /// </summary>
        /// <param name="dataEntrega">Data e hora da conclusão da entrega (tag &#x60;dhEntrega&#x60;). (required).</param>
        /// <param name="documentoRecebedor">Número do documento de identificação da pessoa que recebeu a entrega (tag &#x60;nDoc&#x60;). (required).</param>
        /// <param name="nomeRecebedor">Nome da pessoa que recebeu a entrega (tag &#x60;xNome&#x60;). (required).</param>
        /// <param name="latitude">Latitude do ponto de entrega, em graus decimais. Informe junto com a &#x60;longitude&#x60;..</param>
        /// <param name="longitude">Longitude do ponto de entrega, em graus decimais. Informe junto com a &#x60;latitude&#x60;..</param>
        /// <param name="imagem">Imagem capturada na entrega (assinatura, digital, foto etc.), em Base64. A API calcula o hash (tag &#x60;hashEntrega&#x60;) a partir dela.  Informe a &#x60;imagem&#x60; ou o &#x60;hash&#x60;: um dos dois é obrigatório..</param>
        /// <param name="hash">Hash já calculado da entrega: SHA-1, em Base64, da chave de acesso do CT-e concatenada com o Base64 da imagem..</param>
        /// <param name="dataHash">Data e hora de geração do hash (tag &#x60;dhHashEntrega&#x60;). Se não for informada, a API usa a data e hora do envio..</param>
        /// <param name="chavesNfe">Chaves de acesso das NF-e entregues ao destinatário (grupo &#x60;infEntrega&#x60;). Informe apenas para CT-e com tipo de serviço normal..</param>
        public CteEventoComprovanteEntrega(DateTime? dataEntrega = default(DateTime?), string documentoRecebedor = default(string), string nomeRecebedor = default(string), decimal? latitude = default(decimal?), decimal? longitude = default(decimal?), string imagem = default(string), string hash = default(string), DateTime? dataHash = default(DateTime?), List<string> chavesNfe = default(List<string>))
        {
            // to ensure "dataEntrega" is required (not null)
            if (dataEntrega == null)
            {
                throw new ArgumentNullException("dataEntrega is a required property for CteEventoComprovanteEntrega and cannot be null");
            }
            this.data_entrega = dataEntrega;
            // to ensure "documentoRecebedor" is required (not null)
            if (documentoRecebedor == null)
            {
                throw new ArgumentNullException("documentoRecebedor is a required property for CteEventoComprovanteEntrega and cannot be null");
            }
            this.documento_recebedor = documentoRecebedor;
            // to ensure "nomeRecebedor" is required (not null)
            if (nomeRecebedor == null)
            {
                throw new ArgumentNullException("nomeRecebedor is a required property for CteEventoComprovanteEntrega and cannot be null");
            }
            this.nome_recebedor = nomeRecebedor;
            this.latitude = latitude;
            this.longitude = longitude;
            this.imagem = imagem;
            this.hash = hash;
            this.data_hash = dataHash;
            this.chaves_nfe = chavesNfe;
        }

        /// <summary>
        /// Data e hora da conclusão da entrega (tag &#x60;dhEntrega&#x60;).
        /// </summary>
        /// <value>Data e hora da conclusão da entrega (tag &#x60;dhEntrega&#x60;).</value>
        [DataMember(Name = "data_entrega", IsRequired = true, EmitDefaultValue = true)]
        public DateTime? data_entrega { get; set; }

        /// <summary>
        /// Número do documento de identificação da pessoa que recebeu a entrega (tag &#x60;nDoc&#x60;).
        /// </summary>
        /// <value>Número do documento de identificação da pessoa que recebeu a entrega (tag &#x60;nDoc&#x60;).</value>
        [DataMember(Name = "documento_recebedor", IsRequired = true, EmitDefaultValue = true)]
        public string documento_recebedor { get; set; }

        /// <summary>
        /// Nome da pessoa que recebeu a entrega (tag &#x60;xNome&#x60;).
        /// </summary>
        /// <value>Nome da pessoa que recebeu a entrega (tag &#x60;xNome&#x60;).</value>
        [DataMember(Name = "nome_recebedor", IsRequired = true, EmitDefaultValue = true)]
        public string nome_recebedor { get; set; }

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
        /// Imagem capturada na entrega (assinatura, digital, foto etc.), em Base64. A API calcula o hash (tag &#x60;hashEntrega&#x60;) a partir dela.  Informe a &#x60;imagem&#x60; ou o &#x60;hash&#x60;: um dos dois é obrigatório.
        /// </summary>
        /// <value>Imagem capturada na entrega (assinatura, digital, foto etc.), em Base64. A API calcula o hash (tag &#x60;hashEntrega&#x60;) a partir dela.  Informe a &#x60;imagem&#x60; ou o &#x60;hash&#x60;: um dos dois é obrigatório.</value>
        [DataMember(Name = "imagem", EmitDefaultValue = true)]
        public string imagem { get; set; }

        /// <summary>
        /// Hash já calculado da entrega: SHA-1, em Base64, da chave de acesso do CT-e concatenada com o Base64 da imagem.
        /// </summary>
        /// <value>Hash já calculado da entrega: SHA-1, em Base64, da chave de acesso do CT-e concatenada com o Base64 da imagem.</value>
        [DataMember(Name = "hash", EmitDefaultValue = true)]
        public string hash { get; set; }

        /// <summary>
        /// Data e hora de geração do hash (tag &#x60;dhHashEntrega&#x60;). Se não for informada, a API usa a data e hora do envio.
        /// </summary>
        /// <value>Data e hora de geração do hash (tag &#x60;dhHashEntrega&#x60;). Se não for informada, a API usa a data e hora do envio.</value>
        [DataMember(Name = "data_hash", EmitDefaultValue = true)]
        public DateTime? data_hash { get; set; }

        /// <summary>
        /// Chaves de acesso das NF-e entregues ao destinatário (grupo &#x60;infEntrega&#x60;). Informe apenas para CT-e com tipo de serviço normal.
        /// </summary>
        /// <value>Chaves de acesso das NF-e entregues ao destinatário (grupo &#x60;infEntrega&#x60;). Informe apenas para CT-e com tipo de serviço normal.</value>
        [DataMember(Name = "chaves_nfe", EmitDefaultValue = false)]
        public List<string> chaves_nfe { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class CteEventoComprovanteEntrega {\n");
            sb.Append("  data_entrega: ").Append(data_entrega).Append("\n");
            sb.Append("  documento_recebedor: ").Append(documento_recebedor).Append("\n");
            sb.Append("  nome_recebedor: ").Append(nome_recebedor).Append("\n");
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
            return this.Equals(input as CteEventoComprovanteEntrega);
        }

        /// <summary>
        /// Returns true if CteEventoComprovanteEntrega instances are equal
        /// </summary>
        /// <param name="input">Instance of CteEventoComprovanteEntrega to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CteEventoComprovanteEntrega input)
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
                    this.documento_recebedor == input.documento_recebedor ||
                    (this.documento_recebedor != null &&
                    this.documento_recebedor.Equals(input.documento_recebedor))
                ) && 
                (
                    this.nome_recebedor == input.nome_recebedor ||
                    (this.nome_recebedor != null &&
                    this.nome_recebedor.Equals(input.nome_recebedor))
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
                if (this.data_entrega != null)
                {
                    hashCode = (hashCode * 59) + this.data_entrega.GetHashCode();
                }
                if (this.documento_recebedor != null)
                {
                    hashCode = (hashCode * 59) + this.documento_recebedor.GetHashCode();
                }
                if (this.nome_recebedor != null)
                {
                    hashCode = (hashCode * 59) + this.nome_recebedor.GetHashCode();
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
            // documento_recebedor (string) maxLength
            if (this.documento_recebedor != null && this.documento_recebedor.Length > 20)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for documento_recebedor, length must be less than 20.", new [] { "documento_recebedor" });
            }

            // documento_recebedor (string) minLength
            if (this.documento_recebedor != null && this.documento_recebedor.Length < 2)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for documento_recebedor, length must be greater than 2.", new [] { "documento_recebedor" });
            }

            // nome_recebedor (string) maxLength
            if (this.nome_recebedor != null && this.nome_recebedor.Length > 60)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for nome_recebedor, length must be less than 60.", new [] { "nome_recebedor" });
            }

            // nome_recebedor (string) minLength
            if (this.nome_recebedor != null && this.nome_recebedor.Length < 2)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for nome_recebedor, length must be greater than 2.", new [] { "nome_recebedor" });
            }

            yield break;
        }
    }

}
