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
    /// Notas de antecipação de pagamento abatidas neste item, conforme Art. 10, § 4º. Substitui o &#x60;ide.gPagAntecipado&#x60; a partir do PL_010i (NT 2025.002 v1.60).    Regras da SEFAZ (produção em 22/03/2027):  * só na NF-e (modelo 55); na NFC-e é rejeitado (VD01-10);  * não informar junto com &#x60;ide.gPagAntecipado&#x60; (VD01-20);  * cada chave só uma vez no item, válida, de modelo 55 e diferente da chave da própria nota (VD03-05 a VD03-30);  * a nota referenciada precisa existir e não estar cancelada (11VD03-10), salvo se for de outra UF ou em contingência.
    /// </summary>
    [DataContract(Name = "NfeSefazDet_GPagAntecipado")]
    public partial class NfeSefazDetGPagAntecipado : IEquatable<NfeSefazDetGPagAntecipado>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NfeSefazDetGPagAntecipado" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected NfeSefazDetGPagAntecipado() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="NfeSefazDetGPagAntecipado" /> class.
        /// </summary>
        /// <param name="gRefNFe">gRefNFe (required).</param>
        public NfeSefazDetGPagAntecipado(List<NfeSefazGRefNFe> gRefNFe = default(List<NfeSefazGRefNFe>))
        {
            // to ensure "gRefNFe" is required (not null)
            if (gRefNFe == null)
            {
                throw new ArgumentNullException("gRefNFe is a required property for NfeSefazDetGPagAntecipado and cannot be null");
            }
            this.gRefNFe = gRefNFe;
        }

        /// <summary>
        /// Gets or Sets gRefNFe
        /// </summary>
        [DataMember(Name = "gRefNFe", IsRequired = true, EmitDefaultValue = true)]
        public List<NfeSefazGRefNFe> gRefNFe { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class NfeSefazDetGPagAntecipado {\n");
            sb.Append("  gRefNFe: ").Append(gRefNFe).Append("\n");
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
            return this.Equals(input as NfeSefazDetGPagAntecipado);
        }

        /// <summary>
        /// Returns true if NfeSefazDetGPagAntecipado instances are equal
        /// </summary>
        /// <param name="input">Instance of NfeSefazDetGPagAntecipado to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(NfeSefazDetGPagAntecipado input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    this.gRefNFe == input.gRefNFe ||
                    this.gRefNFe != null &&
                    input.gRefNFe != null &&
                    this.gRefNFe.SequenceEqual(input.gRefNFe)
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
                if (this.gRefNFe != null)
                {
                    hashCode = (hashCode * 59) + this.gRefNFe.GetHashCode();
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
