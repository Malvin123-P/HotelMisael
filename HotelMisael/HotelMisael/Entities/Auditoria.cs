using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace HotelMisael.Entities
{
    public class Auditoria
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int AuditoriaId { get; set; }

        [StringLength(50)]
        public string EntidadAfectada { get; set; }

        public int IdEntidad { get; set; }

        [StringLength(20)]
        public string Accion { get; set; } // Insert, Update, Delete

        [StringLength(50)]
        public string Usuario { get; set; }

        public DateTime FechaAccion { get; set; } = DateTime.Now;

        public string DetalleCambio { get; set; }
    }
}
