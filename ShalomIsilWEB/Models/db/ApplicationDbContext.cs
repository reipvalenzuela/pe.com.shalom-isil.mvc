using Microsoft.EntityFrameworkCore;

namespace ShalomIsilWEB.Models.db
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // Catálogos y tablas base
        public DbSet<Rol> rol { get; set; }
        public DbSet<Sexo> sexo { get; set; }
        public DbSet<TipoDocumento> tipo_documento { get; set; }
        public DbSet<CategoriaPaquete> categoria_paquete { get; set; }
        public DbSet<Departamento> departamento { get; set; }
        public DbSet<Provincia> provincia { get; set; }
        public DbSet<Distrito> distrito { get; set; }

        // Entidades principales
        public DbSet<Agencia> agencia { get; set; }
        public DbSet<Cliente> cliente { get; set; }
        public DbSet<Empleado> empleado { get; set; }
        public DbSet<Envio> envio { get; set; }
        public DbSet<Paquete> paquete { get; set; }
        public DbSet<Ruta> ruta { get; set; }
        public DbSet<DetalleRuta> detalle_ruta { get; set; }
        public DbSet<HistorialTrazabilidad> historial_trazabilidad { get; set; }
        public DbSet<Devolucion> devolucion { get; set; }
        public DbSet<LogAuditoria> log_auditoria { get; set; }
        public DbSet<EstadoTrazabilidad> estado_trazabilidad { get; set; }
        public DbSet<Pantalla> pantalla { get; set; }
        public DbSet<RolPantalla> rol_pantalla { get; set; }

        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    base.OnModelCreating(modelBuilder);

        //    // Evita ciclos o múltiples rutas de cascada en SQL Server
        //    foreach (var foreignKey in modelBuilder.Model.GetEntityTypes()
        //        .SelectMany(e => e.GetForeignKeys()))
        //    {
        //        foreignKey.DeleteBehavior = DeleteBehavior.Restrict;
        //    }

        //    // Mantiene el borrado en cascada de paquete cuando se elimina un envio, tal como en tu DDL
        //    modelBuilder.Entity<Paquete>()
        //        .HasOne(p => p.Envio)
        //        .WithMany()
        //        .HasForeignKey(p => p.id_envio)
        //        .OnDelete(DeleteBehavior.Cascade);
        //}
    }
}