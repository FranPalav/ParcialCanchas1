using ParcialCanchas.DTOs;

namespace ParcialCanchas.Services.Interfaces
{
    public interface IReservaService
    {
        void AddOne(AddReservaDto reserva);
        int GetByFechaHoraReserva(string fecha, string hora, int idCancha);
    }
}
