using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShalomIsilWEB.Models
{
    [Table("tipo_documento")]
    public class TipoDocumento
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Display(Name = "IdTipoDocumento")]
        [Column("id_tipo_documento")]
        public int id_tipo_documento { get; set; }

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