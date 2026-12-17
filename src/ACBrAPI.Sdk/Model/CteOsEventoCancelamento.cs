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
    /// CteOsEventoCancelamento
    /// </summary>
    [DataContract(Name = "CteOsEventoCancelamento")]
    public partial class CteOsEventoCancelamento : IEquatable<CteOsEventoCancelamento>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CteOsEventoCancelamento" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected CteOsEventoCancelamento() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="CteOsEventoCancelamento" /> class.
        /// </summary>
        /// <param name="eventoId">ID do evento a ser cancelado, gerado pela API. (required).</param>
        public CteOsEventoCancelamento(string eventoId = default(string))
        {
            // to ensure "eventoId" is required (not null)
            if (eventoId == null)
            {
                throw new ArgumentNullException("eventoId is a required property for CteOsEventoCancelamento and cannot be null");
            }
            this.evento_id = eventoId;
        }

        /// <summary>
        /// ID do evento a ser cancelado, gerado pela API.
        /// </summary>
        /// <value>ID do evento a ser cancelado, gerado pela API.</value>
        [DataMember(Name = "evento_id", IsRequired = true, EmitDefaultValue = true)]
        public string evento_id { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class CteOsEventoCancelamento {\n");
            sb.Append("  evento_id: ").Append(evento_id).Append("\n");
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
            return this.Equals(input as CteOsEventoCancelamento);
        }

        /// <summary>
        /// Returns true if CteOsEventoCancelamento instances are equal
        /// </summary>
        /// <param name="input">Instance of CteOsEventoCancelamento to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CteOsEventoCancelamento input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    this.evento_id == input.evento_id ||
                    (this.evento_id != null &&
                    this.evento_id.Equals(input.evento_id))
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
                if (this.evento_id != null)
                {
                    hashCode = (hashCode * 59) + this.evento_id.GetHashCode();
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
