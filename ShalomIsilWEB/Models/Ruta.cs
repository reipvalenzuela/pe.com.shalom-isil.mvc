using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShalomIsilWEB.Models
{
    [Table("ruta")]
    public class Ruta
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Display(Name = "IdRuta")]
        [Column("id_ruta")]
        public int id_ruta { get; set; }

        [Display(Name = "AgenciaOrigen")]
        [Column("id_agencia_origen")]
        [Required]
        public int id_agencia_origen { get; set; }

        [Display(Name = "AgenciaDestino")]
        [Column("id_agencia_destino")]
        [Required]
        public int id_agencia_destino { get; set; }

        [Display(Name = "FechaSalida")]
        [Column("fecha_salida")]
        public DateTime? fecha_salida { get; set; }

        [Display(Name = "FechaLlegada")]
        [Column("fecha_llegada")]
        public DateTime? fecha_llegada { get; set; }

        [Display(Name = "Estado")]
        [Column("estado")]
        [StringLength(15)]
        public string? estado { get; set; }

        [ForeignKey(nameof(id_agencia_origen))]
        public Agencia? AgenciaOrigen { get; set; }

        [ForeignKey(nameof(id_agencia_destino))]
        public Agencia? AgenciaDestino { get; set; }
    }
}