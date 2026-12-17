using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShalomIsilWEB.Models
{
    [Table("estado_trazabilidad")]
    public class EstadoTrazabilidad
    {
        [Key]
        [Column("id_estado")]
        public int id_estado { get; set; }

        [Required(ErrorMessage = "El código es obligatorio.")]
        [StringLength(30, ErrorMessage = "Máximo 30 caracteres.")]
        [Column("codigo")]
        public string codigo { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre visible es obligatorio.")]
        [StringLength(80, ErrorMessage = "Máximo 80 caracteres.")]
        [Column("nombre_visible")]
        public string nombre_visible { get; set; } = string.Empty;

        [StringLength(250, ErrorMessage = "Máximo 250 caracteres.")]
        [Column("descripcion_defecto")]
        public string? descripcion_defecto { get; set; }

        [Required(ErrorMessage = "El ícono es obligatorio.")]
        [StringLength(50, ErrorMessage = "Máximo 50 caracteres.")]
        [Column("icono")]
        public string icono { get; set; } = "bi-clock";

        [Column("estado")]
        public bool estado { get; set; } = true;
    }
}