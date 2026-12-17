using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShalomIsilWEB.Models
{
    [Table("pantalla")]
    public class Pantalla
    {
        [Key]
        [Column("id_pantalla")]
        public int id_pantalla { get; set; }

        [Required, StringLength(50)]
        [Column("clave")]
        public string clave { get; set; } = string.Empty;

        [Required, StringLength(80)]
        [Column("nombre_visible")]
        public string nombre_visible { get; set; } = string.Empty;

        [Column("estado")]
        public bool estado { get; set; } = true;

    }
}