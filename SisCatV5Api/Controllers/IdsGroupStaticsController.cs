using Contracts;
using Entities.Parameters;
using Microsoft.AspNetCore.Mvc;
using static Entities.NonPersistentTypes.myTypes;

namespace SisCatV5Api.Controllers
{
    /// <summary>
    /// Controlador para operaciones estadísticas sobre grupos de propiedades por IDs
    /// </summary>
    [ApiController]
    [Route("[controller]")]
    public class IdsGroupStaticsController : ControllerBase
    {
        private readonly Serilog.ILogger _logger;
        private IQueriesWrapper _queries;

        /// <summary>
        /// Constructor del controlador de estadísticas de grupos
        /// </summary>
        /// <param name="serviceWrapper">Wrapper de servicios de queries</param>
        /// <param name="logger">Servicio de logging</param>
        public IdsGroupStaticsController(IQueriesWrapper serviceWrapper, Serilog.ILogger logger)
        {
            _logger = logger;
            _queries = serviceWrapper;
        }

        /// <summary>
        /// Obtiene información general de un grupo de propiedades por sus IDs
        /// </summary>
        /// <param name="queryParameters">Lista de IDs de propiedades para el análisis</param>
        /// <returns>Información estadística general del grupo de propiedades</returns>
        /// <response code="200">Retorna la información estadística del grupo</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPost]
        [Route("GetGrupoGenerales")]
        [ProducesResponseType(typeof(IEnumerable<clsInfoResumenBarrio>), 200)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> GetGrupoGenerales([FromBody] NeighborhoodSummaryQueryParameters queryParameters)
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

        /// <summary>
        /// Obtiene información del IBI de un grupo de propiedades por sus IDs
        /// </summary>
        /// <param name="queryParameters">Lista de IDs de propiedades para el análisis</param>
        /// <returns>Información estadística del IBI para el grupo de propiedades</returns>
        /// <response code="200">Retorna la información estadística del IBI</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPost]
        [Route("GetGrupoIBIInfo")]
        [ProducesResponseType(typeof(IEnumerable<clsInfoResumenBarrio>), 200)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> GetGrupoIBIInfo([FromBody] NeighborhoodSummaryQueryParameters queryParameters)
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

        /// <summary>
        /// Obtiene información de terrenos de un grupo de propiedades por sus IDs
        /// </summary>
        /// <param name="queryParameters">Lista de IDs de propiedades para el análisis</param>
        /// <returns>Información estadística de terrenos para el grupo de propiedades</returns>
        /// <response code="200">Retorna la información estadística de terrenos</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPost]
        [Route("GetGrupoTerrenoInfo")]
        [ProducesResponseType(typeof(IEnumerable<clsInfoResumenBarrio>), 200)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> GetGrupoTerrenoInfo([FromBody] NeighborhoodSummaryQueryParameters queryParameters)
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

        /// <summary>
        /// Obtiene información de edificaciones de un grupo de propiedades por sus IDs
        /// </summary>
        /// <param name="queryParameters">Lista de IDs de propiedades para el análisis</param>
        /// <returns>Información estadística de edificaciones para el grupo de propiedades</returns>
        /// <response code="200">Retorna la información estadística de edificaciones</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPost]
        [Route("GetGrupoEdificacionesInfo")]
        [ProducesResponseType(typeof(IEnumerable<clsInfoResumenBarrio>), 200)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> GetGrupoEdificacionesInfo([FromBody] NeighborhoodSummaryQueryParameters queryParameters)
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

        /// <summary>
        /// Obtiene información de deudas de un grupo de propiedades por sus IDs
        /// </summary>
        /// <param name="queryParameters">Lista de IDs de propiedades para el análisis</param>
        /// <returns>Información estadística de deudas para el grupo de propiedades</returns>
        /// <response code="200">Retorna la información estadística de deudas</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPost]
        [Route("GetGrupoDeudasInfo")]
        [ProducesResponseType(typeof(IEnumerable<clsInfoResumenBarrio>), 200)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> GetGrupoDeudasInfo([FromBody] NeighborhoodSummaryQueryParameters queryParameters)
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

        /// <summary>
        /// Obtiene lista de deudores de un grupo de propiedades por sus IDs
        /// </summary>
        /// <param name="queryParameters">Lista de IDs de propiedades para el análisis</param>
        /// <returns>Lista de propiedades deudoras del grupo seleccionado</returns>
        /// <response code="200">Retorna la lista de propiedades deudoras</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPost]
        [Route("GetGrupoDeudores")]
        [ProducesResponseType(typeof(IEnumerable<clsPropsBarrioInfo>), 200)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> GetGrupoDeudores([FromBody] NeighborhoodSummaryQueryParameters queryParameters)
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

        /// <summary>
        /// Obtiene lista de propiedades solventes de un grupo por sus IDs
        /// </summary>
        /// <param name="queryParameters">Lista de IDs de propiedades para el análisis</param>
        /// <returns>Lista de propiedades solventes del grupo seleccionado</returns>
        /// <response code="200">Retorna la lista de propiedades solventes</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPost]
        [Route("GetGrupoSolventes")]
        [ProducesResponseType(typeof(IEnumerable<clsPropsBarrioInfo>), 200)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> GetGrupoSolventes([FromBody] NeighborhoodSummaryQueryParameters queryParameters)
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

        /// <summary>
        /// Obtiene lista de propiedades de alto valor de un grupo por sus IDs
        /// </summary>
        /// <param name="queryParameters">Lista de IDs de propiedades para el análisis</param>
        /// <returns>Lista de propiedades de alto valor del grupo seleccionado</returns>
        /// <response code="200">Retorna la lista de propiedades de alto valor</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPost]
        [Route("GetGrupoPropsAltoValor")]
        [ProducesResponseType(typeof(IEnumerable<clsPropsBarrioInfo>), 200)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> GetGrupoPropsAltoValor([FromBody] NeighborhoodSummaryQueryParameters queryParameters)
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
