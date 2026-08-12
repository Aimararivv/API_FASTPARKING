using FastParking.Models;
using Microsoft.EntityFrameworkCore;

namespace FastParking.Data
{
    public class FastParkingContext : DbContext
    {
        public FastParkingContext(DbContextOptions<FastParkingContext> options)
            : base(options)
        {
        }

        

        public DbSet<Rol> Roles { get; set; }

        public DbSet<Usuario> Usuarios { get; set; }

        public DbSet<Marca> Marcas { get; set; }

        public DbSet<TipoPlaca> TiposPlaca { get; set; }

        public DbSet<Vehiculo> Vehiculos { get; set; }

        public DbSet<Lote> Lotes { get; set; }

        public DbSet<Espacio> Espacios { get; set; }

        public DbSet<Tarifa> Tarifas { get; set; }

        public DbSet<Reserva> Reservas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

         

            modelBuilder.Entity<Rol>()
                .HasIndex(r => r.Nombre)
                .IsUnique();

          

            modelBuilder.Entity<Usuario>()
                .HasIndex(u => u.Correo)
                .IsUnique();

           

            modelBuilder.Entity<Vehiculo>()
                .HasIndex(v => v.Placas)
                .IsUnique();

            

            modelBuilder.Entity<Espacio>()
                .HasIndex(e => new
                {
                    e.IdLote,
                    e.Numero
                })
                .IsUnique();

            

            modelBuilder.Entity<Reserva>()
                .HasIndex(r => r.CodigoReserva)
                .IsUnique();
        }
    }
}