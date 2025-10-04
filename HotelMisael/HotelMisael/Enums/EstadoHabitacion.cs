    namespace HotelMisael.Enums
{
    public enum EstadoHabitacion
    {
        Disponible,
        Ocupada,
        Mantenimiento
    }
    public enum EstadoReserva
    {
        Pendiente,
        Confirmada,
        Cancelada,
        Finalizada
    }

    public enum EstadoPago
    {
        Pagado,
        Pendiente,
        Reembolsado
    }

    public enum MetodoPago
    {
        Efectivo,
        Tarjeta,
        Transferencia
    }

    public enum EstadoUsuario
    {
        Activo,
        Suspendido
    }

    public enum EstadoServicio
    {
        Activo,
        Inactivo
    }

    public enum UnidadServicio
    {
        PorDia,
        PorUso
    }
}
