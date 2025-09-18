using Microsoft.AspNetCore.Mvc;
using Tema.Models;
using Tema.Services;
using Tema.DTOs;

namespace Tema.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GhiseuController : ControllerBase
    {
        private readonly IGhiseuService _ghiseuService;
        private readonly ILogger<GhiseuController> _logger;

        public GhiseuController(IGhiseuService ghiseuService, ILogger<GhiseuController> logger)
        {
            _ghiseuService = ghiseuService;
            _logger = logger;
        }

        /// <summary>
        /// Obtine toate ghiseele
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Ghiseu>>> GetAll()
        {
            try
            {
                var ghisee = await _ghiseuService.GetAllAsync();
                return Ok(ghisee);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Eroare la obtinerea ghiseelor");
                return StatusCode(500, "Eroare interna a serverului");
            }
        }

        /// <summary>
        /// Obtine doar ghiseele active
        /// </summary>
        [HttpGet("active")]
        public async Task<ActionResult<IEnumerable<Ghiseu>>> GetActive()
        {
            try
            {
                var ghisee = await _ghiseuService.GetActiveAsync();
                return Ok(ghisee);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Eroare la obtinerea ghiseelor active");
                return StatusCode(500, "Eroare interna a serverului");
            }
        }

        /// <summary>
        /// Obtine un ghiseu dupa ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<Ghiseu>> GetById(int id)
        {
            try
            {
                var ghiseu = await _ghiseuService.GetByIdAsync(id);
                return Ok(ghiseu);
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Eroare la obtinerea ghiseului cu ID {Id}", id);
                return StatusCode(500, "Eroare interna a serverului");
            }
        }

        /// <summary>
        /// Adauga un ghiseu nou
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<Ghiseu>> Add([FromBody] CreateGhiseuRequest request)
        {
            try
            {
                var ghiseu = await _ghiseuService.CreateAsync(request);
                return CreatedAtAction(nameof(GetById), new { id = ghiseu.Id }, ghiseu);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Eroare la adaugarea ghiseului");
                return StatusCode(500, "Eroare interna a serverului");
            }
        }

        /// <summary>
        /// Editeaza un ghiseu existent
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult> Edit(int id, [FromBody] UpdateGhiseuRequest request)
        {
            try
            {
                await _ghiseuService.UpdateAsync(id, request);
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Eroare la editarea ghiseului cu ID {Id}", id);
                return StatusCode(500, "Eroare interna a serverului");
            }
        }

        /// <summary>
        /// Marcheaza un ghiseu ca activ
        /// </summary>
        [HttpPatch("{id}/activate")]
        public async Task<ActionResult> MarkAsActive(int id)
        {
            try
            {
                await _ghiseuService.ActivateAsync(id);
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Eroare la activarea ghiseului cu ID {Id}", id);
                return StatusCode(500, "Eroare interna a serverului");
            }
        }

        /// <summary>
        /// Marcheaza un ghiseu ca inactiv
        /// </summary>
        [HttpPatch("{id}/deactivate")]
        public async Task<ActionResult> MarkAsInactive(int id)
        {
            try
            {
                await _ghiseuService.DeactivateAsync(id);
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Eroare la dezactivarea ghiseului cu ID {Id}", id);
                return StatusCode(500, "Eroare interna a serverului");
            }
        }

        /// <summary>
        /// Sterge un ghiseu
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                await _ghiseuService.DeleteAsync(id);
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Eroare la stergerea ghiseului cu ID {Id}", id);
                return StatusCode(500, "Eroare interna a serverului");
            }
        }
    }
}