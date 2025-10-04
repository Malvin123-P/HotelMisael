using System.ComponentModel.DataAnnotations;

namespace HotelMisael.DTOs
{
    public class ServicioCreateDto
    {
        [Required(ErrorMessage = "El nombre del servicio es requerido")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres")]
        public string NombreServicio { get; set; }

        [Required(ErrorMessage = "El precio es requerido")]
        [Range(0.01, 10000, ErrorMessage = "El precio debe ser mayor a 0")]
        public decimal Precio { get; set; }

        [Required(ErrorMessage = "La unidad es requerida")]
        public string Unidad { get; set; }

        [Required(ErrorMessage = "El estado es requerido")]
        public string Estado { get; set; } = "Activo";

        [StringLength(500, ErrorMessage = "La descripción no puede exceder 500 caracteres")]
        public string Descripcion { get; set; }

        [Required(ErrorMessage = "La categoría es requerida")]
        [StringLength(50, ErrorMessage = "La categoría no puede exceder 50 caracteres")]
        public string Categoria { get; set; }

        public bool DisponibleLas24Horas { get; set; } = false;
        public int TiempoEstimadoMinutos { get; set; } = 30;
    }

    public class ServicioUpdateDto
    {
        [Required(ErrorMessage = "El ID del servicio es requerido")]
        public int ServicioId { get; set; }

        [Required(ErrorMessage = "El nombre del servicio es requerido")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres")]
        public string NombreServicio { get; set; }

        [Required(ErrorMessage = "El precio es requerido")]
        [Range(0.01, 10000, ErrorMessage = "El precio debe ser mayor a 0")]
        public decimal Precio { get; set; }

        [Required(ErrorMessage = "La unidad es requerida")]
        public string Unidad { get; set; }

        [Required(ErrorMessage = "El estado es requerido")]
        public string Estado { get; set; }

        [StringLength(500, ErrorMessage = "La descripción no puede exceder 500 caracteres")]
        public string Descripcion { get; set; }

        [Required(ErrorMessage = "La categoría es requerida")]
        [StringLength(50, ErrorMessage = "La categoría no puede exceder 50 caracteres")]
        public string Categoria { get; set; }

        public bool DisponibleLas24Horas { get; set; }
        public int TiempoEstimadoMinutos { get; set; }
    }

    public class ServicioDto
    {
        public int ServicioId { get; set; }
        public string NombreServicio { get; set; }
        public decimal Precio { get; set; }
        public string Unidad { get; set; }
        public string Estado { get; set; }
        public string Descripcion { get; set; }
        public string Categoria { get; set; }
        public bool DisponibleLas24Horas { get; set; }
        public int TiempoEstimadoMinutos { get; set; }
        public int TotalConsumos { get; set; }
        public decimal TotalRecaudado { get; set; }

        public string EstadoBadgeClass
        {
            get
            {
                return Estado switch
                {
                    "Activo" => "bg-success",
                    "Inactivo" => "bg-danger",
                    "Suspendido" => "bg-warning",
                    "Mantenimiento" => "bg-info",
                    _ => "bg-secondary"
                };
            }
        }

        public string UnidadDisplay
        {
            get
            {
                return Unidad switch
                {
                    "PorDia" => "Por Día",
                    "PorUso" => "Por Uso",
                    "PorPersona" => "Por Persona",
                    "PorHora" => "Por Hora",
                    "PorNoche" => "Por Noche",
                    _ => Unidad
                };
            }
        }

        public string PrecioDisplay => $"${Precio:N2}";
        public string TiempoEstimadoDisplay => TiempoEstimadoMinutos + " min";
        public string DisponibilidadDisplay => DisponibleLas24Horas ? "24/7" : "Horario normal";
    }

    public class ServicioSearchDto
    {
        public string Estado { get; set; }
        public string Categoria { get; set; }
        public string Unidad { get; set; }
        public decimal? PrecioMin { get; set; }
        public decimal? PrecioMax { get; set; }
    }

    public class ServicioEstadisticasDto
    {
        public int TotalServicios { get; set; }
        public int ServiciosActivos { get; set; }
        public int ServiciosInactivos { get; set; }
        public decimal PrecioPromedio { get; set; }
        public string ServicioMasCaro { get; set; }
        public decimal PrecioMasCaro { get; set; }
        public string ServicioMasBarato { get; set; }
        public decimal PrecioMasBarato { get; set; }
        public int TotalCategorias { get; set; }
        public Dictionary<string, int> ServiciosPorCategoria { get; set; }
        public Dictionary<string, int> ServiciosPorUnidad { get; set; }
    }

    public class ServicioCategoriaDto
    {
        public string Categoria { get; set; }
        public int CantidadServicios { get; set; }
        public decimal PrecioPromedio { get; set; }
        public decimal TotalRecaudado { get; set; }
    }

    public class ServicioReporteDto
    {
        public string Servicio { get; set; }
        public string Categoria { get; set; }
        public decimal Precio { get; set; }
        public string Estado { get; set; }
        public int TotalConsumos { get; set; }
        public decimal TotalRecaudado { get; set; }
        public decimal PorcentajeUtilizacion { get; set; }
    }
}