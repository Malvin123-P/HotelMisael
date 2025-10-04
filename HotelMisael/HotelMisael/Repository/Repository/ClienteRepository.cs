using HotelMisael.Controllers;
using HotelMisael.Entities;
using HotelMisael.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HotelMisael.Repository.Repository
{
        public class ClienteRepository : IClienteRepository
        {
            private readonly HotelMisaelDbContext _context;

            public ClienteRepository(HotelMisaelDbContext context)
            {
                _context = context;
            }

            public async Task<Cliente> GetByIdAsync(int id)
            {
                return await _context.Clientes
                    .Include(c => c.Reservas)
                    .FirstOrDefaultAsync(c => c.ClienteId == id);
            }

            public async Task<Cliente> GetByDocumentoAsync(string documento)
            {
                return await _context.Clientes
                    .FirstOrDefaultAsync(c => c.DocumentoIdentidad == documento);
            }

            public async Task<IEnumerable<Cliente>> GetAllAsync()
            {
                return await _context.Clientes
                    .OrderBy(c => c.NombreCompleto)
                    .ToListAsync();
            }

            public async Task<IEnumerable<Cliente>> GetByNombreAsync(string nombre)
            {
                return await _context.Clientes
                    .Where(c => c.NombreCompleto.Contains(nombre))
                    .OrderBy(c => c.NombreCompleto)
                    .ToListAsync();
            }

            public async Task<Cliente> AddAsync(Cliente cliente)
            {
                _context.Clientes.Add(cliente);
                await _context.SaveChangesAsync();
                return cliente;
            }

            public async Task<Cliente> UpdateAsync(Cliente cliente)
            {
                _context.Clientes.Update(cliente);
                await _context.SaveChangesAsync();
                return cliente;
            }

            public async Task<bool> DeleteAsync(int id)
            {
                var cliente = await _context.Clientes.FindAsync(id);
                if (cliente == null)
                    return false;

                _context.Clientes.Remove(cliente);
                await _context.SaveChangesAsync();
                return true;
            }

            public async Task<bool> ExistsAsync(int id)
            {
                return await _context.Clientes.AnyAsync(c => c.ClienteId == id);
            }

            public async Task<bool> DocumentoExistsAsync(string documento, int excludeId = 0)
            {
                return await _context.Clientes
                    .AnyAsync(c => c.DocumentoIdentidad == documento && c.ClienteId != excludeId);
            }
        }
}

