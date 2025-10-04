using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace HotelMisael.Entities
{
    public class Permiso
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PermisoId { get; set; }

        [ForeignKey("Rol")]
        public int RolId { get; set; }

        [StringLength(50)]
        public string Modulo { get; set; }

        [StringLength(50)]
        public string Accion { get; set; } // Ver, Editar, Eliminar, Crear

        // Navigation properties
        public virtual Rol Rol { get; set; }
    }
}
