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
    /// Alteração do pagamento do serviço de transporte (evento 110118, NT 2022.001).
    /// </summary>
    [DataContract(Name = "MdfeEventoAlteracaoPagamento")]
    public partial class MdfeEventoAlteracaoPagamento : IEquatable<MdfeEventoAlteracaoPagamento>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MdfeEventoAlteracaoPagamento" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected MdfeEventoAlteracaoPagamento() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="MdfeEventoAlteracaoPagamento" /> class.
        /// </summary>
        /// <param name="pagamentos">Novas informações do pagamento do frete (tag &#x60;infPag&#x60;), no mesmo formato do grupo &#x60;infPag&#x60; da emissão do MDF-e rodoviário. O campo &#x60;indAltoDesemp&#x60; não é utilizado no evento. (required).</param>
        public MdfeEventoAlteracaoPagamento(List<MdfeSefazInfPag> pagamentos = default(List<MdfeSefazInfPag>))
        {
            // to ensure "pagamentos" is required (not null)
            if (pagamentos == null)
            {
                throw new ArgumentNullException("pagamentos is a required property for MdfeEventoAlteracaoPagamento and cannot be null");
            }
            this.pagamentos = pagamentos;
        }

        /// <summary>
        /// Novas informações do pagamento do frete (tag &#x60;infPag&#x60;), no mesmo formato do grupo &#x60;infPag&#x60; da emissão do MDF-e rodoviário. O campo &#x60;indAltoDesemp&#x60; não é utilizado no evento.
        /// </summary>
        /// <value>Novas informações do pagamento do frete (tag &#x60;infPag&#x60;), no mesmo formato do grupo &#x60;infPag&#x60; da emissão do MDF-e rodoviário. O campo &#x60;indAltoDesemp&#x60; não é utilizado no evento.</value>
        [DataMember(Name = "pagamentos", IsRequired = true, EmitDefaultValue = true)]
        public List<MdfeSefazInfPag> pagamentos { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class MdfeEventoAlteracaoPagamento {\n");
            sb.Append("  pagamentos: ").Append(pagamentos).Append("\n");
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
            return this.Equals(input as MdfeEventoAlteracaoPagamento);
        }

        /// <summary>
        /// Returns true if MdfeEventoAlteracaoPagamento instances are equal
        /// </summary>
        /// <param name="input">Instance of MdfeEventoAlteracaoPagamento to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(MdfeEventoAlteracaoPagamento input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    this.pagamentos == input.pagamentos ||
                    this.pagamentos != null &&
                    input.pagamentos != null &&
                    this.pagamentos.SequenceEqual(input.pagamentos)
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
                if (this.pagamentos != null)
                {
                    hashCode = (hashCode * 59) + this.pagamentos.GetHashCode();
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
