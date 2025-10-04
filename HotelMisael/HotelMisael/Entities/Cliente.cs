using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace HotelMisael.Entities
{
    public class Cliente
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ClienteId { get; set; }

        [Required]
        [StringLength(100)]
        public string NombreCompleto { get; set; }

        [Required]
        [StringLength(20)]
        public string DocumentoIdentidad { get; set; }

        [StringLength(100)]
        [EmailAddress]
        public string Correo { get; set; }

        [StringLength(20)]
        public string Telefono { get; set; }

        public string Direccion { get; set; }

        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        // Navigation properties
        public virtual ICollection<Reserva> Reservas { get; set; }
    }
}
