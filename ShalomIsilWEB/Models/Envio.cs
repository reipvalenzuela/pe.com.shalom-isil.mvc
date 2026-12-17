using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShalomIsilWEB.Models
{
    [Table("envio")]
    public class Envio
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Display(Name = "IdEnvio")]
        [Column("id_envio")]
        public int id_envio { get; set; }

        [Display(Name = "Codigo")]
        [Column("codigo")]
        [StringLength(25)]
        [Required]
        public string? codigo { get; set; }

        [Display(Name = "Remitente")]
        [Column("id_remitente")]
        [Required]
        public int id_remitente { get; set; }

        [Display(Name = "Destinatario")]
        [Column("id_destinatario")]
        [Required]
        public int id_destinatario { get; set; }

        [Display(Name = "AgenciaOrigen")]
        [Column("id_agencia_origen")]
        [Required]
        public int id_agencia_origen { get; set; }

        [Display(Name = "AgenciaDestino")]
        [Column("id_agencia_destino")]
        [Required]
        public int id_agencia_destino { get; set; }

        [Display(Name = "EmpleadoRegistro")]
        [Column("id_empleado_registro")]
        [Required]
        public int id_empleado_registro { get; set; }

        [Display(Name = "Estado")]
        [Column("estado")]
        [StringLength(25)]
        public string? estado { get; set; }

        [Display(Name = "FechaRegistro")]
        [Column("fecha_registro")]
        public DateTime? fecha_registro { get; set; }

        [Display(Name = "Observaciones")]
        [Column("observaciones")]
        [StringLength(500)]
        public string? observaciones { get; set; }

        [Display(Name = "TipoComprobante")]
        [Column("tipo_comprobante")]
        [StringLength(15)]
        public string? tipo_comprobante { get; set; }

        [Display(Name = "TotalPagado")]
        [Column("total_pagado", TypeName = "decimal(10, 2)")]
        [Required]
        public decimal total_pagado { get; set; }

        [Display(Name = "MetodoPago")]
        [Column("metodo_pago")]
        [StringLength(20)]
        public string? metodo_pago { get; set; }

        [Display(Name = "DniReceptor")]
        [Column("dni_receptor")]
        [StringLength(15)]
        public string? dni_receptor { get; set; }

        [Display(Name = "NombreReceptor")]
        [Column("nombre_receptor")]
        [StringLength(150)]
        public string? nombre_receptor { get; set; }

        [Display(Name = "FechaEntrega")]
        [Column("fecha_entrega")]
        public DateTime? fecha_entrega { get; set; }

        [ForeignKey(nameof(id_remitente))]
        public Cliente? Remitente { get; set; }

        [ForeignKey(nameof(id_destinatario))]
        public Cliente? Destinatario { get; set; }

        [ForeignKey(nameof(id_agencia_origen))]
        public Agencia? AgenciaOrigen { get; set; }

        [ForeignKey(nameof(id_agencia_destino))]
        public Agencia? AgenciaDestino { get; set; }

        [ForeignKey(nameof(id_empleado_registro))]
        public Empleado? EmpleadoRegistro { get; set; }
    }
}