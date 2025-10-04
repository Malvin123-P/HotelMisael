using HotelMisael.Entities;
using HotelMisael.Repository.Interfaces;
using HotelMisael.Servicios.Interfaces;

namespace HotelMisael.Servicios.Services
{

        public class HabitacionService : IHabitacionService
        {
            private readonly IHabitacionRepository _habitacionRepository;

            public HabitacionService(IHabitacionRepository habitacionRepository)
            {
                _habitacionRepository = habitacionRepository;
            }

            public async Task<Habitacion> CrearHabitacionAsync(Habitacion habitacion)
            {
                // Validar que el número no exista
                if (await _habitacionRepository.NumeroExistsAsync(habitacion.NumeroHabitacion))
                {
                    throw new InvalidOperationException($"Ya existe una habitación con el número {habitacion.NumeroHabitacion}");
                }

                // Validar datos requeridos
                if (string.IsNullOrWhiteSpace(habitacion.NumeroHabitacion))
                {
                    throw new ArgumentException("El número de habitación es requerido");
                }

                if (habitacion.Capacidad <= 0)
                {
                    throw new ArgumentException("La capacidad debe ser mayor a 0");
                }

                if (habitacion.PrecioPorNoche <= 0)
                {
                    throw new ArgumentException("El precio por noche debe ser mayor a 0");
                }

                return await _habitacionRepository.AddAsync(habitacion);
            }

            public async Task<Habitacion> ActualizarHabitacionAsync(Habitacion habitacion)
            {
                // Validar que la habitación exista
                var existingHabitacion = await _habitacionRepository.GetByIdAsync(habitacion.HabitacionId);
                if (existingHabitacion == null)
                {
                    throw new KeyNotFoundException($"Habitación con ID {habitacion.HabitacionId} no encontrada");
                }

                // Validar que el número no esté en uso por otra habitación
                if (await _habitacionRepository.NumeroExistsAsync(habitacion.NumeroHabitacion, habitacion.HabitacionId))
                {
                    throw new InvalidOperationException($"Ya existe otra habitación con el número {habitacion.NumeroHabitacion}");
                }

                // Actualizar propiedades
                existingHabitacion.NumeroHabitacion = habitacion.NumeroHabitacion;
                existingHabitacion.TipoHabitacion = habitacion.TipoHabitacion;
                existingHabitacion.Capacidad = habitacion.Capacidad;
                existingHabitacion.PrecioPorNoche = habitacion.PrecioPorNoche;
                existingHabitacion.Estado = habitacion.Estado;
                existingHabitacion.Descripcion = habitacion.Descripcion;

                return await _habitacionRepository.UpdateAsync(existingHabitacion);
            }

            public async Task<bool> EliminarHabitacionAsync(int id)
            {
                var habitacion = await _habitacionRepository.GetByIdAsync(id);
                if (habitacion == null)
                {
                    throw new KeyNotFoundException($"Habitación con ID {id} no encontrada");
                }

                // Validar que no tenga reservas activas
                if (habitacion.Reservas != null && habitacion.Reservas.Any(r =>
                    r.EstadoReserva == "Confirmada" || r.EstadoReserva == "Pendiente"))
                {
                    throw new InvalidOperationException("No se puede eliminar una habitación con reservas activas o pendientes");
                }

                return await _habitacionRepository.DeleteAsync(id);
            }

            public async Task<Habitacion> ObtenerHabitacionPorIdAsync(int id)
            {
                var habitacion = await _habitacionRepository.GetByIdAsync(id);
                if (habitacion == null)
                {
                    throw new KeyNotFoundException($"Habitación con ID {id} no encontrada");
                }
                return habitacion;
            }

            public async Task<Habitacion> ObtenerHabitacionPorNumeroAsync(string numero)
            {
                var habitacion = await _habitacionRepository.GetByNumeroAsync(numero);
                if (habitacion == null)
                {
                    throw new KeyNotFoundException($"Habitación con número {numero} no encontrada");
                }
                return habitacion;
            }

            public async Task<IEnumerable<Habitacion>> ObtenerTodasHabitacionesAsync()
            {
                return await _habitacionRepository.GetAllAsync();
            }

            public async Task<IEnumerable<Habitacion>> ObtenerHabitacionesPorTipoAsync(string tipo)
            {
                if (string.IsNullOrWhiteSpace(tipo))
                {
                    return await _habitacionRepository.GetAllAsync();
                }

                return await _habitacionRepository.GetByTipoAsync(tipo);
            }

            public async Task<IEnumerable<Habitacion>> ObtenerHabitacionesPorEstadoAsync(string estado)
            {
                if (string.IsNullOrWhiteSpace(estado))
                {
                    return await _habitacionRepository.GetAllAsync();
                }

                return await _habitacionRepository.GetByEstadoAsync(estado);
            }

            public async Task<IEnumerable<Habitacion>> ObtenerHabitacionesDisponiblesAsync()
            {
                return await _habitacionRepository.GetDisponiblesAsync();
            }

            public async Task<bool> ExisteHabitacionAsync(int id)
            {
                return await _habitacionRepository.ExistsAsync(id);
            }

            public async Task<bool> ExisteNumeroAsync(string numero, int excludeId = 0)
            {
                return await _habitacionRepository.NumeroExistsAsync(numero, excludeId);
            }

            public async Task<bool> CambiarEstadoHabitacionAsync(int id, string estado)
            {
                var habitacion = await _habitacionRepository.GetByIdAsync(id);
                if (habitacion == null)
                {
                    throw new KeyNotFoundException($"Habitación con ID {id} no encontrada");
                }

                habitacion.Estado = estado;
                await _habitacionRepository.UpdateAsync(habitacion);
                return true;
            }
        }
    
}
