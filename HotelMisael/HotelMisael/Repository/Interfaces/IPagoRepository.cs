
    using global::HotelMisael.Entities;
    using HotelMisael.Models;
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    namespace HotelMisael.Interfaces
    {
        public interface IPagoRepository
        {
            Task<Pago> GetByIdAsync(int id);
            Task<IEnumerable<Pago>> GetAllAsync();
            Task<IEnumerable<Pago>> GetByReservaIdAsync(int reservaId);
            Task<IEnumerable<Pago>> GetByFechaAsync(DateTime fecha);
            Task<IEnumerable<Pago>> GetByRangoFechasAsync(DateTime fechaInicio, DateTime fechaFin);
            Task<IEnumerable<Pago>> GetByEstadoAsync(string estado);
            Task<IEnumerable<Pago>> GetByMetodoPagoAsync(string metodoPago);
            Task<Pago> AddAsync(Pago pago);
            Task<Pago> UpdateAsync(Pago pago);
            Task<bool> DeleteAsync(int id);
            Task<bool> ExistsAsync(int id);
            Task<decimal> GetTotalIngresosPorFechaAsync(DateTime fecha);
            Task<decimal> GetTotalIngresosPorRangoFechasAsync(DateTime fechaInicio, DateTime fechaFin);
        }
    }

