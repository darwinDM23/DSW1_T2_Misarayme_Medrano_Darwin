namespace DSW1_T2_Misarayme_Medrano_Darwin.Models
{
    public class VehiculoPaginado
    {
        public List<Vehiculo> Vehiculos { get; set; } = new();
        public int PaginaActual { get; set; } = 1;
        public int TotalPaginas { get; set; } = 1;
        public int TotalRegistros { get; set; } = 0;
        public string? Marca { get; set; }
        public string? Modelo { get; set; }
    }
}