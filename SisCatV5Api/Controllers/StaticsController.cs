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
        [Route("IBI")]
        [ProducesResponseType(typeof(myTypes.clsEstadisticasResumen), 200)]
        public async Task<IActionResult> GetEstadisticasIBI([FromQuery] StaticsIBIParameters statticsIBIParameters)
        {
            try
            {
                Console.WriteLine(statticsIBIParameters.InitialFiscalYear);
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
        [Route("Deudas")]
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

        [HttpGet]
        [Route("GetCBUTerrenoHelp")]
        public async Task<IActionResult> GetCBUTerrenoHelp([FromQuery] StaticsIBIParameters statticsIBIParameters)
        {
            try
            {
                var staticsIBI = await _queries.Statics.GetCBUTerrenoHelp(
                    statticsIBIParameters.NeighborhoodId ?? 4,
                    statticsIBIParameters.BlockId,
                    "100",
                    statticsIBIParameters.FinalFiscalYear ?? 2023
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
        [Route("GetCBUEdifHelp")]
        public async Task<IActionResult> GetCBUEdifHelp([FromQuery] StaticsIBIParameters statticsIBIParameters)
        {
            try
            {
                var staticsIBI = await _queries.Statics.GetCBUEdifHelp(
                    statticsIBIParameters.NeighborhoodId ?? 4,
                    statticsIBIParameters.BlockId,
                    "100",
                    statticsIBIParameters.FinalFiscalYear ?? 2023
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
        [Route("GetTypeEdifHelp")]
        public async Task<IActionResult> GetTypeEdifHelp([FromQuery] StaticsIBIParameters statticsIBIParameters)
        {
            try
            {
                var staticsIBI = await _queries.Statics.GetTypeEdifHelp(
                    statticsIBIParameters.NeighborhoodId ?? 4,
                    statticsIBIParameters.BlockId,
                    statticsIBIParameters.Amplitud ?? 180,
                    statticsIBIParameters.FinalFiscalYear ?? 2023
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
        [Route("GetPropiedadIBI")]
        public async Task<IActionResult> GetPropiedadIBI([FromQuery] StaticsIBIParameters statticsIBIParameters)
        {
            try
            {
                var staticsIBI = await _queries.Statics.GetPropiedadIBI(
                    statticsIBIParameters.SisCat,
                    statticsIBIParameters.InitialFiscalYear ?? 2015,
                    statticsIBIParameters.FinalFiscalYear ?? 2023,
                    ""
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
        [Route("GetPropiedadDeudas")]
        public async Task<IActionResult> GetPropiedadDeudas([FromQuery] StaticsIBIParameters statticsIBIParameters)
        {
            try
            {
                var staticsIBI = await _queries.Statics.GetPropiedadDeudas(
                    statticsIBIParameters.SisCat,
                    statticsIBIParameters.InitialFiscalYear ?? 2015,
                    statticsIBIParameters.FinalFiscalYear ?? 2023,
                    ""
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
        [Route("GetPropiedadCatastrales")]
        public async Task<IActionResult> GetPropiedadCatastrales([FromQuery] StaticsIBIParameters statticsIBIParameters)
        {
            try
            {
                var staticsIBI = await _queries.Statics.GetPropiedadCatastrales(
                    statticsIBIParameters.SisCat,
                    statticsIBIParameters.InitialFiscalYear ?? 2015,
                    statticsIBIParameters.FinalFiscalYear ?? 2023,
                    ""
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
        [Route("GetPropiedadEvolucionCBU")]
        public async Task<IActionResult> GetPropiedadEvolucionCBU([FromQuery] StaticsIBIParameters statticsIBIParameters)
        {
            try
            {
                var staticsIBI = await _queries.Statics.GetPropiedadEvolucionCBU(
                    statticsIBIParameters.SisCat,
                    statticsIBIParameters.InitialFiscalYear ?? 2015,
                    statticsIBIParameters.FinalFiscalYear ?? 2023,
                    ""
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
        [Route("GetPropiedadHistoria")]
        public async Task<IActionResult> GetPropiedadHistoria([FromQuery] StaticsIBIParameters statticsIBIParameters)
        {
            try
            {
                var staticsIBI = await _queries.Statics.GetPropiedadHistoria(
                    statticsIBIParameters.SisCat,
                    statticsIBIParameters.FinalFiscalYear ?? 2023,
                    ""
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
        [Route("GetPropiedadCambiosFisicos")]
        public async Task<IActionResult> GetPropiedadCambiosFisicos([FromQuery] StaticsIBIParameters statticsIBIParameters)
        {
            try
            {
                var staticsIBI = await _queries.Statics.GetPropiedadCambiosFisicos(
                    statticsIBIParameters.SisCat,
                    statticsIBIParameters.FinalFiscalYear ?? 2023,
                    ""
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
                // TODO: add miscleaneous log
                _logger.LogError($"Something went wrong inside GetBarrioResumen action: {ex.Message}");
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
                // TODO: add miscleaneous log
                _logger.LogError($"Something went wrong inside GetBarrioResumen action: {ex.Message}");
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
                _logger.LogError($"Something went wrong inside GetBarrioIBIInfo action: {ex.Message}");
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
                _logger.LogError($"Something went wrong inside GetBarrioTerrenoInfo action: {ex.Message}");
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
                _logger.LogError($"Something went wrong inside GetBarrioEdificaciones1Info action: {ex.Message}");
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
                _logger.LogError($"Something went wrong inside GetBarrioEdificaciones2Info action: {ex.Message}");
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
                _logger.LogError($"Something went wrong inside GetBarrioEdificaciones3Info action: {ex.Message}");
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
                _logger.LogError($"Something went wrong inside GetBarrioEdificaciones4Info action: {ex.Message}");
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
                _logger.LogError($"Something went wrong inside GetBarrioDeudasInfo action: {ex.Message}");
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
                _logger.LogError($"Something went wrong inside GetBarrioDeudores action: {ex.Message}");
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
                _logger.LogError($"Something went wrong inside GetBarrioSolventes action: {ex.Message}");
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
                _logger.LogError($"Something went wrong inside GetBarrioPropsAltoValor action: {ex.Message}");
                return StatusCode(500, "Internal server error");
            }
        }



    }
}
