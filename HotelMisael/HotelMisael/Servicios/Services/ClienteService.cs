using HotelMisael.Entities;
using HotelMisael.Repository.Interfaces;
using HotelMisael.Servicios.Interfaces;

namespace HotelMisael.Servicios.Services
{

        public class ClienteService : IClienteService
        {
            private readonly IClienteRepository _clienteRepository;

            public ClienteService(IClienteRepository clienteRepository)
            {
                _clienteRepository = clienteRepository;
            }

            public async Task<Cliente> CrearClienteAsync(Cliente cliente)
            {
                // Validar que el documento no exista
                if (await _clienteRepository.DocumentoExistsAsync(cliente.DocumentoIdentidad))
                {
                    throw new InvalidOperationException($"Ya existe un cliente con el documento {cliente.DocumentoIdentidad}");
                }

                // Validar datos requeridos
                if (string.IsNullOrWhiteSpace(cliente.NombreCompleto))
                {
                    throw new ArgumentException("El nombre completo es requerido");
                }

                if (string.IsNullOrWhiteSpace(cliente.DocumentoIdentidad))
                {
                    throw new ArgumentException("El documento de identidad es requerido");
                }

                cliente.FechaRegistro = DateTime.Now;
                return await _clienteRepository.AddAsync(cliente);
            }

            public async Task<Cliente> ActualizarClienteAsync(Cliente cliente)
            {
                // Validar que el cliente exista
                var existingCliente = await _clienteRepository.GetByIdAsync(cliente.ClienteId);
                if (existingCliente == null)
                {
                    throw new KeyNotFoundException($"Cliente con ID {cliente.ClienteId} no encontrado");
                }

                // Validar que el documento no esté en uso por otro cliente
                if (await _clienteRepository.DocumentoExistsAsync(cliente.DocumentoIdentidad, cliente.ClienteId))
                {
                    throw new InvalidOperationException($"Ya existe otro cliente con el documento {cliente.DocumentoIdentidad}");
                }

                // Actualizar propiedades
                existingCliente.NombreCompleto = cliente.NombreCompleto;
                existingCliente.DocumentoIdentidad = cliente.DocumentoIdentidad;
                existingCliente.Correo = cliente.Correo;
                existingCliente.Telefono = cliente.Telefono;
                existingCliente.Direccion = cliente.Direccion;

                return await _clienteRepository.UpdateAsync(existingCliente);
            }

            public async Task<bool> EliminarClienteAsync(int id)
            {
                var cliente = await _clienteRepository.GetByIdAsync(id);
                if (cliente == null)
                {
                    throw new KeyNotFoundException($"Cliente con ID {id} no encontrado");
                }

                // Validar que no tenga reservas activas
                if (cliente.Reservas != null && cliente.Reservas.Any(r =>
                    r.EstadoReserva == "Confirmada" || r.EstadoReserva == "Pendiente"))
                {
                    throw new InvalidOperationException("No se puede eliminar un cliente con reservas activas o pendientes");
                }

                return await _clienteRepository.DeleteAsync(id);
            }

            public async Task<Cliente> ObtenerClientePorIdAsync(int id)
            {
                var cliente = await _clienteRepository.GetByIdAsync(id);
                if (cliente == null)
                {
                    throw new KeyNotFoundException($"Cliente con ID {id} no encontrado");
                }
                return cliente;
            }

            public async Task<Cliente> ObtenerClientePorDocumentoAsync(string documento)
            {
                var cliente = await _clienteRepository.GetByDocumentoAsync(documento);
                if (cliente == null)
                {
                    throw new KeyNotFoundException($"Cliente con documento {documento} no encontrado");
                }
                return cliente;
            }

            public async Task<IEnumerable<Cliente>> ObtenerTodosClientesAsync()
            {
                return await _clienteRepository.GetAllAsync();
            }

            public async Task<IEnumerable<Cliente>> BuscarClientesPorNombreAsync(string nombre)
            {
                if (string.IsNullOrWhiteSpace(nombre))
                {
                    return await _clienteRepository.GetAllAsync();
                }

                return await _clienteRepository.GetByNombreAsync(nombre);
            }

            public async Task<bool> ExisteClienteAsync(int id)
            {
                return await _clienteRepository.ExistsAsync(id);
            }

            public async Task<bool> ExisteDocumentoAsync(string documento, int excludeId = 0)
            {
                return await _clienteRepository.DocumentoExistsAsync(documento, excludeId);
            }
        }
}
