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
    /// Grupo de informações relativas às operações de condomínios.  Grupo só é admitido quando se tratar de atividades de condomínio - subitem 99.05 do cTribNac.  *Disponível a partir da NT 009 (leiaute 009.1.01).*
    /// </summary>
    [DataContract(Name = "RTCInfoCondominios")]
    public partial class RTCInfoCondominios : IEquatable<RTCInfoCondominios>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RTCInfoCondominios" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected RTCInfoCondominios() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="RTCInfoCondominios" /> class.
        /// </summary>
        /// <param name="dVencOrig">Data de vencimento original  Ano, Mês e Dia (AAAA-MM-DD)  (Informar a data de vencimento original das taxas e demais valores condominiais cobrados do condômino). (required).</param>
        /// <param name="gCobranca">gCobranca (required).</param>
        /// <param name="gDesconto">gDesconto.</param>
        public RTCInfoCondominios(DateTime? dVencOrig = default(DateTime?), List<RTCCobrancaCondominio> gCobranca = default(List<RTCCobrancaCondominio>), List<RTCDescontoCondominio> gDesconto = default(List<RTCDescontoCondominio>))
        {
            // to ensure "dVencOrig" is required (not null)
            if (dVencOrig == null)
            {
                throw new ArgumentNullException("dVencOrig is a required property for RTCInfoCondominios and cannot be null");
            }
            this.dVencOrig = dVencOrig;
            // to ensure "gCobranca" is required (not null)
            if (gCobranca == null)
            {
                throw new ArgumentNullException("gCobranca is a required property for RTCInfoCondominios and cannot be null");
            }
            this.gCobranca = gCobranca;
            this.gDesconto = gDesconto;
        }

        /// <summary>
        /// Data de vencimento original  Ano, Mês e Dia (AAAA-MM-DD)  (Informar a data de vencimento original das taxas e demais valores condominiais cobrados do condômino).
        /// </summary>
        /// <value>Data de vencimento original  Ano, Mês e Dia (AAAA-MM-DD)  (Informar a data de vencimento original das taxas e demais valores condominiais cobrados do condômino).</value>
        [DataMember(Name = "dVencOrig", IsRequired = true, EmitDefaultValue = true)]
        [JsonConverter(typeof(OpenAPIDateConverter))]
        public DateTime? dVencOrig { get; set; }

        /// <summary>
        /// Gets or Sets gCobranca
        /// </summary>
        [DataMember(Name = "gCobranca", IsRequired = true, EmitDefaultValue = true)]
        public List<RTCCobrancaCondominio> gCobranca { get; set; }

        /// <summary>
        /// Gets or Sets gDesconto
        /// </summary>
        [DataMember(Name = "gDesconto", EmitDefaultValue = false)]
        public List<RTCDescontoCondominio> gDesconto { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class RTCInfoCondominios {\n");
            sb.Append("  dVencOrig: ").Append(dVencOrig).Append("\n");
            sb.Append("  gCobranca: ").Append(gCobranca).Append("\n");
            sb.Append("  gDesconto: ").Append(gDesconto).Append("\n");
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
            return this.Equals(input as RTCInfoCondominios);
        }

        /// <summary>
        /// Returns true if RTCInfoCondominios instances are equal
        /// </summary>
        /// <param name="input">Instance of RTCInfoCondominios to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(RTCInfoCondominios input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    this.dVencOrig == input.dVencOrig ||
                    (this.dVencOrig != null &&
                    this.dVencOrig.Equals(input.dVencOrig))
                ) && 
                (
                    this.gCobranca == input.gCobranca ||
                    this.gCobranca != null &&
                    input.gCobranca != null &&
                    this.gCobranca.SequenceEqual(input.gCobranca)
                ) && 
                (
                    this.gDesconto == input.gDesconto ||
                    this.gDesconto != null &&
                    input.gDesconto != null &&
                    this.gDesconto.SequenceEqual(input.gDesconto)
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
                if (this.dVencOrig != null)
                {
                    hashCode = (hashCode * 59) + this.dVencOrig.GetHashCode();
                }
                if (this.gCobranca != null)
                {
                    hashCode = (hashCode * 59) + this.gCobranca.GetHashCode();
                }
                if (this.gDesconto != null)
                {
                    hashCode = (hashCode * 59) + this.gDesconto.GetHashCode();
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
