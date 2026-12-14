using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShalomIsilWEB.Models
{

    [Table("rol")]
    public class Rol
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Display(Name = "IdRol")]
        [Column("id_rol")]
        public int id_rol { get; set; }

        [Display(Name = "Descripcion")]
        [Column("descripcion")]
        [StringLength(50)]
        [Required]
        public string? descripcion { get; set; }

        [Display(Name = "Estado")]
        [Column("estado")]
        [Required]
        public bool estado { get; set; }
    }
}
