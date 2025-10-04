
    using System.ComponentModel.DataAnnotations;

    namespace HotelMisael.DTOs
    {
        public class HabitacionCreateDto
        {
            [Required(ErrorMessage = "El número de habitación es requerido")]
            [StringLength(10, ErrorMessage = "El número no puede exceder 10 caracteres")]
            public string NumeroHabitacion { get; set; }

            [Required(ErrorMessage = "El tipo de habitación es requerido")]
            [StringLength(50, ErrorMessage = "El tipo no puede exceder 50 caracteres")]
            public string TipoHabitacion { get; set; }

            [Required(ErrorMessage = "La capacidad es requerida")]
            [Range(1, 10, ErrorMessage = "La capacidad debe estar entre 1 y 10")]
            public int Capacidad { get; set; }

            [Required(ErrorMessage = "El precio por noche es requerido")]
            [Range(0.01, 10000, ErrorMessage = "El precio debe ser mayor a 0")]
            public decimal PrecioPorNoche { get; set; }

            [Required(ErrorMessage = "El estado es requerido")]
            public string Estado { get; set; }

            public string Descripcion { get; set; }
        }

        public class HabitacionUpdateDto
        {
            [Required(ErrorMessage = "El ID de la habitación es requerido")]
            public int HabitacionId { get; set; }

            [Required(ErrorMessage = "El número de habitación es requerido")]
            [StringLength(10, ErrorMessage = "El número no puede exceder 10 caracteres")]
            public string NumeroHabitacion { get; set; }

            [Required(ErrorMessage = "El tipo de habitación es requerido")]
            [StringLength(50, ErrorMessage = "El tipo no puede exceder 50 caracteres")]
            public string TipoHabitacion { get; set; }

            [Required(ErrorMessage = "La capacidad es requerida")]
            [Range(1, 10, ErrorMessage = "La capacidad debe estar entre 1 y 10")]
            public int Capacidad { get; set; }

            [Required(ErrorMessage = "El precio por noche es requerido")]
            [Range(0.01, 10000, ErrorMessage = "El precio debe ser mayor a 0")]
            public decimal PrecioPorNoche { get; set; }

            [Required(ErrorMessage = "El estado es requerido")]
            public string Estado { get; set; }

            public string Descripcion { get; set; }
        }

        public class HabitacionDto
        {
            public int HabitacionId { get; set; }
            public string NumeroHabitacion { get; set; }
            public string TipoHabitacion { get; set; }
            public int Capacidad { get; set; }
            public decimal PrecioPorNoche { get; set; }
            public string Estado { get; set; }
            public string Descripcion { get; set; }
            public int TotalReservas { get; set; }
            public string EstadoBadgeClass
            {
                get
                {
                    return Estado switch
                    {
                        "Disponible" => "bg-success",
                        "Ocupada" => "bg-danger",
                        "Mantenimiento" => "bg-warning",
                        _ => "bg-secondary"
                    };
                }
            }
        }

        public class HabitacionSearchDto
        {
            public string Tipo { get; set; }
            public string Estado { get; set; }
            public int? CapacidadMinima { get; set; }
            public int? CapacidadMaxima { get; set; }
        }
    }

