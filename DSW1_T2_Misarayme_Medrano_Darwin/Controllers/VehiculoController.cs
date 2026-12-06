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

        // Método solicitado explícitamente en la Pregunta 1
        [NonAction]
        public IEnumerable<Vehiculo> ListarVehiculos()
        {
            return _repositorio.ListarVehiculos();
        }

        // PREGUNTA 1: Mostrar listado
        [HttpGet]
        public IActionResult Index()
        {
            var vehiculos = ListarVehiculos();
            return View(vehiculos);
        }

        // PREGUNTA 1: Registrar vehículo (GET)
        [HttpGet]
        public IActionResult Crear()
        {
            return View(new Vehiculo { Anio = DateTime.Now.Year, Estado = "Disponible" });
        }

        // PREGUNTA 1: Registrar vehículo (POST)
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

        // PREGUNTA 1: Actualizar vehículo (GET)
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

        // PREGUNTA 1: Actualizar vehículo (POST)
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



        // pregunta 1
         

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

       
     

        //pregunta 2
      

        [HttpGet]
        public IActionResult Buscar(string marca = "", string modelo = "")
        {
            ViewBag.MarcaBuscada = marca;
            ViewBag.ModeloBuscado = modelo;
            var resultados = _repositorio.BuscarVehiculos(marca, modelo);
            return View("Index", resultados);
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