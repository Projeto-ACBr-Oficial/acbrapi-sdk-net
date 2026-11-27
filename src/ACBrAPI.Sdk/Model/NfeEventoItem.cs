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
    /// Item da NF-e referenciada, com os valores de IBS/CBS e a quantidade  que é objeto do evento.
    /// </summary>
    [DataContract(Name = "NfeEventoItem")]
    public partial class NfeEventoItem : IEquatable<NfeEventoItem>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NfeEventoItem" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected NfeEventoItem() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="NfeEventoItem" /> class.
        /// </summary>
        /// <param name="numeroItem">Número do item na NF-e referenciada (atributo &#x60;nItem&#x60; do grupo &#x60;det&#x60;). (required).</param>
        /// <param name="valorIbs">Valor do IBS do item correspondente à quantidade informada (tag &#x60;vIBS&#x60;). (required).</param>
        /// <param name="valorCbs">Valor da CBS do item correspondente à quantidade informada (tag &#x60;vCBS&#x60;). (required).</param>
        /// <param name="quantidade">Quantidade objeto do evento (tags &#x60;qtde&#x60;, &#x60;qPerecimento&#x60; ou &#x60;qNaoFornecida&#x60;, conforme o evento). (required).</param>
        /// <param name="unidade">Unidade da quantidade informada (tags &#x60;unidade&#x60;, &#x60;uPerecimento&#x60; ou &#x60;uNaoFornecida&#x60;, conforme o evento). (required).</param>
        /// <param name="valorCreditoIbs">Valor do crédito de IBS referente às aquisições a ser estornado, correspondente à quantidade informada.    *Obrigatório apenas no evento &#x60;112130&#x60; (Perecimento, perda, roubo ou furto durante o transporte contratado pelo fornecedor)*..</param>
        /// <param name="valorCreditoCbs">Valor do crédito de CBS referente às aquisições a ser estornado, correspondente à quantidade informada.    *Obrigatório apenas no evento &#x60;112130&#x60; (Perecimento, perda, roubo ou furto durante o transporte contratado pelo fornecedor)*..</param>
        public NfeEventoItem(int? numeroItem = default(int?), decimal? valorIbs = default(decimal?), decimal? valorCbs = default(decimal?), decimal? quantidade = default(decimal?), string unidade = default(string), decimal? valorCreditoIbs = default(decimal?), decimal? valorCreditoCbs = default(decimal?))
        {
            // to ensure "numeroItem" is required (not null)
            if (numeroItem == null)
            {
                throw new ArgumentNullException("numeroItem is a required property for NfeEventoItem and cannot be null");
            }
            this.numero_item = numeroItem;
            // to ensure "valorIbs" is required (not null)
            if (valorIbs == null)
            {
                throw new ArgumentNullException("valorIbs is a required property for NfeEventoItem and cannot be null");
            }
            this.valor_ibs = valorIbs;
            // to ensure "valorCbs" is required (not null)
            if (valorCbs == null)
            {
                throw new ArgumentNullException("valorCbs is a required property for NfeEventoItem and cannot be null");
            }
            this.valor_cbs = valorCbs;
            // to ensure "quantidade" is required (not null)
            if (quantidade == null)
            {
                throw new ArgumentNullException("quantidade is a required property for NfeEventoItem and cannot be null");
            }
            this.quantidade = quantidade;
            // to ensure "unidade" is required (not null)
            if (unidade == null)
            {
                throw new ArgumentNullException("unidade is a required property for NfeEventoItem and cannot be null");
            }
            this.unidade = unidade;
            this.valor_credito_ibs = valorCreditoIbs;
            this.valor_credito_cbs = valorCreditoCbs;
        }

        /// <summary>
        /// Número do item na NF-e referenciada (atributo &#x60;nItem&#x60; do grupo &#x60;det&#x60;).
        /// </summary>
        /// <value>Número do item na NF-e referenciada (atributo &#x60;nItem&#x60; do grupo &#x60;det&#x60;).</value>
        [DataMember(Name = "numero_item", IsRequired = true, EmitDefaultValue = true)]
        public int? numero_item { get; set; }

        /// <summary>
        /// Valor do IBS do item correspondente à quantidade informada (tag &#x60;vIBS&#x60;).
        /// </summary>
        /// <value>Valor do IBS do item correspondente à quantidade informada (tag &#x60;vIBS&#x60;).</value>
        [DataMember(Name = "valor_ibs", IsRequired = true, EmitDefaultValue = true)]
        public decimal? valor_ibs { get; set; }

        /// <summary>
        /// Valor da CBS do item correspondente à quantidade informada (tag &#x60;vCBS&#x60;).
        /// </summary>
        /// <value>Valor da CBS do item correspondente à quantidade informada (tag &#x60;vCBS&#x60;).</value>
        [DataMember(Name = "valor_cbs", IsRequired = true, EmitDefaultValue = true)]
        public decimal? valor_cbs { get; set; }

        /// <summary>
        /// Quantidade objeto do evento (tags &#x60;qtde&#x60;, &#x60;qPerecimento&#x60; ou &#x60;qNaoFornecida&#x60;, conforme o evento).
        /// </summary>
        /// <value>Quantidade objeto do evento (tags &#x60;qtde&#x60;, &#x60;qPerecimento&#x60; ou &#x60;qNaoFornecida&#x60;, conforme o evento).</value>
        [DataMember(Name = "quantidade", IsRequired = true, EmitDefaultValue = true)]
        public decimal? quantidade { get; set; }

        /// <summary>
        /// Unidade da quantidade informada (tags &#x60;unidade&#x60;, &#x60;uPerecimento&#x60; ou &#x60;uNaoFornecida&#x60;, conforme o evento).
        /// </summary>
        /// <value>Unidade da quantidade informada (tags &#x60;unidade&#x60;, &#x60;uPerecimento&#x60; ou &#x60;uNaoFornecida&#x60;, conforme o evento).</value>
        [DataMember(Name = "unidade", IsRequired = true, EmitDefaultValue = true)]
        public string unidade { get; set; }

        /// <summary>
        /// Valor do crédito de IBS referente às aquisições a ser estornado, correspondente à quantidade informada.    *Obrigatório apenas no evento &#x60;112130&#x60; (Perecimento, perda, roubo ou furto durante o transporte contratado pelo fornecedor)*.
        /// </summary>
        /// <value>Valor do crédito de IBS referente às aquisições a ser estornado, correspondente à quantidade informada.    *Obrigatório apenas no evento &#x60;112130&#x60; (Perecimento, perda, roubo ou furto durante o transporte contratado pelo fornecedor)*.</value>
        [DataMember(Name = "valor_credito_ibs", EmitDefaultValue = true)]
        public decimal? valor_credito_ibs { get; set; }

        /// <summary>
        /// Valor do crédito de CBS referente às aquisições a ser estornado, correspondente à quantidade informada.    *Obrigatório apenas no evento &#x60;112130&#x60; (Perecimento, perda, roubo ou furto durante o transporte contratado pelo fornecedor)*.
        /// </summary>
        /// <value>Valor do crédito de CBS referente às aquisições a ser estornado, correspondente à quantidade informada.    *Obrigatório apenas no evento &#x60;112130&#x60; (Perecimento, perda, roubo ou furto durante o transporte contratado pelo fornecedor)*.</value>
        [DataMember(Name = "valor_credito_cbs", EmitDefaultValue = true)]
        public decimal? valor_credito_cbs { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class NfeEventoItem {\n");
            sb.Append("  numero_item: ").Append(numero_item).Append("\n");
            sb.Append("  valor_ibs: ").Append(valor_ibs).Append("\n");
            sb.Append("  valor_cbs: ").Append(valor_cbs).Append("\n");
            sb.Append("  quantidade: ").Append(quantidade).Append("\n");
            sb.Append("  unidade: ").Append(unidade).Append("\n");
            sb.Append("  valor_credito_ibs: ").Append(valor_credito_ibs).Append("\n");
            sb.Append("  valor_credito_cbs: ").Append(valor_credito_cbs).Append("\n");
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
            return this.Equals(input as NfeEventoItem);
        }

        /// <summary>
        /// Returns true if NfeEventoItem instances are equal
        /// </summary>
        /// <param name="input">Instance of NfeEventoItem to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(NfeEventoItem input)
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
                    this.valor_ibs == input.valor_ibs ||
                    (this.valor_ibs != null &&
                    this.valor_ibs.Equals(input.valor_ibs))
                ) && 
                (
                    this.valor_cbs == input.valor_cbs ||
                    (this.valor_cbs != null &&
                    this.valor_cbs.Equals(input.valor_cbs))
                ) && 
                (
                    this.quantidade == input.quantidade ||
                    (this.quantidade != null &&
                    this.quantidade.Equals(input.quantidade))
                ) && 
                (
                    this.unidade == input.unidade ||
                    (this.unidade != null &&
                    this.unidade.Equals(input.unidade))
                ) && 
                (
                    this.valor_credito_ibs == input.valor_credito_ibs ||
                    (this.valor_credito_ibs != null &&
                    this.valor_credito_ibs.Equals(input.valor_credito_ibs))
                ) && 
                (
                    this.valor_credito_cbs == input.valor_credito_cbs ||
                    (this.valor_credito_cbs != null &&
                    this.valor_credito_cbs.Equals(input.valor_credito_cbs))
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
                if (this.valor_ibs != null)
                {
                    hashCode = (hashCode * 59) + this.valor_ibs.GetHashCode();
                }
                if (this.valor_cbs != null)
                {
                    hashCode = (hashCode * 59) + this.valor_cbs.GetHashCode();
                }
                if (this.quantidade != null)
                {
                    hashCode = (hashCode * 59) + this.quantidade.GetHashCode();
                }
                if (this.unidade != null)
                {
                    hashCode = (hashCode * 59) + this.unidade.GetHashCode();
                }
                if (this.valor_credito_ibs != null)
                {
                    hashCode = (hashCode * 59) + this.valor_credito_ibs.GetHashCode();
                }
                if (this.valor_credito_cbs != null)
                {
                    hashCode = (hashCode * 59) + this.valor_credito_cbs.GetHashCode();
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

            // valor_ibs (decimal?) minimum
            if (this.valor_ibs < (decimal?)0)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for valor_ibs, must be a value greater than or equal to 0.", new [] { "valor_ibs" });
            }

            // valor_cbs (decimal?) minimum
            if (this.valor_cbs < (decimal?)0)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for valor_cbs, must be a value greater than or equal to 0.", new [] { "valor_cbs" });
            }

            // quantidade (decimal?) minimum
            if (this.quantidade < (decimal?)0)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for quantidade, must be a value greater than or equal to 0.", new [] { "quantidade" });
            }

            // unidade (string) maxLength
            if (this.unidade != null && this.unidade.Length > 6)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for unidade, length must be less than 6.", new [] { "unidade" });
            }

            // unidade (string) minLength
            if (this.unidade != null && this.unidade.Length < 1)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for unidade, length must be greater than 1.", new [] { "unidade" });
            }

            // valor_credito_ibs (decimal?) minimum
            if (this.valor_credito_ibs < (decimal?)0)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for valor_credito_ibs, must be a value greater than or equal to 0.", new [] { "valor_credito_ibs" });
            }

            // valor_credito_cbs (decimal?) minimum
            if (this.valor_credito_cbs < (decimal?)0)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for valor_credito_cbs, must be a value greater than or equal to 0.", new [] { "valor_credito_cbs" });
            }

            yield break;
        }
    }

}
