using DSW1_T2_Misarayme_Medrano_Darwin.Models;

namespace DSW1_T2_Misarayme_Medrano_Darwin.Repositorio
{
    public interface IVehiculoRepositorio
    {
        IEnumerable<Vehiculo> ListarVehiculos();
        IEnumerable<Vehiculo> BuscarVehiculos(string marca, string modelo);
        Vehiculo? ObtenerPorId(int id);
        bool RegistrarVehiculo(Vehiculo vehiculo);
        bool ActualizarVehiculo(Vehiculo vehiculo);
        bool EliminarVehiculo(int id);
    }
}