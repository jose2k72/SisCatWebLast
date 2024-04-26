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
    public class NomenclatorsController : Controller
    {
        private readonly ILoggerManager _logger;
        private INomenclators _nomenclatorsService;

        public NomenclatorsController(INomenclators nomenclatorsService, ILoggerManager logger)
        {
            _logger = logger;
            _nomenclatorsService = nomenclatorsService;
        }


        [HttpGet]
        [Route("neighborhood")]
        [ProducesResponseType(typeof(MZ_Barrios), 200)] 
        public async Task<IActionResult> GetNeighborhoods()
        {
            try
            {
                return Ok(await _nomenclatorsService.GetNeighborhoods());
            }
            catch (Exception ex)
            {
                // TODO: add miscleaneous log
                _logger.LogError($"Something went wrong inside GetAllOwners action: {ex.Message}");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet]
        [Route("blocks")]
        [ProducesResponseType(typeof(MZ_Manzanas), 200)]
        public async Task<IActionResult> GetBlocks()
        {
            try
            {
                return Ok(await _nomenclatorsService.GetBlocks());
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
        [ProducesResponseType(typeof(REF_EstadoPropiedad), 200)]
        public async Task<IActionResult> GetStates()
        {
            try
            {
                return Ok(await _nomenclatorsService.GetStates());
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
