using ParcialCanchas.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ParcialCanchas.Services.Interfaces;

namespace ParcialCanchas.Controlers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReservaController : ControllerBase
    {
        private IReservaService _reservaService;

        // Inyección de dependencias
        public ReservaController(IReservaService reservaService)
        {
            _reservaService = reservaService;
        }

        [HttpPost]
        public IActionResult AddOne([FromBody] AddReservaDto reservaDto)
        {
            try
            {
                _reservaService.AddOne(reservaDto);

                // Devolvemos 204 No Content en caso de éxito
                return NoContent();
            }
            catch (ArgumentException e1)
            {
                // 400 
                return BadRequest(e1.Message);
            }
            catch (InvalidOperationException e2)
            {
                // 400
                return BadRequest(e2.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = ex.Message,
                    stack = ex.StackTrace
                });
            }
        }
    }
}
