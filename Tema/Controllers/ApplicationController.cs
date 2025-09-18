using Microsoft.AspNetCore.Mvc;
using Tema.Models;
using Tema.Services;
using Tema.DTOs;

namespace Tema.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ApplicationController : ControllerBase
    {
        private readonly IApplicationService _applicationService;
        private readonly ILogger<ApplicationController> _logger;

        public ApplicationController(IApplicationService applicationService, ILogger<ApplicationController> logger)
        {
            _applicationService = applicationService;
            _logger = logger;
        }

        /// <summary>
        /// Endpoint pentru startul aplicatiei - selectarea tipului de persoana
        /// </summary>
        [HttpGet("start")]
        public ActionResult<StartResponse> Start()
        {
            try
            {
                var response = _applicationService.GetStartOptions();
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Eroare la obtinerea optiunilor de start");
                return StatusCode(500, "Eroare interna a serverului");
            }
        }

        /// <summary>
        /// Obtine lista ghiseelor active pentru alegere
        /// </summary>
        [HttpGet("ghisee/{tipPersoana}")]
        public async Task<ActionResult<GhiseeResponse>> GetGhisee(TipPersoanaEnum tipPersoana)
        {
            try
            {
                var response = await _applicationService.GetGhiseeForPersonTypeAsync(tipPersoana);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Eroare la obtinerea ghiseelor pentru tipul de persoana {TipPersoana}", tipPersoana);
                return StatusCode(500, "Eroare interna a serverului");
            }
        }

        /// <summary>
        /// Elibereaza un bon pentru ghiseul selectat
        /// </summary>
        [HttpPost("eliberare-bon")]
        public async Task<ActionResult<BonResponse>> ElibereazaBon([FromBody] ElibereazaBonRequest request)
        {
            try
            {
                var response = await _applicationService.ElibereazaBonAsync(request);
                return Ok(response);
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
                _logger.LogError(ex, "Eroare la eliberarea bonului");
                return StatusCode(500, "Eroare interna a serverului");
            }
        }

        /// <summary>
        /// Finalizeaza procesul si imprima chitanta
        /// </summary>
        [HttpPost("finalize/{bonId}")]
        public async Task<ActionResult<FinalizeResponse>> Finalize(int bonId)
        {
            try
            {
                var response = await _applicationService.FinalizeAsync(bonId);
                return Ok(response);
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Eroare la finalizarea procesului pentru bonul {BonId}", bonId);
                return StatusCode(500, "Eroare interna a serverului");
            }
        }
    }
}