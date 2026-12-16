using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShalomIsilWEB.Models
{
    [Table("log_auditoria")]
    public class LogAuditoria
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Display(Name = "IdLog")]
        [Column("id_log")]
        public int id_log { get; set; }

        [Display(Name = "Empleado")]
        [Column("id_empleado")]
        public int? id_empleado { get; set; }

        [Display(Name = "Cliente")]
        [Column("id_cliente")]
        public int? id_cliente { get; set; }

        [Display(Name = "Accion")]
        [Column("accion")]
        [StringLength(50)]
        [Required]
        public string? accion { get; set; }

        [Display(Name = "TablaAfectada")]
        [Column("tabla_afectada")]
        [StringLength(50)]
        [Required]
        public string? tabla_afectada { get; set; }

        [Display(Name = "IdRegistroAfectado")]
        [Column("id_registro_afectado")]
        [Required]
        public int id_registro_afectado { get; set; }

        [Display(Name = "Detalle")]
        [Column("detalle")]
        [StringLength(500)]
        public string? detalle { get; set; }

        [Display(Name = "IpOrigen")]
        [Column("ip_origen")]
        [StringLength(45)]
        public string? ip_origen { get; set; }

        [Display(Name = "FechaHora")]
        [Column("fecha_hora")]
        public DateTime? fecha_hora { get; set; }

        [ForeignKey(nameof(id_empleado))]
        public Empleado? Empleado { get; set; }

        [ForeignKey(nameof(id_cliente))]
        public Cliente? Cliente { get; set; }
    }
}