using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelMisael.Entities
{
    public class Reserva
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ReservaId { get; set; }

        [ForeignKey("Cliente")]
        public int ClienteId { get; set; }

        [ForeignKey("Habitacion")]
        public int HabitacionId { get; set; }

        [Required]
        public DateTime FechaInicio { get; set; }

        [Required]
        public DateTime FechaFin { get; set; }

        [StringLength(20)]
        public string EstadoReserva { get; set; } // Pendiente, Confirmada, Cancelada, Finalizada

        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        [StringLength(50)]
        public string UsuarioCreacion { get; set; }

        // Navigation properties
        public virtual Cliente Cliente { get; set; }
        public virtual Habitacion Habitacion { get; set; }
        public virtual ICollection<Pago> Pagos { get; set; }
        public virtual ICollection<Consumo> Consumos { get; set; }
    }
}
