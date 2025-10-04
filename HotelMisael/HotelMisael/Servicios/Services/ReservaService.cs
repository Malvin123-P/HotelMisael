using HotelMisael.Entities;
using HotelMisael.Interfaces;
using HotelMisael.Servicios.Interfaces;

namespace HotelMisael.Services
{
    public class ReservaService : IReservaService
    {
        private readonly IReservaRepository _reservaRepository;
        private readonly IHabitacionService _habitacionService;
        private readonly IClienteService _clienteService;

        public ReservaService(IReservaRepository reservaRepository,
                            IHabitacionService habitacionService,
                            IClienteService clienteService)
        {
            _reservaRepository = reservaRepository;
            _habitacionService = habitacionService;
            _clienteService = clienteService;
        }

        public async Task<Reserva> CrearReservaAsync(Reserva reserva)
        {
            // Validar que el cliente exista
            var cliente = await _clienteService.ObtenerClientePorIdAsync(reserva.ClienteId);
            if (cliente == null)
            {
                throw new KeyNotFoundException($"Cliente con ID {reserva.ClienteId} no encontrado");
            }

            // Validar que la habitación exista
            var habitacion = await _habitacionService.ObtenerHabitacionPorIdAsync(reserva.HabitacionId);
            if (habitacion == null)
            {
                throw new KeyNotFoundException($"Habitación con ID {reserva.HabitacionId} no encontrada");
            }

            // Validar disponibilidad de la habitación
            if (!await _reservaRepository.HabitacionDisponibleAsync(reserva.HabitacionId, reserva.FechaInicio, reserva.FechaFin))
            {
                throw new InvalidOperationException("La habitación no está disponible para las fechas seleccionadas");
            }

            // Validar fechas
            if (reserva.FechaFin <= reserva.FechaInicio)
            {
                throw new ArgumentException("La fecha de fin debe ser posterior a la fecha de inicio");
            }

            if (reserva.FechaInicio < DateTime.Today)
            {
                throw new ArgumentException("La fecha de inicio no puede ser en el pasado");
            }

            reserva.FechaCreacion = DateTime.Now;

            return await _reservaRepository.AddAsync(reserva);
        }

        public async Task<Reserva> ActualizarReservaAsync(Reserva reserva)
        {
            // Validar que la reserva exista
            var existingReserva = await _reservaRepository.GetByIdAsync(reserva.ReservaId);
            if (existingReserva == null)
            {
                throw new KeyNotFoundException($"Reserva con ID {reserva.ReservaId} no encontrada");
            }

            // Validar que el cliente exista
            var cliente = await _clienteService.ObtenerClientePorIdAsync(reserva.ClienteId);
            if (cliente == null)
            {
                throw new KeyNotFoundException($"Cliente con ID {reserva.ClienteId} no encontrado");
            }

            // Validar que la habitación exista
            var habitacion = await _habitacionService.ObtenerHabitacionPorIdAsync(reserva.HabitacionId);
            if (habitacion == null)
            {
                throw new KeyNotFoundException($"Habitación con ID {reserva.HabitacionId} no encontrada");
            }

            // Validar disponibilidad de la habitación (excluyendo la reserva actual)
            if (!await _reservaRepository.HabitacionDisponibleAsync(reserva.HabitacionId, reserva.FechaInicio, reserva.FechaFin, reserva.ReservaId))
            {
                throw new InvalidOperationException("La habitación no está disponible para las fechas seleccionadas");
            }

            // Validar fechas
            if (reserva.FechaFin <= reserva.FechaInicio)
            {
                throw new ArgumentException("La fecha de fin debe ser posterior a la fecha de inicio");
            }

            // Actualizar propiedades
            existingReserva.ClienteId = reserva.ClienteId;
            existingReserva.HabitacionId = reserva.HabitacionId;
            existingReserva.FechaInicio = reserva.FechaInicio;
            existingReserva.FechaFin = reserva.FechaFin;
            existingReserva.EstadoReserva = reserva.EstadoReserva;
            existingReserva.UsuarioCreacion = reserva.UsuarioCreacion;

            return await _reservaRepository.UpdateAsync(existingReserva);
        }

        public async Task<bool> EliminarReservaAsync(int id)
        {
            var reserva = await _reservaRepository.GetByIdAsync(id);
            if (reserva == null)
            {
                throw new KeyNotFoundException($"Reserva con ID {id} no encontrada");
            }

            // Validar que no tenga pagos asociados
            if (reserva.Pagos != null && reserva.Pagos.Any(p => p.EstadoPago == "Pagado"))
            {
                throw new InvalidOperationException("No se puede eliminar una reserva con pagos procesados");
            }

            return await _reservaRepository.DeleteAsync(id);
        }

        public async Task<Reserva> ObtenerReservaPorIdAsync(int id)
        {
            var reserva = await _reservaRepository.GetByIdAsync(id);
            if (reserva == null)
            {
                throw new KeyNotFoundException($"Reserva con ID {id} no encontrada");
            }
            return reserva;
        }

        public async Task<IEnumerable<Reserva>> ObtenerTodasReservasAsync()
        {
            return await _reservaRepository.GetAllAsync();
        }

        public async Task<IEnumerable<Reserva>> ObtenerReservasPorClienteAsync(int clienteId)
        {
            return await _reservaRepository.GetByClienteIdAsync(clienteId);
        }

        public async Task<IEnumerable<Reserva>> ObtenerReservasPorHabitacionAsync(int habitacionId)
        {
            return await _reservaRepository.GetByHabitacionIdAsync(habitacionId);
        }

        public async Task<IEnumerable<Reserva>> ObtenerReservasPorEstadoAsync(string estado)
        {
            return await _reservaRepository.GetByEstadoAsync(estado);
        }

        public async Task<IEnumerable<Reserva>> ObtenerReservasPorFechaAsync(DateTime fecha)
        {
            return await _reservaRepository.GetByFechaInicioAsync(fecha);
        }

        public async Task<IEnumerable<Reserva>> ObtenerReservasPorRangoFechasAsync(DateTime fechaInicio, DateTime fechaFin)
        {
            return await _reservaRepository.GetByRangoFechasAsync(fechaInicio, fechaFin);
        }

        public async Task<IEnumerable<Reserva>> ObtenerReservasActivasAsync()
        {
            return await _reservaRepository.GetReservasActivasAsync();
        }

        public async Task<IEnumerable<Reserva>> ObtenerReservasPendientesAsync()
        {
            return await _reservaRepository.GetReservasPendientesAsync();
        }

        public async Task<bool> ExisteReservaAsync(int id)
        {
            return await _reservaRepository.ExistsAsync(id);
        }

        public async Task<bool> HabitacionDisponibleAsync(int habitacionId, DateTime fechaInicio, DateTime fechaFin, int excludeReservaId = 0)
        {
            return await _reservaRepository.HabitacionDisponibleAsync(habitacionId, fechaInicio, fechaFin, excludeReservaId);
        }

        public async Task<bool> CambiarEstadoReservaAsync(int id, string estado)
        {
            var reserva = await _reservaRepository.GetByIdAsync(id);
            if (reserva == null)
            {
                throw new KeyNotFoundException($"Reserva con ID {id} no encontrada");
            }

            // Validaciones de cambio de estado
            if (estado == "Check-In" && reserva.EstadoReserva != "Confirmada")
            {
                throw new InvalidOperationException("Solo se puede hacer check-in de reservas confirmadas");
            }

            if (estado == "Check-Out" && reserva.EstadoReserva != "Check-In")
            {
                throw new InvalidOperationException("Solo se puede hacer check-out de reservas con check-in");
            }

            reserva.EstadoReserva = estado;
            await _reservaRepository.UpdateAsync(reserva);
            return true;
        }

        public async Task<decimal> CalcularTotalReservaAsync(int habitacionId, DateTime fechaInicio, DateTime fechaFin)
        {
            var habitacion = await _habitacionService.ObtenerHabitacionPorIdAsync(habitacionId);
            if (habitacion == null)
            {
                throw new KeyNotFoundException($"Habitación con ID {habitacionId} no encontrada");
            }

            var dias = (fechaFin - fechaInicio).Days;
            if (dias <= 0) dias = 1;

            return habitacion.PrecioPorNoche * dias;
        }

        public async Task<int> GetTotalReservasHoyAsync()
        {
            return await _reservaRepository.GetTotalReservasPorFechaAsync(DateTime.Today);
        }
    }
}