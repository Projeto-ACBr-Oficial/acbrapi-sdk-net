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
    /// NfeEventoPrevisaoEntrega
    /// </summary>
    [DataContract(Name = "NfeEventoPrevisaoEntrega")]
    public partial class NfeEventoPrevisaoEntrega : IEquatable<NfeEventoPrevisaoEntrega>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NfeEventoPrevisaoEntrega" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected NfeEventoPrevisaoEntrega() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="NfeEventoPrevisaoEntrega" /> class.
        /// </summary>
        /// <param name="dataPrevisaoEntrega">Nova data prevista para a entrega (tag &#x60;dPrevEntrega&#x60;). (required).</param>
        public NfeEventoPrevisaoEntrega(DateTime? dataPrevisaoEntrega = default(DateTime?))
        {
            // to ensure "dataPrevisaoEntrega" is required (not null)
            if (dataPrevisaoEntrega == null)
            {
                throw new ArgumentNullException("dataPrevisaoEntrega is a required property for NfeEventoPrevisaoEntrega and cannot be null");
            }
            this.data_previsao_entrega = dataPrevisaoEntrega;
        }

        /// <summary>
        /// Nova data prevista para a entrega (tag &#x60;dPrevEntrega&#x60;).
        /// </summary>
        /// <value>Nova data prevista para a entrega (tag &#x60;dPrevEntrega&#x60;).</value>
        [DataMember(Name = "data_previsao_entrega", IsRequired = true, EmitDefaultValue = true)]
        [JsonConverter(typeof(OpenAPIDateConverter))]
        public DateTime? data_previsao_entrega { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class NfeEventoPrevisaoEntrega {\n");
            sb.Append("  data_previsao_entrega: ").Append(data_previsao_entrega).Append("\n");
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
            return this.Equals(input as NfeEventoPrevisaoEntrega);
        }

        /// <summary>
        /// Returns true if NfeEventoPrevisaoEntrega instances are equal
        /// </summary>
        /// <param name="input">Instance of NfeEventoPrevisaoEntrega to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(NfeEventoPrevisaoEntrega input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    this.data_previsao_entrega == input.data_previsao_entrega ||
                    (this.data_previsao_entrega != null &&
                    this.data_previsao_entrega.Equals(input.data_previsao_entrega))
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
                if (this.data_previsao_entrega != null)
                {
                    hashCode = (hashCode * 59) + this.data_previsao_entrega.GetHashCode();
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
