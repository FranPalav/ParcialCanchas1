using ParcialCanchas.Models;
using ParcialCanchas.DTOs;
using ParcialCanchas.Repositories.Interfaces;
using ParcialCanchas.Services.Interfaces;
using Microsoft.IdentityModel.Tokens;

namespace ParcialCanchas.Services.Implementations
{
    public class ReservaService:IReservaService
    {
        private IReservaRepository _reservaRepository;

        // Inyección de dependencias
        public ReservaService(IReservaRepository reservaRepository)
        {
            _reservaRepository = reservaRepository;
        }

        public void AddOne(AddReservaDto reservaDto)
        {
            // Convertimos el DTO en un Model
            TReserva reserva = reservaDto.ConvertToModel();

            // Validamos datos mínimos
            if (reserva.IdSocio < 1 ||
                string.IsNullOrEmpty(reserva.Estado) ||
                reserva.TDetallesReservas.Count == 0)
            {
                throw new ArgumentException("La reserva está mal hecha");
            }

            List<int> ListReservas = new List<int>();

            foreach (TDetallesReserva detalle in reserva.TDetallesReservas)
            {
                DateTime fechaParse = DateTime.Parse(detalle.Fecha);

                // Validamos fecha adecuada
                if (DateTime.Today.AddDays(1) > fechaParse)
                {
                    throw new ArgumentException("La fecha de la reserva debe ser al menos un día después de la fecha actual.");
                }

                // Validamos turno repetido
                if (_reservaRepository.GetByFechaHoraReserva(detalle.Fecha, detalle.Hora, detalle.IdCancha) > 0)
                {
                    throw new InvalidOperationException("Ya existe un turno para el mismo profesional en la misma fecha y hora.");
                }

                // Validamos médico repetido
                if (ListReservas.Contains(detalle.IdCancha))
                {
                    throw new InvalidOperationException("No se pueden asignar dos turnos al mismo profesional en una misma solicitud.");
                }
                else
                {
                    ListReservas.Add(detalle.IdReserva);
                }
            }

            if (!_reservaRepository.AddOne(reserva))
            {
                throw new Exception();
            }


        }

        public int GetByFechaHoraReserva(string fecha, string hora, int idCancha)
        {
            // Validamos datos mínimos
            if (string.IsNullOrEmpty(fecha) ||
                string.IsNullOrEmpty(hora) ||
                idCancha < 0)
            {
                throw new ArgumentException("Se requiere fecha, hora y matricula.");
            }


            return _reservaRepository.GetByFechaHoraReserva(fecha, hora, idCancha);
        }
    }
}
