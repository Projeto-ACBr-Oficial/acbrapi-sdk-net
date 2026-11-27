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
    /// NfsePedidoAnaliseFiscal
    /// </summary>
    [DataContract(Name = "NfsePedidoAnaliseFiscal")]
    public partial class NfsePedidoAnaliseFiscal : IEquatable<NfsePedidoAnaliseFiscal>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NfsePedidoAnaliseFiscal" /> class.
        /// </summary>
        /// <param name="codigo">Código do motivo da solicitação:  * &#x60;1&#x60; - Erro na emissão  * &#x60;2&#x60; - Serviço não prestado  * &#x60;9&#x60; - Outros.</param>
        /// <param name="motivo">Descrição do motivo da solicitação, com 15 a 255 caracteres..</param>
        public NfsePedidoAnaliseFiscal(int codigo = default(int), string motivo = default(string))
        {
            this.codigo = codigo;
            this.motivo = motivo;
        }

        /// <summary>
        /// Código do motivo da solicitação:  * &#x60;1&#x60; - Erro na emissão  * &#x60;2&#x60; - Serviço não prestado  * &#x60;9&#x60; - Outros
        /// </summary>
        /// <value>Código do motivo da solicitação:  * &#x60;1&#x60; - Erro na emissão  * &#x60;2&#x60; - Serviço não prestado  * &#x60;9&#x60; - Outros</value>
        [DataMember(Name = "codigo", EmitDefaultValue = false)]
        public int codigo { get; set; }

        /// <summary>
        /// Descrição do motivo da solicitação, com 15 a 255 caracteres.
        /// </summary>
        /// <value>Descrição do motivo da solicitação, com 15 a 255 caracteres.</value>
        [DataMember(Name = "motivo", EmitDefaultValue = false)]
        public string motivo { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class NfsePedidoAnaliseFiscal {\n");
            sb.Append("  codigo: ").Append(codigo).Append("\n");
            sb.Append("  motivo: ").Append(motivo).Append("\n");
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
            return this.Equals(input as NfsePedidoAnaliseFiscal);
        }

        /// <summary>
        /// Returns true if NfsePedidoAnaliseFiscal instances are equal
        /// </summary>
        /// <param name="input">Instance of NfsePedidoAnaliseFiscal to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(NfsePedidoAnaliseFiscal input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    this.codigo == input.codigo ||
                    this.codigo.Equals(input.codigo)
                ) && 
                (
                    this.motivo == input.motivo ||
                    (this.motivo != null &&
                    this.motivo.Equals(input.motivo))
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
                hashCode = (hashCode * 59) + this.codigo.GetHashCode();
                if (this.motivo != null)
                {
                    hashCode = (hashCode * 59) + this.motivo.GetHashCode();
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
