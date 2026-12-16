using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShalomIsilWEB.Models
{
    [Table("agencia")]
    public class Agencia
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Display(Name = "IdAgencia")]
        [Column("id_agencia")]
        public int id_agencia { get; set; }

        [Display(Name = "CodigoAgencia")]
        [Column("codigo_agencia")]
        [StringLength(20)]
        [Required]
        public string? codigo_agencia { get; set; }

        [Display(Name = "Nombre")]
        [Column("nombre")]
        [StringLength(100)]
        [Required]
        public string? nombre { get; set; }

        [Display(Name = "Direccion")]
        [Column("direccion")]
        [StringLength(200)]
        [Required]
        public string? direccion { get; set; }

        [Display(Name = "Telefono")]
        [Column("telefono")]
        [StringLength(20)]
        public string? telefono { get; set; }

        [Display(Name = "Departamento")]
        [Column("id_departamento")]
        [Required]
        public int id_departamento { get; set; }

        [Display(Name = "Provincia")]
        [Column("id_provincia")]
        [Required]
        public int id_provincia { get; set; }

        [Display(Name = "Distrito")]
        [Column("id_distrito")]
        [Required]
        public int id_distrito { get; set; }

        [Display(Name = "Estado")]
        [Column("estado")]
        [Required]
        public bool estado { get; set; }

        [ForeignKey(nameof(id_departamento))]
        public Departamento? Departamento { get; set; }

        [ForeignKey(nameof(id_provincia))]
        public Provincia? Provincia { get; set; }

        [ForeignKey(nameof(id_distrito))]
        public Distrito? Distrito { get; set; }
    }
}