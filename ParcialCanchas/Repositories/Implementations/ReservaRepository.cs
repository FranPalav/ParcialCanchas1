using ParcialCanchas.Models;
using ParcialCanchas.Repositories.Interfaces;

namespace ParcialCanchas.Repositories.Implementations
{
    public class ReservaRepository : IReservaRepository
    {
        public db_reservasContext _db;

        // Inyección de dependencias
        public ReservaRepository(db_reservasContext db)
        {
            _db = db;
        }

        public bool AddOne(TReserva reserva)
        {
            _db.TReservas.Add(reserva);

            return _db.SaveChanges() > 0;
        }

        public int GetByFechaHoraReserva(string fecha, string hora, int idcancha)
        {
            /* La siguiente expresión Linq es equivalente a
             * 
             * SELECT COUNT(*)
             * FROM TDetallesTurnos
             * WHERE
             *  matricula = @matricula AND
             *  fecha = @fecha AND
             *  hora = @hora
             */
            return _db.TDetallesReservas.Count(d =>
                d.IdCancha == idcancha &&
                d.Fecha == fecha &&
                d.Hora == hora);
        }


    }
}
