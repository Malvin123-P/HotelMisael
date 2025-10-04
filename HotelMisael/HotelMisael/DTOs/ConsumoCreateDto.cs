using System;
using System.ComponentModel.DataAnnotations;

namespace HotelMisael.DTOs
{
    public class ConsumoCreateDto
    {
        [Required(ErrorMessage = "La reserva es requerida")]
        public int ReservaId { get; set; }

        [Required(ErrorMessage = "El servicio es requerido")]
        public int ServicioId { get; set; }

        [Required(ErrorMessage = "La cantidad es requerida")]
        [Range(1, 100, ErrorMessage = "La cantidad debe estar entre 1 y 100")]
        public int Cantidad { get; set; }

        public DateTime FechaConsumo { get; set; } = DateTime.Now;

        public string UsuarioRegistro { get; set; }
    }

    public class ConsumoUpdateDto
    {
        [Required(ErrorMessage = "El ID del consumo es requerido")]
        public int ConsumoId { get; set; }

        [Required(ErrorMessage = "La reserva es requerida")]
        public int ReservaId { get; set; }

        [Required(ErrorMessage = "El servicio es requerido")]
        public int ServicioId { get; set; }

        [Required(ErrorMessage = "La cantidad es requerida")]
        [Range(1, 100, ErrorMessage = "La cantidad debe estar entre 1 y 100")]
        public int Cantidad { get; set; }

        public DateTime FechaConsumo { get; set; }

        public string UsuarioRegistro { get; set; }
    }

    public class ConsumoDto
    {
        public int ConsumoId { get; set; }
        public int ReservaId { get; set; }
        public string NumeroHabitacion { get; set; }
        public string ClienteNombre { get; set; }
        public int ServicioId { get; set; }
        public string NombreServicio { get; set; }
        public decimal PrecioServicio { get; set; }
        public string UnidadServicio { get; set; }
        public int Cantidad { get; set; }
        public decimal Subtotal { get; set; }
        public DateTime FechaConsumo { get; set; }
        public string UsuarioRegistro { get; set; }

        // Propiedades calculadas
        public decimal Total => PrecioServicio * Cantidad;
        public string UnidadDisplay => UnidadServicio == "PorDia" ? "Día" :
                                     UnidadServicio == "PorUso" ? "Uso" :
                                     UnidadServicio == "PorPersona" ? "Persona" :
                                     UnidadServicio == "PorHora" ? "Hora" : UnidadServicio;
    }

    public class ConsumoReservaDto
    {
        public int ConsumoId { get; set; }
        public string NombreServicio { get; set; }
        public decimal PrecioServicio { get; set; }
        public string UnidadServicio { get; set; }
        public int Cantidad { get; set; }
        public decimal Subtotal { get; set; }
        public DateTime FechaConsumo { get; set; }
        public string UsuarioRegistro { get; set; }
    }

    public class ConsumoSearchDto
    {
        public DateTime? FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }
        public int? ReservaId { get; set; }
        public int? ServicioId { get; set; }
    }

    public class EstadisticasConsumosDto
    {
        public decimal TotalHoy { get; set; }
        public int TotalConsumosHoy { get; set; }
        public decimal TotalMes { get; set; }
        public string ServicioMasPopular { get; set; }
        public int TotalServiciosVendidos { get; set; }
        public Dictionary<string, decimal> ConsumosPorServicio { get; set; }
    }
}