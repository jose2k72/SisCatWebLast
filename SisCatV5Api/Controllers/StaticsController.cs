using Contracts;
using Microsoft.AspNetCore.Mvc;
using Entities.NonPersistentTypes;
using Autofac.Core;
using Entities.Parameters;

namespace SisCatV5Api.Controllers
{
    [Route("[controller]")]
    public class StaticsController : ControllerBase
    {

        private readonly ILoggerManager _logger;
        private IQueriesWrapper _queries;

        public StaticsController(IQueriesWrapper serviceWrapper, ILoggerManager logger)
        {
            _logger = logger;
            _queries = serviceWrapper;
        }



        [HttpGet]
        [Route("GetEstadisticasIBI")]
        [ProducesResponseType(typeof(myTypes.clsEstadisticasResumen), 200)]
        public async Task<IActionResult> GetEstadisticasIBI([FromQuery] StaticsIBIParameters statticsIBIParameters)
        {
            try
            {
                var staticsIBI = await _queries.Statics.GetEstadisticasIBI(
                    statticsIBIParameters.NeighborhoodId,
                    statticsIBIParameters.BlockId,
                    statticsIBIParameters.InitialFiscalYear,
                    statticsIBIParameters.FinalFiscalYear,
                    statticsIBIParameters.StateId,
                    statticsIBIParameters.UserId
                 );
                return Ok(staticsIBI);
            }
            catch (Exception ex)
            {
                // TODO: add miscleaneous log
                _logger.LogError($"Something went wrong inside GetAllOwners action: {ex.Message}");
                return StatusCode(500, "Internal server error");
            }
        }


        [HttpGet]
        [Route("GetEstadisticasDeudas")]
        [ProducesResponseType(typeof(myTypes.clsEstadisticasResumen), 200)]
        public async Task<IActionResult> GetEstadisticasDeudas([FromQuery] StaticsIBIParameters statticsIBIParameters)
        {
            try
            {
                var staticsIBI = await _queries.Statics.GetEstadisticasDeudas(
                    statticsIBIParameters.NeighborhoodId,
                    statticsIBIParameters.BlockId,
                    statticsIBIParameters.InitialFiscalYear,
                    statticsIBIParameters.FinalFiscalYear,
                    statticsIBIParameters.StateId,
                    statticsIBIParameters.UserId
                 );
                return Ok(staticsIBI);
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
