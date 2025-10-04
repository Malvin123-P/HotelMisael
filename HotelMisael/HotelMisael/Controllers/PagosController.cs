using HotelMisael.DTOs;
using HotelMisael.Entities;
using HotelMisael.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HotelMisael.Controllers
{
    public class PagosController : Controller
    {
        private readonly IPagoService _pagoService;
        private readonly IReservaService _reservaService;

        public PagosController(IPagoService pagoService, IReservaService reservaService)
        {
            _pagoService = pagoService;
            _reservaService = reservaService;
        }

        // GET: Pagos
        public async Task<IActionResult> Index()
        {
            var pagos = await _pagoService.ObtenerTodosPagosAsync();
            var estadisticas = await ObtenerEstadisticas();
            ViewBag.Estadisticas = estadisticas;
            ViewBag.MetodosPago = ObtenerMetodosPago();
            ViewBag.EstadosPago = ObtenerEstadosPago();
            return View(pagos);
        }

        // GET: Pagos/Details/5
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var pago = await _pagoService.ObtenerPagoPorIdAsync(id);
                return View(pago);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        // GET: Pagos/Create
        public async Task<IActionResult> Create()
        {
            await CargarViewBags();
            return View();
        }

        // POST: Pagos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PagoCreateDto pagoDto)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var pago = new Pago
                    {
                        ReservaId = pagoDto.ReservaId,
                        Monto = pagoDto.Monto,
                        FechaPago = pagoDto.FechaPago,
                        MetodoPago = pagoDto.MetodoPago,
                        EstadoPago = pagoDto.EstadoPago,
                        UsuarioRegistro = User.Identity?.Name ?? "Sistema"
                    };

                    await _pagoService.CrearPagoAsync(pago);
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }

            await CargarViewBags();
            return View(pagoDto);
        }

        // GET: Pagos/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var pago = await _pagoService.ObtenerPagoPorIdAsync(id);
                var pagoDto = new PagoUpdateDto
                {
                    PagoId = pago.PagoId,
                    ReservaId = pago.ReservaId,
                    Monto = pago.Monto,
                    FechaPago = pago.FechaPago,
                    MetodoPago = pago.MetodoPago,
                    EstadoPago = pago.EstadoPago,
                    UsuarioRegistro = pago.UsuarioRegistro
                };

                await CargarViewBags();
                return View(pagoDto);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        // POST: Pagos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, PagoUpdateDto pagoDto)
        {
            if (id != pagoDto.PagoId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var pago = new Pago
                    {
                        PagoId = pagoDto.PagoId,
                        ReservaId = pagoDto.ReservaId,
                        Monto = pagoDto.Monto,
                        FechaPago = pagoDto.FechaPago,
                        MetodoPago = pagoDto.MetodoPago,
                        EstadoPago = pagoDto.EstadoPago,
                        UsuarioRegistro = pagoDto.UsuarioRegistro
                    };

                    await _pagoService.ActualizarPagoAsync(pago);
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }

            await CargarViewBags();
            return View(pagoDto);
        }

        // AJAX: Buscar pagos
        [HttpGet]
        public async Task<IActionResult> BuscarPagos(DateTime? fechaInicio, DateTime? fechaFin, string estado, string metodoPago)
        {
            IEnumerable<Pago> pagos;

            if (fechaInicio.HasValue && fechaFin.HasValue)
            {
                pagos = await _pagoService.ObtenerPagosPorRangoFechasAsync(fechaInicio.Value, fechaFin.Value);
            }
            else if (!string.IsNullOrEmpty(estado) && !string.IsNullOrEmpty(metodoPago))
            {
                var porEstado = await _pagoService.ObtenerPagosPorEstadoAsync(estado);
                pagos = porEstado.Where(p => p.MetodoPago == metodoPago);
            }
            else if (!string.IsNullOrEmpty(estado))
            {
                pagos = await _pagoService.ObtenerPagosPorEstadoAsync(estado);
            }
            else if (!string.IsNullOrEmpty(metodoPago))
            {
                pagos = await _pagoService.ObtenerPagosPorMetodoAsync(metodoPago);
            }
            else
            {
                pagos = await _pagoService.ObtenerTodosPagosAsync();
            }

            return PartialView("_PagosTable", pagos);
        }

        // AJAX: Procesar reembolso
        [HttpPost]
        public async Task<IActionResult> ProcesarReembolso(int id)
        {
            try
            {
                await _pagoService.ProcesarReembolsoAsync(id);
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // AJAX: Obtener estadísticas
        [HttpGet]
        public async Task<IActionResult> ObtenerEstadisticas()
        {
            var estadisticas = await ObtenerEstadistica();
            return Json(estadisticas);
        }

        // Partial View para la tabla de pagos
        public IActionResult _PagosTable(IEnumerable<Pago> pagos)
        {
            return PartialView(pagos);
        }

        // Métodos auxiliares
        private async Task<EstadisticasPagosDto> ObtenerEstadistica()
        {
            var totalHoy = await _pagoService.ObtenerTotalIngresosHoyAsync();
            var totalMes = await _pagoService.ObtenerTotalIngresosMesAsync();
            var pagosHoy = await _pagoService.ObtenerPagosPorFechaAsync(DateTime.Today);
            var pagosPendientes = await _pagoService.ObtenerPagosPorEstadoAsync("Pendiente");
            var todosPagos = await _pagoService.ObtenerTodosPagosAsync();

            return new EstadisticasPagosDto
            {
                TotalHoy = totalHoy,
                TotalMes = totalMes,
                TotalPagosHoy = pagosHoy.Count(),
                TotalPendientes = pagosPendientes.Count(),
                PromedioPago = todosPagos.Any() ? todosPagos.Average(p => p.Monto) : 0
            };
        }

        private async Task CargarViewBags()
        {
            var reservas = await _reservaService.ObtenerTodasReservasAsync();
            ViewBag.Reservas = new SelectList(reservas, "ReservaId", "ReservaInfo");
            ViewBag.MetodosPago = ObtenerMetodosPagoLista();
            ViewBag.EstadosPago = ObtenerEstadosPagoLista();
        }

        private List<string> ObtenerMetodosPago()
        {
            return new List<string> { "Efectivo", "Tarjeta", "Transferencia" };
        }

        private List<SelectListItem> ObtenerMetodosPagoLista()
        {
            return new List<SelectListItem>
            {
                new SelectListItem { Value = "Efectivo", Text = "Efectivo" },
                new SelectListItem { Value = "Tarjeta", Text = "Tarjeta" },
                new SelectListItem { Value = "Transferencia", Text = "Transferencia" }
            };
        }

        private List<string> ObtenerEstadosPago()
        {
            return new List<string> { "Pagado", "Pendiente", "Reembolsado" };
        }

        private List<SelectListItem> ObtenerEstadosPagoLista()
        {
            return new List<SelectListItem>
            {
                new SelectListItem { Value = "Pagado", Text = "Pagado" },
                new SelectListItem { Value = "Pendiente", Text = "Pendiente" },
                new SelectListItem { Value = "Reembolsado", Text = "Reembolsado" }
            };
        }
    }
}