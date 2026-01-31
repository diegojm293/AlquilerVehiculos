using Microsoft.EntityFrameworkCore;
using AlquilerVehiculos.Models;

namespace AlquilerVehiculos.Data
{
    public class AlquilerVehiculosContext : DbContext
    {
        public AlquilerVehiculosContext(DbContextOptions<AlquilerVehiculosContext> options)
            : base(options) { }

        public DbSet<Vehiculo> Vehiculos { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Alquiler> Alquileres { get; set; }
    }
}

