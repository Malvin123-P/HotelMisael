using HotelMisael.Entities;
using HotelMisael.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HotelMisael.Interfaces
{
    public interface IConsumoRepository
    {
        Task<Consumo> GetByIdAsync(int id);
        Task<IEnumerable<Consumo>> GetAllAsync();
        Task<IEnumerable<Consumo>> GetByReservaIdAsync(int reservaId);
        Task<IEnumerable<Consumo>> GetByServicioIdAsync(int servicioId);
        Task<IEnumerable<Consumo>> GetByFechaAsync(DateTime fecha);
        Task<IEnumerable<Consumo>> GetByRangoFechasAsync(DateTime fechaInicio, DateTime fechaFin);
        Task<Consumo> AddAsync(Consumo consumo);
        Task<Consumo> UpdateAsync(Consumo consumo);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<decimal> GetTotalConsumosPorReservaAsync(int reservaId);
        Task<decimal> GetTotalConsumosPorFechaAsync(DateTime fecha);
        Task<int> GetCantidadConsumosPorServicioAsync(int servicioId, DateTime fechaInicio, DateTime fechaFin);
    }
}