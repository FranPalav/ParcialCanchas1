using ParcialCanchas.Models;
using ParcialCanchas.Repositories.Interfaces;
using ParcialCanchas.Services.Interfaces;

namespace ParcialCanchas.Services.Implementations
{
    public class CanchaService:ICanchaService
    {
        private ICanchaRepository _canchaRepository;

        // Inyección de dependencias
        public CanchaService(ICanchaRepository canchaRepository)
        {
            _canchaRepository = canchaRepository;
        }

        public List<TCancha> GetAll()
        {
            return _canchaRepository.GetAll();
        }
    }
}
