using Contracts;
using Microsoft.AspNetCore.Mvc;
using Entities.NonPersistentTypes;
using Serilog;
using Entities.Parameters;

namespace SisCatV5Api.Controllers
{
    [Route("[controller]")]
    public class StaticsController : ControllerBase
    {

        private readonly Serilog.ILogger _logger;
        private IQueriesWrapper _queries;

        public StaticsController(IQueriesWrapper serviceWrapper, Serilog.ILogger logger)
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
                _logger.Error(ex, "Something went wrong inside GetEstadisticasIBI action");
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
                _logger.Error(ex, "Something went wrong inside GetEstadisticasDeudas action");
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
                _logger.Error(ex, "Something went wrong inside GetCBUTerrenoHelp action");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet]
        [Route("GetCBUTerrenoHelpList")]
        public async Task<IActionResult> GetCBUTerrenoHelpList([FromQuery] StaticsIBIParameters statticsIBIParameters)
        {
            try
            {
                var staticsIBI = await _queries.Statics.GetCBUTerrenoHelp(
                    statticsIBIParameters.IdList ?? [],
                    "100",
                    statticsIBIParameters.FinalFiscalYear ?? 2023
                 );
                return Ok(staticsIBI);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Something went wrong inside GetCBUTerrenoHelpList action");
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
                _logger.Error(ex, "Something went wrong inside GetCBUEdifHelp action");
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
                _logger.Error(ex, "Something went wrong inside GetTypeEdifHelp action");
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
                _logger.Error(ex, "Something went wrong inside GetPropiedadIBI action");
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
                _logger.Error(ex, "Something went wrong inside GetPropiedadDeudas action");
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
                _logger.Error(ex, "Something went wrong inside GetPropiedadCatastrales action");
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
                _logger.Error(ex, "Something went wrong inside GetPropiedadEvolucionCBU action");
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
                _logger.Error(ex, "Something went wrong inside GetPropiedadHistoria action");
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
                _logger.Error(ex, "Something went wrong inside GetPropiedadCambiosFisicos action");
                return StatusCode(500, "Internal server error");
            }
        }

        #region BARRIOS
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
        #endregion

        #region Properties ids Resumen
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
        #endregion
    }
}
