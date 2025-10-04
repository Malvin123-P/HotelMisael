using HotelMisael.Entities;
using HotelMisael.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HotelMisael.Interfaces
{
    public interface IReservaService
    {
        Task<Reserva> CrearReservaAsync(Reserva reserva);
        Task<Reserva> ActualizarReservaAsync(Reserva reserva);
        Task<bool> EliminarReservaAsync(int id);
        Task<Reserva> ObtenerReservaPorIdAsync(int id);
        Task<IEnumerable<Reserva>> ObtenerTodasReservasAsync();
        Task<IEnumerable<Reserva>> ObtenerReservasPorClienteAsync(int clienteId);
        Task<IEnumerable<Reserva>> ObtenerReservasPorHabitacionAsync(int habitacionId);
        Task<IEnumerable<Reserva>> ObtenerReservasPorEstadoAsync(string estado);
        Task<IEnumerable<Reserva>> ObtenerReservasPorFechaAsync(DateTime fecha);
        Task<IEnumerable<Reserva>> ObtenerReservasPorRangoFechasAsync(DateTime fechaInicio, DateTime fechaFin);
        Task<IEnumerable<Reserva>> ObtenerReservasActivasAsync();
        Task<IEnumerable<Reserva>> ObtenerReservasPendientesAsync();
        Task<bool> ExisteReservaAsync(int id);
        Task<bool> HabitacionDisponibleAsync(int habitacionId, DateTime fechaInicio, DateTime fechaFin, int excludeReservaId = 0);
        Task<bool> CambiarEstadoReservaAsync(int id, string estado);
        Task<decimal> CalcularTotalReservaAsync(int habitacionId, DateTime fechaInicio, DateTime fechaFin);
        Task<int> GetTotalReservasHoyAsync();
    }
}