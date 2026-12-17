using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShalomIsilWEB.Models
{
    [Table("rol_pantalla")]
    public class RolPantalla
    {
        [Key]
        [Column("id_rol_pantalla")]
        public int id_rol_pantalla { get; set; }

        [Column("id_rol")]
        public int id_rol { get; set; }

        [Column("id_pantalla")]
        public int id_pantalla { get; set; }

        [Column("activo")]
        public bool activo { get; set; } = true;

        [ForeignKey(nameof(id_rol))]
        public Rol? Rol { get; set; }

        [ForeignKey(nameof(id_pantalla))]
        public Pantalla? Pantalla { get; set; }
    }
}