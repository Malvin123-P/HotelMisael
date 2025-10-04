using HotelMisael.Entities;

namespace HotelMisael.Repository.Interfaces
{
    public interface IClienteRepository
    {
        Task<Cliente> GetByIdAsync(int id);
        Task<Cliente> GetByDocumentoAsync(string documento);
        Task<IEnumerable<Cliente>> GetAllAsync();
        Task<IEnumerable<Cliente>> GetByNombreAsync(string nombre);
        Task<Cliente> AddAsync(Cliente cliente);
        Task<Cliente> UpdateAsync(Cliente cliente);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<bool> DocumentoExistsAsync(string documento, int excludeId = 0);
    }
}
