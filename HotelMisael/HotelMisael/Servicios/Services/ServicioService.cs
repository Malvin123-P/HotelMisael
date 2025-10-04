using HotelMisael.Entities;
using HotelMisael.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HotelMisael.Services
{
    public class ServicioService : IServicioService
    {
        private readonly IServicioRepository _servicioRepository;

        public ServicioService(IServicioRepository servicioRepository)
        {
            _servicioRepository = servicioRepository;
        }

        public async Task<Servicio> CrearServicioAsync(Servicio servicio)
        {
            // Validar que el nombre no exista
            if (await _servicioRepository.NombreExistsAsync(servicio.NombreServicio))
            {
                throw new InvalidOperationException($"Ya existe un servicio con el nombre '{servicio.NombreServicio}'");
            }

            // Validar datos requeridos
            if (string.IsNullOrWhiteSpace(servicio.NombreServicio))
            {
                throw new ArgumentException("El nombre del servicio es requerido");
            }

            if (servicio.Precio <= 0)
            {
                throw new ArgumentException("El precio debe ser mayor a 0");
            }

            if (string.IsNullOrWhiteSpace(servicio.Unidad))
            {
                throw new ArgumentException("La unidad es requerida");
            }

            return await _servicioRepository.AddAsync(servicio);
        }

        public async Task<Servicio> ActualizarServicioAsync(Servicio servicio)
        {
            // Validar que el servicio exista
            var existingServicio = await _servicioRepository.GetByIdAsync(servicio.ServicioId);
            if (existingServicio == null)
            {
                throw new KeyNotFoundException($"Servicio con ID {servicio.ServicioId} no encontrado");
            }

            // Validar que el nombre no esté en uso por otro servicio
            if (await _servicioRepository.NombreExistsAsync(servicio.NombreServicio, servicio.ServicioId))
            {
                throw new InvalidOperationException($"Ya existe otro servicio con el nombre '{servicio.NombreServicio}'");
            }

            // Actualizar propiedades
            existingServicio.NombreServicio = servicio.NombreServicio;
            existingServicio.Precio = servicio.Precio;
            existingServicio.Unidad = servicio.Unidad;
            existingServicio.Estado = servicio.Estado;

            return await _servicioRepository.UpdateAsync(existingServicio);
        }

        public async Task<bool> EliminarServicioAsync(int id)
        {
            var servicio = await _servicioRepository.GetByIdAsync(id);
            if (servicio == null)
            {
                throw new KeyNotFoundException($"Servicio con ID {id} no encontrado");
            }

            // Validar que no tenga consumos asociados
            if (servicio.Consumos != null && servicio.Consumos.Any())
            {
                throw new InvalidOperationException("No se puede eliminar un servicio que tiene consumos registrados");
            }

            return await _servicioRepository.DeleteAsync(id);
        }

        public async Task<Servicio> ObtenerServicioPorIdAsync(int id)
        {
            var servicio = await _servicioRepository.GetByIdAsync(id);
            if (servicio == null)
            {
                throw new KeyNotFoundException($"Servicio con ID {id} no encontrado");
            }
            return servicio;
        }

        public async Task<Servicio> ObtenerServicioPorNombreAsync(string nombre)
        {
            var servicio = await _servicioRepository.GetByNombreAsync(nombre);
            if (servicio == null)
            {
                throw new KeyNotFoundException($"Servicio '{nombre}' no encontrado");
            }
            return servicio;
        }

        public async Task<IEnumerable<Servicio>> ObtenerTodosServiciosAsync()
        {
            return await _servicioRepository.GetAllAsync();
        }

        public async Task<IEnumerable<Servicio>> ObtenerServiciosActivosAsync()
        {
            return await _servicioRepository.GetActivosAsync();
        }

        public async Task<IEnumerable<Servicio>> ObtenerServiciosPorEstadoAsync(string estado)
        {
            if (string.IsNullOrWhiteSpace(estado))
            {
                return await _servicioRepository.GetAllAsync();
            }

            return await _servicioRepository.GetByEstadoAsync(estado);
        }

        public async Task<IEnumerable<Servicio>> ObtenerServiciosPorCategoriaAsync(string categoria)
        {
            // Si no existe la propiedad Categoria, devolver todos
            return await _servicioRepository.GetAllAsync();
        }

        public async Task<IEnumerable<Servicio>> ObtenerServiciosPorUnidadAsync(string unidad)
        {
            if (string.IsNullOrWhiteSpace(unidad))
            {
                return await _servicioRepository.GetAllAsync();
            }

            return await _servicioRepository.GetByUnidadAsync(unidad);
        }

        public async Task<bool> ExisteServicioAsync(int id)
        {
            return await _servicioRepository.ExistsAsync(id);
        }

        public async Task<bool> ExisteNombreAsync(string nombre, int excludeId = 0)
        {
            return await _servicioRepository.NombreExistsAsync(nombre, excludeId);
        }

        public async Task<bool> CambiarEstadoServicioAsync(int id, string estado)
        {
            var servicio = await _servicioRepository.GetByIdAsync(id);
            if (servicio == null)
            {
                throw new KeyNotFoundException($"Servicio con ID {id} no encontrado");
            }

            servicio.Estado = estado;
            await _servicioRepository.UpdateAsync(servicio);
            return true;
        }

        public async Task<IEnumerable<string>> ObtenerCategoriasAsync()
        {
            return await _servicioRepository.GetCategoriasAsync();
        }

        public async Task<ServicioEstadisticas> ObtenerEstadisticasAsync()
        {
            var servicios = await _servicioRepository.GetAllAsync();
            var serviciosActivos = await _servicioRepository.GetActivosAsync();

            var servicioMasCaro = servicios.OrderByDescending(s => s.Precio).FirstOrDefault();
            var servicioMasBarato = servicios.Where(s => s.Precio > 0).OrderBy(s => s.Precio).FirstOrDefault();

            var serviciosPorUnidad = servicios
                .GroupBy(s => s.Unidad)
                .ToDictionary(g => g.Key, g => g.Count());

            return new ServicioEstadisticas
            {
                TotalServicios = servicios.Count(),
                ServiciosActivos = serviciosActivos.Count(),
                ServiciosInactivos = servicios.Count(s => s.Estado != "Activo"),
                PrecioPromedio = servicios.Any() ? servicios.Average(s => s.Precio) : 0,
                ServicioMasCaro = servicioMasCaro?.NombreServicio ?? "N/A",
                ServicioMasBarato = servicioMasBarato?.NombreServicio ?? "N/A",
                TotalCategorias = 0,
                ServiciosPorCategoria = new Dictionary<string, int>(),
                ServiciosPorUnidad = serviciosPorUnidad
            };
        }

        public async Task<int> GetTotalServiciosActivosAsync()
        {
            return await _servicioRepository.GetTotalServiciosActivosAsync();
        }
    }
}