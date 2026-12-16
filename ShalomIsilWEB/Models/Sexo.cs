using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShalomIsilWEB.Models
{
    [Table("sexo")]
    public class Sexo
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Display(Name = "IdSexo")]
        [Column("id_sexo")]
        public int id_sexo { get; set; }

        [Display(Name = "Descripcion")]
        [Column("descripcion")]
        [StringLength(30)]
        [Required]
        public string? descripcion { get; set; }

        [Display(Name = "Estado")]
        [Column("estado")]
        [Required]
        public bool estado { get; set; }
    }
}