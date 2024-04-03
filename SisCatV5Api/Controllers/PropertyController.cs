using Contracts;
using Microsoft.AspNetCore.Mvc;
using SisCatV5Api.DapperQueries;
using Entities.NonPersistentTypes;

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
        public async Task<IEnumerable<myTypes.clsEncontradas>> Get()
        {
            var asd = await _service.Properties.SearchPropiedades(null, 2023, null, null, 4, 3, "");
            return asd;
        }

        /*        [HttpGet(Name = "GetWeatherForecast")]
                public IEnumerable<string> Get()
                {
                    _logger.LogInfo("Here is info message from the controller.");
                    _logger.LogDebug("Here is debug message from the controller.");
                    _logger.LogWarn("Here is warn message from the controller.");
                    _logger.LogError("Here is error message from the controller.");
                    return new string[] { "value1", "value2" };
                }*/
    }
}