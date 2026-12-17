using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShalomIsilWEB.Models
{
    [Table("historial_trazabilidad")]
    public class HistorialTrazabilidad
    {
        [Key]
        [Column("id_trazabilidad")]
        public int id_trazabilidad { get; set; }

        [Required(ErrorMessage = "El envío es obligatorio.")]
        [Column("id_envio")]
        public int id_envio { get; set; }

        [Required(ErrorMessage = "El estado de trazabilidad es obligatorio.")]
        [Column("id_estado")]
        public int id_estado { get; set; }

        [Required(ErrorMessage = "La agencia es obligatoria.")]
        [Column("id_agencia")]
        public int id_agencia { get; set; }

        [Column("id_empleado")]
        public int? id_empleado { get; set; }

        [Column("fecha_hora")]
        public DateTime? fecha_hora { get; set; }

        [StringLength(500, ErrorMessage = "Máximo 500 caracteres.")]
        [Column("comentario")]
        public string? comentario { get; set; }

        [ForeignKey(nameof(id_envio))]
        public Envio? Envio { get; set; }

        [ForeignKey(nameof(id_estado))]
        public EstadoTrazabilidad? EstadoTrazabilidad { get; set; }

        [ForeignKey(nameof(id_agencia))]
        public Agencia? Agencia { get; set; }

        [ForeignKey(nameof(id_empleado))]
        public Empleado? Empleado { get; set; }
    }
}