using Contracts;
using Microsoft.AspNetCore.Mvc;
using Entities.NonPersistentTypes;
using Entities.Parameters;
using static Entities.NonPersistentTypes.myTypes;
using Serilog;

namespace SisCatV5Api.Controllers
{
    /// <summary>
    /// Controlador para operaciones relacionadas con propiedades catastrales
    /// </summary>
    [ApiController]
    [Route("[controller]")]
    public class PropertyController : ControllerBase
    {
        private readonly Serilog.ILogger _logger;
        private IQueriesWrapper _service;

        /// <summary>
        /// Constructor del controlador de propiedades
        /// </summary>
        /// <param name="serviceWrapper">Wrapper de servicios de queries</param>
        /// <param name="logger">Servicio de logging</param>
        public PropertyController(IQueriesWrapper serviceWrapper, Serilog.ILogger logger)
        {
            _logger = logger;
            _service = serviceWrapper;
        }

        /// <summary>
        /// Realiza una búsqueda exacta de propiedades por diversos criterios
        /// </summary>
        /// <param name="parameters">Parámetros de búsqueda exacta</param>
        /// <returns>Lista de propiedades que coinciden con los criterios de búsqueda</returns>
        /// <response code="200">Retorna la lista de propiedades encontradas</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet]
        [Route("properties")]
        [ProducesResponseType(typeof(IEnumerable<clsEncontradas>), 200)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> ExactSearchPropiedad([FromQuery] ExactSearchPropertiesParameters parameters)
        {
            try
            {
                string? mp = null, nc = null, nap = null;

                if (!string.IsNullOrEmpty(parameters.Ineter))
                {
                    if (parameters.Ineter.Length >= 2)
                    {
                        if (parameters.Ineter.Substring(0, 2) == "29" && parameters.Ineter.Length == 15)
                        {
                            mp = parameters.Ineter;
                        }
                        else if (parameters.Ineter.Substring(0, 2) == "53" && parameters.Ineter.Length == 14)
                        {
                            nc = parameters.Ineter;
                        }
                    }
                }

                var models = await _service.Properties.ExactSearchPropiedad(
                    parameters.SisCat,
                    parameters.Siscat4,
                    mp,
                    nc,
                    nap,
                    parameters.Address,
                    parameters.InitialFiscalYear,
                    parameters.FinalFiscalYear,
                    null,
                    parameters.NeighborhoodId,
                    parameters.StateId,
                    ""
                );

                return Ok(models);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Something went wrong inside ExactSearchPropiedad action");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Busca propiedades por contribuyente
        /// </summary>
        /// <param name="parameters">Parámetros de búsqueda por contribuyente</param>
        /// <returns>Lista de propiedades asociadas al contribuyente</returns>
        /// <response code="200">Retorna la lista de propiedades encontradas</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet]
        [Route("contribuyente")]
        [ProducesResponseType(typeof(IEnumerable<clsEncontradas>), 200)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> Contribuyente([FromQuery] SearchByContributorParameters parameters)
        {
            try
            {
                var models = await _service.Properties.SearchPropiedadPorContribuyente(
                    parameters.Name,
                    parameters.Identification,
                    parameters.InitialFiscalYear,
                    parameters.FinalFiscalYear,
                    parameters.StateId,
                    ""
                );

                return Ok(models);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Something went wrong inside Contribuyente action");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Busca propiedades por propietario
        /// </summary>
        /// <param name="parameters">Parámetros de búsqueda por propietario</param>
        /// <returns>Lista de propiedades asociadas al propietario</returns>
        /// <response code="200">Retorna la lista de propiedades encontradas</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet]
        [Route("propietario")]
        [ProducesResponseType(typeof(IEnumerable<clsEncontradas>), 200)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> Propietario([FromQuery] SearchByOwnerParameters parameters)
        {
            try
            {
                var models = await _service.Properties.SearchPropiedadPorPropietario(
                    parameters.Name,
                    parameters.Identification,
                    parameters.InitialFiscalYear,
                    parameters.FinalFiscalYear,
                    parameters.StateId,
                    ""
                );

                return Ok(models);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Something went wrong inside Propietario action");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Busca propiedades que estén asociadas como propietario o contribuyente
        /// </summary>
        /// <param name="parameters">Parámetros de búsqueda combinada por propietario o contribuyente</param>
        /// <returns>Lista de propiedades que coinciden con los criterios</returns>
        /// <response code="200">Retorna la lista de propiedades encontradas</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet]
        [Route("propietario-contribuyente")]
        [ProducesResponseType(typeof(IEnumerable<clsEncontradas>), 200)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> ContribuyenteORPropietario([FromQuery] SearchByContributorOrOwnerParameters parameters)
        {
            try
            {
                var models = await _service.Properties.SearchPropiedadPorContribyenteORPropietario(
                    parameters.Name,
                    parameters.Identification,
                    parameters.InitialFiscalYear,
                    parameters.FinalFiscalYear,
                    parameters.StateId,
                    ""
                );

                return Ok(models);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Something went wrong inside ContribuyenteORPropietario action");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Obtiene el detalle de una propiedad por su ID
        /// </summary>
        /// <param name="id">ID de la propiedad</param>
        /// <returns>Información detallada de la propiedad</returns>
        /// <response code="200">Retorna los detalles de la propiedad</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet]
        [Route("properties/{id}")]
        [ProducesResponseType(typeof(clsPreviewPropiedad), 200)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> Get(int id)
        {
            try
            {
                var models = await _service.Properties.GetPropiedadPreview(id, "");

                return Ok(models);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Something went wrong inside Get action");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Busca propiedades por IDs de LTN para visualización en mapa
        /// </summary>
        /// <param name="map">Parámetros con IDs de LTN separados por comas</param>
        /// <returns>Lista de propiedades asociadas a los IDs LTN</returns>
        /// <response code="200">Retorna la lista de propiedades encontradas</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPost]
        [Route("Map")]
        [ProducesResponseType(typeof(IEnumerable<clsEncontradas>), 200)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> GetMap([FromBody] MapParams map)
        {
            try
            {
                int currentYear = DateTime.Now.Year;
                int previousYear = currentYear - 1;

                var models = await _service.Properties.SearchPropiedadesPorLtnId(map.ids, previousYear, currentYear, "");

                return Ok(models);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Something went wrong inside GetMap action");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Busca propiedades por barrio/sector
        /// </summary>
        /// <param name="parameters">Parámetros de búsqueda por barrio</param>
        /// <returns>Lista de propiedades ubicadas en el barrio especificado</returns>
        /// <response code="200">Retorna la lista de propiedades encontradas</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet]
        [Route("neighborhood")]
        [ProducesResponseType(typeof(IEnumerable<clsEncontradas>), 200)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> Neighborhood([FromQuery] SearchByBarrioParameters parameters)
        {
            try
            {
                var models = await _service.Properties.SearchPropiedadPorBarrio(
                    parameters.NeighborhoodId,
                    parameters.InitialFiscalYear,
                    parameters.FinalFiscalYear ?? DateTime.Now.Year,
                    parameters.StateId,
                    ""
                );

                return Ok(models);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Something went wrong inside Neighborhood action");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Realiza una búsqueda avanzada de propiedades con múltiples criterios
        /// </summary>
        /// <param name="parameters">Criterios de búsqueda avanzada</param>
        /// <returns>Lista de propiedades que cumplen con los criterios especificados</returns>
        /// <response code="200">Retorna la lista de propiedades encontradas</response>
        /// <response code="400">Parámetros de búsqueda inválidos</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet]
        [Route("advanced-search")]
        [ProducesResponseType(typeof(IEnumerable<clsEncontradas>), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> AdvancedSearch([FromQuery] AdvancedSearchParameters parameters)
        {
            try
            {
                // Validar parámetros mínimos requeridos
                if (parameters.Criteria1 == null)
                {
                    return BadRequest("Se requiere al menos un criterio de búsqueda");
                }

                // Validar si el segundo criterio tiene todos los datos necesarios
                if (parameters.Criteria2 != null && !parameters.LogicalOperator.HasValue)
                {
                    return BadRequest("Se requiere un operador lógico cuando se especifican dos criterios");
                }

                // Validar que el valor de operador Between tenga el segundo valor
                if (parameters.Criteria1.Operator == FilterOperator.Between && string.IsNullOrEmpty(parameters.Criteria1.Value2))
                {
                    return BadRequest("El operador 'Between' requiere dos valores para el primer criterio");
                }

                if (parameters.Criteria2 != null && parameters.Criteria2.Operator == FilterOperator.Between
                    && string.IsNullOrEmpty(parameters.Criteria2.Value2))
                {
                    return BadRequest("El operador 'Between' requiere dos valores para el segundo criterio");
                }

                var models = await _service.Properties.SearchPropiedadesAvanzado(
                    parameters.Criteria1,
                    parameters.Criteria2,
                    parameters.LogicalOperator,
                    parameters.NeighborhoodId,
                    parameters.StateId,
                    parameters.InitialFiscalYear,
                    parameters.FinalFiscalYear,
                    ""
                );

                return Ok(models);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Something went wrong inside AdvancedSearch action");
                return StatusCode(500, "Internal server error");
            }
        }
    }
}
