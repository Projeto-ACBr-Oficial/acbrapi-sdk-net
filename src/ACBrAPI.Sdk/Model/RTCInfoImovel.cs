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
    /// Grupo de informações de operações relacionadas a bens imóveis, exceto obras.
    /// </summary>
    [DataContract(Name = "RTCInfoImovel")]
    public partial class RTCInfoImovel : IEquatable<RTCInfoImovel>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RTCInfoImovel" /> class.
        /// </summary>
        /// <param name="cMun">Código do município do endereço do imóvel (Tabela do IBGE).  *Disponível a partir da NT 009 (leiaute 009.1.01).*.</param>
        /// <param name="gLocacao">gLocacao.</param>
        /// <param name="gUnidImob">gUnidImob.</param>
        /// <param name="inscImobFisc">&#x60;Deprecated&#x60;    **Propriedade depreciada** a partir da NT 009 (leiaute 009.1.01).    *Utilize &#x60;IBSCBS.imovel.gUnidImob[].inscImobFisc&#x60;*.  Inscrição imobiliária fiscal (código fornecido pela Prefeitura Municipal para a identificação da obra ou para fins de recolhimento do IPTU)..</param>
        /// <param name="cCIB">&#x60;Deprecated&#x60;    **Propriedade depreciada** a partir da NT 009 (leiaute 009.1.01).    *Utilize &#x60;IBSCBS.imovel.gUnidImob[].cCIB&#x60;*.  Código do Cadastro Imobiliário Brasileiro - CIB..</param>
        /// <param name="end">end.</param>
        public RTCInfoImovel(string cMun = default(string), RTCLocacaoImovel gLocacao = default(RTCLocacaoImovel), List<RTCUnidadesImobiliarias> gUnidImob = default(List<RTCUnidadesImobiliarias>), string inscImobFisc = default(string), string cCIB = default(string), EnderObraEvento end = default(EnderObraEvento))
        {
            this.cMun = cMun;
            this.gLocacao = gLocacao;
            this.gUnidImob = gUnidImob;
            this.inscImobFisc = inscImobFisc;
            this.cCIB = cCIB;
            this.end = end;
        }

        /// <summary>
        /// Código do município do endereço do imóvel (Tabela do IBGE).  *Disponível a partir da NT 009 (leiaute 009.1.01).*
        /// </summary>
        /// <value>Código do município do endereço do imóvel (Tabela do IBGE).  *Disponível a partir da NT 009 (leiaute 009.1.01).*</value>
        [DataMember(Name = "cMun", EmitDefaultValue = true)]
        public string cMun { get; set; }

        /// <summary>
        /// Gets or Sets gLocacao
        /// </summary>
        [DataMember(Name = "gLocacao", EmitDefaultValue = false)]
        public RTCLocacaoImovel gLocacao { get; set; }

        /// <summary>
        /// Gets or Sets gUnidImob
        /// </summary>
        [DataMember(Name = "gUnidImob", EmitDefaultValue = false)]
        public List<RTCUnidadesImobiliarias> gUnidImob { get; set; }

        /// <summary>
        /// &#x60;Deprecated&#x60;    **Propriedade depreciada** a partir da NT 009 (leiaute 009.1.01).    *Utilize &#x60;IBSCBS.imovel.gUnidImob[].inscImobFisc&#x60;*.  Inscrição imobiliária fiscal (código fornecido pela Prefeitura Municipal para a identificação da obra ou para fins de recolhimento do IPTU).
        /// </summary>
        /// <value>&#x60;Deprecated&#x60;    **Propriedade depreciada** a partir da NT 009 (leiaute 009.1.01).    *Utilize &#x60;IBSCBS.imovel.gUnidImob[].inscImobFisc&#x60;*.  Inscrição imobiliária fiscal (código fornecido pela Prefeitura Municipal para a identificação da obra ou para fins de recolhimento do IPTU).</value>
        [DataMember(Name = "inscImobFisc", EmitDefaultValue = true)]
        public string inscImobFisc { get; set; }

        /// <summary>
        /// &#x60;Deprecated&#x60;    **Propriedade depreciada** a partir da NT 009 (leiaute 009.1.01).    *Utilize &#x60;IBSCBS.imovel.gUnidImob[].cCIB&#x60;*.  Código do Cadastro Imobiliário Brasileiro - CIB.
        /// </summary>
        /// <value>&#x60;Deprecated&#x60;    **Propriedade depreciada** a partir da NT 009 (leiaute 009.1.01).    *Utilize &#x60;IBSCBS.imovel.gUnidImob[].cCIB&#x60;*.  Código do Cadastro Imobiliário Brasileiro - CIB.</value>
        [DataMember(Name = "cCIB", EmitDefaultValue = true)]
        public string cCIB { get; set; }

        /// <summary>
        /// Gets or Sets end
        /// </summary>
        [DataMember(Name = "end", EmitDefaultValue = false)]
        public EnderObraEvento end { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class RTCInfoImovel {\n");
            sb.Append("  cMun: ").Append(cMun).Append("\n");
            sb.Append("  gLocacao: ").Append(gLocacao).Append("\n");
            sb.Append("  gUnidImob: ").Append(gUnidImob).Append("\n");
            sb.Append("  inscImobFisc: ").Append(inscImobFisc).Append("\n");
            sb.Append("  cCIB: ").Append(cCIB).Append("\n");
            sb.Append("  end: ").Append(end).Append("\n");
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
            return this.Equals(input as RTCInfoImovel);
        }

        /// <summary>
        /// Returns true if RTCInfoImovel instances are equal
        /// </summary>
        /// <param name="input">Instance of RTCInfoImovel to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(RTCInfoImovel input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    this.cMun == input.cMun ||
                    (this.cMun != null &&
                    this.cMun.Equals(input.cMun))
                ) && 
                (
                    this.gLocacao == input.gLocacao ||
                    (this.gLocacao != null &&
                    this.gLocacao.Equals(input.gLocacao))
                ) && 
                (
                    this.gUnidImob == input.gUnidImob ||
                    this.gUnidImob != null &&
                    input.gUnidImob != null &&
                    this.gUnidImob.SequenceEqual(input.gUnidImob)
                ) && 
                (
                    this.inscImobFisc == input.inscImobFisc ||
                    (this.inscImobFisc != null &&
                    this.inscImobFisc.Equals(input.inscImobFisc))
                ) && 
                (
                    this.cCIB == input.cCIB ||
                    (this.cCIB != null &&
                    this.cCIB.Equals(input.cCIB))
                ) && 
                (
                    this.end == input.end ||
                    (this.end != null &&
                    this.end.Equals(input.end))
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
                if (this.cMun != null)
                {
                    hashCode = (hashCode * 59) + this.cMun.GetHashCode();
                }
                if (this.gLocacao != null)
                {
                    hashCode = (hashCode * 59) + this.gLocacao.GetHashCode();
                }
                if (this.gUnidImob != null)
                {
                    hashCode = (hashCode * 59) + this.gUnidImob.GetHashCode();
                }
                if (this.inscImobFisc != null)
                {
                    hashCode = (hashCode * 59) + this.inscImobFisc.GetHashCode();
                }
                if (this.cCIB != null)
                {
                    hashCode = (hashCode * 59) + this.cCIB.GetHashCode();
                }
                if (this.end != null)
                {
                    hashCode = (hashCode * 59) + this.end.GetHashCode();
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
            // inscImobFisc (string) maxLength
            if (this.inscImobFisc != null && this.inscImobFisc.Length > 30)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for inscImobFisc, length must be less than 30.", new [] { "inscImobFisc" });
            }

            // inscImobFisc (string) minLength
            if (this.inscImobFisc != null && this.inscImobFisc.Length < 1)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for inscImobFisc, length must be greater than 1.", new [] { "inscImobFisc" });
            }

            // cCIB (string) maxLength
            if (this.cCIB != null && this.cCIB.Length > 8)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for cCIB, length must be less than 8.", new [] { "cCIB" });
            }

            yield break;
        }
    }

}
