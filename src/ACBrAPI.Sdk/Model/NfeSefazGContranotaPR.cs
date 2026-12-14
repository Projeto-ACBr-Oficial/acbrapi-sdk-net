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
    /// Grupo de informações de Contranota de Produtor Rural.
    /// </summary>
    [DataContract(Name = "NfeSefazGContranotaPR")]
    public partial class NfeSefazGContranotaPR : IEquatable<NfeSefazGContranotaPR>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NfeSefazGContranotaPR" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected NfeSefazGContranotaPR() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="NfeSefazGContranotaPR" /> class.
        /// </summary>
        /// <param name="cIndOpCN">Código do tipo de operação da contranota de produtor rural:  * 1 - Contranota de fixação: quantidade e/ou valor definitivos apurados depois do recebimento da mercadoria (ex.: preço a fixar, pesagem ou classificação no destino)  * 2 - Contranota simples: mesmas quantidades e valores da nota do produtor rural referenciada, sem ajuste  * 3 - NF-e de Entrada de complementação, referenciando a nota do produtor rural complementada  * 4 - NF-e de Entrada, sem emissão de nota pelo produtor rural  * 5 - NF-e de Entrada, com emissão de nota posterior pelo produtor rural referenciando a NF-e de Entrada (required).</param>
        public NfeSefazGContranotaPR(int? cIndOpCN = default(int?))
        {
            // to ensure "cIndOpCN" is required (not null)
            if (cIndOpCN == null)
            {
                throw new ArgumentNullException("cIndOpCN is a required property for NfeSefazGContranotaPR and cannot be null");
            }
            this.cIndOpCN = cIndOpCN;
        }

        /// <summary>
        /// Código do tipo de operação da contranota de produtor rural:  * 1 - Contranota de fixação: quantidade e/ou valor definitivos apurados depois do recebimento da mercadoria (ex.: preço a fixar, pesagem ou classificação no destino)  * 2 - Contranota simples: mesmas quantidades e valores da nota do produtor rural referenciada, sem ajuste  * 3 - NF-e de Entrada de complementação, referenciando a nota do produtor rural complementada  * 4 - NF-e de Entrada, sem emissão de nota pelo produtor rural  * 5 - NF-e de Entrada, com emissão de nota posterior pelo produtor rural referenciando a NF-e de Entrada
        /// </summary>
        /// <value>Código do tipo de operação da contranota de produtor rural:  * 1 - Contranota de fixação: quantidade e/ou valor definitivos apurados depois do recebimento da mercadoria (ex.: preço a fixar, pesagem ou classificação no destino)  * 2 - Contranota simples: mesmas quantidades e valores da nota do produtor rural referenciada, sem ajuste  * 3 - NF-e de Entrada de complementação, referenciando a nota do produtor rural complementada  * 4 - NF-e de Entrada, sem emissão de nota pelo produtor rural  * 5 - NF-e de Entrada, com emissão de nota posterior pelo produtor rural referenciando a NF-e de Entrada</value>
        [DataMember(Name = "cIndOpCN", IsRequired = true, EmitDefaultValue = true)]
        public int? cIndOpCN { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class NfeSefazGContranotaPR {\n");
            sb.Append("  cIndOpCN: ").Append(cIndOpCN).Append("\n");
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
            return this.Equals(input as NfeSefazGContranotaPR);
        }

        /// <summary>
        /// Returns true if NfeSefazGContranotaPR instances are equal
        /// </summary>
        /// <param name="input">Instance of NfeSefazGContranotaPR to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(NfeSefazGContranotaPR input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    this.cIndOpCN == input.cIndOpCN ||
                    (this.cIndOpCN != null &&
                    this.cIndOpCN.Equals(input.cIndOpCN))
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
                if (this.cIndOpCN != null)
                {
                    hashCode = (hashCode * 59) + this.cIndOpCN.GetHashCode();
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
