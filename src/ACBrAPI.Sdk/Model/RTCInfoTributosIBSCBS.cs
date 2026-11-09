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
    /// Grupo de informações relacionados aos tributos IBS e CBS.
    /// </summary>
    [DataContract(Name = "RTCInfoTributosIBSCBS")]
    public partial class RTCInfoTributosIBSCBS : IEquatable<RTCInfoTributosIBSCBS>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RTCInfoTributosIBSCBS" /> class.
        /// </summary>
        /// <param name="cST">Código de Situação Tributária do IBS e da CBS.  *Disponível a partir da NT 009 (leiaute 009.1.01).*.</param>
        /// <param name="cClassTrib">Código de Classificação Tributária do IBS e da CBS.  *Disponível a partir da NT 009 (leiaute 009.1.01).*.</param>
        /// <param name="gIBSCBS">gIBSCBS.</param>
        public RTCInfoTributosIBSCBS(string cST = default(string), string cClassTrib = default(string), RTCInfoTributosSitClas gIBSCBS = default(RTCInfoTributosSitClas))
        {
            this.CST = cST;
            this.cClassTrib = cClassTrib;
            this.gIBSCBS = gIBSCBS;
        }

        /// <summary>
        /// Código de Situação Tributária do IBS e da CBS.  *Disponível a partir da NT 009 (leiaute 009.1.01).*
        /// </summary>
        /// <value>Código de Situação Tributária do IBS e da CBS.  *Disponível a partir da NT 009 (leiaute 009.1.01).*</value>
        [DataMember(Name = "CST", EmitDefaultValue = true)]
        public string CST { get; set; }

        /// <summary>
        /// Código de Classificação Tributária do IBS e da CBS.  *Disponível a partir da NT 009 (leiaute 009.1.01).*
        /// </summary>
        /// <value>Código de Classificação Tributária do IBS e da CBS.  *Disponível a partir da NT 009 (leiaute 009.1.01).*</value>
        [DataMember(Name = "cClassTrib", EmitDefaultValue = true)]
        public string cClassTrib { get; set; }

        /// <summary>
        /// Gets or Sets gIBSCBS
        /// </summary>
        [DataMember(Name = "gIBSCBS", EmitDefaultValue = false)]
        public RTCInfoTributosSitClas gIBSCBS { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class RTCInfoTributosIBSCBS {\n");
            sb.Append("  CST: ").Append(CST).Append("\n");
            sb.Append("  cClassTrib: ").Append(cClassTrib).Append("\n");
            sb.Append("  gIBSCBS: ").Append(gIBSCBS).Append("\n");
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
            return this.Equals(input as RTCInfoTributosIBSCBS);
        }

        /// <summary>
        /// Returns true if RTCInfoTributosIBSCBS instances are equal
        /// </summary>
        /// <param name="input">Instance of RTCInfoTributosIBSCBS to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(RTCInfoTributosIBSCBS input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    this.CST == input.CST ||
                    (this.CST != null &&
                    this.CST.Equals(input.CST))
                ) && 
                (
                    this.cClassTrib == input.cClassTrib ||
                    (this.cClassTrib != null &&
                    this.cClassTrib.Equals(input.cClassTrib))
                ) && 
                (
                    this.gIBSCBS == input.gIBSCBS ||
                    (this.gIBSCBS != null &&
                    this.gIBSCBS.Equals(input.gIBSCBS))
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
                if (this.CST != null)
                {
                    hashCode = (hashCode * 59) + this.CST.GetHashCode();
                }
                if (this.cClassTrib != null)
                {
                    hashCode = (hashCode * 59) + this.cClassTrib.GetHashCode();
                }
                if (this.gIBSCBS != null)
                {
                    hashCode = (hashCode * 59) + this.gIBSCBS.GetHashCode();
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
