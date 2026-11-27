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
    /// NfeEventoProrrogacaoItem
    /// </summary>
    [DataContract(Name = "NfeEventoProrrogacaoItem")]
    public partial class NfeEventoProrrogacaoItem : IEquatable<NfeEventoProrrogacaoItem>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NfeEventoProrrogacaoItem" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected NfeEventoProrrogacaoItem() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="NfeEventoProrrogacaoItem" /> class.
        /// </summary>
        /// <param name="numeroItem">Número do item na NF-e (tag &#x60;numItem&#x60;). (required).</param>
        /// <param name="quantidade">Quantidade do item para a qual é solicitada a prorrogação (tag &#x60;qtdeItem&#x60;). (required).</param>
        public NfeEventoProrrogacaoItem(int? numeroItem = default(int?), decimal? quantidade = default(decimal?))
        {
            // to ensure "numeroItem" is required (not null)
            if (numeroItem == null)
            {
                throw new ArgumentNullException("numeroItem is a required property for NfeEventoProrrogacaoItem and cannot be null");
            }
            this.numero_item = numeroItem;
            // to ensure "quantidade" is required (not null)
            if (quantidade == null)
            {
                throw new ArgumentNullException("quantidade is a required property for NfeEventoProrrogacaoItem and cannot be null");
            }
            this.quantidade = quantidade;
        }

        /// <summary>
        /// Número do item na NF-e (tag &#x60;numItem&#x60;).
        /// </summary>
        /// <value>Número do item na NF-e (tag &#x60;numItem&#x60;).</value>
        [DataMember(Name = "numero_item", IsRequired = true, EmitDefaultValue = true)]
        public int? numero_item { get; set; }

        /// <summary>
        /// Quantidade do item para a qual é solicitada a prorrogação (tag &#x60;qtdeItem&#x60;).
        /// </summary>
        /// <value>Quantidade do item para a qual é solicitada a prorrogação (tag &#x60;qtdeItem&#x60;).</value>
        [DataMember(Name = "quantidade", IsRequired = true, EmitDefaultValue = true)]
        public decimal? quantidade { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class NfeEventoProrrogacaoItem {\n");
            sb.Append("  numero_item: ").Append(numero_item).Append("\n");
            sb.Append("  quantidade: ").Append(quantidade).Append("\n");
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
            return this.Equals(input as NfeEventoProrrogacaoItem);
        }

        /// <summary>
        /// Returns true if NfeEventoProrrogacaoItem instances are equal
        /// </summary>
        /// <param name="input">Instance of NfeEventoProrrogacaoItem to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(NfeEventoProrrogacaoItem input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    this.numero_item == input.numero_item ||
                    (this.numero_item != null &&
                    this.numero_item.Equals(input.numero_item))
                ) && 
                (
                    this.quantidade == input.quantidade ||
                    (this.quantidade != null &&
                    this.quantidade.Equals(input.quantidade))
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
                if (this.numero_item != null)
                {
                    hashCode = (hashCode * 59) + this.numero_item.GetHashCode();
                }
                if (this.quantidade != null)
                {
                    hashCode = (hashCode * 59) + this.quantidade.GetHashCode();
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
            // numero_item (int?) maximum
            if (this.numero_item > (int?)990)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for numero_item, must be a value less than or equal to 990.", new [] { "numero_item" });
            }

            // numero_item (int?) minimum
            if (this.numero_item < (int?)1)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for numero_item, must be a value greater than or equal to 1.", new [] { "numero_item" });
            }

            // quantidade (decimal?) minimum
            if (this.quantidade < (decimal?)0)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for quantidade, must be a value greater than or equal to 0.", new [] { "quantidade" });
            }

            yield break;
        }
    }

}
