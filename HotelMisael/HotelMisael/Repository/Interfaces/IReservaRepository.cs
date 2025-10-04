using HotelMisael.Entities;

namespace HotelMisael.Interfaces
{
    public interface IReservaRepository
    {
        Task<Reserva> GetByIdAsync(int id);
        Task<IEnumerable<Reserva>> GetAllAsync();
        Task<IEnumerable<Reserva>> GetByClienteIdAsync(int clienteId);
        Task<IEnumerable<Reserva>> GetByHabitacionIdAsync(int habitacionId);
        Task<IEnumerable<Reserva>> GetByEstadoAsync(string estado);
        Task<IEnumerable<Reserva>> GetByFechaInicioAsync(DateTime fecha);
        Task<IEnumerable<Reserva>> GetByRangoFechasAsync(DateTime fechaInicio, DateTime fechaFin);
        Task<IEnumerable<Reserva>> GetReservasActivasAsync();
        Task<IEnumerable<Reserva>> GetReservasPendientesAsync();
        Task<Reserva> AddAsync(Reserva reserva);
        Task<Reserva> UpdateAsync(Reserva reserva);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<bool> HabitacionDisponibleAsync(int habitacionId, DateTime fechaInicio, DateTime fechaFin, int excludeReservaId = 0);
        Task<int> GetTotalReservasPorFechaAsync(DateTime fecha);
    }
}