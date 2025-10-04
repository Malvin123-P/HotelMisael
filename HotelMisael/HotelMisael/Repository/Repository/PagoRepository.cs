using HotelMisael.Controllers;
using HotelMisael.Entities;
using HotelMisael.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HotelMisael.Repositories
{
    public class PagoRepository : IPagoRepository
    {
        private readonly HotelMisaelDbContext _context;

        public PagoRepository(HotelMisaelDbContext context)
        {
            _context = context;
        }

        public async Task<Pago> GetByIdAsync(int id)
        {
            return await _context.Pagos
                .Include(p => p.Reserva)
                    .ThenInclude(r => r.Cliente)
                .Include(p => p.Reserva)
                    .ThenInclude(r => r.Habitacion)
                .FirstOrDefaultAsync(p => p.PagoId == id);
        }

        public async Task<IEnumerable<Pago>> GetAllAsync()
        {
            return await _context.Pagos
                .Include(p => p.Reserva)
                    .ThenInclude(r => r.Cliente)
                .Include(p => p.Reserva)
                    .ThenInclude(r => r.Habitacion)
                .OrderByDescending(p => p.FechaPago)
                .ToListAsync();
        }

        public async Task<IEnumerable<Pago>> GetByReservaIdAsync(int reservaId)
        {
            return await _context.Pagos
                .Include(p => p.Reserva)
                    .ThenInclude(r => r.Cliente)
                .Include(p => p.Reserva)
                    .ThenInclude(r => r.Habitacion)
                .Where(p => p.ReservaId == reservaId)
                .OrderByDescending(p => p.FechaPago)
                .ToListAsync();
        }

        public async Task<IEnumerable<Pago>> GetByFechaAsync(DateTime fecha)
        {
            return await _context.Pagos
                .Include(p => p.Reserva)
                    .ThenInclude(r => r.Cliente)
                .Include(p => p.Reserva)
                    .ThenInclude(r => r.Habitacion)
                .Where(p => p.FechaPago.Date == fecha.Date)
                .OrderByDescending(p => p.FechaPago)
                .ToListAsync();
        }

        public async Task<IEnumerable<Pago>> GetByRangoFechasAsync(DateTime fechaInicio, DateTime fechaFin)
        {
            return await _context.Pagos
                .Include(p => p.Reserva)
                    .ThenInclude(r => r.Cliente)
                .Include(p => p.Reserva)
                    .ThenInclude(r => r.Habitacion)
                .Where(p => p.FechaPago.Date >= fechaInicio.Date && p.FechaPago.Date <= fechaFin.Date)
                .OrderByDescending(p => p.FechaPago)
                .ToListAsync();
        }

        public async Task<IEnumerable<Pago>> GetByEstadoAsync(string estado)
        {
            return await _context.Pagos
                .Include(p => p.Reserva)
                    .ThenInclude(r => r.Cliente)
                .Include(p => p.Reserva)
                    .ThenInclude(r => r.Habitacion)
                .Where(p => p.EstadoPago == estado)
                .OrderByDescending(p => p.FechaPago)
                .ToListAsync();
        }

        public async Task<IEnumerable<Pago>> GetByMetodoPagoAsync(string metodoPago)
        {
            return await _context.Pagos
                .Include(p => p.Reserva)
                    .ThenInclude(r => r.Cliente)
                .Include(p => p.Reserva)
                    .ThenInclude(r => r.Habitacion)
                .Where(p => p.MetodoPago == metodoPago)
                .OrderByDescending(p => p.FechaPago)
                .ToListAsync();
        }

        public async Task<Pago> AddAsync(Pago pago)
        {
            _context.Pagos.Add(pago);
            await _context.SaveChangesAsync();
            return pago;
        }

        public async Task<Pago> UpdateAsync(Pago pago)
        {
            _context.Pagos.Update(pago);
            await _context.SaveChangesAsync();
            return pago;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var pago = await _context.Pagos.FindAsync(id);
            if (pago == null)
                return false;

            _context.Pagos.Remove(pago);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Pagos.AnyAsync(p => p.PagoId == id);
        }

        public async Task<decimal> GetTotalIngresosPorFechaAsync(DateTime fecha)
        {
            return await _context.Pagos
                .Where(p => p.FechaPago.Date == fecha.Date && p.EstadoPago == "Pagado")
                .SumAsync(p => p.Monto);
        }

        public async Task<decimal> GetTotalIngresosPorRangoFechasAsync(DateTime fechaInicio, DateTime fechaFin)
        {
            return await _context.Pagos
                .Where(p => p.FechaPago.Date >= fechaInicio.Date &&
                           p.FechaPago.Date <= fechaFin.Date &&
                           p.EstadoPago == "Pagado")
                .SumAsync(p => p.Monto);
        }
    }
}
