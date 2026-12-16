using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShalomIsilWEB.Models
{
    [Table("historial_trazabilidad")]
    public class HistorialTrazabilidad
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Display(Name = "IdTrazabilidad")]
        [Column("id_trazabilidad")]
        public int id_trazabilidad { get; set; }

        [Display(Name = "Envio")]
        [Column("id_envio")]
        [Required]
        public int id_envio { get; set; }

        [Display(Name = "Estado")]
        [Column("estado")]
        [StringLength(25)]
        [Required]
        public string? estado { get; set; }

        [Display(Name = "Agencia")]
        [Column("id_agencia")]
        [Required]
        public int id_agencia { get; set; }

        [Display(Name = "Empleado")]
        [Column("id_empleado")]
        [Required]
        public int id_empleado { get; set; }

        [Display(Name = "FechaHora")]
        [Column("fecha_hora")]
        public DateTime? fecha_hora { get; set; }

        [Display(Name = "Comentario")]
        [Column("comentario")]
        [StringLength(255)]
        public string? comentario { get; set; }

        [ForeignKey(nameof(id_envio))]
        public Envio? Envio { get; set; }

        [ForeignKey(nameof(id_agencia))]
        public Agencia? Agencia { get; set; }

        [ForeignKey(nameof(id_empleado))]
        public Empleado? Empleado { get; set; }
    }
}