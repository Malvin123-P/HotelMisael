using HotelMisael.Entities;
using HotelMisael.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HotelMisael.Interfaces
{
    public interface IConsumoService
    {
        Task<Consumo> CrearConsumoAsync(Consumo consumo);
        Task<Consumo> ActualizarConsumoAsync(Consumo consumo);
        Task<bool> EliminarConsumoAsync(int id);
        Task<Consumo> ObtenerConsumoPorIdAsync(int id);
        Task<IEnumerable<Consumo>> ObtenerTodosConsumosAsync();
        Task<IEnumerable<Consumo>> ObtenerConsumosPorReservaAsync(int reservaId);
        Task<IEnumerable<Consumo>> ObtenerConsumosPorServicioAsync(int servicioId);
        Task<IEnumerable<Consumo>> ObtenerConsumosPorFechaAsync(DateTime fecha);
        Task<IEnumerable<Consumo>> ObtenerConsumosPorRangoFechasAsync(DateTime fechaInicio, DateTime fechaFin);
        Task<bool> ExisteConsumoAsync(int id);
        Task<decimal> ObtenerTotalConsumosPorReservaAsync(int reservaId);
        Task<decimal> ObtenerTotalConsumosHoyAsync();
        Task<Dictionary<string, decimal>> ObtenerEstadisticasConsumosPorServicioAsync(DateTime fechaInicio, DateTime fechaFin);
        Task<List<ConsumoReporte>> ObtenerReporteConsumosAsync(DateTime fechaInicio, DateTime fechaFin);
    }

    public class ConsumoReporte
    {
        public string Servicio { get; set; }
        public int CantidadVendida { get; set; }
        public decimal TotalRecaudado { get; set; }
        public decimal Porcentaje { get; set; }
    }
}