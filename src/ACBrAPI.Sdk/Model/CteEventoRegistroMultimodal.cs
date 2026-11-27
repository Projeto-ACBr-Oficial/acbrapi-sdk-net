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
    /// CteEventoRegistroMultimodal
    /// </summary>
    [DataContract(Name = "CteEventoRegistroMultimodal")]
    public partial class CteEventoRegistroMultimodal : IEquatable<CteEventoRegistroMultimodal>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CteEventoRegistroMultimodal" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected CteEventoRegistroMultimodal() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="CteEventoRegistroMultimodal" /> class.
        /// </summary>
        /// <param name="registro">Informação sobre o registro: tipo de documento utilizado e demais situações ocorridas no multimodal (tag &#x60;xRegistro&#x60;). (required).</param>
        /// <param name="numeroDocumento">Número do documento lançado no CT-e multimodal (tag &#x60;nDoc&#x60;), somente dígitos..</param>
        public CteEventoRegistroMultimodal(string registro = default(string), string numeroDocumento = default(string))
        {
            // to ensure "registro" is required (not null)
            if (registro == null)
            {
                throw new ArgumentNullException("registro is a required property for CteEventoRegistroMultimodal and cannot be null");
            }
            this.registro = registro;
            this.numero_documento = numeroDocumento;
        }

        /// <summary>
        /// Informação sobre o registro: tipo de documento utilizado e demais situações ocorridas no multimodal (tag &#x60;xRegistro&#x60;).
        /// </summary>
        /// <value>Informação sobre o registro: tipo de documento utilizado e demais situações ocorridas no multimodal (tag &#x60;xRegistro&#x60;).</value>
        [DataMember(Name = "registro", IsRequired = true, EmitDefaultValue = true)]
        public string registro { get; set; }

        /// <summary>
        /// Número do documento lançado no CT-e multimodal (tag &#x60;nDoc&#x60;), somente dígitos.
        /// </summary>
        /// <value>Número do documento lançado no CT-e multimodal (tag &#x60;nDoc&#x60;), somente dígitos.</value>
        [DataMember(Name = "numero_documento", EmitDefaultValue = true)]
        public string numero_documento { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class CteEventoRegistroMultimodal {\n");
            sb.Append("  registro: ").Append(registro).Append("\n");
            sb.Append("  numero_documento: ").Append(numero_documento).Append("\n");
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
            return this.Equals(input as CteEventoRegistroMultimodal);
        }

        /// <summary>
        /// Returns true if CteEventoRegistroMultimodal instances are equal
        /// </summary>
        /// <param name="input">Instance of CteEventoRegistroMultimodal to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CteEventoRegistroMultimodal input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    this.registro == input.registro ||
                    (this.registro != null &&
                    this.registro.Equals(input.registro))
                ) && 
                (
                    this.numero_documento == input.numero_documento ||
                    (this.numero_documento != null &&
                    this.numero_documento.Equals(input.numero_documento))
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
                if (this.registro != null)
                {
                    hashCode = (hashCode * 59) + this.registro.GetHashCode();
                }
                if (this.numero_documento != null)
                {
                    hashCode = (hashCode * 59) + this.numero_documento.GetHashCode();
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
            // registro (string) maxLength
            if (this.registro != null && this.registro.Length > 1000)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for registro, length must be less than 1000.", new [] { "registro" });
            }

            // registro (string) minLength
            if (this.registro != null && this.registro.Length < 15)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for registro, length must be greater than 15.", new [] { "registro" });
            }

            yield break;
        }
    }

}
