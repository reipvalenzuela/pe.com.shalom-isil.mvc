using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShalomIsilWEB.Models
{
    [Table("distrito")]
    public class Distrito
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Display(Name = "IdDistrito")]
        [Column("id_distrito")]
        public int id_distrito { get; set; }

        [Display(Name = "Provincia")]
        [Column("id_provincia")]
        [Required]
        public int id_provincia { get; set; }

        [Display(Name = "Descripcion")]
        [Column("descripcion")]
        [StringLength(30)]
        [Required]
        public string? descripcion { get; set; }

        [Display(Name = "Estado")]
        [Column("estado")]
        [Required]
        public bool estado { get; set; }

        [ForeignKey(nameof(id_provincia))]
        public Provincia? Provincia { get; set; }
    }
}