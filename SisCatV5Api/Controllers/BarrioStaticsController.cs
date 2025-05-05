using Contracts;
using Microsoft.AspNetCore.Mvc;
using Entities.NonPersistentTypes;
using Serilog;
using Entities.Parameters;

namespace SisCatV5Api.Controllers
{
    /// <summary>
    /// Controlador para operaciones estadísticas específicas de barrios/sectores
    /// </summary>
    [Route("[controller]")]
    [ApiController]
    public class BarrioStaticsController : ControllerBase
    {
        private readonly Serilog.ILogger _logger;
        private IQueriesWrapper _queries;

        /// <summary>
        /// Constructor del controlador de estadísticas de barrios
        /// </summary>
        /// <param name="serviceWrapper">Wrapper de servicios de queries</param>
        /// <param name="logger">Servicio de logging</param>
        public BarrioStaticsController(IQueriesWrapper serviceWrapper, Serilog.ILogger logger)
        {
            _logger = logger;
            _queries = serviceWrapper;
        }

        /// <summary>
        /// Obtiene un resumen estadístico del barrio
        /// </summary>
        /// <param name="queryParameters">Parámetros para el resumen del barrio</param>
        /// <returns>Resumen estadístico del barrio especificado</returns>
        /// <response code="200">Retorna el resumen del barrio</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet]
        [Route("GetBarrioResumen")]
        [ProducesResponseType(200)]
        [ProducesResponseType(500)]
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

        /// <summary>
        /// Obtiene información general del barrio
        /// </summary>
        /// <param name="queryParameters">Parámetros para la información general del barrio</param>
        /// <returns>Información general del barrio especificado</returns>
        /// <response code="200">Retorna la información general del barrio</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet]
        [Route("GetBarriosGenerales")]
        [ProducesResponseType(200)]
        [ProducesResponseType(500)]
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

        /// <summary>
        /// Obtiene información del IBI del barrio
        /// </summary>
        /// <param name="queryParameters">Parámetros para la información del IBI del barrio</param>
        /// <returns>Información del IBI del barrio especificado</returns>
        /// <response code="200">Retorna la información del IBI del barrio</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet]
        [Route("GetBarrioIBIInfo")]
        [ProducesResponseType(200)]
        [ProducesResponseType(500)]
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

        /// <summary>
        /// Obtiene información del terreno del barrio
        /// </summary>
        /// <param name="queryParameters">Parámetros para la información del terreno del barrio</param>
        /// <returns>Información del terreno del barrio especificado</returns>
        /// <response code="200">Retorna la información del terreno del barrio</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet]
        [Route("GetBarrioTerrenoInfo")]
        [ProducesResponseType(200)]
        [ProducesResponseType(500)]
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

        /// <summary>
        /// Obtiene información de edificaciones 1 del barrio
        /// </summary>
        /// <param name="queryParameters">Parámetros para la información de edificaciones 1 del barrio</param>
        /// <returns>Información de edificaciones 1 del barrio especificado</returns>
        /// <response code="200">Retorna la información de edificaciones 1 del barrio</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet]
        [Route("GetBarrioEdificaciones1Info")]
        [ProducesResponseType(200)]
        [ProducesResponseType(500)]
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

        /// <summary>
        /// Obtiene información de edificaciones 2 del barrio
        /// </summary>
        /// <param name="queryParameters">Parámetros para la información de edificaciones 2 del barrio</param>
        /// <returns>Información de edificaciones 2 del barrio especificado</returns>
        /// <response code="200">Retorna la información de edificaciones 2 del barrio</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet]
        [Route("GetBarrioEdificaciones2Info")]
        [ProducesResponseType(200)]
        [ProducesResponseType(500)]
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

        /// <summary>
        /// Obtiene información de edificaciones 3 del barrio
        /// </summary>
        /// <param name="queryParameters">Parámetros para la información de edificaciones 3 del barrio</param>
        /// <returns>Información de edificaciones 3 del barrio especificado</returns>
        /// <response code="200">Retorna la información de edificaciones 3 del barrio</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet]
        [Route("GetBarrioEdificaciones3Info")]
        [ProducesResponseType(200)]
        [ProducesResponseType(500)]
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

        /// <summary>
        /// Obtiene información de edificaciones 4 del barrio
        /// </summary>
        /// <param name="queryParameters">Parámetros para la información de edificaciones 4 del barrio</param>
        /// <returns>Información de edificaciones 4 del barrio especificado</returns>
        /// <response code="200">Retorna la información de edificaciones 4 del barrio</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet]
        [Route("GetBarrioEdificaciones4Info")]
        [ProducesResponseType(200)]
        [ProducesResponseType(500)]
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

        /// <summary>
        /// Obtiene información de deudas del barrio
        /// </summary>
        /// <param name="queryParameters">Parámetros para la información de deudas del barrio</param>
        /// <returns>Información de deudas del barrio especificado</returns>
        /// <response code="200">Retorna la información de deudas del barrio</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet]
        [Route("GetBarrioDeudasInfo")]
        [ProducesResponseType(200)]
        [ProducesResponseType(500)]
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

        /// <summary>
        /// Obtiene información de deudores del barrio
        /// </summary>
        /// <param name="queryParameters">Parámetros para la información de deudores del barrio</param>
        /// <returns>Información de deudores del barrio especificado</returns>
        /// <response code="200">Retorna la información de deudores del barrio</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet]
        [Route("GetBarrioDeudores")]
        [ProducesResponseType(200)]
        [ProducesResponseType(500)]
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

        /// <summary>
        /// Obtiene información de solventes del barrio
        /// </summary>
        /// <param name="queryParameters">Parámetros para la información de solventes del barrio</param>
        /// <returns>Información de solventes del barrio especificado</returns>
        /// <response code="200">Retorna la información de solventes del barrio</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet]
        [Route("GetBarrioSolventes")]
        [ProducesResponseType(200)]
        [ProducesResponseType(500)]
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

        /// <summary>
        /// Obtiene información de propiedades de alto valor del barrio
        /// </summary>
        /// <param name="queryParameters">Parámetros para la información de propiedades de alto valor del barrio</param>
        /// <returns>Información de propiedades de alto valor del barrio especificado</returns>
        /// <response code="200">Retorna la información de propiedades de alto valor del barrio</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet]
        [Route("GetBarrioPropsAltoValor")]
        [ProducesResponseType(200)]
        [ProducesResponseType(500)]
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
