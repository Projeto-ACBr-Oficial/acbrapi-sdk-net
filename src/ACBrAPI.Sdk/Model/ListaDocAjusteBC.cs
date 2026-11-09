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
    /// Grupo de informações de documento utilizado para ajuste dos valores de base de cálculo (ISSQN e/ou IBS/CBS).
    /// </summary>
    [DataContract(Name = "ListaDocAjusteBC")]
    public partial class ListaDocAjusteBC : IEquatable<ListaDocAjusteBC>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ListaDocAjusteBC" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected ListaDocAjusteBC() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="ListaDocAjusteBC" /> class.
        /// </summary>
        /// <param name="docAjusteBC">docAjusteBC (required).</param>
        public ListaDocAjusteBC(List<DocAjusteBC> docAjusteBC = default(List<DocAjusteBC>))
        {
            // to ensure "docAjusteBC" is required (not null)
            if (docAjusteBC == null)
            {
                throw new ArgumentNullException("docAjusteBC is a required property for ListaDocAjusteBC and cannot be null");
            }
            this.docAjusteBC = docAjusteBC;
        }

        /// <summary>
        /// Gets or Sets docAjusteBC
        /// </summary>
        [DataMember(Name = "docAjusteBC", IsRequired = true, EmitDefaultValue = true)]
        public List<DocAjusteBC> docAjusteBC { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class ListaDocAjusteBC {\n");
            sb.Append("  docAjusteBC: ").Append(docAjusteBC).Append("\n");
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
            return this.Equals(input as ListaDocAjusteBC);
        }

        /// <summary>
        /// Returns true if ListaDocAjusteBC instances are equal
        /// </summary>
        /// <param name="input">Instance of ListaDocAjusteBC to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(ListaDocAjusteBC input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    this.docAjusteBC == input.docAjusteBC ||
                    this.docAjusteBC != null &&
                    input.docAjusteBC != null &&
                    this.docAjusteBC.SequenceEqual(input.docAjusteBC)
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
                if (this.docAjusteBC != null)
                {
                    hashCode = (hashCode * 59) + this.docAjusteBC.GetHashCode();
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
