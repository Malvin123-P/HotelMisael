using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelMisael.Entities
{
    [Table("Servicios")]
    public class Servicio
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ServicioId { get; set; }

        [Required]
        [StringLength(100)]
        public string NombreServicio { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Precio { get; set; }

        [Required]
        [StringLength(20)]
        public string Unidad { get; set; } // PorDia, PorUso, PorPersona, PorHora, PorNoche

        [Required]
        [StringLength(20)]
        public string Estado { get; set; } = "Activo"; // Activo, Inactivo, Suspendido, Mantenimiento

        [StringLength(500)]
        public string Descripcion { get; set; }

        [Required]
        [StringLength(50)]
        public string Categoria { get; set; } // Alimentos y Bebidas, Limpieza, Entretenimiento, etc.

        public bool DisponibleLas24Horas { get; set; } = false;

        public int TiempoEstimadoMinutos { get; set; } = 30;

        // Navigation properties
        public virtual ICollection<Consumo> Consumos { get; set; } = new List<Consumo>();
    }
}
