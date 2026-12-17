using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShalomIsilWEB.Models
{
    [Table("provincia")]
    public class Provincia
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Display(Name = "IdProvincia")]
        [Column("id_provincia")]
        public int id_provincia { get; set; }

        [Display(Name = "Departamento")]
        [Column("id_departamento")]
        [Required]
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

        [ForeignKey(nameof(id_departamento))]
        public Departamento? Departamento { get; set; }
    }
}