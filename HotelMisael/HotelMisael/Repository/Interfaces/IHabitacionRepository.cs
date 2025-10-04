using HotelMisael.Entities;

namespace HotelMisael.Repository.Interfaces
{
        public interface IHabitacionRepository
    {
            Task<Habitacion> GetByIdAsync(int id);
            Task<Habitacion> GetByNumeroAsync(string numero);
            Task<IEnumerable<Habitacion>> GetAllAsync();
            Task<IEnumerable<Habitacion>> GetByTipoAsync(string tipo);
            Task<IEnumerable<Habitacion>> GetByEstadoAsync(string estado);
            Task<Habitacion> AddAsync(Habitacion habitacion);
            Task<Habitacion> UpdateAsync(Habitacion habitacion);
            Task<bool> DeleteAsync(int id);
            Task<bool> ExistsAsync(int id);
            Task<bool> NumeroExistsAsync(string numero, int excludeId = 0);
            Task<IEnumerable<Habitacion>> GetDisponiblesAsync();
        }
}

