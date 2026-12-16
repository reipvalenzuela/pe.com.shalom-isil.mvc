using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShalomIsilWEB.Models
{
    [Table("categoria_paquete")]
    public class CategoriaPaquete
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Display(Name = "IdCategoria")]
        [Column("id_categoria")]
        public int id_categoria { get; set; }

        [Display(Name = "Nombre")]
        [Column("nombre")]
        [StringLength(80)]
        [Required]
        public string? nombre { get; set; }

        [Display(Name = "Descripcion")]
        [Column("descripcion")]
        [StringLength(200)]
        public string? descripcion { get; set; }

        [Display(Name = "Estado")]
        [Column("estado")]
        [Required]
        public bool estado { get; set; }
    }
}