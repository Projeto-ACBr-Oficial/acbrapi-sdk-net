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
    /// Evento registrado no Sistema Nacional NFS-e para a nota.
    /// </summary>
    [DataContract(Name = "NfseEvento")]
    public partial class NfseEvento : IEquatable<NfseEvento>, IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NfseEvento" /> class.
        /// </summary>
        /// <param name="tipoEvento">Código do tipo de evento. Exemplos:  * &#x60;101101&#x60; - Cancelamento de NFS-e  * &#x60;101103&#x60; - Solicitação de análise fiscal para cancelamento de NFS-e  * &#x60;105102&#x60; - Cancelamento de NFS-e por substituição  * &#x60;105104&#x60; - Cancelamento de NFS-e deferido por análise fiscal  * &#x60;105105&#x60; - Cancelamento de NFS-e indeferido por análise fiscal  * &#x60;305101&#x60; - Cancelamento de NFS-e por ofício.</param>
        /// <param name="descricao">Descrição do tipo de evento..</param>
        /// <param name="numeroPedido">Número do pedido de registro do evento..</param>
        /// <param name="dataHora">Data e hora do registro do evento no Sistema Nacional NFS-e..</param>
        /// <param name="autorCpfCnpj">CNPJ ou CPF do autor do evento. Vazio quando o evento é registrado  pelo Fisco sem identificação de CNPJ ou CPF..</param>
        /// <param name="xml">XML do evento..</param>
        public NfseEvento(string tipoEvento = default(string), string descricao = default(string), int? numeroPedido = default(int?), DateTime? dataHora = default(DateTime?), string autorCpfCnpj = default(string), string xml = default(string))
        {
            this.tipo_evento = tipoEvento;
            this.descricao = descricao;
            this.numero_pedido = numeroPedido;
            this.data_hora = dataHora;
            this.autor_cpf_cnpj = autorCpfCnpj;
            this.xml = xml;
        }

        /// <summary>
        /// Código do tipo de evento. Exemplos:  * &#x60;101101&#x60; - Cancelamento de NFS-e  * &#x60;101103&#x60; - Solicitação de análise fiscal para cancelamento de NFS-e  * &#x60;105102&#x60; - Cancelamento de NFS-e por substituição  * &#x60;105104&#x60; - Cancelamento de NFS-e deferido por análise fiscal  * &#x60;105105&#x60; - Cancelamento de NFS-e indeferido por análise fiscal  * &#x60;305101&#x60; - Cancelamento de NFS-e por ofício
        /// </summary>
        /// <value>Código do tipo de evento. Exemplos:  * &#x60;101101&#x60; - Cancelamento de NFS-e  * &#x60;101103&#x60; - Solicitação de análise fiscal para cancelamento de NFS-e  * &#x60;105102&#x60; - Cancelamento de NFS-e por substituição  * &#x60;105104&#x60; - Cancelamento de NFS-e deferido por análise fiscal  * &#x60;105105&#x60; - Cancelamento de NFS-e indeferido por análise fiscal  * &#x60;305101&#x60; - Cancelamento de NFS-e por ofício</value>
        [DataMember(Name = "tipo_evento", EmitDefaultValue = false)]
        public string tipo_evento { get; set; }

        /// <summary>
        /// Descrição do tipo de evento.
        /// </summary>
        /// <value>Descrição do tipo de evento.</value>
        [DataMember(Name = "descricao", EmitDefaultValue = false)]
        public string descricao { get; set; }

        /// <summary>
        /// Número do pedido de registro do evento.
        /// </summary>
        /// <value>Número do pedido de registro do evento.</value>
        [DataMember(Name = "numero_pedido", EmitDefaultValue = true)]
        public int? numero_pedido { get; set; }

        /// <summary>
        /// Data e hora do registro do evento no Sistema Nacional NFS-e.
        /// </summary>
        /// <value>Data e hora do registro do evento no Sistema Nacional NFS-e.</value>
        [DataMember(Name = "data_hora", EmitDefaultValue = true)]
        public DateTime? data_hora { get; set; }

        /// <summary>
        /// CNPJ ou CPF do autor do evento. Vazio quando o evento é registrado  pelo Fisco sem identificação de CNPJ ou CPF.
        /// </summary>
        /// <value>CNPJ ou CPF do autor do evento. Vazio quando o evento é registrado  pelo Fisco sem identificação de CNPJ ou CPF.</value>
        [DataMember(Name = "autor_cpf_cnpj", EmitDefaultValue = false)]
        public string autor_cpf_cnpj { get; set; }

        /// <summary>
        /// XML do evento.
        /// </summary>
        /// <value>XML do evento.</value>
        [DataMember(Name = "xml", EmitDefaultValue = false)]
        public string xml { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class NfseEvento {\n");
            sb.Append("  tipo_evento: ").Append(tipo_evento).Append("\n");
            sb.Append("  descricao: ").Append(descricao).Append("\n");
            sb.Append("  numero_pedido: ").Append(numero_pedido).Append("\n");
            sb.Append("  data_hora: ").Append(data_hora).Append("\n");
            sb.Append("  autor_cpf_cnpj: ").Append(autor_cpf_cnpj).Append("\n");
            sb.Append("  xml: ").Append(xml).Append("\n");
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
            return this.Equals(input as NfseEvento);
        }

        /// <summary>
        /// Returns true if NfseEvento instances are equal
        /// </summary>
        /// <param name="input">Instance of NfseEvento to be compared</param>
        /// <returns>Boolean</returns>
        public bool Equals(NfseEvento input)
        {
            if (input == null)
            {
                return false;
            }
            return 
                (
                    this.tipo_evento == input.tipo_evento ||
                    (this.tipo_evento != null &&
                    this.tipo_evento.Equals(input.tipo_evento))
                ) && 
                (
                    this.descricao == input.descricao ||
                    (this.descricao != null &&
                    this.descricao.Equals(input.descricao))
                ) && 
                (
                    this.numero_pedido == input.numero_pedido ||
                    (this.numero_pedido != null &&
                    this.numero_pedido.Equals(input.numero_pedido))
                ) && 
                (
                    this.data_hora == input.data_hora ||
                    (this.data_hora != null &&
                    this.data_hora.Equals(input.data_hora))
                ) && 
                (
                    this.autor_cpf_cnpj == input.autor_cpf_cnpj ||
                    (this.autor_cpf_cnpj != null &&
                    this.autor_cpf_cnpj.Equals(input.autor_cpf_cnpj))
                ) && 
                (
                    this.xml == input.xml ||
                    (this.xml != null &&
                    this.xml.Equals(input.xml))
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
                if (this.tipo_evento != null)
                {
                    hashCode = (hashCode * 59) + this.tipo_evento.GetHashCode();
                }
                if (this.descricao != null)
                {
                    hashCode = (hashCode * 59) + this.descricao.GetHashCode();
                }
                if (this.numero_pedido != null)
                {
                    hashCode = (hashCode * 59) + this.numero_pedido.GetHashCode();
                }
                if (this.data_hora != null)
                {
                    hashCode = (hashCode * 59) + this.data_hora.GetHashCode();
                }
                if (this.autor_cpf_cnpj != null)
                {
                    hashCode = (hashCode * 59) + this.autor_cpf_cnpj.GetHashCode();
                }
                if (this.xml != null)
                {
                    hashCode = (hashCode * 59) + this.xml.GetHashCode();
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
