using Contracts;
using Entities.Models;
using Entities.Parameters;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.Caching;
using static Entities.NonPersistentTypes.myTypes;

namespace SisCatV5Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class NomenclatorsController : ControllerBase
    {
        private readonly ILoggerManager _logger;
        private INomenclators _nomenclatorsService;
        private ICacheService _cache;

        public NomenclatorsController(INomenclators nomenclatorsService, ILoggerManager logger, ICacheService cache)
        {
            _logger = logger;
            _nomenclatorsService = nomenclatorsService;
            _cache = cache;
        }


        [HttpGet]
        [Route("neighborhood")]
        // [ProducesResponseType(typeof(IEnumerable<MZ_Barrios>), 200)] 
        public async Task<IActionResult> GetNeighborhoods()
        {
            IEnumerable<MZ_Barrios>? models = (IEnumerable<MZ_Barrios>?)_cache.Get("barrios");
            try
            {
                if (models is null) 
                {
                    models = await _nomenclatorsService.GetNeighborhoods();
                    _cache.Add("barrios", models);
                }
                return Ok(models);
            }
            catch (Exception ex)
            {
                // TODO: add miscleaneous log
                Console.WriteLine($"Something went wrong inside Neighborhoods action: {ex.Message}");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet]
        [Route("blocks")]
        // [ProducesResponseType(typeof(IEnumerable<MZ_Manzanas>), 200)]
        public async Task<IActionResult> GetBlocks()
        {
            IEnumerable<MZ_Manzanas>? models = (IEnumerable<MZ_Manzanas>?)_cache.Get("blocks");
            try
            {
                if (models is null)
                {
                    models = await _nomenclatorsService.GetBlocks();
                    _cache.Add("blocks", models);
                }
                return Ok(models);
            }
            catch (Exception ex)
            {
                // TODO: add miscleaneous log
                _logger.LogError($"Something went wrong inside GetAllOwners action: {ex.Message}");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet]
        [Route("states")]
        // [ProducesResponseType(typeof(IEnumerable<REF_EstadoPropiedad>), 200)]
        public async Task<IActionResult> GetStates()
        {
            IEnumerable<REF_EstadoPropiedad>? models = (IEnumerable<REF_EstadoPropiedad>?)_cache.Get("states");
            try
            {
                if (models is null)
                {
                    models = await _nomenclatorsService.GetStates();
                    _cache.Add("states", models);
                }
                return Ok(models);
            }
            catch (Exception ex)
            {
                // TODO: add miscleaneous log
                _logger.LogError($"Something went wrong inside GetAllOwners action: {ex.Message}");
                return StatusCode(500, "Internal server error");
            }
        }
    }
}
