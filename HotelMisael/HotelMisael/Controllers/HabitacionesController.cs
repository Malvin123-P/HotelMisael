using HotelMisael.DTOs;
using HotelMisael.Entities;
using HotelMisael.Servicios.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HotelMisael.Controllers
{
    public class HabitacionesController : Controller
    {
        private readonly IHabitacionService _habitacionService;

        public HabitacionesController(IHabitacionService habitacionService)
        {
            _habitacionService = habitacionService;
        }

        // GET: Habitaciones
        public async Task<IActionResult> Index()
        {
            var habitaciones = await _habitacionService.ObtenerTodasHabitacionesAsync();
            ViewBag.TiposHabitacion = await ObtenerTiposHabitacion();
            ViewBag.Estados = ObtenerEstados();
            return View(habitaciones);
        }

        // GET: Habitaciones/Details/5
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var habitacion = await _habitacionService.ObtenerHabitacionPorIdAsync(id);
                return View(habitacion);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        // GET: Habitaciones/Create
        public IActionResult Create()
        {
            ViewBag.TiposHabitacion = ObtenerTiposHabitacionLista();
            ViewBag.Estados = ObtenerEstadosLista();
            return View();
        }

        // POST: Habitaciones/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(HabitacionCreateDto habitacionDto)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var habitacion = new Habitacion
                    {
                        NumeroHabitacion = habitacionDto.NumeroHabitacion,
                        TipoHabitacion = habitacionDto.TipoHabitacion,
                        Capacidad = habitacionDto.Capacidad,
                        PrecioPorNoche = habitacionDto.PrecioPorNoche,
                        Estado = habitacionDto.Estado,
                        Descripcion = habitacionDto.Descripcion
                    };

                    await _habitacionService.CrearHabitacionAsync(habitacion);
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }

            ViewBag.TiposHabitacion = ObtenerTiposHabitacionLista();
            ViewBag.Estados = ObtenerEstadosLista();
            return View(habitacionDto);
        }

        // GET: Habitaciones/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var habitacion = await _habitacionService.ObtenerHabitacionPorIdAsync(id);
                var habitacionDto = new HabitacionUpdateDto
                {
                    HabitacionId = habitacion.HabitacionId,
                    NumeroHabitacion = habitacion.NumeroHabitacion,
                    TipoHabitacion = habitacion.TipoHabitacion,
                    Capacidad = habitacion.Capacidad,
                    PrecioPorNoche = habitacion.PrecioPorNoche,
                    Estado = habitacion.Estado,
                    Descripcion = habitacion.Descripcion
                };

                ViewBag.TiposHabitacion = ObtenerTiposHabitacionLista();
                ViewBag.Estados = ObtenerEstadosLista();
                return View(habitacionDto);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        // POST: Habitaciones/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, HabitacionUpdateDto habitacionDto)
        {
            if (id != habitacionDto.HabitacionId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var habitacion = new Habitacion
                    {
                        HabitacionId = habitacionDto.HabitacionId,
                        NumeroHabitacion = habitacionDto.NumeroHabitacion,
                        TipoHabitacion = habitacionDto.TipoHabitacion,
                        Capacidad = habitacionDto.Capacidad,
                        PrecioPorNoche = habitacionDto.PrecioPorNoche,
                        Estado = habitacionDto.Estado,
                        Descripcion = habitacionDto.Descripcion
                    };

                    await _habitacionService.ActualizarHabitacionAsync(habitacion);
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }

            ViewBag.TiposHabitacion = ObtenerTiposHabitacionLista();
            ViewBag.Estados = ObtenerEstadosLista();
            return View(habitacionDto);
        }

        // AJAX: Buscar habitaciones
        [HttpGet]
        public async Task<IActionResult> BuscarHabitaciones(string tipo, string estado)
        {
            IEnumerable<Habitacion> habitaciones;

            if (!string.IsNullOrEmpty(tipo) && !string.IsNullOrEmpty(estado))
            {
                var porTipo = await _habitacionService.ObtenerHabitacionesPorTipoAsync(tipo);
                habitaciones = porTipo.Where(h => h.Estado == estado);
            }
            else if (!string.IsNullOrEmpty(tipo))
            {
                habitaciones = await _habitacionService.ObtenerHabitacionesPorTipoAsync(tipo);
            }
            else if (!string.IsNullOrEmpty(estado))
            {
                habitaciones = await _habitacionService.ObtenerHabitacionesPorEstadoAsync(estado);
            }
            else
            {
                habitaciones = await _habitacionService.ObtenerTodasHabitacionesAsync();
            }

            return PartialView("_HabitacionesTable", habitaciones);
        }

        // AJAX: Cambiar estado
        [HttpPost]
        public async Task<IActionResult> CambiarEstado(int id, string estado)
        {
            try
            {
                await _habitacionService.CambiarEstadoHabitacionAsync(id, estado);
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // Partial View para la tabla de habitaciones
        public IActionResult _HabitacionesTable(IEnumerable<Habitacion> habitaciones)
        {
            return PartialView(habitaciones);
        }

        // Métodos auxiliares
        private async Task<List<string>> ObtenerTiposHabitacion()
        {
            var habitaciones = await _habitacionService.ObtenerTodasHabitacionesAsync();
            return habitaciones.Select(h => h.TipoHabitacion).Distinct().ToList();
        }

        private List<SelectListItem> ObtenerTiposHabitacionLista()
        {
            return new List<SelectListItem>
            {
                new SelectListItem { Value = "Individual", Text = "Individual" },
                new SelectListItem { Value = "Doble", Text = "Doble" },
                new SelectListItem { Value = "Suite", Text = "Suite" },
                new SelectListItem { Value = "Familiar", Text = "Familiar" },
                new SelectListItem { Value = "Presidencial", Text = "Presidencial" }
            };
        }

        private List<string> ObtenerEstados()
        {
            return new List<string> { "Disponible", "Ocupada", "Mantenimiento" };
        }

        private List<SelectListItem> ObtenerEstadosLista()
        {
            return new List<SelectListItem>
            {
                new SelectListItem { Value = "Disponible", Text = "Disponible" },
                new SelectListItem { Value = "Ocupada", Text = "Ocupada" },
                new SelectListItem { Value = "Mantenimiento", Text = "Mantenimiento" }
            };
        }
    }
}
