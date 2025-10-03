using ParcialCanchas.Models;

namespace ParcialCanchas.Repositories.Interfaces
{
    public interface IReservaRepository
    {
        bool AddOne(TReserva reserva);

        int GetByFechaHoraReserva(string fecha, string hora, int idCancha);
    }
}
