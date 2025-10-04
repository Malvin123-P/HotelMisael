using HotelMisael.Entities;

namespace HotelMisael.Servicios.Interfaces
{
        public interface IHabitacionService
        {
            Task<Habitacion> CrearHabitacionAsync(Habitacion habitacion);
            Task<Habitacion> ActualizarHabitacionAsync(Habitacion habitacion);
            Task<bool> EliminarHabitacionAsync(int id);
            Task<Habitacion> ObtenerHabitacionPorIdAsync(int id);
            Task<Habitacion> ObtenerHabitacionPorNumeroAsync(string numero);
            Task<IEnumerable<Habitacion>> ObtenerTodasHabitacionesAsync();
            Task<IEnumerable<Habitacion>> ObtenerHabitacionesPorTipoAsync(string tipo);
            Task<IEnumerable<Habitacion>> ObtenerHabitacionesPorEstadoAsync(string estado);
            Task<IEnumerable<Habitacion>> ObtenerHabitacionesDisponiblesAsync();
            Task<bool> ExisteHabitacionAsync(int id);
            Task<bool> ExisteNumeroAsync(string numero, int excludeId = 0);
            Task<bool> CambiarEstadoHabitacionAsync(int id, string estado);
        }
    
}

