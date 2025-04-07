using Contracts;
using Microsoft.AspNetCore.Mvc;
using Entities.NonPersistentTypes;
using Serilog;
using Entities.Parameters;

namespace SisCatV5Api.Controllers
{
    [Route("[controller]")]
    public class BarrioStaticsController : ControllerBase
    {

        private readonly Serilog.ILogger _logger;
        private IQueriesWrapper _queries;

        public BarrioStaticsController(IQueriesWrapper serviceWrapper, Serilog.ILogger logger)
        {
            _logger = logger;
            _queries = serviceWrapper;
        }

        [HttpGet]
        [Route("GetBarrioResumen")]
        public async Task<IActionResult> GetBarrioResumen([FromQuery] NeighborhoodSummaryQueryParameters queryParameters)
        {
            try
            {
                var summary = await _queries.Statics.GetBarrioResumen(
                    queryParameters.IdProps,
                    queryParameters.AnnoFiscal
                 );

                return Ok(summary);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Something went wrong inside GetBarrioResumen action");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet]
        [Route("GetBarriosGenerales")]
        public async Task<IActionResult> GetBarriosGenerales([FromQuery] NeighborhoodSummaryQueryParameters queryParameters)
        {
            try
            {
                var summary = await _queries.Statics.GetBarrioGenerales(
                    (int)queryParameters.IdBarrio,
                    queryParameters.AnnoFiscal
                 );

                return Ok(summary);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Something went wrong inside GetBarriosGenerales action");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet]
        [Route("GetBarrioIBIInfo")]
        public async Task<IActionResult> GetBarrioIBIInfo([FromQuery] NeighborhoodSummaryQueryParameters queryParameters)
        {
            try
            {
                var summary = await _queries.Statics.GetBarrioIBIInfo(
                    (int)queryParameters.IdBarrio,
                    queryParameters.AnnoFiscal
                );

                return Ok(summary);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Something went wrong inside GetBarrioIBIInfo action");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet]
        [Route("GetBarrioTerrenoInfo")]
        public async Task<IActionResult> GetBarrioTerrenoInfo([FromQuery] NeighborhoodSummaryQueryParameters queryParameters)
        {
            try
            {
                var summary = await _queries.Statics.GetBarrioTerrenoInfo(
                    (int)queryParameters.IdBarrio,
                    queryParameters.AnnoFiscal
                );

                return Ok(summary);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Something went wrong inside GetBarrioTerrenoInfo action");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet]
        [Route("GetBarrioEdificaciones1Info")]
        public async Task<IActionResult> GetBarrioEdificaciones1Info([FromQuery] NeighborhoodSummaryQueryParameters queryParameters)
        {
            try
            {
                var summary = await _queries.Statics.GetBarrioEdificaciones1Info(
                    (int)queryParameters.IdBarrio,
                    queryParameters.AnnoFiscal
                );

                return Ok(summary);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Something went wrong inside GetBarrioEdificaciones1Info action");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet]
        [Route("GetBarrioEdificaciones2Info")]
        public async Task<IActionResult> GetBarrioEdificaciones2Info([FromQuery] NeighborhoodSummaryQueryParameters queryParameters)
        {
            try
            {
                var summary = await _queries.Statics.GetBarrioEdificaciones2Info(
                    (int)queryParameters.IdBarrio,
                    queryParameters.AnnoFiscal
                );

                return Ok(summary);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Something went wrong inside GetBarrioEdificaciones2Info action");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet]
        [Route("GetBarrioEdificaciones3Info")]
        public async Task<IActionResult> GetBarrioEdificaciones3Info([FromQuery] NeighborhoodSummaryQueryParameters queryParameters)
        {
            try
            {
                var summary = await _queries.Statics.GetBarrioEdificaciones3Info(
                    (int)queryParameters.IdBarrio,
                    queryParameters.AnnoFiscal
                );

                return Ok(summary);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Something went wrong inside GetBarrioEdificaciones3Info action");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet]
        [Route("GetBarrioEdificaciones4Info")]
        public async Task<IActionResult> GetBarrioEdificaciones4Info([FromQuery] NeighborhoodSummaryQueryParameters queryParameters)
        {
            try
            {
                var summary = await _queries.Statics.GetBarrioEdificaciones4Info(
                    (int)queryParameters.IdBarrio,
                    queryParameters.AnnoFiscal
                );

                return Ok(summary);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Something went wrong inside GetBarrioEdificaciones4Info action");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet]
        [Route("GetBarrioDeudasInfo")]
        public async Task<IActionResult> GetBarrioDeudasInfo([FromQuery] NeighborhoodSummaryQueryParameters queryParameters)
        {
            try
            {
                var summary = await _queries.Statics.GetBarrioDeudasInfo(
                    (int)queryParameters.IdBarrio,
                    queryParameters.AnnoFiscal
                );

                return Ok(summary);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Something went wrong inside GetBarrioDeudasInfo action");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet]
        [Route("GetBarrioDeudores")]
        public async Task<IActionResult> GetBarrioDeudores([FromQuery] NeighborhoodSummaryQueryParameters queryParameters)
        {
            try
            {
                var summary = await _queries.Statics.GetBarrioDeudores(
                    (int)queryParameters.IdBarrio,
                    queryParameters.AnnoFiscal
                );

                return Ok(summary);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Something went wrong inside GetBarrioDeudores action");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet]
        [Route("GetBarrioSolventes")]
        public async Task<IActionResult> GetBarrioSolventes([FromQuery] NeighborhoodSummaryQueryParameters queryParameters)
        {
            try
            {
                var summary = await _queries.Statics.GetBarrioSolventes(
                    (int)queryParameters.IdBarrio,
                    queryParameters.AnnoFiscal
                );

                return Ok(summary);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Something went wrong inside GetBarrioSolventes action");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet]
        [Route("GetBarrioPropsAltoValor")]
        public async Task<IActionResult> GetBarrioPropsAltoValor([FromQuery] NeighborhoodSummaryQueryParameters queryParameters)
        {
            try
            {
                var summary = await _queries.Statics.GetBarrioPropsAltoValor(
                    (int)queryParameters.IdBarrio,
                    queryParameters.AnnoFiscal
                );

                return Ok(summary);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Something went wrong inside GetBarrioPropsAltoValor action");
                return StatusCode(500, "Internal server error");
            }
        }

    }
}
