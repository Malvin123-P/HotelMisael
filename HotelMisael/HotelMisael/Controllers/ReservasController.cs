using HotelMisael.DTOs;
using HotelMisael.Entities;
using HotelMisael.Interfaces;
using HotelMisael.Servicios.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HotelMisael.Controllers
{
    public class ReservasController : Controller
    {
        private readonly IReservaService _reservaService;
        private readonly IClienteService _clienteService;
        private readonly IHabitacionService _habitacionService;

        public ReservasController(IReservaService reservaService,
                                IClienteService clienteService,
                                IHabitacionService habitacionService)
        {
            _reservaService = reservaService;
            _clienteService = clienteService;
            _habitacionService = habitacionService;
        }

        // GET: Reservas
        public async Task<IActionResult> Index()
        {
            var reservas = await _reservaService.ObtenerTodasReservasAsync();
            var estadisticas = await ObtenerEstadisticas();
            ViewBag.Estadisticas = estadisticas;
            ViewBag.EstadosReserva = ObtenerEstadosReserva();
            return View(reservas);
        }

        // GET: Reservas/Details/5
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var reserva = await _reservaService.ObtenerReservaPorIdAsync(id);
                return View(reserva);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        // GET: Reservas/Create
        public async Task<IActionResult> Create()
        {
            await CargarViewBags();
            return View();
        }

        // POST: Reservas/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ReservaCreateDto reservaDto)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var reserva = new Reserva
                    {
                        ClienteId = reservaDto.ClienteId,
                        HabitacionId = reservaDto.HabitacionId,
                        FechaInicio = reservaDto.FechaInicio,
                        FechaFin = reservaDto.FechaFin,
                        EstadoReserva = reservaDto.EstadoReserva,
                        UsuarioCreacion = User.Identity?.Name ?? "Sistema"
                    };

                    await _reservaService.CrearReservaAsync(reserva);
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }

            await CargarViewBags();
            return View(reservaDto);
        }

        // GET: Reservas/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var reserva = await _reservaService.ObtenerReservaPorIdAsync(id);
                var reservaDto = new ReservaUpdateDto
                {
                    ReservaId = reserva.ReservaId,
                    ClienteId = reserva.ClienteId,
                    HabitacionId = reserva.HabitacionId,
                    FechaInicio = reserva.FechaInicio,
                    FechaFin = reserva.FechaFin,
                    EstadoReserva = reserva.EstadoReserva,
                    UsuarioCreacion = reserva.UsuarioCreacion
                };

                await CargarViewBags();
                return View(reservaDto);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        // POST: Reservas/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ReservaUpdateDto reservaDto)
        {
            if (id != reservaDto.ReservaId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var reserva = new Reserva
                    {
                        ReservaId = reservaDto.ReservaId,
                        ClienteId = reservaDto.ClienteId,
                        HabitacionId = reservaDto.HabitacionId,
                        FechaInicio = reservaDto.FechaInicio,
                        FechaFin = reservaDto.FechaFin,
                        EstadoReserva = reservaDto.EstadoReserva,
                        UsuarioCreacion = reservaDto.UsuarioCreacion
                    };

                    await _reservaService.ActualizarReservaAsync(reserva);
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }

            await CargarViewBags();
            return View(reservaDto);
        }

        // AJAX: Buscar reservas
        [HttpGet]
        public async Task<IActionResult> BuscarReservas(DateTime? fechaInicio, DateTime? fechaFin, string estado)
        {
            IEnumerable<Reserva> reservas;

            if (fechaInicio.HasValue && fechaFin.HasValue)
            {
                reservas = await _reservaService.ObtenerReservasPorRangoFechasAsync(fechaInicio.Value, fechaFin.Value);
            }
            else if (!string.IsNullOrEmpty(estado))
            {
                reservas = await _reservaService.ObtenerReservasPorEstadoAsync(estado);
            }
            else
            {
                reservas = await _reservaService.ObtenerTodasReservasAsync();
            }

            return PartialView("_ReservasTable", reservas);
        }

        // AJAX: Verificar disponibilidad
        [HttpPost]
        public async Task<IActionResult> VerificarDisponibilidad(int habitacionId, DateTime fechaInicio, DateTime fechaFin)
        {
            try
            {
                var disponible = await _reservaService.HabitacionDisponibleAsync(habitacionId, fechaInicio, fechaFin);
                var total = await _reservaService.CalcularTotalReservaAsync(habitacionId, fechaInicio, fechaFin);

                return Json(new
                {
                    disponible = disponible,
                    total = total,
                    mensaje = disponible ? "Habitación disponible" : "Habitación no disponible para las fechas seleccionadas"
                });
            }
            catch (Exception ex)
            {
                return Json(new { disponible = false, mensaje = ex.Message });
            }
        }

        // AJAX: Obtener habitaciones disponibles
        [HttpGet]
        public async Task<IActionResult> ObtenerHabitacionesDisponibles(DateTime fechaInicio, DateTime fechaFin)
        {
            try
            {
                var habitaciones = await _habitacionService.ObtenerHabitacionesDisponiblesAsync();
                var resultado = new List<DisponibilidadHabitacionDto>();

                foreach (var habitacion in habitaciones)
                {
                    var disponible = await _reservaService.HabitacionDisponibleAsync(habitacion.HabitacionId, fechaInicio, fechaFin);
                    var total = await _reservaService.CalcularTotalReservaAsync(habitacion.HabitacionId, fechaInicio, fechaFin);

                    resultado.Add(new DisponibilidadHabitacionDto
                    {
                        HabitacionId = habitacion.HabitacionId,
                        NumeroHabitacion = habitacion.NumeroHabitacion,
                        TipoHabitacion = habitacion.TipoHabitacion,
                        Capacidad = habitacion.Capacidad,
                        PrecioPorNoche = habitacion.PrecioPorNoche,
                        Disponible = disponible,
                        Mensaje = disponible ? "Disponible" : "Ocupada",
                        TotalEstadia = total
                    });
                }

                return Json(resultado);
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message });
            }
        }

        // AJAX: Cambiar estado reserva
        [HttpPost]
        public async Task<IActionResult> CambiarEstado(int id, string estado)
        {
            try
            {
                await _reservaService.CambiarEstadoReservaAsync(id, estado);
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // Partial View para la tabla de reservas
        public IActionResult _ReservasTable(IEnumerable<Reserva> reservas)
        {
            return PartialView(reservas);
        }

        // Métodos auxiliares
        private async Task<EstadisticasReservasDto> ObtenerEstadisticas()
        {
            var reservasHoy = await _reservaService.ObtenerReservasPorFechaAsync(DateTime.Today);
            var reservasActivas = await _reservaService.ObtenerReservasActivasAsync();
            var reservasPendientes = await _reservaService.ObtenerReservasPendientesAsync();
            var checkInHoy = await _reservaService.ObtenerReservasPorEstadoAsync("Check-In");
            var checkOutHoy = await _reservaService.ObtenerReservasPorEstadoAsync("Check-Out");
            var totalHabitaciones = (await _habitacionService.ObtenerTodasHabitacionesAsync()).Count();

            return new EstadisticasReservasDto
            {
                TotalHoy = reservasHoy.Count(),
                TotalActivas = reservasActivas.Count(),
                TotalPendientes = reservasPendientes.Count(),
                TotalCheckInHoy = checkInHoy.Count(r => r.FechaInicio.Date == DateTime.Today),
                TotalCheckOutHoy = checkOutHoy.Count(r => r.FechaFin.Date == DateTime.Today),
                OcupacionPorcentaje = totalHabitaciones > 0 ?
                    (decimal)reservasActivas.Count() / totalHabitaciones * 100 : 0
            };
        }

        private async Task CargarViewBags()
        {
            var clientes = await _clienteService.ObtenerTodosClientesAsync();
            var habitaciones = await _habitacionService.ObtenerTodasHabitacionesAsync();

            ViewBag.Clientes = new SelectList(clientes, "ClienteId", "NombreCompleto");
            ViewBag.Habitaciones = new SelectList(habitaciones, "HabitacionId", "NumeroHabitacion");
            ViewBag.EstadosReserva = ObtenerEstadosReservaLista();
        }

        private List<string> ObtenerEstadosReserva()
        {
            return new List<string> { "Pendiente", "Confirmada", "Check-In", "Check-Out", "Cancelada", "Finalizada" };
        }

        private List<SelectListItem> ObtenerEstadosReservaLista()
        {
            return new List<SelectListItem>
            {
                new SelectListItem { Value = "Pendiente", Text = "Pendiente" },
                new SelectListItem { Value = "Confirmada", Text = "Confirmada" },
                new SelectListItem { Value = "Check-In", Text = "Check-In" },
                new SelectListItem { Value = "Check-Out", Text = "Check-Out" },
                new SelectListItem { Value = "Cancelada", Text = "Cancelada" },
                new SelectListItem { Value = "Finalizada", Text = "Finalizada" }
            };
        }
    }
}