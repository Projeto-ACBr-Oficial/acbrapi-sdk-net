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
    /// Grupo de informações relativas ao valores para ajuste dos valores de base de cálculo.  *Disponível a partir da NT 009 (leiaute 009.1.01).*
    /// </summary>
    [DataContract(Name = "InfoAjusteBC")]
    public partial class InfoAjusteBC : IEquatable<InfoAjusteBC>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="InfoAjusteBC" /> class.
        /// </summary>
        /// <param name="pAjusteBCISSQN">Valor percentual padrão para ajuste dos valores de base de cálculo do ISSQN..</param>
        /// <param name="vAjusteBCISSQN">Valor monetário padrão para ajuste dos valores de base de cálculo do ISSQN..</param>
        /// <param name="documentos">documentos.</param>
        /// <param name="vAjusteBCIBSCBSComExt">Valor monetário padrão para ajuste dos valores de base de cálculo do IBS/CBS nos casos de Comércio Exterior..</param>
        public InfoAjusteBC(decimal? pAjusteBCISSQN = default(decimal?), decimal? vAjusteBCISSQN = default(decimal?), ListaDocAjusteBC documentos = default(ListaDocAjusteBC), decimal? vAjusteBCIBSCBSComExt = default(decimal?))
        {
            this.pAjusteBCISSQN = pAjusteBCISSQN;
            this.vAjusteBCISSQN = vAjusteBCISSQN;
            this.documentos = documentos;
            this.vAjusteBCIBSCBSComExt = vAjusteBCIBSCBSComExt;
        }

        /// <summary>
        /// Valor percentual padrão para ajuste dos valores de base de cálculo do ISSQN.
        /// </summary>
        /// <value>Valor percentual padrão para ajuste dos valores de base de cálculo do ISSQN.</value>
        [DataMember(Name = "pAjusteBCISSQN", EmitDefaultValue = true)]
        public decimal? pAjusteBCISSQN { get; set; }

        /// <summary>
        /// Valor monetário padrão para ajuste dos valores de base de cálculo do ISSQN.
        /// </summary>
        /// <value>Valor monetário padrão para ajuste dos valores de base de cálculo do ISSQN.</value>
        [DataMember(Name = "vAjusteBCISSQN", EmitDefaultValue = true)]
        public decimal? vAjusteBCISSQN { get; set; }

        /// <summary>
        /// Gets or Sets documentos
        /// </summary>
        [DataMember(Name = "documentos", EmitDefaultValue = false)]
        public ListaDocAjusteBC documentos { get; set; }

        /// <summary>
        /// Valor monetário padrão para ajuste dos valores de base de cálculo do IBS/CBS nos casos de Comércio Exterior.
        /// </summary>
        /// <value>Valor monetário padrão para ajuste dos valores de base de cálculo do IBS/CBS nos casos de Comércio Exterior.</value>
        [DataMember(Name = "vAjusteBCIBSCBSComExt", EmitDefaultValue = true)]
        public decimal? vAjusteBCIBSCBSComExt { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class InfoAjusteBC {\n");
            sb.Append("  pAjusteBCISSQN: ").Append(pAjusteBCISSQN).Append("\n");
            sb.Append("  vAjusteBCISSQN: ").Append(vAjusteBCISSQN).Append("\n");
            sb.Append("  documentos: ").Append(documentos).Append("\n");
            sb.Append("  vAjusteBCIBSCBSComExt: ").Append(vAjusteBCIBSCBSComExt).Append("\n");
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
            return this.Equals(input as InfoAjusteBC);
        }

        /// <summary>
        /// Returns true if InfoAjusteBC instances are equal
        /// </summary>
        /// <param name="input">Instance of InfoAjusteBC to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(InfoAjusteBC input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    this.pAjusteBCISSQN == input.pAjusteBCISSQN ||
                    (this.pAjusteBCISSQN != null &&
                    this.pAjusteBCISSQN.Equals(input.pAjusteBCISSQN))
                ) && 
                (
                    this.vAjusteBCISSQN == input.vAjusteBCISSQN ||
                    (this.vAjusteBCISSQN != null &&
                    this.vAjusteBCISSQN.Equals(input.vAjusteBCISSQN))
                ) && 
                (
                    this.documentos == input.documentos ||
                    (this.documentos != null &&
                    this.documentos.Equals(input.documentos))
                ) && 
                (
                    this.vAjusteBCIBSCBSComExt == input.vAjusteBCIBSCBSComExt ||
                    (this.vAjusteBCIBSCBSComExt != null &&
                    this.vAjusteBCIBSCBSComExt.Equals(input.vAjusteBCIBSCBSComExt))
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
                if (this.pAjusteBCISSQN != null)
                {
                    hashCode = (hashCode * 59) + this.pAjusteBCISSQN.GetHashCode();
                }
                if (this.vAjusteBCISSQN != null)
                {
                    hashCode = (hashCode * 59) + this.vAjusteBCISSQN.GetHashCode();
                }
                if (this.documentos != null)
                {
                    hashCode = (hashCode * 59) + this.documentos.GetHashCode();
                }
                if (this.vAjusteBCIBSCBSComExt != null)
                {
                    hashCode = (hashCode * 59) + this.vAjusteBCIBSCBSComExt.GetHashCode();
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
            // pAjusteBCISSQN (decimal?) minimum
            if (this.pAjusteBCISSQN < (decimal?)0)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for pAjusteBCISSQN, must be a value greater than or equal to 0.", new [] { "pAjusteBCISSQN" });
            }

            // vAjusteBCISSQN (decimal?) minimum
            if (this.vAjusteBCISSQN < (decimal?)0)
            {
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for vAjusteBCISSQN, must be a value greater than or equal to 0.", new [] { "vAjusteBCISSQN" });
            }

            yield break;
        }
    }

}
