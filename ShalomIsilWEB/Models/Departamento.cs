using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShalomIsilWEB.Models
{
    [Table("departamento")]
    public class Departamento
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Display(Name = "IdDepartamento")]
        [Column("id_departamento")]
        public int id_departamento { get; set; }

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