using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShalomIsilWEB.Models
{
    [Table("devolucion")]
    public class Devolucion
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Display(Name = "IdDevolucion")]
        [Column("id_devolucion")]
        public int id_devolucion { get; set; }

        [Display(Name = "Envio")]
        [Column("id_envio")]
        [Required]
        public int id_envio { get; set; }

        [Display(Name = "AgenciaRetorno")]
        [Column("id_agencia_retorno")]
        [Required]
        public int id_agencia_retorno { get; set; }

        [Display(Name = "Motivo")]
        [Column("motivo")]
        [StringLength(30)]
        [Required]
        public string? motivo { get; set; }

        [Display(Name = "CostoRetorno")]
        [Column("costo_retorno", TypeName = "decimal(10, 2)")]
        public decimal? costo_retorno { get; set; }

        [Display(Name = "Estado")]
        [Column("estado")]
        [StringLength(25)]
        public string? estado { get; set; }

        [Display(Name = "FechaSolicitud")]
        [Column("fecha_solicitud")]
        public DateTime? fecha_solicitud { get; set; }

        [Display(Name = "FechaCierre")]
        [Column("fecha_cierre")]
        public DateTime? fecha_cierre { get; set; }

        [ForeignKey(nameof(id_envio))]
        public Envio? Envio { get; set; }

        [ForeignKey(nameof(id_agencia_retorno))]
        public Agencia? AgenciaRetorno { get; set; }
    }
}