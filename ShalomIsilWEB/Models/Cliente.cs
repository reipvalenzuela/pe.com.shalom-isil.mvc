using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShalomIsilWEB.Models
{
    [Table("cliente")]
    public class Cliente
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Display(Name = "IdCliente")]
        [Column("id_cliente")]
        public int id_cliente { get; set; }

        [Display(Name = "TipoDocumento")]
        [Column("id_tipo_documento")]
        [Required]
        public int id_tipo_documento { get; set; }

        [Display(Name = "NumeroDocumento")]
        [Column("numero_documento")]
        [StringLength(15)]
        [Required]
        public string? numero_documento { get; set; }

        [Display(Name = "Sexo")]
        [Column("id_sexo")]
        public int? id_sexo { get; set; }

        [Display(Name = "NombresRazonSocial")]
        [Column("nombres_razon_social")]
        [StringLength(150)]
        [Required]
        public string? nombres_razon_social { get; set; }

        [Display(Name = "Telefono")]
        [Column("telefono")]
        [StringLength(20)]
        public string? telefono { get; set; }

        [Display(Name = "Correo")]
        [Column("correo")]
        [StringLength(100)]
        public string? correo { get; set; }

        [Display(Name = "Direccion")]
        [Column("direccion")]
        [StringLength(200)]
        public string? direccion { get; set; }

        [Display(Name = "Departamento")]
        [Column("id_departamento")]
        public int? id_departamento { get; set; }

        [Display(Name = "Provincia")]
        [Column("id_provincia")]
        public int? id_provincia { get; set; }

        [Display(Name = "Distrito")]
        [Column("id_distrito")]
        public int? id_distrito { get; set; }

        [Display(Name = "PasswordHash")]
        [Column("password_hash")]
        [StringLength(255)]
        public string? password_hash { get; set; }

        [Display(Name = "CreatedAt")]
        [Column("created_at")]
        public DateTime? created_at { get; set; }

        [Display(Name = "Estado")]
        [Column("estado")]
        [Required]
        public bool estado { get; set; }

        [ForeignKey(nameof(id_tipo_documento))]
        public TipoDocumento? TipoDocumento { get; set; }

        [ForeignKey(nameof(id_sexo))]
        public Sexo? Sexo { get; set; }

        [ForeignKey(nameof(id_departamento))]
        public Departamento? Departamento { get; set; }

        [ForeignKey(nameof(id_provincia))]
        public Provincia? Provincia { get; set; }

        [ForeignKey(nameof(id_distrito))]
        public Distrito? Distrito { get; set; }
    }
}