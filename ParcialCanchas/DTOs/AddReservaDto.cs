using ParcialCanchas.Models;

namespace ParcialCanchas.DTOs
{
    public class AddReservaDto
    {
        public int IdSocio { get; set; } = 0;
        public string Estado { get; set; } = null!;
        public List<AddDetalleReservaDto> DetallesReserva { get; set; } = new List<AddDetalleReservaDto>();

        // Método que permite convertir el DTO actual en el modelo de base de datos
        public TReserva ConvertToModel()
        {
            TReserva reserva = new TReserva
            {
                IdSocio = this.IdSocio,
                Estado = this.Estado,
                TDetallesReservas = new List<TDetallesReserva>(),
            };

            foreach (var detalleDto in this.DetallesReserva)
            {
                TDetallesReserva detalle = new TDetallesReserva
                {
                    IdCancha     = detalleDto.IdCancha,
                    Fecha = detalleDto.Fecha,
                    Hora = detalleDto.Hora,
                    DuracionHoras = detalleDto.DuracionHoras,
                };
                reserva.TDetallesReservas.Add(detalle);
            }

            return reserva;
        }

        
    }
    public class AddDetalleReservaDto
    {
        public int IdCancha { get; set; }
        public int DuracionHoras { get; set; } = 0!;
        public string Fecha { get; set; } = null!;
        public string Hora { get; set; } = null!;
    }

}
