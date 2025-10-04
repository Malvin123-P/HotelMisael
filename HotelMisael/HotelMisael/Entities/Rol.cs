using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace HotelMisael.Entities
{
    public class Rol
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RolId { get; set; }

        [Required]
        [StringLength(50)]
        public string NombreRol { get; set; }

        public string Descripcion { get; set; }

        // Navigation properties
        public virtual ICollection<Usuario> Usuarios { get; set; }
        public virtual ICollection<Permiso> Permisos { get; set; }
    }
}
