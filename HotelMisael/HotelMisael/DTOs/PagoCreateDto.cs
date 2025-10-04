using System;
using System.ComponentModel.DataAnnotations;

namespace HotelMisael.DTOs
{
    public class PagoCreateDto
    {
        [Required(ErrorMessage = "La reserva es requerida")]
        public int ReservaId { get; set; }

        [Required(ErrorMessage = "El monto es requerido")]
        [Range(0.01, 100000, ErrorMessage = "El monto debe ser mayor a 0")]
        public decimal Monto { get; set; }

        [Required(ErrorMessage = "La fecha de pago es requerida")]
        public DateTime FechaPago { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "El método de pago es requerido")]
        public string MetodoPago { get; set; }

        [Required(ErrorMessage = "El estado del pago es requerido")]
        public string EstadoPago { get; set; }

        public string UsuarioRegistro { get; set; }
    }

    public class PagoUpdateDto
    {
        [Required(ErrorMessage = "El ID del pago es requerido")]
        public int PagoId { get; set; }

        [Required(ErrorMessage = "La reserva es requerida")]
        public int ReservaId { get; set; }

        [Required(ErrorMessage = "El monto es requerido")]
        [Range(0.01, 100000, ErrorMessage = "El monto debe ser mayor a 0")]
        public decimal Monto { get; set; }

        [Required(ErrorMessage = "La fecha de pago es requerida")]
        public DateTime FechaPago { get; set; }

        [Required(ErrorMessage = "El método de pago es requerido")]
        public string MetodoPago { get; set; }

        [Required(ErrorMessage = "El estado del pago es requerido")]
        public string EstadoPago { get; set; }

        public string UsuarioRegistro { get; set; }
    }

    public class PagoDto
    {
        public int PagoId { get; set; }
        public int ReservaId { get; set; }
        public string NumeroHabitacion { get; set; }
        public string ClienteNombre { get; set; }
        public decimal Monto { get; set; }
        public DateTime FechaPago { get; set; }
        public string MetodoPago { get; set; }
        public string EstadoPago { get; set; }
        public string UsuarioRegistro { get; set; }

        public string EstadoBadgeClass
        {
            get
            {
                return EstadoPago switch
                {
                    "Pagado" => "bg-success",
                    "Pendiente" => "bg-warning",
                    "Reembolsado" => "bg-info",
                    _ => "bg-secondary"
                };
            }
        }

        public string MetodoBadgeClass
        {
            get
            {
                return MetodoPago switch
                {
                    "Efectivo" => "bg-primary",
                    "Tarjeta" => "bg-info",
                    "Transferencia" => "bg-success",
                    _ => "bg-secondary"
                };
            }
        }
    }

    public class PagoSearchDto
    {
        public DateTime? FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }
        public string Estado { get; set; }
        public string MetodoPago { get; set; }
        public int? ReservaId { get; set; }
    }

    public class EstadisticasPagosDto
    {
        public decimal TotalHoy { get; set; }
        public decimal TotalMes { get; set; }
        public int TotalPagosHoy { get; set; }
        public int TotalPendientes { get; set; }
        public decimal PromedioPago { get; set; }
    }
}