using HotelMisael.Controllers;
using HotelMisael.Entities;
using HotelMisael.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HotelMisael.Repositories
{
    public class ReservaRepository : IReservaRepository
    {
        private readonly HotelMisaelDbContext _context;

        public ReservaRepository(HotelMisaelDbContext context)
        {
            _context = context;
        }

        public async Task<Reserva> GetByIdAsync(int id)
        {
            return await _context.Reservas
                .Include(r => r.Cliente)
                .Include(r => r.Habitacion)
                .Include(r => r.Pagos)
                .Include(r => r.Consumos)
                    .ThenInclude(c => c.Servicio)
                .FirstOrDefaultAsync(r => r.ReservaId == id);
        }

        public async Task<IEnumerable<Reserva>> GetAllAsync()
        {
            return await _context.Reservas
                .Include(r => r.Cliente)
                .Include(r => r.Habitacion)
                .Include(r => r.Pagos)
                .OrderByDescending(r => r.FechaCreacion)
                .ToListAsync();
        }

        public async Task<IEnumerable<Reserva>> GetByClienteIdAsync(int clienteId)
        {
            return await _context.Reservas
                .Include(r => r.Cliente)
                .Include(r => r.Habitacion)
                .Where(r => r.ClienteId == clienteId)
                .OrderByDescending(r => r.FechaCreacion)
                .ToListAsync();
        }

        public async Task<IEnumerable<Reserva>> GetByHabitacionIdAsync(int habitacionId)
        {
            return await _context.Reservas
                .Include(r => r.Cliente)
                .Include(r => r.Habitacion)
                .Where(r => r.HabitacionId == habitacionId)
                .OrderByDescending(r => r.FechaCreacion)
                .ToListAsync();
        }

        public async Task<IEnumerable<Reserva>> GetByEstadoAsync(string estado)
        {
            return await _context.Reservas
                .Include(r => r.Cliente)
                .Include(r => r.Habitacion)
                .Where(r => r.EstadoReserva == estado)
                .OrderByDescending(r => r.FechaCreacion)
                .ToListAsync();
        }

        public async Task<IEnumerable<Reserva>> GetByFechaInicioAsync(DateTime fecha)
        {
            return await _context.Reservas
                .Include(r => r.Cliente)
                .Include(r => r.Habitacion)
                .Where(r => r.FechaInicio.Date == fecha.Date)
                .OrderByDescending(r => r.FechaCreacion)
                .ToListAsync();
        }

        public async Task<IEnumerable<Reserva>> GetByRangoFechasAsync(DateTime fechaInicio, DateTime fechaFin)
        {
            return await _context.Reservas
                .Include(r => r.Cliente)
                .Include(r => r.Habitacion)
                .Where(r => r.FechaInicio.Date >= fechaInicio.Date && r.FechaInicio.Date <= fechaFin.Date)
                .OrderByDescending(r => r.FechaCreacion)
                .ToListAsync();
        }

        public async Task<IEnumerable<Reserva>> GetReservasActivasAsync()
        {
            return await _context.Reservas
                .Include(r => r.Cliente)
                .Include(r => r.Habitacion)
                .Where(r => r.EstadoReserva == "Confirmada" || r.EstadoReserva == "Check-In")
                .OrderByDescending(r => r.FechaCreacion)
                .ToListAsync();
        }

        public async Task<IEnumerable<Reserva>> GetReservasPendientesAsync()
        {
            return await _context.Reservas
                .Include(r => r.Cliente)
                .Include(r => r.Habitacion)
                .Where(r => r.EstadoReserva == "Pendiente")
                .OrderByDescending(r => r.FechaCreacion)
                .ToListAsync();
        }

        public async Task<Reserva> AddAsync(Reserva reserva)
        {
            _context.Reservas.Add(reserva);
            await _context.SaveChangesAsync();
            return reserva;
        }

        public async Task<Reserva> UpdateAsync(Reserva reserva)
        {
            _context.Reservas.Update(reserva);
            await _context.SaveChangesAsync();
            return reserva;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var reserva = await _context.Reservas.FindAsync(id);
            if (reserva == null)
                return false;

            _context.Reservas.Remove(reserva);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Reservas.AnyAsync(r => r.ReservaId == id);
        }

        public async Task<bool> HabitacionDisponibleAsync(int habitacionId, DateTime fechaInicio, DateTime fechaFin, int excludeReservaId = 0)
        {
            return !await _context.Reservas
                .Where(r => r.HabitacionId == habitacionId && r.ReservaId != excludeReservaId)
                .Where(r => r.EstadoReserva != "Cancelada" && r.EstadoReserva != "Finalizada")
                .AnyAsync(r => (fechaInicio >= r.FechaInicio && fechaInicio < r.FechaFin) ||
                              (fechaFin > r.FechaInicio && fechaFin <= r.FechaFin) ||
                              (fechaInicio <= r.FechaInicio && fechaFin >= r.FechaFin));
        }

        public async Task<int> GetTotalReservasPorFechaAsync(DateTime fecha)
        {
            return await _context.Reservas
                .CountAsync(r => r.FechaCreacion.Date == fecha.Date);
        }
    }
}