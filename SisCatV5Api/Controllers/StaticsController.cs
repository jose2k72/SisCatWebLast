using Contracts;
using Microsoft.AspNetCore.Mvc;
using Entities.NonPersistentTypes;
using Serilog;
using Entities.Parameters;

namespace SisCatV5Api.Controllers
{
    /// <summary>
    /// Controlador para operaciones estadísticas de propiedades e impuestos
    /// </summary>
    [Route("[controller]")]
    [ApiController]
    public class StaticsController : ControllerBase
    {
        private readonly Serilog.ILogger _logger;
        private IQueriesWrapper _queries;

        /// <summary>
        /// Constructor del controlador de estadísticas
        /// </summary>
        /// <param name="serviceWrapper">Wrapper de servicios de queries</param>
        /// <param name="logger">Servicio de logging</param>
        public StaticsController(IQueriesWrapper serviceWrapper, Serilog.ILogger logger)
        {
            _logger = logger;
            _queries = serviceWrapper;
        }

        /// <summary>
        /// Obtiene estadísticas relacionadas con el IBI (Impuesto sobre Bienes Inmuebles)
        /// </summary>
        /// <param name="statticsIBIParameters">Parámetros para filtrar las estadísticas del IBI</param>
        /// <returns>Resumen estadístico del IBI según los parámetros especificados</returns>
        /// <response code="200">Retorna las estadísticas del IBI</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet]
        [Route("IBI")]
        [ProducesResponseType(typeof(myTypes.clsEstadisticasResumen), 200)]
        [ProducesResponseType(500)]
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

        /// <summary>
        /// Obtiene estadísticas relacionadas con las deudas de propiedades
        /// </summary>
        /// <param name="statticsIBIParameters">Parámetros para filtrar las estadísticas de deudas</param>
        /// <returns>Resumen estadístico de deudas según los parámetros especificados</returns>
        /// <response code="200">Retorna las estadísticas de deudas</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet]
        [Route("Deudas")]
        [ProducesResponseType(typeof(myTypes.clsEstadisticasResumen), 200)]
        [ProducesResponseType(500)]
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

        /// <summary>
        /// Obtiene información de ayuda para CBU de terrenos
        /// </summary>
        /// <param name="statticsIBIParameters">Parámetros para filtrar la información de terrenos</param>
        /// <returns>Información de ayuda para CBU de terrenos según los parámetros especificados</returns>
        /// <response code="200">Retorna la información de CBU de terrenos</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet]
        [Route("GetCBUTerrenoHelp")]
        [ProducesResponseType(200)]
        [ProducesResponseType(500)]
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
    }
}
