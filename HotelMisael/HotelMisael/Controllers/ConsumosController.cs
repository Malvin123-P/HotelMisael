using HotelMisael.DTOs;
using HotelMisael.Entities;
using HotelMisael.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HotelMisael.Controllers
{
    public class ConsumosController : Controller
    {
        private readonly IConsumoService _consumoService;
        private readonly IReservaService _reservaService;
        private readonly IServicioService _servicioService;

        public ConsumosController(IConsumoService consumoService,
                                IReservaService reservaService,
                                IServicioService servicioService)
        {
            _consumoService = consumoService;
            _reservaService = reservaService;
            _servicioService = servicioService;
        }

        // GET: Consumos
        public async Task<IActionResult> Index()
        {
            var consumos = await _consumoService.ObtenerTodosConsumosAsync();
            var estadisticas = await ObtenerEstadisticas();
            ViewBag.Estadisticas = estadisticas;
            return View(consumos);
        }

        // GET: Consumos/Details/5
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var consumo = await _consumoService.ObtenerConsumoPorIdAsync(id);
                return View(consumo);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        // GET: Consumos/Create
        public async Task<IActionResult> Create()
        {
            await CargarViewBags();
            return View();
        }

        // POST: Consumos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ConsumoCreateDto consumoDto)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var consumo = new Consumo
                    {
                        ReservaId = consumoDto.ReservaId,
                        ServicioId = consumoDto.ServicioId,
                        Cantidad = consumoDto.Cantidad,
                        FechaConsumo = consumoDto.FechaConsumo,
                        UsuarioRegistro = User.Identity?.Name ?? "Sistema"
                    };

                    await _consumoService.CrearConsumoAsync(consumo);
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }

            await CargarViewBags();
            return View(consumoDto);
        }

        // GET: Consumos/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var consumo = await _consumoService.ObtenerConsumoPorIdAsync(id);
                var consumoDto = new ConsumoUpdateDto
                {
                    ConsumoId = consumo.ConsumoId,
                    ReservaId = consumo.ReservaId,
                    ServicioId = consumo.ServicioId,
                    Cantidad = consumo.Cantidad,
                    FechaConsumo = consumo.FechaConsumo,
                    UsuarioRegistro = consumo.UsuarioRegistro
                };

                await CargarViewBags();
                return View(consumoDto);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        // POST: Consumos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ConsumoUpdateDto consumoDto)
        {
            if (id != consumoDto.ConsumoId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var consumo = new Consumo
                    {
                        ConsumoId = consumoDto.ConsumoId,
                        ReservaId = consumoDto.ReservaId,
                        ServicioId = consumoDto.ServicioId,
                        Cantidad = consumoDto.Cantidad,
                        FechaConsumo = consumoDto.FechaConsumo,
                        UsuarioRegistro = consumoDto.UsuarioRegistro
                    };

                    await _consumoService.ActualizarConsumoAsync(consumo);
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }

            await CargarViewBags();
            return View(consumoDto);
        }

        // GET: Consumos/PorReserva/5
        public async Task<IActionResult> PorReserva(int id)
        {
            try
            {
                var reserva = await _reservaService.ObtenerReservaPorIdAsync(id);
                var consumos = await _consumoService.ObtenerConsumosPorReservaAsync(id);
                var totalConsumos = await _consumoService.ObtenerTotalConsumosPorReservaAsync(id);

                ViewBag.Reserva = reserva;
                ViewBag.TotalConsumos = totalConsumos;
                ViewBag.Servicios = await ObtenerServiciosActivos();

                return View(consumos);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        // AJAX: Buscar consumos
        [HttpGet]
        public async Task<IActionResult> BuscarConsumos(DateTime? fechaInicio, DateTime? fechaFin, int? reservaId)
        {
            IEnumerable<Consumo> consumos;

            if (fechaInicio.HasValue && fechaFin.HasValue)
            {
                consumos = await _consumoService.ObtenerConsumosPorRangoFechasAsync(fechaInicio.Value, fechaFin.Value);
            }
            else if (reservaId.HasValue)
            {
                consumos = await _consumoService.ObtenerConsumosPorReservaAsync(reservaId.Value);
            }
            else
            {
                consumos = await _consumoService.ObtenerTodosConsumosAsync();
            }

            return PartialView("_ConsumosTable", consumos);
        }

        // AJAX: Agregar consumo a reserva
        [HttpPost]
        public async Task<IActionResult> AgregarConsumoReserva(int reservaId, int servicioId, int cantidad)
        {
            try
            {
                var consumo = new Consumo
                {
                    ReservaId = reservaId,
                    ServicioId = servicioId,
                    Cantidad = cantidad,
                    FechaConsumo = DateTime.Now,
                    UsuarioRegistro = User.Identity?.Name ?? "Sistema"
                };

                await _consumoService.CrearConsumoAsync(consumo);
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }


        // AJAX: Obtener reporte de consumos
        [HttpGet]
        public async Task<IActionResult> ObtenerReporteConsumos(DateTime fechaInicio, DateTime fechaFin)
        {
            try
            {
                var reporte = await _consumoService.ObtenerReporteConsumosAsync(fechaInicio, fechaFin);
                return Json(reporte);
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message });
            }
        }

        // Partial View para la tabla de consumos
        public IActionResult _ConsumosTable(IEnumerable<Consumo> consumos)
        {
            return PartialView(consumos);
        }

        // Métodos auxiliares
        private async Task<EstadisticasConsumosDto> ObtenerEstadisticas()
        {
            var consumosHoy = await _consumoService.ObtenerConsumosPorFechaAsync(DateTime.Today);
            var totalHoy = await _consumoService.ObtenerTotalConsumosHoyAsync();
            var inicioMes = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            var finMes = inicioMes.AddMonths(1).AddDays(-1);
            var totalMes = await _consumoService.ObtenerEstadisticasConsumosPorServicioAsync(inicioMes, finMes);
            var todosConsumos = await _consumoService.ObtenerTodosConsumosAsync();

            var servicioMasPopular = todosConsumos
                .GroupBy(c => c.Servicio.NombreServicio)
                .OrderByDescending(g => g.Sum(c => c.Cantidad))
                .FirstOrDefault();

            return new EstadisticasConsumosDto
            {
                TotalHoy = totalHoy,
                TotalConsumosHoy = consumosHoy.Count(),
                TotalMes = totalMes.Values.Sum(),
                ServicioMasPopular = servicioMasPopular?.Key ?? "N/A",
                TotalServiciosVendidos = todosConsumos.Sum(c => c.Cantidad),
                ConsumosPorServicio = totalMes
            };
        }

        private async Task CargarViewBags()
        {
            var reservas = await _reservaService.ObtenerReservasActivasAsync();
            var servicios = await _servicioService.ObtenerServiciosActivosAsync();

            ViewBag.Reservas = new SelectList(reservas, "ReservaId", "ReservaInfo");
            ViewBag.Servicios = new SelectList(servicios, "ServicioId", "NombreServicio");
        }

        private async Task<List<SelectListItem>> ObtenerServiciosActivos()
        {
            var servicios = await _servicioService.ObtenerServiciosActivosAsync();
            return servicios.Select(s => new SelectListItem
            {
                Value = s.ServicioId.ToString(),
                Text = $"{s.NombreServicio} - ${s.Precio} ({GetUnidadDisplay(s.Unidad)})"
            }).ToList();
        }

        private string GetUnidadDisplay(string unidad)
        {
            return unidad switch
            {
                "PorDia" => "Día",
                "PorUso" => "Uso",
                "PorPersona" => "Persona",
                "PorHora" => "Hora",
                _ => unidad
            };
        }
    }
}