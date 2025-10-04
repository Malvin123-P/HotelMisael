using HotelMisael.DTOs;
using HotelMisael.Entities;
using HotelMisael.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HotelMisael.Controllers
{
    public class ServiciosController : Controller
    {
        private readonly IServicioService _servicioService;
        private readonly IConsumoService _consumoService;

        public ServiciosController(IServicioService servicioService, IConsumoService consumoService)
        {
            _servicioService = servicioService;
            _consumoService = consumoService;
        }

        // GET: Servicios
        public async Task<IActionResult> Index()
        {
            var servicios = await _servicioService.ObtenerTodosServiciosAsync();
            var estadisticas = await ObtenerEstadisticas();
            ViewBag.Estadisticas = estadisticas;
            ViewBag.Estados = ObtenerEstados();
            ViewBag.Unidades = ObtenerUnidades();
            ViewBag.Categorias = await ObtenerCategorias();
            return View(servicios);
        }

        // GET: Servicios/Details/5
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var servicio = await _servicioService.ObtenerServicioPorIdAsync(id);
                var consumos = await _consumoService.ObtenerConsumosPorServicioAsync(id);
                var totalRecaudado = consumos.Sum(c => c.Servicio.Precio * c.Cantidad);

                ViewBag.Consumos = consumos;
                ViewBag.TotalRecaudado = totalRecaudado;
                ViewBag.TotalConsumos = consumos.Sum(c => c.Cantidad);
                ViewBag.PromedioMensual = await CalcularPromedioMensual(id);

                return View(servicio);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        // GET: Servicios/Create
        public IActionResult Create()
        {
            ViewBag.Unidades = ObtenerUnidadesLista();
            ViewBag.Estados = ObtenerEstadosLista();
            ViewBag.Categorias = ObtenerCategoriasLista();
            return View();
        }

        // POST: Servicios/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ServicioCreateDto servicioDto)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var servicio = new Servicio
                    {
                        NombreServicio = servicioDto.NombreServicio,
                        Precio = servicioDto.Precio,
                        Unidad = servicioDto.Unidad,
                        Estado = servicioDto.Estado,
                        Descripcion = servicioDto.Descripcion,
                        Categoria = servicioDto.Categoria,
                        DisponibleLas24Horas = servicioDto.DisponibleLas24Horas,
                        TiempoEstimadoMinutos = servicioDto.TiempoEstimadoMinutos
                    };

                    await _servicioService.CrearServicioAsync(servicio);
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }

            ViewBag.Unidades = ObtenerUnidadesLista();
            ViewBag.Estados = ObtenerEstadosLista();
            ViewBag.Categorias = ObtenerCategoriasLista();
            return View(servicioDto);
        }

        // GET: Servicios/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var servicio = await _servicioService.ObtenerServicioPorIdAsync(id);
                var servicioDto = new ServicioUpdateDto
                {
                    ServicioId = servicio.ServicioId,
                    NombreServicio = servicio.NombreServicio,
                    Precio = servicio.Precio,
                    Unidad = servicio.Unidad,
                    Estado = servicio.Estado,
                    Descripcion = servicio.Descripcion,
                    Categoria = servicio.Categoria,
                    DisponibleLas24Horas = servicio.DisponibleLas24Horas,
                    TiempoEstimadoMinutos = servicio.TiempoEstimadoMinutos
                };

                ViewBag.Unidades = ObtenerUnidadesLista();
                ViewBag.Estados = ObtenerEstadosLista();
                ViewBag.Categorias = ObtenerCategoriasLista();
                return View(servicioDto);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        // POST: Servicios/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ServicioUpdateDto servicioDto)
        {
            if (id != servicioDto.ServicioId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var servicio = new Servicio
                    {
                        ServicioId = servicioDto.ServicioId,
                        NombreServicio = servicioDto.NombreServicio,
                        Precio = servicioDto.Precio,
                        Unidad = servicioDto.Unidad,
                        Estado = servicioDto.Estado,
                        Descripcion = servicioDto.Descripcion,
                        Categoria = servicioDto.Categoria,
                        DisponibleLas24Horas = servicioDto.DisponibleLas24Horas,
                        TiempoEstimadoMinutos = servicioDto.TiempoEstimadoMinutos
                    };

                    await _servicioService.ActualizarServicioAsync(servicio);
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }

            ViewBag.Unidades = ObtenerUnidadesLista();
            ViewBag.Estados = ObtenerEstadosLista();
            ViewBag.Categorias = ObtenerCategoriasLista();
            return View(servicioDto);
        }

        // AJAX: Buscar servicios
        [HttpGet]
        public async Task<IActionResult> BuscarServicios(string estado, string categoria, string unidad, decimal? precioMin, decimal? precioMax)
        {
            IEnumerable<Servicio> servicios = await _servicioService.ObtenerTodosServiciosAsync();

            // Aplicar filtros
            if (!string.IsNullOrEmpty(estado))
            {
                servicios = servicios.Where(s => s.Estado == estado);
            }

            if (!string.IsNullOrEmpty(categoria))
            {
                servicios = servicios.Where(s => s.Categoria == categoria);
            }

            if (!string.IsNullOrEmpty(unidad))
            {
                servicios = servicios.Where(s => s.Unidad == unidad);
            }

            if (precioMin.HasValue)
            {
                servicios = servicios.Where(s => s.Precio >= precioMin.Value);
            }

            if (precioMax.HasValue)
            {
                servicios = servicios.Where(s => s.Precio <= precioMax.Value);
            }

            return PartialView("_ServiciosTable", servicios);
        }

        // AJAX: Cambiar estado servicio
        [HttpPost]
        public async Task<IActionResult> CambiarEstado(int id, string estado)
        {
            try
            {
                await _servicioService.CambiarEstadoServicioAsync(id, estado);
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // AJAX: Obtener servicios activos
        [HttpGet]
        public async Task<IActionResult> ObtenerServiciosActivos()
        {
            var servicios = await _servicioService.ObtenerServiciosActivosAsync();
            return Json(servicios.Select(s => new {
                s.ServicioId,
                s.NombreServicio,
                s.Precio,
                s.Unidad,
                s.Categoria
            }));
        }

        // AJAX: Obtener estadísticas detalladas
        [HttpGet]
        public async Task<IActionResult> ObtenerEstadisticasDetalladas()
        {
            var servicios = await _servicioService.ObtenerTodosServiciosAsync();
            var estadisticas = new List<ServicioCategoriaDto>();

            var categorias = servicios
                .Where(s => !string.IsNullOrEmpty(s.Categoria))
                .GroupBy(s => s.Categoria)
                .Select(g => new ServicioCategoriaDto
                {
                    Categoria = g.Key,
                    CantidadServicios = g.Count(),
                    PrecioPromedio = g.Average(s => s.Precio)
                })
                .OrderByDescending(c => c.CantidadServicios)
                .ToList();

            return Json(categorias);
        }

        // AJAX: Obtener reporte de servicios
        [HttpGet]
        public async Task<IActionResult> ObtenerReporteServicios()
        {
            try
            {
                var servicios = await _servicioService.ObtenerTodosServiciosAsync();
                var reporte = new List<ServicioReporteDto>();

                foreach (var servicio in servicios)
                {
                    var consumos = await _consumoService.ObtenerConsumosPorServicioAsync(servicio.ServicioId);
                    var totalConsumos = consumos.Sum(c => c.Cantidad);
                    var totalRecaudado = consumos.Sum(c => c.Servicio.Precio * c.Cantidad);

                    reporte.Add(new ServicioReporteDto
                    {
                        Servicio = servicio.NombreServicio,
                        Categoria = servicio.Categoria,
                        Precio = servicio.Precio,
                        Estado = servicio.Estado,
                        TotalConsumos = totalConsumos,
                        TotalRecaudado = totalRecaudado,
                        PorcentajeUtilizacion = servicios.Any() ? (decimal)totalConsumos / servicios.Sum(s => s.Consumos?.Sum(c => c.Cantidad) ?? 0) * 100 : 0
                    });
                }

                return Json(reporte.OrderByDescending(r => r.TotalRecaudado));
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message });
            }
        }

        // Partial View para la tabla de servicios
        public IActionResult _ServiciosTable(IEnumerable<Servicio> servicios)
        {
            return PartialView(servicios);
        }

        // Métodos auxiliares
        private async Task<ServicioEstadisticasDto> ObtenerEstadisticas()
        {
            var servicios = await _servicioService.ObtenerTodosServiciosAsync();
            var serviciosActivos = await _servicioService.ObtenerServiciosActivosAsync();
            var categorias = await _servicioService.ObtenerCategoriasAsync();

            var servicioMasCaro = servicios.OrderByDescending(s => s.Precio).FirstOrDefault();
            var servicioMasBarato = servicios.OrderBy(s => s.Precio).FirstOrDefault();

            var serviciosPorCategoria = servicios
                .Where(s => !string.IsNullOrEmpty(s.Categoria))
                .GroupBy(s => s.Categoria)
                .ToDictionary(g => g.Key, g => g.Count());

            var serviciosPorUnidad = servicios
                .GroupBy(s => s.Unidad)
                .ToDictionary(g => g.Key, g => g.Count());

            return new ServicioEstadisticasDto
            {
                TotalServicios = servicios.Count(),
                ServiciosActivos = serviciosActivos.Count(),
                ServiciosInactivos = servicios.Count(s => s.Estado != "Activo"),
                PrecioPromedio = servicios.Any() ? servicios.Average(s => s.Precio) : 0,
                ServicioMasCaro = servicioMasCaro?.NombreServicio ?? "N/A",
                PrecioMasCaro = servicioMasCaro?.Precio ?? 0,
                ServicioMasBarato = servicioMasBarato?.NombreServicio ?? "N/A",
                PrecioMasBarato = servicioMasBarato?.Precio ?? 0,
                TotalCategorias = categorias.Count(),
                ServiciosPorCategoria = serviciosPorCategoria,
                ServiciosPorUnidad = serviciosPorUnidad
            };
        }

        private async Task<decimal> CalcularPromedioMensual(int servicioId)
        {
            var inicioMes = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            var finMes = inicioMes.AddMonths(1).AddDays(-1);
            var consumos = await _consumoService.ObtenerConsumosPorRangoFechasAsync(inicioMes, finMes);

            var consumosServicio = consumos.Where(c => c.ServicioId == servicioId);
            return consumosServicio.Sum(c => c.Servicio.Precio * c.Cantidad);
        }

        private async Task<List<string>> ObtenerCategorias()
        {
            return (await _servicioService.ObtenerCategoriasAsync()).ToList();
        }

        private List<string> ObtenerEstados()
        {
            return new List<string> { "Activo", "Inactivo", "Suspendido", "Mantenimiento" };
        }

        private List<string> ObtenerUnidades()
        {
            return new List<string> { "PorDia", "PorUso", "PorPersona", "PorHora", "PorNoche" };
        }

        private List<SelectListItem> ObtenerUnidadesLista()
        {
            return new List<SelectListItem>
            {
                new SelectListItem { Value = "PorDia", Text = "Por Día" },
                new SelectListItem { Value = "PorUso", Text = "Por Uso" },
                new SelectListItem { Value = "PorPersona", Text = "Por Persona" },
                new SelectListItem { Value = "PorHora", Text = "Por Hora" },
                new SelectListItem { Value = "PorNoche", Text = "Por Noche" }
            };
        }

        private List<SelectListItem> ObtenerEstadosLista()
        {
            return new List<SelectListItem>
            {
                new SelectListItem { Value = "Activo", Text = "Activo" },
                new SelectListItem { Value = "Inactivo", Text = "Inactivo" },
                new SelectListItem { Value = "Suspendido", Text = "Suspendido" },
                new SelectListItem { Value = "Mantenimiento", Text = "Mantenimiento" }
            };
        }

        private List<SelectListItem> ObtenerCategoriasLista()
        {
            return new List<SelectListItem>
            {
                new SelectListItem { Value = "Alimentos y Bebidas", Text = "Alimentos y Bebidas" },
                new SelectListItem { Value = "Limpieza", Text = "Limpieza" },
                new SelectListItem { Value = "Entretenimiento", Text = "Entretenimiento" },
                new SelectListItem { Value = "Transporte", Text = "Transporte" },
                new SelectListItem { Value = "Bienestar", Text = "Bienestar" },
                new SelectListItem { Value = "Hospedaje", Text = "Hospedaje" },
                new SelectListItem { Value = "Otros", Text = "Otros" }
            };
        }
    }
}
