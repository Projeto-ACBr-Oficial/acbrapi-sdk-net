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
    /// CteOsEventoGtvEspecie
    /// </summary>
    [DataContract(Name = "CteOsEventoGtvEspecie")]
    public partial class CteOsEventoGtvEspecie : IEquatable<CteOsEventoGtvEspecie>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CteOsEventoGtvEspecie" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected CteOsEventoGtvEspecie() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="CteOsEventoGtvEspecie" /> class.
        /// </summary>
        /// <param name="tipo">Tipo da espécie transportada (tag &#x60;tpEspecie&#x60;):  * &#x60;1&#x60; - Numerário  * &#x60;2&#x60; - Cheque  * &#x60;3&#x60; - Moeda  * &#x60;4&#x60; - Outros (required).</param>
        /// <param name="valor">Valor transportado na espécie indicada (tag &#x60;vEspecie&#x60;)..</param>
        public CteOsEventoGtvEspecie(int? tipo = default(int?), decimal? valor = default(decimal?))
        {
            // to ensure "tipo" is required (not null)
            if (tipo == null)
            {
                throw new ArgumentNullException("tipo is a required property for CteOsEventoGtvEspecie and cannot be null");
            }
            this.tipo = tipo;
            this.valor = valor;
        }

        /// <summary>
        /// Tipo da espécie transportada (tag &#x60;tpEspecie&#x60;):  * &#x60;1&#x60; - Numerário  * &#x60;2&#x60; - Cheque  * &#x60;3&#x60; - Moeda  * &#x60;4&#x60; - Outros
        /// </summary>
        /// <value>Tipo da espécie transportada (tag &#x60;tpEspecie&#x60;):  * &#x60;1&#x60; - Numerário  * &#x60;2&#x60; - Cheque  * &#x60;3&#x60; - Moeda  * &#x60;4&#x60; - Outros</value>
        [DataMember(Name = "tipo", IsRequired = true, EmitDefaultValue = true)]
        public int? tipo { get; set; }

        /// <summary>
        /// Valor transportado na espécie indicada (tag &#x60;vEspecie&#x60;).
        /// </summary>
        /// <value>Valor transportado na espécie indicada (tag &#x60;vEspecie&#x60;).</value>
        [DataMember(Name = "valor", EmitDefaultValue = true)]
        public decimal? valor { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class CteOsEventoGtvEspecie {\n");
            sb.Append("  tipo: ").Append(tipo).Append("\n");
            sb.Append("  valor: ").Append(valor).Append("\n");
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
            return this.Equals(input as CteOsEventoGtvEspecie);
        }

        /// <summary>
        /// Returns true if CteOsEventoGtvEspecie instances are equal
        /// </summary>
        /// <param name="input">Instance of CteOsEventoGtvEspecie to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(CteOsEventoGtvEspecie input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    this.tipo == input.tipo ||
                    (this.tipo != null &&
                    this.tipo.Equals(input.tipo))
                ) && 
                (
                    this.valor == input.valor ||
                    (this.valor != null &&
                    this.valor.Equals(input.valor))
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
                if (this.tipo != null)
                {
                    hashCode = (hashCode * 59) + this.tipo.GetHashCode();
                }
                if (this.valor != null)
                {
                    hashCode = (hashCode * 59) + this.valor.GetHashCode();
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
            // valor (decimal?) minimum
            if (this.valor < (decimal?)0)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for valor, must be a value greater than or equal to 0.", new [] { "valor" });
            }

            yield break;
        }
    }

}
