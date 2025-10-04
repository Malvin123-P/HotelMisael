using HotelMisael.Entities;
using HotelMisael.Interfaces;
using HotelMisael.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HotelMisael.Services
{
    public class PagoService : IPagoService
    {
        private readonly IPagoRepository _pagoRepository;
        private readonly IReservaService _reservaService;

        public PagoService(IPagoRepository pagoRepository, IReservaService reservaService)
        {
            _pagoRepository = pagoRepository;
            _reservaService = reservaService;
        }

        public async Task<Pago> CrearPagoAsync(Pago pago)
        {
            // Validar que la reserva exista
            var reserva = await _reservaService.ObtenerReservaPorIdAsync(pago.ReservaId);
            if (reserva == null)
            {
                throw new KeyNotFoundException($"Reserva con ID {pago.ReservaId} no encontrada");
            }

            // Validar datos requeridos
            if (pago.Monto <= 0)
            {
                throw new ArgumentException("El monto debe ser mayor a 0");
            }

            if (string.IsNullOrWhiteSpace(pago.MetodoPago))
            {
                throw new ArgumentException("El método de pago es requerido");
            }

            if (string.IsNullOrWhiteSpace(pago.EstadoPago))
            {
                throw new ArgumentException("El estado del pago es requerido");
            }

            pago.FechaPago = DateTime.Now;

            return await _pagoRepository.AddAsync(pago);
        }

        public async Task<Pago> ActualizarPagoAsync(Pago pago)
        {
            // Validar que el pago exista
            var existingPago = await _pagoRepository.GetByIdAsync(pago.PagoId);
            if (existingPago == null)
            {
                throw new KeyNotFoundException($"Pago con ID {pago.PagoId} no encontrado");
            }

            // Validar que la reserva exista
            var reserva = await _reservaService.ObtenerReservaPorIdAsync(pago.ReservaId);
            if (reserva == null)
            {
                throw new KeyNotFoundException($"Reserva con ID {pago.ReservaId} no encontrada");
            }

            // Actualizar propiedades
            existingPago.ReservaId = pago.ReservaId;
            existingPago.Monto = pago.Monto;
            existingPago.FechaPago = pago.FechaPago;
            existingPago.MetodoPago = pago.MetodoPago;
            existingPago.EstadoPago = pago.EstadoPago;
            existingPago.UsuarioRegistro = pago.UsuarioRegistro;

            return await _pagoRepository.UpdateAsync(existingPago);
        }

        public async Task<bool> EliminarPagoAsync(int id)
        {
            var pago = await _pagoRepository.GetByIdAsync(id);
            if (pago == null)
            {
                throw new KeyNotFoundException($"Pago con ID {id} no encontrado");
            }

            // Validar que no sea un pago procesado
            if (pago.EstadoPago == "Pagado")
            {
                throw new InvalidOperationException("No se puede eliminar un pago que ya ha sido procesado");
            }

            return await _pagoRepository.DeleteAsync(id);
        }

        public async Task<Pago> ObtenerPagoPorIdAsync(int id)
        {
            var pago = await _pagoRepository.GetByIdAsync(id);
            if (pago == null)
            {
                throw new KeyNotFoundException($"Pago con ID {id} no encontrado");
            }
            return pago;
        }

        public async Task<IEnumerable<Pago>> ObtenerTodosPagosAsync()
        {
            return await _pagoRepository.GetAllAsync();
        }

        public async Task<IEnumerable<Pago>> ObtenerPagosPorReservaAsync(int reservaId)
        {
            return await _pagoRepository.GetByReservaIdAsync(reservaId);
        }

        public async Task<IEnumerable<Pago>> ObtenerPagosPorFechaAsync(DateTime fecha)
        {
            return await _pagoRepository.GetByFechaAsync(fecha);
        }

        public async Task<IEnumerable<Pago>> ObtenerPagosPorRangoFechasAsync(DateTime fechaInicio, DateTime fechaFin)
        {
            return await _pagoRepository.GetByRangoFechasAsync(fechaInicio, fechaFin);
        }

        public async Task<IEnumerable<Pago>> ObtenerPagosPorEstadoAsync(string estado)
        {
            return await _pagoRepository.GetByEstadoAsync(estado);
        }

        public async Task<IEnumerable<Pago>> ObtenerPagosPorMetodoAsync(string metodoPago)
        {
            return await _pagoRepository.GetByMetodoPagoAsync(metodoPago);
        }

        public async Task<bool> ExistePagoAsync(int id)
        {
            return await _pagoRepository.ExistsAsync(id);
        }

        public async Task<decimal> ObtenerTotalIngresosHoyAsync()
        {
            return await _pagoRepository.GetTotalIngresosPorFechaAsync(DateTime.Today);
        }

        public async Task<decimal> ObtenerTotalIngresosMesAsync()
        {
            var inicioMes = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            var finMes = inicioMes.AddMonths(1).AddDays(-1);
            return await _pagoRepository.GetTotalIngresosPorRangoFechasAsync(inicioMes, finMes);
        }

        public async Task<bool> ProcesarReembolsoAsync(int pagoId)
        {
            var pago = await _pagoRepository.GetByIdAsync(pagoId);
            if (pago == null)
            {
                throw new KeyNotFoundException($"Pago con ID {pagoId} no encontrado");
            }

            if (pago.EstadoPago != "Pagado")
            {
                throw new InvalidOperationException("Solo se pueden reembolsar pagos con estado 'Pagado'");
            }

            pago.EstadoPago = "Reembolsado";
            await _pagoRepository.UpdateAsync(pago);
            return true;
        }
    }
}
