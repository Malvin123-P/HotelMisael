using HotelMisael.Controllers;
using HotelMisael.Entities;
using HotelMisael.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HotelMisael.Repositories
{
    public class ConsumoRepository : IConsumoRepository
    {
        private readonly HotelMisaelDbContext _context;

        public ConsumoRepository(HotelMisaelDbContext context)
        {
            _context = context;
        }

        public async Task<Consumo> GetByIdAsync(int id)
        {
            return await _context.Consumos
                .Include(c => c.Reserva)
                    .ThenInclude(r => r.Cliente)
                .Include(c => c.Reserva)
                    .ThenInclude(r => r.Habitacion)
                .Include(c => c.Servicio)
                .FirstOrDefaultAsync(c => c.ConsumoId == id);
        }

        public async Task<IEnumerable<Consumo>> GetAllAsync()
        {
            return await _context.Consumos
                .Include(c => c.Reserva)
                    .ThenInclude(r => r.Cliente)
                .Include(c => c.Reserva)
                    .ThenInclude(r => r.Habitacion)
                .Include(c => c.Servicio)
                .OrderByDescending(c => c.FechaConsumo)
                .ToListAsync();
        }

        public async Task<IEnumerable<Consumo>> GetByReservaIdAsync(int reservaId)
        {
            return await _context.Consumos
                .Include(c => c.Reserva)
                    .ThenInclude(r => r.Cliente)
                .Include(c => c.Reserva)
                    .ThenInclude(r => r.Habitacion)
                .Include(c => c.Servicio)
                .Where(c => c.ReservaId == reservaId)
                .OrderByDescending(c => c.FechaConsumo)
                .ToListAsync();
        }

        public async Task<IEnumerable<Consumo>> GetByServicioIdAsync(int servicioId)
        {
            return await _context.Consumos
                .Include(c => c.Reserva)
                    .ThenInclude(r => r.Cliente)
                .Include(c => c.Reserva)
                    .ThenInclude(r => r.Habitacion)
                .Include(c => c.Servicio)
                .Where(c => c.ServicioId == servicioId)
                .OrderByDescending(c => c.FechaConsumo)
                .ToListAsync();
        }

        public async Task<IEnumerable<Consumo>> GetByFechaAsync(DateTime fecha)
        {
            return await _context.Consumos
                .Include(c => c.Reserva)
                    .ThenInclude(r => r.Cliente)
                .Include(c => c.Reserva)
                    .ThenInclude(r => r.Habitacion)
                .Include(c => c.Servicio)
                .Where(c => c.FechaConsumo.Date == fecha.Date)
                .OrderByDescending(c => c.FechaConsumo)
                .ToListAsync();
        }

        public async Task<IEnumerable<Consumo>> GetByRangoFechasAsync(DateTime fechaInicio, DateTime fechaFin)
        {
            return await _context.Consumos
                .Include(c => c.Reserva)
                    .ThenInclude(r => r.Cliente)
                .Include(c => c.Reserva)
                    .ThenInclude(r => r.Habitacion)
                .Include(c => c.Servicio)
                .Where(c => c.FechaConsumo.Date >= fechaInicio.Date && c.FechaConsumo.Date <= fechaFin.Date)
                .OrderByDescending(c => c.FechaConsumo)
                .ToListAsync();
        }

        public async Task<Consumo> AddAsync(Consumo consumo)
        {
            _context.Consumos.Add(consumo);
            await _context.SaveChangesAsync();
            return consumo;
        }

        public async Task<Consumo> UpdateAsync(Consumo consumo)
        {
            _context.Consumos.Update(consumo);
            await _context.SaveChangesAsync();
            return consumo;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var consumo = await _context.Consumos.FindAsync(id);
            if (consumo == null)
                return false;

            _context.Consumos.Remove(consumo);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Consumos.AnyAsync(c => c.ConsumoId == id);
        }

        public async Task<decimal> GetTotalConsumosPorReservaAsync(int reservaId)
        {
            return await _context.Consumos
                .Include(c => c.Servicio)
                .Where(c => c.ReservaId == reservaId)
                .SumAsync(c => c.Servicio.Precio * c.Cantidad);
        }

        public async Task<decimal> GetTotalConsumosPorFechaAsync(DateTime fecha)
        {
            return await _context.Consumos
                .Include(c => c.Servicio)
                .Where(c => c.FechaConsumo.Date == fecha.Date)
                .SumAsync(c => c.Servicio.Precio * c.Cantidad);
        }

        public async Task<int> GetCantidadConsumosPorServicioAsync(int servicioId, DateTime fechaInicio, DateTime fechaFin)
        {
            return await _context.Consumos
                .Where(c => c.ServicioId == servicioId &&
                           c.FechaConsumo.Date >= fechaInicio.Date &&
                           c.FechaConsumo.Date <= fechaFin.Date)
                .SumAsync(c => c.Cantidad);
        }
    }
}