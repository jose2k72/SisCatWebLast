using Contracts;
using Microsoft.AspNetCore.Mvc;
using Entities.NonPersistentTypes;
using Entities.Parameters;
using Dapper.Extensions;

namespace SisCatV5Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PropertyController : ControllerBase
    {
        private readonly ILoggerManager _logger;
        private IQueriesWrapper _service;

        public PropertyController(IQueriesWrapper serviceWrapper, ILoggerManager logger)
        {
            _logger = logger;
            _service = serviceWrapper;
        }


        [HttpGet]
        [Route("SearchPropiedades")]
        public async Task<IActionResult> SearchPropiedades([FromQuery] PropertyParameters propertyParameters)
        {
            try
            {
                _logger.LogInfo($"Returned all properties from database b");
                var propertiesResult = await _service.Properties.SearchPropiedades(
                    propertyParameters.Address,
                    propertyParameters.InitialFiscalYear,
                    propertyParameters.FinalFiscalYear, 
                    propertyParameters.District, 
                    propertyParameters.NeighborhoodId,
                    propertyParameters.BlockId,
                    ""
                 );
                return Ok(propertiesResult);
            }
            catch (Exception ex)
            {
                // TODO: add miscleaneous log
                _logger.LogError($"Something went wrong inside GetAllOwners action: {ex.Message}");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet]
        [Route("GetPropiedadPreview/{id}")]
        public async Task<IActionResult> Get(int id)
        {
            try
            {
                _logger.LogInfo($"Returned all properties from database b");
                var propertiesResult = await _service.Properties.GetPropiedadPreview(id, null);
                return Ok(propertiesResult);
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