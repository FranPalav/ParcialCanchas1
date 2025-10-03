using Microsoft.EntityFrameworkCore;
using ParcialCanchas.Models;
using ParcialCanchas.Repositories.Interfaces;

namespace ParcialCanchas.Repositories.Implementations
{
    public class CanchaRepository:ICanchaRepository
    {
        private db_reservasContext _db;

        // Inyección de dependencias
        public CanchaRepository(db_reservasContext db)
        {
            _db = db;
        }

        public List<TCancha> GetAll()
        {
            return _db.TCanchas.Include(m => m.TDetallesReservas).ToList();
        }
    }
}
