
    using global::HotelMisael.Entities;
    using HotelMisael.Models;
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    namespace HotelMisael.Interfaces
    {
        public interface IPagoService
        {
            Task<Pago> CrearPagoAsync(Pago pago);
            Task<Pago> ActualizarPagoAsync(Pago pago);
            Task<bool> EliminarPagoAsync(int id);
            Task<Pago> ObtenerPagoPorIdAsync(int id);
            Task<IEnumerable<Pago>> ObtenerTodosPagosAsync();
            Task<IEnumerable<Pago>> ObtenerPagosPorReservaAsync(int reservaId);
            Task<IEnumerable<Pago>> ObtenerPagosPorFechaAsync(DateTime fecha);
            Task<IEnumerable<Pago>> ObtenerPagosPorRangoFechasAsync(DateTime fechaInicio, DateTime fechaFin);
            Task<IEnumerable<Pago>> ObtenerPagosPorEstadoAsync(string estado);
            Task<IEnumerable<Pago>> ObtenerPagosPorMetodoAsync(string metodoPago);
            Task<bool> ExistePagoAsync(int id);
            Task<decimal> ObtenerTotalIngresosHoyAsync();
            Task<decimal> ObtenerTotalIngresosMesAsync();
            Task<bool> ProcesarReembolsoAsync(int pagoId);
        }
    }

