using HotelMisael.Controllers;
using HotelMisael.Entities;
using HotelMisael.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HotelMisael.Repositories
{
    public class ServicioRepository : IServicioRepository
    {
        private readonly HotelMisaelDbContext _context;

        public ServicioRepository(HotelMisaelDbContext context)
        {
            _context = context;
        }

        public async Task<Servicio> GetByIdAsync(int id)
        {
            return await _context.Servicios
                .Include(s => s.Consumos)
                .FirstOrDefaultAsync(s => s.ServicioId == id);
        }

        public async Task<Servicio> GetByNombreAsync(string nombre)
        {
            return await _context.Servicios
                .FirstOrDefaultAsync(s => s.NombreServicio.ToLower() == nombre.ToLower());
        }

        public async Task<IEnumerable<Servicio>> GetAllAsync()
        {
            return await _context.Servicios
                .Include(s => s.Consumos)
                .OrderBy(s => s.NombreServicio)
                .ToListAsync();
        }

        public async Task<IEnumerable<Servicio>> GetActivosAsync()
        {
            return await _context.Servicios
                .Where(s => s.Estado == "Activo")
                .OrderBy(s => s.NombreServicio)
                .ToListAsync();
        }

        public async Task<IEnumerable<Servicio>> GetByEstadoAsync(string estado)
        {
            return await _context.Servicios
                .Where(s => s.Estado == estado)
                .OrderBy(s => s.NombreServicio)
                .ToListAsync();
        }

        public async Task<IEnumerable<Servicio>> GetByCategoriaAsync(string categoria)
        {
            return await _context.Servicios
                .Where(s => s.Categoria == categoria)
                .OrderBy(s => s.NombreServicio)
                .ToListAsync();
        }

        public async Task<IEnumerable<Servicio>> GetByUnidadAsync(string unidad)
        {
            return await _context.Servicios
                .Where(s => s.Unidad == unidad)
                .OrderBy(s => s.NombreServicio)
                .ToListAsync();
        }

        public async Task<Servicio> AddAsync(Servicio servicio)
        {
            _context.Servicios.Add(servicio);
            await _context.SaveChangesAsync();
            return servicio;
        }

        public async Task<Servicio> UpdateAsync(Servicio servicio)
        {
            _context.Servicios.Update(servicio);
            await _context.SaveChangesAsync();
            return servicio;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var servicio = await _context.Servicios.FindAsync(id);
            if (servicio == null)
                return false;

            _context.Servicios.Remove(servicio);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Servicios.AnyAsync(s => s.ServicioId == id);
        }

        public async Task<bool> NombreExistsAsync(string nombre, int excludeId = 0)
        {
            return await _context.Servicios
                .AnyAsync(s => s.NombreServicio.ToLower() == nombre.ToLower() && s.ServicioId != excludeId);
        }

        public async Task<IEnumerable<string>> GetCategoriasAsync()
        {
            return await _context.Servicios
                .Where(s => !string.IsNullOrEmpty(s.Categoria))
                .Select(s => s.Categoria)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();
        }

        public async Task<int> GetTotalServiciosActivosAsync()
        {
            return await _context.Servicios
                .CountAsync(s => s.Estado == "Activo");
        }
    }
}