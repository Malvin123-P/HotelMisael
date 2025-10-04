using HotelMisael.Entities;
using HotelMisael.Interfaces;

namespace HotelMisael.Services
{
    public class ConsumoService : IConsumoService
    {
        private readonly IConsumoRepository _consumoRepository;
        private readonly IReservaService _reservaService;
        private readonly IServicioService _servicioService;

        public ConsumoService(IConsumoRepository consumoRepository,
                            IReservaService reservaService,
                            IServicioService servicioService)
        {
            _consumoRepository = consumoRepository;
            _reservaService = reservaService;
            _servicioService = servicioService;
        }

        public async Task<Consumo> CrearConsumoAsync(Consumo consumo)
        {
            // Validar que la reserva exista
            var reserva = await _reservaService.ObtenerReservaPorIdAsync(consumo.ReservaId);
            if (reserva == null)
            {
                throw new KeyNotFoundException($"Reserva con ID {consumo.ReservaId} no encontrada");
            }

            // Validar que el servicio exista
            var servicio = await _servicioService.ObtenerServicioPorIdAsync(consumo.ServicioId);
            if (servicio == null)
            {
                throw new KeyNotFoundException($"Servicio con ID {consumo.ServicioId} no encontrado");
            }

            // Validar que el servicio esté activo
            if (servicio.Estado != "Activo")
            {
                throw new InvalidOperationException("El servicio no está disponible");
            }

            // Validar cantidad
            if (consumo.Cantidad <= 0)
            {
                throw new ArgumentException("La cantidad debe ser mayor a 0");
            }

            consumo.FechaConsumo = DateTime.Now;

            return await _consumoRepository.AddAsync(consumo);
        }

        public async Task<Consumo> ActualizarConsumoAsync(Consumo consumo)
        {
            // Validar que el consumo exista
            var existingConsumo = await _consumoRepository.GetByIdAsync(consumo.ConsumoId);
            if (existingConsumo == null)
            {
                throw new KeyNotFoundException($"Consumo con ID {consumo.ConsumoId} no encontrado");
            }

            // Validar que la reserva exista
            var reserva = await _reservaService.ObtenerReservaPorIdAsync(consumo.ReservaId);
            if (reserva == null)
            {
                throw new KeyNotFoundException($"Reserva con ID {consumo.ReservaId} no encontrada");
            }

            // Validar que el servicio exista
            var servicio = await _servicioService.ObtenerServicioPorIdAsync(consumo.ServicioId);
            if (servicio == null)
            {
                throw new KeyNotFoundException($"Servicio con ID {consumo.ServicioId} no encontrado");
            }

            // Validar que el servicio esté activo
            if (servicio.Estado != "Activo")
            {
                throw new InvalidOperationException("El servicio no está disponible");
            }

            // Validar cantidad
            if (consumo.Cantidad <= 0)
            {
                throw new ArgumentException("La cantidad debe ser mayor a 0");
            }

            // Actualizar propiedades
            existingConsumo.ReservaId = consumo.ReservaId;
            existingConsumo.ServicioId = consumo.ServicioId;
            existingConsumo.Cantidad = consumo.Cantidad;
            existingConsumo.FechaConsumo = consumo.FechaConsumo;
            existingConsumo.UsuarioRegistro = consumo.UsuarioRegistro;

            return await _consumoRepository.UpdateAsync(existingConsumo);
        }

        public async Task<bool> EliminarConsumoAsync(int id)
        {
            var consumo = await _consumoRepository.GetByIdAsync(id);
            if (consumo == null)
            {
                throw new KeyNotFoundException($"Consumo con ID {id} no encontrado");
            }

            return await _consumoRepository.DeleteAsync(id);
        }

        public async Task<Consumo> ObtenerConsumoPorIdAsync(int id)
        {
            var consumo = await _consumoRepository.GetByIdAsync(id);
            if (consumo == null)
            {
                throw new KeyNotFoundException($"Consumo con ID {id} no encontrado");
            }
            return consumo;
        }

        public async Task<IEnumerable<Consumo>> ObtenerTodosConsumosAsync()
        {
            return await _consumoRepository.GetAllAsync();
        }

        public async Task<IEnumerable<Consumo>> ObtenerConsumosPorReservaAsync(int reservaId)
        {
            return await _consumoRepository.GetByReservaIdAsync(reservaId);
        }

        public async Task<IEnumerable<Consumo>> ObtenerConsumosPorServicioAsync(int servicioId)
        {
            return await _consumoRepository.GetByServicioIdAsync(servicioId);
        }

        public async Task<IEnumerable<Consumo>> ObtenerConsumosPorFechaAsync(DateTime fecha)
        {
            return await _consumoRepository.GetByFechaAsync(fecha);
        }

        public async Task<IEnumerable<Consumo>> ObtenerConsumosPorRangoFechasAsync(DateTime fechaInicio, DateTime fechaFin)
        {
            return await _consumoRepository.GetByRangoFechasAsync(fechaInicio, fechaFin);
        }

        public async Task<bool> ExisteConsumoAsync(int id)
        {
            return await _consumoRepository.ExistsAsync(id);
        }

        public async Task<decimal> ObtenerTotalConsumosPorReservaAsync(int reservaId)
        {
            return await _consumoRepository.GetTotalConsumosPorReservaAsync(reservaId);
        }

        public async Task<decimal> ObtenerTotalConsumosHoyAsync()
        {
            return await _consumoRepository.GetTotalConsumosPorFechaAsync(DateTime.Today);
        }

        public async Task<Dictionary<string, decimal>> ObtenerEstadisticasConsumosPorServicioAsync(DateTime fechaInicio, DateTime fechaFin)
        {
            var consumos = await _consumoRepository.GetByRangoFechasAsync(fechaInicio, fechaFin);
            var estadisticas = new Dictionary<string, decimal>();

            var agrupados = consumos
                .GroupBy(c => c.Servicio.NombreServicio)
                .Select(g => new
                {
                    Servicio = g.Key,
                    Total = g.Sum(c => c.Servicio.Precio * c.Cantidad)
                });

            foreach (var item in agrupados)
            {
                estadisticas[item.Servicio] = item.Total;
            }

            return estadisticas;
        }

        public async Task<List<ConsumoReporte>> ObtenerReporteConsumosAsync(DateTime fechaInicio, DateTime fechaFin)
        {
            var consumos = await _consumoRepository.GetByRangoFechasAsync(fechaInicio, fechaFin);

            var reporte = consumos
                .GroupBy(c => c.Servicio.NombreServicio)
                .Select(g => new ConsumoReporte
                {
                    Servicio = g.Key,
                    CantidadVendida = g.Sum(c => c.Cantidad),
                    TotalRecaudado = g.Sum(c => c.Servicio.Precio * c.Cantidad)
                })
                .OrderByDescending(r => r.TotalRecaudado)
                .ToList();

            var totalGeneral = reporte.Sum(r => r.TotalRecaudado);
            foreach (var item in reporte)
            {
                item.Porcentaje = totalGeneral > 0 ? (item.TotalRecaudado / totalGeneral) * 100 : 0;
            }

            return reporte;
        }
    }
}