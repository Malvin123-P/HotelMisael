using HotelMisael.DTOs;
using HotelMisael.Entities;
using HotelMisael.Servicios.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HotelMisael.Controllers
{
    public class ClientesController : Controller
    {
        private readonly IClienteService _clienteService;

        public ClientesController(IClienteService clienteService)
        {
            _clienteService = clienteService;
        }

        // GET: Clientes
        public async Task<IActionResult> Index()
        {
            var clientes = await _clienteService.ObtenerTodosClientesAsync();
            return View(clientes);
        }

        // GET: Clientes/Details/5
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var cliente = await _clienteService.ObtenerClientePorIdAsync(id);
                return View(cliente);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        // GET: Clientes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Clientes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ClienteCreateDto clienteDto)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var cliente = new Cliente
                    {
                        NombreCompleto = clienteDto.NombreCompleto,
                        DocumentoIdentidad = clienteDto.DocumentoIdentidad,
                        Correo = clienteDto.Correo,
                        Telefono = clienteDto.Telefono,
                        Direccion = clienteDto.Direccion
                    };

                    await _clienteService.CrearClienteAsync(cliente);
                    return RedirectToAction(nameof(Index));
                }
                catch (System.Exception ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }
            return View(clienteDto);
        }

        // GET: Clientes/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var cliente = await _clienteService.ObtenerClientePorIdAsync(id);
                var clienteDto = new ClienteUpdateDto
                {
                    ClienteId = cliente.ClienteId,
                    NombreCompleto = cliente.NombreCompleto,
                    DocumentoIdentidad = cliente.DocumentoIdentidad,
                    Correo = cliente.Correo,
                    Telefono = cliente.Telefono,
                    Direccion = cliente.Direccion
                };
                return View(clienteDto);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        // POST: Clientes/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ClienteUpdateDto clienteDto)
        {
            if (id != clienteDto.ClienteId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var cliente = new Cliente
                    {
                        ClienteId = clienteDto.ClienteId,
                        NombreCompleto = clienteDto.NombreCompleto,
                        DocumentoIdentidad = clienteDto.DocumentoIdentidad,
                        Correo = clienteDto.Correo,
                        Telefono = clienteDto.Telefono,
                        Direccion = clienteDto.Direccion
                    };

                    await _clienteService.ActualizarClienteAsync(cliente);
                    return RedirectToAction(nameof(Index));
                }
                catch (System.Exception ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }
            return View(clienteDto);
        }

        // AJAX: Buscar clientes
        [HttpGet]
        public async Task<IActionResult> BuscarClientes(string nombre)
        {
            var clientes = await _clienteService.BuscarClientesPorNombreAsync(nombre);
            return PartialView("_ClientesTable", clientes);
        }

        // Partial View para la tabla de clientes
        public IActionResult _ClientesTable(IEnumerable<ClienteDto> clientes)
        {
            return PartialView(clientes);
        }
    }
}
