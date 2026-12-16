using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShalomIsilWEB.Models
{
    [Table("empleado")]
    public class Empleado
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Display(Name = "IdEmpleado")]
        [Column("id_empleado")]
        public int id_empleado { get; set; }

        [Display(Name = "Agencia")]
        [Column("id_agencia")]
        [Required]
        public int id_agencia { get; set; }

        [Display(Name = "Rol")]
        [Column("id_rol")]
        [Required]
        public int id_rol { get; set; }

        [Display(Name = "TipoDocumento")]
        [Column("id_tipo_documento")]
        [Required]
        public int id_tipo_documento { get; set; }

        [Display(Name = "Sexo")]
        [Column("id_sexo")]
        public int? id_sexo { get; set; }

        [Display(Name = "NumeroDocumento")]
        [Column("numero_documento")]
        [StringLength(15)]
        [Required]
        public string? numero_documento { get; set; }

        [Display(Name = "Nombres")]
        [Column("nombres")]
        [StringLength(100)]
        [Required]
        public string? nombres { get; set; }

        [Display(Name = "Apellidos")]
        [Column("apellidos")]
        [StringLength(100)]
        [Required]
        public string? apellidos { get; set; }

        [Display(Name = "Usuario")]
        [Column("usuario")]
        [StringLength(50)]
        [Required]
        public string? usuario { get; set; }

        [Display(Name = "PasswordHash")]
        [Column("password_hash")]
        [StringLength(255)]
        [Required]
        public string? password_hash { get; set; }

        [Display(Name = "Estado")]
        [Column("estado")]
        [Required]
        public bool estado { get; set; }

        [Display(Name = "CreatedAt")]
        [Column("created_at")]
        public DateTime? created_at { get; set; }

        [ForeignKey(nameof(id_agencia))]
        public Agencia? Agencia { get; set; }

        [ForeignKey(nameof(id_rol))]
        public Rol? Rol { get; set; }

        [ForeignKey(nameof(id_tipo_documento))]
        public TipoDocumento? TipoDocumento { get; set; }

        [ForeignKey(nameof(id_sexo))]
        public Sexo? Sexo { get; set; }
    }
}