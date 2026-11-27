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
    /// CteOsEventoGtv
    /// </summary>
    [DataContract(Name = "CteOsEventoGtv")]
    public partial class CteOsEventoGtv : IEquatable<CteOsEventoGtv>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CteOsEventoGtv" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected CteOsEventoGtv() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="CteOsEventoGtv" /> class.
        /// </summary>
        /// <param name="documentos">GTV vinculadas ao CT-e OS (grupo &#x60;infGTV&#x60;). (required).</param>
        public CteOsEventoGtv(List<CteOsEventoGtvDocumento> documentos = default(List<CteOsEventoGtvDocumento>))
        {
            // to ensure "documentos" is required (not null)
            if (documentos == null)
            {
                throw new ArgumentNullException("documentos is a required property for CteOsEventoGtv and cannot be null");
            }
            this.documentos = documentos;
        }

        /// <summary>
        /// GTV vinculadas ao CT-e OS (grupo &#x60;infGTV&#x60;).
        /// </summary>
        /// <value>GTV vinculadas ao CT-e OS (grupo &#x60;infGTV&#x60;).</value>
        [DataMember(Name = "documentos", IsRequired = true, EmitDefaultValue = true)]
        public List<CteOsEventoGtvDocumento> documentos { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class CteOsEventoGtv {\n");
            sb.Append("  documentos: ").Append(documentos).Append("\n");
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
            return this.Equals(input as CteOsEventoGtv);
        }

        /// <summary>
        /// Returns true if CteOsEventoGtv instances are equal
        /// </summary>
        /// <param name="input">Instance of CteOsEventoGtv to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CteOsEventoGtv input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    this.documentos == input.documentos ||
                    this.documentos != null &&
                    input.documentos != null &&
                    this.documentos.SequenceEqual(input.documentos)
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
                if (this.documentos != null)
                {
                    hashCode = (hashCode * 59) + this.documentos.GetHashCode();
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
