namespace AlquilerVehiculos.Models
{
    public class Alquiler
    {
        public int AlquilerId { get; set; }
        public int VehiculoId { get; set; }
        public int ClienteId { get; set; }
        public DateTime FechaAlquiler { get; set; }
        public DateTime? FechaDevolucion { get; set; }

        // Relaciones
        public Vehiculo Vehiculo { get; set; }
        public Cliente Cliente { get; set; }
    }
}

