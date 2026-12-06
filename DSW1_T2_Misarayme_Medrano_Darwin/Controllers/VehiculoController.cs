using DSW1_T2_Misarayme_Medrano_Darwin.Models;
using DSW1_T2_Misarayme_Medrano_Darwin.Repositorio;
using Microsoft.AspNetCore.Mvc;

namespace DSW1_T2_Misarayme_Medrano_Darwin.Controllers
{
    public class VehiculoController : Controller
    {
        private readonly IVehiculoRepositorio _repositorio;

        public VehiculoController(IVehiculoRepositorio repositorio)
        {
            _repositorio = repositorio;
        }

        
        [NonAction]
        public IEnumerable<Vehiculo> ListarVehiculos()
        {
            return _repositorio.ListarVehiculos();
        }

        //  Muestra listado 
        [HttpGet]
        public IActionResult Index(string? marca, string? modelo, int pagina = 1)
        {
            const int tamanoPagina = 3;
            if (pagina < 1) pagina = 1;

            bool hayFiltro = !string.IsNullOrWhiteSpace(marca) || !string.IsNullOrWhiteSpace(modelo);

            var listaCompleta = hayFiltro
                ? _repositorio.BuscarVehiculos(marca ?? string.Empty, modelo ?? string.Empty).ToList()
                : ListarVehiculos().ToList();

            int totalRegistros = listaCompleta.Count;
            int totalPaginas = Math.Max(1, (int)Math.Ceiling((double)totalRegistros / tamanoPagina));
            if (pagina > totalPaginas) pagina = totalPaginas;

            var vehiculosPagina = listaCompleta
                .Skip((pagina - 1) * tamanoPagina)
                .Take(tamanoPagina)
                .ToList();

            ViewBag.MarcaBuscada = marca ?? string.Empty;
            ViewBag.ModeloBuscado = modelo ?? string.Empty;

            var modeloVista = new VehiculoPaginado
            {
                Vehiculos = vehiculosPagina,
                PaginaActual = pagina,
                TotalPaginas = totalPaginas,
                TotalRegistros = totalRegistros,
                Marca = marca,
                Modelo = modelo
            };

            return View(modeloVista);
        }

        //  Registrar vehículo (GET)
        [HttpGet]
        public IActionResult Crear()
        {
            return View(new Vehiculo { Anio = DateTime.Now.Year, Estado = "Disponible" });
        }

        // Registrar vehículo (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Crear(Vehiculo vehiculo)
        {
            if (!ModelState.IsValid)
            {
                return View(vehiculo);
            }

            _repositorio.RegistrarVehiculo(vehiculo);
            TempData["MensajeExito"] = $"Vehículo con placa {vehiculo.Placa.ToUpper()} registrado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        // Actualizar vehículo (GET)
        [HttpGet]
        public IActionResult Editar(int id)
        {
            var vehiculo = _repositorio.ObtenerPorId(id);
            if (vehiculo == null)
            {
                TempData["MensajeError"] = "El vehículo solicitado no existe.";
                return RedirectToAction(nameof(Index));
            }
            return View(vehiculo);
        }

        //  Actualiza vehículo (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Editar(Vehiculo vehiculo)
        {
            if (!ModelState.IsValid)
            {
                return View(vehiculo);
            }

            _repositorio.ActualizarVehiculo(vehiculo);
            TempData["MensajeExito"] = $"Vehículo con placa {vehiculo.Placa.ToUpper()} actualizado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        // Elimina vehículo
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Eliminar(int id)
        {
            var vehiculo = _repositorio.ObtenerPorId(id);
            if (vehiculo == null)
            {
                TempData["MensajeError"] = "No se encontró el vehículo a eliminar.";
                return RedirectToAction(nameof(Index));
            }

            _repositorio.EliminarVehiculo(id);
            TempData["MensajeExito"] = $"Vehículo con placa {vehiculo.Placa} eliminado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        // para el listado paginado
        [HttpGet]
        public IActionResult Buscar(string marca = "", string modelo = "", int pagina = 1)
        {
            return RedirectToAction(nameof(Index), new { marca, modelo, pagina });
        }

        [HttpGet]
        public IActionResult Detalle(int id)
        {
            var vehiculo = _repositorio.ObtenerPorId(id);
            if (vehiculo == null)
            {
                TempData["MensajeError"] = "El vehículo consultado no existe.";
                return RedirectToAction(nameof(Index));
            }
            return View(vehiculo);
        }

        [HttpPost]
        public IActionResult Reservar(int id)
        {
            var vehiculo = _repositorio.ObtenerPorId(id);
            if (vehiculo == null)
            {
                TempData["MensajeError"] = "El vehículo no existe.";
                return RedirectToAction(nameof(Index));
            }

            if (!string.Equals(vehiculo.Estado, "Disponible", StringComparison.OrdinalIgnoreCase))
            {
                TempData["MensajeError"] = $"No se puede reservar el vehículo {vehiculo.Placa} porque su estado actual es '{vehiculo.Estado}'.";
                return RedirectToAction(nameof(Index));
            }

            vehiculo.Estado = "Reservado";
            _repositorio.ActualizarVehiculo(vehiculo);

            TempData["MensajeExito"] = $"Reserva confirmada: el vehículo {vehiculo.Marca} {vehiculo.Modelo} ({vehiculo.Placa}) pasó a estado Reservado.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult FinalizarReserva(int id)
        {
            var vehiculo = _repositorio.ObtenerPorId(id);
            if (vehiculo == null)
            {
                TempData["MensajeError"] = "El vehículo no existe.";
                return RedirectToAction(nameof(Index));
            }

            if (!string.Equals(vehiculo.Estado, "Reservado", StringComparison.OrdinalIgnoreCase))
            {
                TempData["MensajeError"] = $"El vehículo {vehiculo.Placa} no se encuentra reservado actualmente.";
                return RedirectToAction(nameof(Index));
            }

            vehiculo.Estado = "Disponible";
            _repositorio.ActualizarVehiculo(vehiculo);

            TempData["MensajeExito"] = $"Reserva finalizada: el vehículo {vehiculo.Marca} {vehiculo.Modelo} ({vehiculo.Placa}) vuelve a estar Disponible.";
            return RedirectToAction(nameof(Index));
        }
    }
}