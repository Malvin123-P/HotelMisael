using HotelMisael.Entities;
using HotelMisael.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HotelMisael.Interfaces
{
    public interface IServicioRepository
    {
        Task<Servicio> GetByIdAsync(int id);
        Task<Servicio> GetByNombreAsync(string nombre);
        Task<IEnumerable<Servicio>> GetAllAsync();
        Task<IEnumerable<Servicio>> GetActivosAsync();
        Task<IEnumerable<Servicio>> GetByEstadoAsync(string estado);
        Task<IEnumerable<Servicio>> GetByCategoriaAsync(string categoria);
        Task<IEnumerable<Servicio>> GetByUnidadAsync(string unidad);
        Task<Servicio> AddAsync(Servicio servicio);
        Task<Servicio> UpdateAsync(Servicio servicio);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<bool> NombreExistsAsync(string nombre, int excludeId = 0);
        Task<IEnumerable<string>> GetCategoriasAsync();
        Task<int> GetTotalServiciosActivosAsync();
    }
}