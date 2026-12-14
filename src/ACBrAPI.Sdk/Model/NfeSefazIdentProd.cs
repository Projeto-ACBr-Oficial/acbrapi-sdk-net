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
    /// Identificação do Produto.  Alternativa aos grupos &#x60;veicProd&#x60;, &#x60;med&#x60;, &#x60;arma&#x60;, &#x60;comb&#x60; e &#x60;nRECOPI&#x60;: informe apenas um deles no item.
    /// </summary>
    [DataContract(Name = "NfeSefazIdentProd")]
    public partial class NfeSefazIdentProd : IEquatable<NfeSefazIdentProd>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NfeSefazIdentProd" /> class.
        /// </summary>
        /// <param name="tpIdentProd">Tipo da Identificação do Produto:  * 01 - RENAVAM  * 02 - TIE / PRPM (Embarcações)  * 03 - RAB (Aeronaves)  * 04 - IMEI (Celulares / Dispositivos móveis)  * 05 - Número de Série / NS (Máquinas, equipamentos, eletrônicos)  * 90 - Numeração ou sistema de rastreamento fornecido por fabricante, órgão público ou entidade reconhecida  * 91 - Outra forma de comprovação  * 99 - Sem controle de identificação    Obrigatório quando &#x60;cCredPres&#x60; &#x3D; 04 (aquisição de bens móveis de pessoa física não contribuinte para revenda). Para o NCM 85171300, informar 04 (IMEI)..</param>
        /// <param name="cIdentProd">Código de Identificação do Produto.    Obrigatório quando &#x60;tpIdentProd&#x60; for diferente de 91 e de 99..</param>
        /// <param name="indAutomotor">Identificador de Veículo Automotor:  * 0 - Não é veículo automotor  * 1 - Veículo automotor    Obrigatório para os NCM 8602.90.00, 8901.90.00, 8903.19.00, 8903.21.00, 8903.22.00, 8903.23.00, 8903.93.00, 8903.99.00, 8906.90.00 e 8711.60.00..</param>
        public NfeSefazIdentProd(string tpIdentProd = default(string), string cIdentProd = default(string), int? indAutomotor = default(int?))
        {
            this.tpIdentProd = tpIdentProd;
            this.cIdentProd = cIdentProd;
            this.indAutomotor = indAutomotor;
        }

        /// <summary>
        /// Tipo da Identificação do Produto:  * 01 - RENAVAM  * 02 - TIE / PRPM (Embarcações)  * 03 - RAB (Aeronaves)  * 04 - IMEI (Celulares / Dispositivos móveis)  * 05 - Número de Série / NS (Máquinas, equipamentos, eletrônicos)  * 90 - Numeração ou sistema de rastreamento fornecido por fabricante, órgão público ou entidade reconhecida  * 91 - Outra forma de comprovação  * 99 - Sem controle de identificação    Obrigatório quando &#x60;cCredPres&#x60; &#x3D; 04 (aquisição de bens móveis de pessoa física não contribuinte para revenda). Para o NCM 85171300, informar 04 (IMEI).
        /// </summary>
        /// <value>Tipo da Identificação do Produto:  * 01 - RENAVAM  * 02 - TIE / PRPM (Embarcações)  * 03 - RAB (Aeronaves)  * 04 - IMEI (Celulares / Dispositivos móveis)  * 05 - Número de Série / NS (Máquinas, equipamentos, eletrônicos)  * 90 - Numeração ou sistema de rastreamento fornecido por fabricante, órgão público ou entidade reconhecida  * 91 - Outra forma de comprovação  * 99 - Sem controle de identificação    Obrigatório quando &#x60;cCredPres&#x60; &#x3D; 04 (aquisição de bens móveis de pessoa física não contribuinte para revenda). Para o NCM 85171300, informar 04 (IMEI).</value>
        [DataMember(Name = "tpIdentProd", EmitDefaultValue = true)]
        public string tpIdentProd { get; set; }

        /// <summary>
        /// Código de Identificação do Produto.    Obrigatório quando &#x60;tpIdentProd&#x60; for diferente de 91 e de 99.
        /// </summary>
        /// <value>Código de Identificação do Produto.    Obrigatório quando &#x60;tpIdentProd&#x60; for diferente de 91 e de 99.</value>
        [DataMember(Name = "cIdentProd", EmitDefaultValue = true)]
        public string cIdentProd { get; set; }

        /// <summary>
        /// Identificador de Veículo Automotor:  * 0 - Não é veículo automotor  * 1 - Veículo automotor    Obrigatório para os NCM 8602.90.00, 8901.90.00, 8903.19.00, 8903.21.00, 8903.22.00, 8903.23.00, 8903.93.00, 8903.99.00, 8906.90.00 e 8711.60.00.
        /// </summary>
        /// <value>Identificador de Veículo Automotor:  * 0 - Não é veículo automotor  * 1 - Veículo automotor    Obrigatório para os NCM 8602.90.00, 8901.90.00, 8903.19.00, 8903.21.00, 8903.22.00, 8903.23.00, 8903.93.00, 8903.99.00, 8906.90.00 e 8711.60.00.</value>
        [DataMember(Name = "indAutomotor", EmitDefaultValue = true)]
        public int? indAutomotor { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class NfeSefazIdentProd {\n");
            sb.Append("  tpIdentProd: ").Append(tpIdentProd).Append("\n");
            sb.Append("  cIdentProd: ").Append(cIdentProd).Append("\n");
            sb.Append("  indAutomotor: ").Append(indAutomotor).Append("\n");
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
            return this.Equals(input as NfeSefazIdentProd);
        }

        /// <summary>
        /// Returns true if NfeSefazIdentProd instances are equal
        /// </summary>
        /// <param name="input">Instance of NfeSefazIdentProd to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(NfeSefazIdentProd input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    this.tpIdentProd == input.tpIdentProd ||
                    (this.tpIdentProd != null &&
                    this.tpIdentProd.Equals(input.tpIdentProd))
                ) && 
                (
                    this.cIdentProd == input.cIdentProd ||
                    (this.cIdentProd != null &&
                    this.cIdentProd.Equals(input.cIdentProd))
                ) && 
                (
                    this.indAutomotor == input.indAutomotor ||
                    (this.indAutomotor != null &&
                    this.indAutomotor.Equals(input.indAutomotor))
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
                if (this.tpIdentProd != null)
                {
                    hashCode = (hashCode * 59) + this.tpIdentProd.GetHashCode();
                }
                if (this.cIdentProd != null)
                {
                    hashCode = (hashCode * 59) + this.cIdentProd.GetHashCode();
                }
                if (this.indAutomotor != null)
                {
                    hashCode = (hashCode * 59) + this.indAutomotor.GetHashCode();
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
            // cIdentProd (string) maxLength
            if (this.cIdentProd != null && this.cIdentProd.Length > 50)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for cIdentProd, length must be less than 50.", new [] { "cIdentProd" });
            }

            // cIdentProd (string) minLength
            if (this.cIdentProd != null && this.cIdentProd.Length < 2)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for cIdentProd, length must be greater than 2.", new [] { "cIdentProd" });
            }

            yield break;
        }
    }

}
