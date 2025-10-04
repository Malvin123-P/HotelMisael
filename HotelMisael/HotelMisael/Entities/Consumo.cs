using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace HotelMisael.Entities
{
    public class Consumo
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ConsumoId { get; set; }

        [ForeignKey("Reserva")]
        public int ReservaId { get; set; }

        [ForeignKey("Servicio")]
        public int ServicioId { get; set; }

        [Range(1, int.MaxValue)]
        public int Cantidad { get; set; }

        public DateTime FechaConsumo { get; set; } = DateTime.Now;

        [StringLength(50)]
        public string UsuarioRegistro { get; set; }

        // Navigation properties
        public virtual Reserva Reserva { get; set; }
        public virtual Servicio Servicio { get; set; }
    }
}
