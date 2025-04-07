using Contracts;
using Entities.Parameters;
using Microsoft.AspNetCore.Mvc;

namespace SisCatV5Api.Controllers
{
    public class IdsGroupStaticsController : Controller
    {
        private readonly Serilog.ILogger _logger;
        private IQueriesWrapper _queries;

        public IdsGroupStaticsController(IQueriesWrapper serviceWrapper, Serilog.ILogger logger)
        {
            _logger = logger;
            _queries = serviceWrapper;
        }

        [HttpGet]
        [Route("GetGrupoGenerales")]
        public async Task<IActionResult> GetGrupoGenerales([FromQuery] NeighborhoodSummaryQueryParameters queryParameters)
        {
            try
            {
                var summary = await _queries.Statics.GetGrupoGenerales(queryParameters.IdProps);
                return Ok(summary);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Something went wrong inside GetGrupoGenerales action");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet]
        [Route("GetGrupoIBIInfo")]
        public async Task<IActionResult> GetGrupoIBIInfo([FromQuery] NeighborhoodSummaryQueryParameters queryParameters)
        {
            try
            {
                var summary = await _queries.Statics.GetGrupoIBIInfo(queryParameters.IdProps);
                return Ok(summary);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Something went wrong inside GetGrupoIBIInfo action");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet]
        [Route("GetGrupoTerrenoInfo")]
        public async Task<IActionResult> GetGrupoTerrenoInfo([FromQuery] NeighborhoodSummaryQueryParameters queryParameters)
        {
            try
            {
                var summary = await _queries.Statics.GetGrupoTerrenoInfo(queryParameters.IdProps);
                return Ok(summary);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Something went wrong inside GetGrupoTerrenoInfo action");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet]
        [Route("GetGrupoEdificacionesInfo")]
        public async Task<IActionResult> GetGrupoEdificacionesInfo([FromQuery] NeighborhoodSummaryQueryParameters queryParameters)
        {
            try
            {
                var summary = await _queries.Statics.GetGrupoEdificacionesInfo(queryParameters.IdProps);
                return Ok(summary);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Something went wrong inside GetGrupoEdificacionesInfo action");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet]
        [Route("GetGrupoDeudasInfo")]
        public async Task<IActionResult> GetGrupoDeudasInfo([FromQuery] NeighborhoodSummaryQueryParameters queryParameters)
        {
            try
            {
                var summary = await _queries.Statics.GetGrupoDeudasInfo(queryParameters.IdProps);
                return Ok(summary);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Something went wrong inside GetGrupoDeudasInfo action");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet]
        [Route("GetGrupoDeudores")]
        public async Task<IActionResult> GetGrupoDeudores([FromQuery] NeighborhoodSummaryQueryParameters queryParameters)
        {
            try
            {
                var summary = await _queries.Statics.GetGrupoDeudores(queryParameters.IdProps);
                return Ok(summary);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Something went wrong inside GetGrupoDeudores action");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet]
        [Route("GetGrupoSolventes")]
        public async Task<IActionResult> GetGrupoSolventes([FromQuery] NeighborhoodSummaryQueryParameters queryParameters)
        {
            try
            {
                var summary = await _queries.Statics.GetGrupoSolventes(queryParameters.IdProps);
                return Ok(summary);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Something went wrong inside GetGrupoSolventes action");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet]
        [Route("GetGrupoPropsAltoValor")]
        public async Task<IActionResult> GetGrupoPropsAltoValor([FromQuery] NeighborhoodSummaryQueryParameters queryParameters)
        {
            try
            {
                var summary = await _queries.Statics.GetGrupoPropsAltoValor(queryParameters.IdProps);
                return Ok(summary);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Something went wrong inside GetGrupoPropsAltoValor action");
                return StatusCode(500, "Internal server error");
            }
        }

    }
}
