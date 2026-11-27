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
    /// Grupo de informações do IBS e CBS.
    /// </summary>
    [DataContract(Name = "NfcomSefazTribNFCom")]
    public partial class NfcomSefazTribNFCom : IEquatable<NfcomSefazTribNFCom>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NfcomSefazTribNFCom" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected NfcomSefazTribNFCom() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="NfcomSefazTribNFCom" /> class.
        /// </summary>
        /// <param name="cST">Código Situação Tributária do IBS/CBS. (required).</param>
        /// <param name="cClassTrib">cClassTrib.</param>
        /// <param name="indDoacao">Indica se a operação é de doação..</param>
        /// <param name="gIBSCBS">gIBSCBS.</param>
        /// <param name="gTribSN">gTribSN.</param>
        /// <param name="gEstornoCred">gEstornoCred.</param>
        public NfcomSefazTribNFCom(string cST = default(string), string cClassTrib = default(string), int? indDoacao = default(int?), NfcomSefazCIBS gIBSCBS = default(NfcomSefazCIBS), NfcomSefazTribSN gTribSN = default(NfcomSefazTribSN), NfcomSefazEstornoCred gEstornoCred = default(NfcomSefazEstornoCred))
        {
            // to ensure "cST" is required (not null)
            if (cST == null)
            {
                throw new ArgumentNullException("cST is a required property for NfcomSefazTribNFCom and cannot be null");
            }
            this.CST = cST;
            this.cClassTrib = cClassTrib;
            this.indDoacao = indDoacao;
            this.gIBSCBS = gIBSCBS;
            this.gTribSN = gTribSN;
            this.gEstornoCred = gEstornoCred;
        }

        /// <summary>
        /// Código Situação Tributária do IBS/CBS.
        /// </summary>
        /// <value>Código Situação Tributária do IBS/CBS.</value>
        [DataMember(Name = "CST", IsRequired = true, EmitDefaultValue = true)]
        public string CST { get; set; }

        /// <summary>
        /// Gets or Sets cClassTrib
        /// </summary>
        [DataMember(Name = "cClassTrib", EmitDefaultValue = true)]
        public string cClassTrib { get; set; }

        /// <summary>
        /// Indica se a operação é de doação.
        /// </summary>
        /// <value>Indica se a operação é de doação.</value>
        [DataMember(Name = "indDoacao", EmitDefaultValue = true)]
        public int? indDoacao { get; set; }

        /// <summary>
        /// Gets or Sets gIBSCBS
        /// </summary>
        [DataMember(Name = "gIBSCBS", EmitDefaultValue = false)]
        public NfcomSefazCIBS gIBSCBS { get; set; }

        /// <summary>
        /// Gets or Sets gTribSN
        /// </summary>
        [DataMember(Name = "gTribSN", EmitDefaultValue = false)]
        public NfcomSefazTribSN gTribSN { get; set; }

        /// <summary>
        /// Gets or Sets gEstornoCred
        /// </summary>
        [DataMember(Name = "gEstornoCred", EmitDefaultValue = false)]
        public NfcomSefazEstornoCred gEstornoCred { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class NfcomSefazTribNFCom {\n");
            sb.Append("  CST: ").Append(CST).Append("\n");
            sb.Append("  cClassTrib: ").Append(cClassTrib).Append("\n");
            sb.Append("  indDoacao: ").Append(indDoacao).Append("\n");
            sb.Append("  gIBSCBS: ").Append(gIBSCBS).Append("\n");
            sb.Append("  gTribSN: ").Append(gTribSN).Append("\n");
            sb.Append("  gEstornoCred: ").Append(gEstornoCred).Append("\n");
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
            return this.Equals(input as NfcomSefazTribNFCom);
        }

        /// <summary>
        /// Returns true if NfcomSefazTribNFCom instances are equal
        /// </summary>
        /// <param name="input">Instance of NfcomSefazTribNFCom to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(NfcomSefazTribNFCom input)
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
                    this.indDoacao == input.indDoacao ||
                    (this.indDoacao != null &&
                    this.indDoacao.Equals(input.indDoacao))
                ) && 
                (
                    this.gIBSCBS == input.gIBSCBS ||
                    (this.gIBSCBS != null &&
                    this.gIBSCBS.Equals(input.gIBSCBS))
                ) && 
                (
                    this.gTribSN == input.gTribSN ||
                    (this.gTribSN != null &&
                    this.gTribSN.Equals(input.gTribSN))
                ) && 
                (
                    this.gEstornoCred == input.gEstornoCred ||
                    (this.gEstornoCred != null &&
                    this.gEstornoCred.Equals(input.gEstornoCred))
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
                if (this.indDoacao != null)
                {
                    hashCode = (hashCode * 59) + this.indDoacao.GetHashCode();
                }
                if (this.gIBSCBS != null)
                {
                    hashCode = (hashCode * 59) + this.gIBSCBS.GetHashCode();
                }
                if (this.gTribSN != null)
                {
                    hashCode = (hashCode * 59) + this.gTribSN.GetHashCode();
                }
                if (this.gEstornoCred != null)
                {
                    hashCode = (hashCode * 59) + this.gEstornoCred.GetHashCode();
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
