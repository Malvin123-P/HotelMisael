using HotelMisael.Controllers;
using HotelMisael.Entities;
using HotelMisael.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HotelMisael.Repository.Repository
{

        public class HabitacionRepository : IHabitacionRepository
        {
            private readonly HotelMisaelDbContext _context;

            public HabitacionRepository(HotelMisaelDbContext context)
            {
                _context = context;
            }

            public async Task<Habitacion> GetByIdAsync(int id)
            {
                return await _context.Habitaciones
                    .Include(h => h.Reservas)
                    .FirstOrDefaultAsync(h => h.HabitacionId == id);
            }

            public async Task<Habitacion> GetByNumeroAsync(string numero)
            {
                return await _context.Habitaciones
                    .FirstOrDefaultAsync(h => h.NumeroHabitacion == numero);
            }

            public async Task<IEnumerable<Habitacion>> GetAllAsync()
            {
                return await _context.Habitaciones
                    .Include(h => h.Reservas)
                    .OrderBy(h => h.NumeroHabitacion)
                    .ToListAsync();
            }

            public async Task<IEnumerable<Habitacion>> GetByTipoAsync(string tipo)
            {
                return await _context.Habitaciones
                    .Where(h => h.TipoHabitacion.Contains(tipo))
                    .OrderBy(h => h.NumeroHabitacion)
                    .ToListAsync();
            }

            public async Task<IEnumerable<Habitacion>> GetByEstadoAsync(string estado)
            {
                return await _context.Habitaciones
                    .Where(h => h.Estado == estado)
                    .OrderBy(h => h.NumeroHabitacion)
                    .ToListAsync();
            }

            public async Task<IEnumerable<Habitacion>> GetDisponiblesAsync()
            {
                return await _context.Habitaciones
                    .Where(h => h.Estado == "Disponible")
                    .OrderBy(h => h.NumeroHabitacion)
                    .ToListAsync();
            }

            public async Task<Habitacion> AddAsync(Habitacion habitacion)
            {
                _context.Habitaciones.Add(habitacion);
                await _context.SaveChangesAsync();
                return habitacion;
            }

            public async Task<Habitacion> UpdateAsync(Habitacion habitacion)
            {
                _context.Habitaciones.Update(habitacion);
                await _context.SaveChangesAsync();
                return habitacion;
            }

            public async Task<bool> DeleteAsync(int id)
            {
                var habitacion = await _context.Habitaciones.FindAsync(id);
                if (habitacion == null)
                    return false;

                _context.Habitaciones.Remove(habitacion);
                await _context.SaveChangesAsync();
                return true;
            }

            public async Task<bool> ExistsAsync(int id)
            {
                return await _context.Habitaciones.AnyAsync(h => h.HabitacionId == id);
            }

            public async Task<bool> NumeroExistsAsync(string numero, int excludeId = 0)
            {
                return await _context.Habitaciones
                    .AnyAsync(h => h.NumeroHabitacion == numero && h.HabitacionId != excludeId);
            }
        }
    
}
