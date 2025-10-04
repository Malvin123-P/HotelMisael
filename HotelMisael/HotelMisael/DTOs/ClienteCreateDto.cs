using System.ComponentModel.DataAnnotations;

namespace HotelMisael.DTOs
{
        public class ClienteCreateDto
        {
            [Required(ErrorMessage = "El nombre completo es requerido")]
            [StringLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres")]
            public string NombreCompleto { get; set; }

            [Required(ErrorMessage = "El documento de identidad es requerido")]
            [StringLength(20, ErrorMessage = "El documento no puede exceder 20 caracteres")]
            public string DocumentoIdentidad { get; set; }

            [EmailAddress(ErrorMessage = "El formato del correo no es válido")]
            [StringLength(100, ErrorMessage = "El correo no puede exceder 100 caracteres")]
            public string Correo { get; set; }

            [StringLength(20, ErrorMessage = "El teléfono no puede exceder 20 caracteres")]
            public string Telefono { get; set; }

            public string Direccion { get; set; }
        }

        public class ClienteUpdateDto
        {
            [Required(ErrorMessage = "El ID del cliente es requerido")]
            public int ClienteId { get; set; }

            [Required(ErrorMessage = "El nombre completo es requerido")]
            [StringLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres")]
            public string NombreCompleto { get; set; }

            [Required(ErrorMessage = "El documento de identidad es requerido")]
            [StringLength(20, ErrorMessage = "El documento no puede exceder 20 caracteres")]
            public string DocumentoIdentidad { get; set; }

            [EmailAddress(ErrorMessage = "El formato del correo no es válido")]
            [StringLength(100, ErrorMessage = "El correo no puede exceder 100 caracteres")]
            public string Correo { get; set; }

            [StringLength(20, ErrorMessage = "El teléfono no puede exceder 20 caracteres")]
            public string Telefono { get; set; }

            public string Direccion { get; set; }
        }

        public class ClienteDto
        {
            public int ClienteId { get; set; }
            public string NombreCompleto { get; set; }
            public string DocumentoIdentidad { get; set; }
            public string Correo { get; set; }
            public string Telefono { get; set; }
            public string Direccion { get; set; }
            public DateTime FechaRegistro { get; set; }
            public int TotalReservas { get; set; }
        }

        public class ClienteSearchDto
        {
            public string Nombre { get; set; }
            public string Documento { get; set; }
            public string Correo { get; set; }
        }
    
}
