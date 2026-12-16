using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShalomIsilWEB.Models
{
    [Table("detalle_ruta")]
    public class DetalleRuta
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Display(Name = "IdDetalle")]
        [Column("id_detalle")]
        public int id_detalle { get; set; }

        [Display(Name = "Ruta")]
        [Column("id_ruta")]
        [Required]
        public int id_ruta { get; set; }

        [Display(Name = "Paquete")]
        [Column("id_paquete")]
        [Required]
        public int id_paquete { get; set; }

        [ForeignKey(nameof(id_ruta))]
        public Ruta? Ruta { get; set; }

        [ForeignKey(nameof(id_paquete))]
        public Paquete? Paquete { get; set; }
    }
}