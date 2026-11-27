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
    /// NfseAnaliseFiscal
    /// </summary>
    [DataContract(Name = "NfseAnaliseFiscal")]
    public partial class NfseAnaliseFiscal : IEquatable<NfseAnaliseFiscal>, IValidatableObject
    {
        /// <summary>
        /// Situação da solicitação:  * &#x60;em_analise&#x60; - evento registrado; o cancelamento aguarda a análise fiscal    do município  * &#x60;rejeitado&#x60; - o Sistema Nacional NFS-e recusou o evento (veja as mensagens)
        /// </summary>
        /// <value>Situação da solicitação:  * &#x60;em_analise&#x60; - evento registrado; o cancelamento aguarda a análise fiscal    do município  * &#x60;rejeitado&#x60; - o Sistema Nacional NFS-e recusou o evento (veja as mensagens)</value>
        [JsonConverter(typeof(StringEnumConverter))]
        public enum StatusEnum
        {
            /// <summary>
            /// Enum EmAnalise for value: em_analise
            /// </summary>
            [EnumMember(Value = "em_analise")]
            EmAnalise = 1,

            /// <summary>
            /// Enum Rejeitado for value: rejeitado
            /// </summary>
            [EnumMember(Value = "rejeitado")]
            Rejeitado = 2

        }


        /// <summary>
        /// Situação da solicitação:  * &#x60;em_analise&#x60; - evento registrado; o cancelamento aguarda a análise fiscal    do município  * &#x60;rejeitado&#x60; - o Sistema Nacional NFS-e recusou o evento (veja as mensagens)
        /// </summary>
        /// <value>Situação da solicitação:  * &#x60;em_analise&#x60; - evento registrado; o cancelamento aguarda a análise fiscal    do município  * &#x60;rejeitado&#x60; - o Sistema Nacional NFS-e recusou o evento (veja as mensagens)</value>
        [DataMember(Name = "status", EmitDefaultValue = false)]
        public StatusEnum? status { get; set; }
        /// <summary>
        /// Initializes a new instance of the <see cref="NfseAnaliseFiscal" /> class.
        /// </summary>
        /// <param name="status">Situação da solicitação:  * &#x60;em_analise&#x60; - evento registrado; o cancelamento aguarda a análise fiscal    do município  * &#x60;rejeitado&#x60; - o Sistema Nacional NFS-e recusou o evento (veja as mensagens).</param>
        /// <param name="codigo">Código do motivo informado na solicitação..</param>
        /// <param name="motivo">Motivo informado na solicitação..</param>
        /// <param name="dataHora">Data e hora do processamento da solicitação..</param>
        /// <param name="mensagens">mensagens.</param>
        public NfseAnaliseFiscal(StatusEnum? status = default(StatusEnum?), int codigo = default(int), string motivo = default(string), DateTime? dataHora = default(DateTime?), List<NfseMensagemRetorno> mensagens = default(List<NfseMensagemRetorno>))
        {
            this.status = status;
            this.codigo = codigo;
            this.motivo = motivo;
            this.data_hora = dataHora;
            this.mensagens = mensagens;
        }

        /// <summary>
        /// Código do motivo informado na solicitação.
        /// </summary>
        /// <value>Código do motivo informado na solicitação.</value>
        [DataMember(Name = "codigo", EmitDefaultValue = false)]
        public int codigo { get; set; }

        /// <summary>
        /// Motivo informado na solicitação.
        /// </summary>
        /// <value>Motivo informado na solicitação.</value>
        [DataMember(Name = "motivo", EmitDefaultValue = false)]
        public string motivo { get; set; }

        /// <summary>
        /// Data e hora do processamento da solicitação.
        /// </summary>
        /// <value>Data e hora do processamento da solicitação.</value>
        [DataMember(Name = "data_hora", EmitDefaultValue = true)]
        public DateTime? data_hora { get; set; }

        /// <summary>
        /// Gets or Sets mensagens
        /// </summary>
        [DataMember(Name = "mensagens", EmitDefaultValue = false)]
        public List<NfseMensagemRetorno> mensagens { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class NfseAnaliseFiscal {\n");
            sb.Append("  status: ").Append(status).Append("\n");
            sb.Append("  codigo: ").Append(codigo).Append("\n");
            sb.Append("  motivo: ").Append(motivo).Append("\n");
            sb.Append("  data_hora: ").Append(data_hora).Append("\n");
            sb.Append("  mensagens: ").Append(mensagens).Append("\n");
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
            return this.Equals(input as NfseAnaliseFiscal);
        }

        /// <summary>
        /// Returns true if NfseAnaliseFiscal instances are equal
        /// </summary>
        /// <param name="input">Instance of NfseAnaliseFiscal to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(NfseAnaliseFiscal input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    this.status == input.status ||
                    this.status.Equals(input.status)
                ) && 
                (
                    this.codigo == input.codigo ||
                    this.codigo.Equals(input.codigo)
                ) && 
                (
                    this.motivo == input.motivo ||
                    (this.motivo != null &&
                    this.motivo.Equals(input.motivo))
                ) && 
                (
                    this.data_hora == input.data_hora ||
                    (this.data_hora != null &&
                    this.data_hora.Equals(input.data_hora))
                ) && 
                (
                    this.mensagens == input.mensagens ||
                    this.mensagens != null &&
                    input.mensagens != null &&
                    this.mensagens.SequenceEqual(input.mensagens)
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
                hashCode = (hashCode * 59) + this.status.GetHashCode();
                hashCode = (hashCode * 59) + this.codigo.GetHashCode();
                if (this.motivo != null)
                {
                    hashCode = (hashCode * 59) + this.motivo.GetHashCode();
                }
                if (this.data_hora != null)
                {
                    hashCode = (hashCode * 59) + this.data_hora.GetHashCode();
                }
                if (this.mensagens != null)
                {
                    hashCode = (hashCode * 59) + this.mensagens.GetHashCode();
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
