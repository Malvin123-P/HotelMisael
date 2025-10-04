using HotelMisael.Entities;
using Microsoft.EntityFrameworkCore;

namespace HotelMisael.Controllers
{
    public class HotelMisaelDbContext : DbContext
    {
        public HotelMisaelDbContext(DbContextOptions<HotelMisaelDbContext> options) : base(options)
        {
        }

        public DbSet<Habitacion> Habitaciones { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Reserva> Reservas { get; set; }
        public DbSet<Pago> Pagos { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Rol> Roles { get; set; }
        public DbSet<Permiso> Permisos { get; set; }
        public DbSet<Auditoria> Auditoria { get; set; }
        public DbSet<Servicio> Servicios { get; set; }
        public DbSet<Consumo> Consumos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}