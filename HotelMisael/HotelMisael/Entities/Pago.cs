using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace HotelMisael.Entities
{
    public class Pago
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PagoId { get; set; }

        [ForeignKey("Reserva")]
        public int ReservaId { get; set; }

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Monto { get; set; }

        [Required]
        public DateTime FechaPago { get; set; }

        [StringLength(20)]
        public string MetodoPago { get; set; } // Efectivo, Tarjeta, Transferencia

        [StringLength(20)]
        public string EstadoPago { get; set; } // Pagado, Pendiente, Reembolsado

        [StringLength(50)]
        public string UsuarioRegistro { get; set; }

        // Navigation properties
        public virtual Reserva Reserva { get; set; }
    }
}
