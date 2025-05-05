using Contracts;
using Entities.Models;
using Entities.Parameters;
using Microsoft.AspNetCore.Mvc;
using Serilog;
using static Entities.NonPersistentTypes.myTypes;

namespace SisCatV5Api.Controllers
{
    /// <summary>
    /// Controlador para operaciones con nomencladores del sistema
    /// </summary>
    [ApiController]
    [Route("[controller]")]
    public class NomenclatorsController : ControllerBase
    {
        private readonly Serilog.ILogger _logger;
        private INomenclators _nomenclatorsService;

        /// <summary>
        /// Constructor del controlador de nomencladores
        /// </summary>
        /// <param name="nomenclatorsService">Servicio de nomencladores</param>
        /// <param name="logger">Servicio de logging</param>
        public NomenclatorsController(INomenclators nomenclatorsService, Serilog.ILogger logger)
        {
            _logger = logger;
            _nomenclatorsService = nomenclatorsService;
        }

        /// <summary>
        /// Obtiene la lista de barrios/vecindarios
        /// </summary>
        /// <returns>Lista de barrios/vecindarios disponibles en el sistema</returns>
        /// <response code="200">Retorna la lista de barrios</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet]
        [Route("neighborhood")]
        // [ProducesResponseType(typeof(IEnumerable<MZ_Barrios>), 200)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> GetNeighborhoods()
        {
            try
            {
                var models = await _nomenclatorsService.GetNeighborhoods();
                return Ok(models);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Something went wrong inside GetNeighborhoods action");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Obtiene la lista de manzanas/bloques
        /// </summary>
        /// <returns>Lista de manzanas/bloques disponibles en el sistema</returns>
        /// <response code="200">Retorna la lista de manzanas</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet]
        [Route("blocks")]
        // [ProducesResponseType(typeof(IEnumerable<MZ_Manzanas>), 200)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> GetBlocks()
        {
            try
            {
                var models = await _nomenclatorsService.GetBlocks();
                return Ok(models);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Something went wrong inside GetBlocks action");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Obtiene la lista de estados de propiedades
        /// </summary>
        /// <returns>Lista de estados de propiedades disponibles en el sistema</returns>
        /// <response code="200">Retorna la lista de estados</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet]
        [Route("states")]
        // [ProducesResponseType(typeof(IEnumerable<REF_EstadoPropiedad>), 200)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> GetStates()
        {
            try
            {
                var models = await _nomenclatorsService.GetStates();
                return Ok(models);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Something went wrong inside GetStates action");
                return StatusCode(500, "Internal server error");
            }
        }
    }
}
