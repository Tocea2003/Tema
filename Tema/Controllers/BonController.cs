using Microsoft.AspNetCore.Mvc;
using Tema.Models;
using Tema.Services;
using Tema.DTOs;

namespace Tema.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BonController : ControllerBase
    {
        private readonly IBonService _bonService;
        private readonly ILogger<BonController> _logger;

        public BonController(IBonService bonService, ILogger<BonController> logger)
        {
            _bonService = bonService;
            _logger = logger;
        }

        /// <summary>
        /// Obtine toate bonurile
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Bon>>> GetAll()
        {
            try
            {
                var bonuri = await _bonService.GetAllAsync();
                return Ok(bonuri);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Eroare la obtinerea bonurilor");
                return StatusCode(500, "Eroare interna a serverului");
            }
        }

        /// <summary>
        /// Obtine un bon dupa ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<Bon>> GetById(int id)
        {
            try
            {
                var bon = await _bonService.GetByIdAsync(id);
                return Ok(bon);
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Eroare la obtinerea bonului cu ID {Id}", id);
                return StatusCode(500, "Eroare interna a serverului");
            }
        }

        /// <summary>
        /// Obtine bonurile pentru un ghiseu specific
        /// </summary>
        [HttpGet("ghiseu/{ghiseuId}")]
        public async Task<ActionResult<IEnumerable<Bon>>> GetByGhiseu(int ghiseuId)
        {
            try
            {
                var bonuri = await _bonService.GetByGhiseuAsync(ghiseuId);
                return Ok(bonuri);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Eroare la obtinerea bonurilor pentru ghiseul {GhiseuId}", ghiseuId);
                return StatusCode(500, "Eroare interna a serverului");
            }
        }

        /// <summary>
        /// Adauga un bon nou (elibereaza un bon de ordine)
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<BonResponse>> Add([FromBody] CreateBonRequest request)
        {
            try
            {
                var response = await _bonService.CreateAsync(request);
                return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Eroare la adaugarea bonului");
                return StatusCode(500, "Eroare interna a serverului");
            }
        }

        /// <summary>
        /// Marcheaza un bon ca fiind in progres
        /// </summary>
        [HttpPatch("{id}/in-progress")]
        public async Task<ActionResult> MarkAsInProgress(int id)
        {
            try
            {
                await _bonService.MarkAsInProgressAsync(id);
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Eroare la marcarea bonului ca in progres cu ID {Id}", id);
                return StatusCode(500, "Eroare interna a serverului");
            }
        }

        /// <summary>
        /// Marcheaza un bon ca preluat
        /// </summary>
        [HttpPatch("{id}/received")]
        public async Task<ActionResult> MarkAsReceived(int id)
        {
            try
            {
                await _bonService.MarkAsReceivedAsync(id);
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Eroare la marcarea bonului ca preluat cu ID {Id}", id);
                return StatusCode(500, "Eroare interna a serverului");
            }
        }

        /// <summary>
        /// Inchide un bon (marcheaza ca finalizat)
        /// </summary>
        [HttpPatch("{id}/close")]
        public async Task<ActionResult<CloseResponse>> MarkAsClosed(int id)
        {
            try
            {
                var response = await _bonService.CloseAsync(id);
                return Ok(response);
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Eroare la inchiderea bonului cu ID {Id}", id);
                return StatusCode(500, "Eroare interna a serverului");
            }
        }
    }
}