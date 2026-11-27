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
    /// NfeEventoProrrogacao
    /// </summary>
    [DataContract(Name = "NfeEventoProrrogacao")]
    public partial class NfeEventoProrrogacao : IEquatable<NfeEventoProrrogacao>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NfeEventoProrrogacao" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected NfeEventoProrrogacao() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="NfeEventoProrrogacao" /> class.
        /// </summary>
        /// <param name="itens">itens (required).</param>
        public NfeEventoProrrogacao(List<NfeEventoProrrogacaoItem> itens = default(List<NfeEventoProrrogacaoItem>))
        {
            // to ensure "itens" is required (not null)
            if (itens == null)
            {
                throw new ArgumentNullException("itens is a required property for NfeEventoProrrogacao and cannot be null");
            }
            this.itens = itens;
        }

        /// <summary>
        /// Gets or Sets itens
        /// </summary>
        [DataMember(Name = "itens", IsRequired = true, EmitDefaultValue = true)]
        public List<NfeEventoProrrogacaoItem> itens { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class NfeEventoProrrogacao {\n");
            sb.Append("  itens: ").Append(itens).Append("\n");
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
            return this.Equals(input as NfeEventoProrrogacao);
        }

        /// <summary>
        /// Returns true if NfeEventoProrrogacao instances are equal
        /// </summary>
        /// <param name="input">Instance of NfeEventoProrrogacao to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(NfeEventoProrrogacao input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    this.itens == input.itens ||
                    this.itens != null &&
                    input.itens != null &&
                    this.itens.SequenceEqual(input.itens)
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
                if (this.itens != null)
                {
                    hashCode = (hashCode * 59) + this.itens.GetHashCode();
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
