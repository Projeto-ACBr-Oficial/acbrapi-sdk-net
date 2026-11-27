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
    /// Mensagem (alerta) da SEFAZ retornada no protocolo de autorização (par cMsg/xMsg).
    /// </summary>
    [DataContract(Name = "DfeAlerta")]
    public partial class DfeAlerta : IEquatable<DfeAlerta>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DfeAlerta" /> class.
        /// </summary>
        /// <param name="codigo">Código da mensagem (cMsg)..</param>
        /// <param name="mensagem">Mensagem da SEFAZ para o emissor (xMsg)..</param>
        public DfeAlerta(int codigo = default(int), string mensagem = default(string))
        {
            this.codigo = codigo;
            this.mensagem = mensagem;
        }

        /// <summary>
        /// Código da mensagem (cMsg).
        /// </summary>
        /// <value>Código da mensagem (cMsg).</value>
        [DataMember(Name = "codigo", EmitDefaultValue = false)]
        public int codigo { get; set; }

        /// <summary>
        /// Mensagem da SEFAZ para o emissor (xMsg).
        /// </summary>
        /// <value>Mensagem da SEFAZ para o emissor (xMsg).</value>
        [DataMember(Name = "mensagem", EmitDefaultValue = false)]
        public string mensagem { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class DfeAlerta {\n");
            sb.Append("  codigo: ").Append(codigo).Append("\n");
            sb.Append("  mensagem: ").Append(mensagem).Append("\n");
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
            return this.Equals(input as DfeAlerta);
        }

        /// <summary>
        /// Returns true if DfeAlerta instances are equal
        /// </summary>
        /// <param name="input">Instance of DfeAlerta to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(DfeAlerta input)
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
                    this.mensagem == input.mensagem ||
                    (this.mensagem != null &&
                    this.mensagem.Equals(input.mensagem))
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
                if (this.mensagem != null)
                {
                    hashCode = (hashCode * 59) + this.mensagem.GetHashCode();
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
