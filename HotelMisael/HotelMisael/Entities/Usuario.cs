using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace HotelMisael.Entities
{
    public class Usuario
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int UsuarioId { get; set; }

        [Required]
        [StringLength(50)]
        public string NombreUsuario { get; set; }

        [Required]
        [StringLength(255)]
        public string ContraseñaHash { get; set; }

        [ForeignKey("Rol")]
        public int RolId { get; set; }

        [StringLength(20)]
        public string Estado { get; set; } // Activo, Suspendido

        public DateTime? UltimoAcceso { get; set; }

        // Navigation properties
        public virtual Rol Rol { get; set; }
    }
}
