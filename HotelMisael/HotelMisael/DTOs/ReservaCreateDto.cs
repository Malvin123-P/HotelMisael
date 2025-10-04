using System;
using System.ComponentModel.DataAnnotations;

namespace HotelMisael.DTOs
{
    public class ReservaCreateDto
    {
        [Required(ErrorMessage = "El cliente es requerido")]
        public int ClienteId { get; set; }

        [Required(ErrorMessage = "La habitación es requerida")]
        public int HabitacionId { get; set; }

        [Required(ErrorMessage = "La fecha de inicio es requerida")]
        public DateTime FechaInicio { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "La fecha de fin es requerida")]
        public DateTime FechaFin { get; set; } = DateTime.Today.AddDays(1);

        [Required(ErrorMessage = "El estado de la reserva es requerido")]
        public string EstadoReserva { get; set; } = "Pendiente";

        public string UsuarioCreacion { get; set; }

        // Validación personalizada
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (FechaFin <= FechaInicio)
            {
                yield return new ValidationResult(
                    "La fecha de fin debe ser posterior a la fecha de inicio",
                    new[] { nameof(FechaFin) });
            }

            if (FechaInicio < DateTime.Today)
            {
                yield return new ValidationResult(
                    "La fecha de inicio no puede ser en el pasado",
                    new[] { nameof(FechaInicio) });
            }
        }
    }

    public class ReservaUpdateDto
    {
        [Required(ErrorMessage = "El ID de la reserva es requerido")]
        public int ReservaId { get; set; }

        [Required(ErrorMessage = "El cliente es requerido")]
        public int ClienteId { get; set; }

        [Required(ErrorMessage = "La habitación es requerida")]
        public int HabitacionId { get; set; }

        [Required(ErrorMessage = "La fecha de inicio es requerida")]
        public DateTime FechaInicio { get; set; }

        [Required(ErrorMessage = "La fecha de fin es requerida")]
        public DateTime FechaFin { get; set; }

        [Required(ErrorMessage = "El estado de la reserva es requerido")]
        public string EstadoReserva { get; set; }

        public string UsuarioCreacion { get; set; }
    }

    public class ReservaDto
    {
        public int ReservaId { get; set; }
        public int ClienteId { get; set; }
        public string ClienteNombre { get; set; }
        public int HabitacionId { get; set; }
        public string NumeroHabitacion { get; set; }
        public string TipoHabitacion { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public string EstadoReserva { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string UsuarioCreacion { get; set; }
        public decimal Total { get; set; }
        public int DuracionDias { get; set; }

        public string EstadoBadgeClass
        {
            get
            {
                return EstadoReserva switch
                {
                    "Confirmada" => "bg-success",
                    "Pendiente" => "bg-warning",
                    "Cancelada" => "bg-danger",
                    "Finalizada" => "bg-info",
                    "Check-In" => "bg-primary",
                    "Check-Out" => "bg-secondary",
                    _ => "bg-secondary"
                };
            }
        }

        public bool PuedeCheckIn => EstadoReserva == "Confirmada" && FechaInicio.Date <= DateTime.Today;
        public bool PuedeCheckOut => EstadoReserva == "Check-In" && FechaFin.Date <= DateTime.Today;
        public bool PuedeCancelar => EstadoReserva == "Pendiente" || EstadoReserva == "Confirmada";
    }

    public class ReservaSearchDto
    {
        public DateTime? FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }
        public string Estado { get; set; }
        public int? ClienteId { get; set; }
        public int? HabitacionId { get; set; }
    }

    public class DisponibilidadHabitacionDto
    {
        public int HabitacionId { get; set; }
        public string NumeroHabitacion { get; set; }
        public string TipoHabitacion { get; set; }
        public int Capacidad { get; set; }
        public decimal PrecioPorNoche { get; set; }
        public bool Disponible { get; set; }
        public string Mensaje { get; set; }
        public decimal TotalEstadia { get; set; }
    }

    public class EstadisticasReservasDto
    {
        public int TotalHoy { get; set; }
        public int TotalActivas { get; set; }
        public int TotalPendientes { get; set; }
        public int TotalCheckInHoy { get; set; }
        public int TotalCheckOutHoy { get; set; }
        public decimal OcupacionPorcentaje { get; set; }
    }
}
