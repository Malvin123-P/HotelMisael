using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace HotelMisael.Entities
{
    public class Habitacion
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int HabitacionId { get; set; }

        [Required]
        [StringLength(10)]
        public string NumeroHabitacion { get; set; }

        [StringLength(50)]
        public string TipoHabitacion { get; set; }

        [Range(1, int.MaxValue)]
        public int Capacidad { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal PrecioPorNoche { get; set; }

        [StringLength(20)]
        public string Estado { get; set; } // Disponible, Ocupada, Mantenimiento

        public string Descripcion { get; set; }

        // Navigation properties
        public virtual ICollection<Reserva> Reservas { get; set; }
    }
}
