namespace AlquilerVehiculos.Models
{
    public class Vehiculo
    {
        public int VehiculoId { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public int Año { get; set; }
        public bool Disponible { get; set; }
    }
}

