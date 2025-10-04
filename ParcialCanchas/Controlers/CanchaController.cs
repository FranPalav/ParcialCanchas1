using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ParcialCanchas.Models;
using ParcialCanchas.Services.Interfaces;
//sexo
namespace ParcialCanchas.Controlers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CanchaController : ControllerBase
    {
        ICanchaService _canchaService;

        // Inyección de dependencias
        public CanchaController(ICanchaService canchaService)
        {
            _canchaService = canchaService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            try
            {
                List<TCancha> canchaList = _canchaService.GetAll();

                return Ok(canchaList);
            }
            catch (Exception)
            {
                return StatusCode(500, "Ocurrió un error al procesar la solicitud.");
            }
        }
    }
}
