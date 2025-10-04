using HotelMisael.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HotelMisael.Interfaces
{
    public interface IServicioService
    {
        Task<Servicio> CrearServicioAsync(Servicio servicio);
        Task<Servicio> ActualizarServicioAsync(Servicio servicio);
        Task<bool> EliminarServicioAsync(int id);
        Task<Servicio> ObtenerServicioPorIdAsync(int id);
        Task<Servicio> ObtenerServicioPorNombreAsync(string nombre);
        Task<IEnumerable<Servicio>> ObtenerTodosServiciosAsync();
        Task<IEnumerable<Servicio>> ObtenerServiciosActivosAsync();
        Task<IEnumerable<Servicio>> ObtenerServiciosPorEstadoAsync(string estado);
        Task<IEnumerable<Servicio>> ObtenerServiciosPorCategoriaAsync(string categoria);
        Task<IEnumerable<Servicio>> ObtenerServiciosPorUnidadAsync(string unidad);
        Task<bool> ExisteServicioAsync(int id);
        Task<bool> ExisteNombreAsync(string nombre, int excludeId = 0);
        Task<bool> CambiarEstadoServicioAsync(int id, string estado);
        Task<IEnumerable<string>> ObtenerCategoriasAsync();
        Task<ServicioEstadisticas> ObtenerEstadisticasAsync();
        Task<int> GetTotalServiciosActivosAsync();
    }

    public class ServicioEstadisticas
    {
        public int TotalServicios { get; set; }
        public int ServiciosActivos { get; set; }
        public int ServiciosInactivos { get; set; }
        public decimal PrecioPromedio { get; set; }
        public string ServicioMasCaro { get; set; }
        public string ServicioMasBarato { get; set; }
        public int TotalCategorias { get; set; }
        public Dictionary<string, int> ServiciosPorCategoria { get; set; }
        public Dictionary<string, int> ServiciosPorUnidad { get; set; }
    }
}