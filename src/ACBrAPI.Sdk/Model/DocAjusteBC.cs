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
    [DataContract(Name = "DocAjusteBC")]
    public partial class DocAjusteBC : IEquatable<DocAjusteBC>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DocAjusteBC" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected DocAjusteBC() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="DocAjusteBC" /> class.
        /// </summary>
        /// <param name="tpAjusteBC">Tipo de Ajuste. (required).</param>
        /// <param name="xTpAjusteBC">Descrição do ajuste quando o tipo informado exige detalhamento..</param>
        /// <param name="vTotDoc">Valor monetário total do documento informado (R$). (required).</param>
        /// <param name="vAjusteAplic">Valor monetário efetivamente utilizado para ajuste de base(s) de cálculo do valor do serviço da NFS-e que está sendo emitida (R$). (required).</param>
        /// <param name="dtEmiDoc">Data da emissão do documento dedutível. Ano, mês e dia (AAAA-MM-DD)..</param>
        /// <param name="dtCompDoc">Data da competência do documento dedutível. Ano, mês e dia (AAAA-MM-DD)..</param>
        /// <param name="dFeNacional">dFeNacional.</param>
        /// <param name="docFiscalOutro">docFiscalOutro.</param>
        /// <param name="docOutro">docOutro.</param>
        /// <param name="fornec">fornec.</param>
        public DocAjusteBC(int? tpAjusteBC = default(int?), string xTpAjusteBC = default(string), decimal? vTotDoc = default(decimal?), decimal? vAjusteAplic = default(decimal?), DateTime? dtEmiDoc = default(DateTime?), DateTime? dtCompDoc = default(DateTime?), RTCListaDocDFe dFeNacional = default(RTCListaDocDFe), RTCListaDocFiscalOutro docFiscalOutro = default(RTCListaDocFiscalOutro), RTCListaDocOutro docOutro = default(RTCListaDocOutro), InfoFornecDocDedRed fornec = default(InfoFornecDocDedRed))
        {
            // to ensure "tpAjusteBC" is required (not null)
            if (tpAjusteBC == null)
            {
                throw new ArgumentNullException("tpAjusteBC is a required property for DocAjusteBC and cannot be null");
            }
            this.tpAjusteBC = tpAjusteBC;
            // to ensure "vTotDoc" is required (not null)
            if (vTotDoc == null)
            {
                throw new ArgumentNullException("vTotDoc is a required property for DocAjusteBC and cannot be null");
            }
            this.vTotDoc = vTotDoc;
            // to ensure "vAjusteAplic" is required (not null)
            if (vAjusteAplic == null)
            {
                throw new ArgumentNullException("vAjusteAplic is a required property for DocAjusteBC and cannot be null");
            }
            this.vAjusteAplic = vAjusteAplic;
            this.xTpAjusteBC = xTpAjusteBC;
            this.dtEmiDoc = dtEmiDoc;
            this.dtCompDoc = dtCompDoc;
            this.dFeNacional = dFeNacional;
            this.docFiscalOutro = docFiscalOutro;
            this.docOutro = docOutro;
            this.fornec = fornec;
        }

        /// <summary>
        /// Tipo de Ajuste.
        /// </summary>
        /// <value>Tipo de Ajuste.</value>
        [DataMember(Name = "tpAjusteBC", IsRequired = true, EmitDefaultValue = true)]
        public int? tpAjusteBC { get; set; }

        /// <summary>
        /// Descrição do ajuste quando o tipo informado exige detalhamento.
        /// </summary>
        /// <value>Descrição do ajuste quando o tipo informado exige detalhamento.</value>
        [DataMember(Name = "xTpAjusteBC", EmitDefaultValue = true)]
        public string xTpAjusteBC { get; set; }

        /// <summary>
        /// Valor monetário total do documento informado (R$).
        /// </summary>
        /// <value>Valor monetário total do documento informado (R$).</value>
        [DataMember(Name = "vTotDoc", IsRequired = true, EmitDefaultValue = true)]
        public decimal? vTotDoc { get; set; }

        /// <summary>
        /// Valor monetário efetivamente utilizado para ajuste de base(s) de cálculo do valor do serviço da NFS-e que está sendo emitida (R$).
        /// </summary>
        /// <value>Valor monetário efetivamente utilizado para ajuste de base(s) de cálculo do valor do serviço da NFS-e que está sendo emitida (R$).</value>
        [DataMember(Name = "vAjusteAplic", IsRequired = true, EmitDefaultValue = true)]
        public decimal? vAjusteAplic { get; set; }

        /// <summary>
        /// Data da emissão do documento dedutível. Ano, mês e dia (AAAA-MM-DD).
        /// </summary>
        /// <value>Data da emissão do documento dedutível. Ano, mês e dia (AAAA-MM-DD).</value>
        [DataMember(Name = "dtEmiDoc", EmitDefaultValue = true)]
        [JsonConverter(typeof(OpenAPIDateConverter))]
        public DateTime? dtEmiDoc { get; set; }

        /// <summary>
        /// Data da competência do documento dedutível. Ano, mês e dia (AAAA-MM-DD).
        /// </summary>
        /// <value>Data da competência do documento dedutível. Ano, mês e dia (AAAA-MM-DD).</value>
        [DataMember(Name = "dtCompDoc", EmitDefaultValue = true)]
        [JsonConverter(typeof(OpenAPIDateConverter))]
        public DateTime? dtCompDoc { get; set; }

        /// <summary>
        /// Gets or Sets dFeNacional
        /// </summary>
        [DataMember(Name = "dFeNacional", EmitDefaultValue = false)]
        public RTCListaDocDFe dFeNacional { get; set; }

        /// <summary>
        /// Gets or Sets docFiscalOutro
        /// </summary>
        [DataMember(Name = "docFiscalOutro", EmitDefaultValue = false)]
        public RTCListaDocFiscalOutro docFiscalOutro { get; set; }

        /// <summary>
        /// Gets or Sets docOutro
        /// </summary>
        [DataMember(Name = "docOutro", EmitDefaultValue = false)]
        public RTCListaDocOutro docOutro { get; set; }

        /// <summary>
        /// Gets or Sets fornec
        /// </summary>
        [DataMember(Name = "fornec", EmitDefaultValue = false)]
        public InfoFornecDocDedRed fornec { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class DocAjusteBC {\n");
            sb.Append("  tpAjusteBC: ").Append(tpAjusteBC).Append("\n");
            sb.Append("  xTpAjusteBC: ").Append(xTpAjusteBC).Append("\n");
            sb.Append("  vTotDoc: ").Append(vTotDoc).Append("\n");
            sb.Append("  vAjusteAplic: ").Append(vAjusteAplic).Append("\n");
            sb.Append("  dtEmiDoc: ").Append(dtEmiDoc).Append("\n");
            sb.Append("  dtCompDoc: ").Append(dtCompDoc).Append("\n");
            sb.Append("  dFeNacional: ").Append(dFeNacional).Append("\n");
            sb.Append("  docFiscalOutro: ").Append(docFiscalOutro).Append("\n");
            sb.Append("  docOutro: ").Append(docOutro).Append("\n");
            sb.Append("  fornec: ").Append(fornec).Append("\n");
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
            return this.Equals(input as DocAjusteBC);
        }

        /// <summary>
        /// Returns true if DocAjusteBC instances are equal
        /// </summary>
        /// <param name="input">Instance of DocAjusteBC to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(DocAjusteBC input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    this.tpAjusteBC == input.tpAjusteBC ||
                    (this.tpAjusteBC != null &&
                    this.tpAjusteBC.Equals(input.tpAjusteBC))
                ) && 
                (
                    this.xTpAjusteBC == input.xTpAjusteBC ||
                    (this.xTpAjusteBC != null &&
                    this.xTpAjusteBC.Equals(input.xTpAjusteBC))
                ) && 
                (
                    this.vTotDoc == input.vTotDoc ||
                    (this.vTotDoc != null &&
                    this.vTotDoc.Equals(input.vTotDoc))
                ) && 
                (
                    this.vAjusteAplic == input.vAjusteAplic ||
                    (this.vAjusteAplic != null &&
                    this.vAjusteAplic.Equals(input.vAjusteAplic))
                ) && 
                (
                    this.dtEmiDoc == input.dtEmiDoc ||
                    (this.dtEmiDoc != null &&
                    this.dtEmiDoc.Equals(input.dtEmiDoc))
                ) && 
                (
                    this.dtCompDoc == input.dtCompDoc ||
                    (this.dtCompDoc != null &&
                    this.dtCompDoc.Equals(input.dtCompDoc))
                ) && 
                (
                    this.dFeNacional == input.dFeNacional ||
                    (this.dFeNacional != null &&
                    this.dFeNacional.Equals(input.dFeNacional))
                ) && 
                (
                    this.docFiscalOutro == input.docFiscalOutro ||
                    (this.docFiscalOutro != null &&
                    this.docFiscalOutro.Equals(input.docFiscalOutro))
                ) && 
                (
                    this.docOutro == input.docOutro ||
                    (this.docOutro != null &&
                    this.docOutro.Equals(input.docOutro))
                ) && 
                (
                    this.fornec == input.fornec ||
                    (this.fornec != null &&
                    this.fornec.Equals(input.fornec))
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
                if (this.tpAjusteBC != null)
                {
                    hashCode = (hashCode * 59) + this.tpAjusteBC.GetHashCode();
                }
                if (this.xTpAjusteBC != null)
                {
                    hashCode = (hashCode * 59) + this.xTpAjusteBC.GetHashCode();
                }
                if (this.vTotDoc != null)
                {
                    hashCode = (hashCode * 59) + this.vTotDoc.GetHashCode();
                }
                if (this.vAjusteAplic != null)
                {
                    hashCode = (hashCode * 59) + this.vAjusteAplic.GetHashCode();
                }
                if (this.dtEmiDoc != null)
                {
                    hashCode = (hashCode * 59) + this.dtEmiDoc.GetHashCode();
                }
                if (this.dtCompDoc != null)
                {
                    hashCode = (hashCode * 59) + this.dtCompDoc.GetHashCode();
                }
                if (this.dFeNacional != null)
                {
                    hashCode = (hashCode * 59) + this.dFeNacional.GetHashCode();
                }
                if (this.docFiscalOutro != null)
                {
                    hashCode = (hashCode * 59) + this.docFiscalOutro.GetHashCode();
                }
                if (this.docOutro != null)
                {
                    hashCode = (hashCode * 59) + this.docOutro.GetHashCode();
                }
                if (this.fornec != null)
                {
                    hashCode = (hashCode * 59) + this.fornec.GetHashCode();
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
            // xTpAjusteBC (string) maxLength
            if (this.xTpAjusteBC != null && this.xTpAjusteBC.Length > 150)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for xTpAjusteBC, length must be less than 150.", new [] { "xTpAjusteBC" });
            }

            // xTpAjusteBC (string) minLength
            if (this.xTpAjusteBC != null && this.xTpAjusteBC.Length < 1)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for xTpAjusteBC, length must be greater than 1.", new [] { "xTpAjusteBC" });
            }

            // vTotDoc (decimal?) minimum
            if (this.vTotDoc < (decimal?)0)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for vTotDoc, must be a value greater than or equal to 0.", new [] { "vTotDoc" });
            }

            // vAjusteAplic (decimal?) minimum
            if (this.vAjusteAplic < (decimal?)0)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for vAjusteAplic, must be a value greater than or equal to 0.", new [] { "vAjusteAplic" });
            }

            yield break;
        }
    }

}
