using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShalomIsilWEB.Models
{
    [Table("paquete")]
    public class Paquete
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Display(Name = "IdPaquete")]
        [Column("id_paquete")]
        public int id_paquete { get; set; }

        [Display(Name = "Envio")]
        [Column("id_envio")]
        [Required]
        public int id_envio { get; set; }

        [Display(Name = "Categoria")]
        [Column("id_categoria")]
        [Required]
        public int id_categoria { get; set; }

        [Display(Name = "PesoKg")]
        [Column("peso_kg", TypeName = "decimal(8, 2)")]
        [Required]
        public decimal peso_kg { get; set; }

        [Display(Name = "EsFragil")]
        [Column("es_fragil")]
        [Required]
        public bool es_fragil { get; set; }

        [ForeignKey(nameof(id_envio))]
        public Envio? Envio { get; set; }

        [ForeignKey(nameof(id_categoria))]
        public CategoriaPaquete? CategoriaPaquete { get; set; }
    }
}