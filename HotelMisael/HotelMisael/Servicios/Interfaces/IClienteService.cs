using HotelMisael.Entities;

namespace HotelMisael.Servicios.Interfaces
{
        public interface IClienteService
        {
            Task<Cliente> CrearClienteAsync(Cliente cliente);
            Task<Cliente> ActualizarClienteAsync(Cliente cliente);
            Task<bool> EliminarClienteAsync(int id);
            Task<Cliente> ObtenerClientePorIdAsync(int id);
            Task<Cliente> ObtenerClientePorDocumentoAsync(string documento);
            Task<IEnumerable<Cliente>> ObtenerTodosClientesAsync();
            Task<IEnumerable<Cliente>> BuscarClientesPorNombreAsync(string nombre);
            Task<bool> ExisteClienteAsync(int id);
            Task<bool> ExisteDocumentoAsync(string documento, int excludeId = 0);
        }
    
}
