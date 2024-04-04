using Contracts;
using Microsoft.AspNetCore.Mvc;
using SisCatV5Api.DapperQueries;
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
        private IServiceWrapper _service;

        public PropertyController(IServiceWrapper serviceWrapper, ILoggerManager logger)
        {
            _logger = logger;
            _service = serviceWrapper;
        }


        [HttpGet(Name = "SearchProperties")]
        public async Task<IActionResult> Get([FromQuery] PropertyParameters propertyParameters)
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
    }
}