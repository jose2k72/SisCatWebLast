using Contracts;
using Microsoft.AspNetCore.Mvc;
using Entities.NonPersistentTypes;
using Entities.Parameters;
using static Entities.NonPersistentTypes.myTypes;
using Serilog;

namespace SisCatV5Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PropertyController : ControllerBase
    {
        private readonly Serilog.ILogger _logger;
        private IQueriesWrapper _service;
        private ICacheService _cache;

        public PropertyController(IQueriesWrapper serviceWrapper, Serilog.ILogger logger, ICacheService cache)
        {
            _logger = logger;
            _service = serviceWrapper;
            _cache = cache;
        }

        [HttpGet]
        [Route("properties")]
        public async Task<IActionResult> ExactSearchPropiedad([FromQuery] ExactSearchPropertiesParameters parameters)
        {
            var cacheKey = CacheKeyBuilder.BuildCacheKey("exact-search-properties", parameters);
            Console.WriteLine(cacheKey);
            IEnumerable<clsEncontradas>? models = (IEnumerable<clsEncontradas>?)_cache.Get(cacheKey);
            try
            {

                if (models is null)
                {
                    string? mp = null, nc = null, nap = null;

                    if (!string.IsNullOrEmpty(parameters.Ineter))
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

                    models = await _service.Properties.ExactSearchPropiedad(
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
                    _cache.Add(cacheKey, models);
                }
                else
                {
                    Console.WriteLine("En Caché" + cacheKey);
                }
                return Ok(models);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Something went wrong inside LikeSearchPropiedades action");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet]
        [Route("contribuyente")]
        public async Task<IActionResult> Contribuyente([FromQuery] SearchByContributorParameters parameters)
        {
            var cacheKey = CacheKeyBuilder.BuildCacheKey("contribuyente", parameters);
            Console.WriteLine(cacheKey);
            IEnumerable<clsEncontradas>? models = (IEnumerable<clsEncontradas>?)_cache.Get(cacheKey);
            try
            {
                if (models is null)
                {
                    models = await _service.Properties.SearchPropiedadPorContribuyente(
                        parameters.Name,
                        parameters.Identification,
                        parameters.InitialFiscalYear,
                        parameters.FinalFiscalYear,
                        parameters.StateId,
                        ""
                    );
                    _cache.Add(cacheKey, models);
                }
                return Ok(models);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Something went wrong inside Contribuyente action");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet]
        [Route("propietario")]
        public async Task<IActionResult> Propietario([FromQuery] SearchByOwnerParameters parameters)
        {
            var cacheKey = CacheKeyBuilder.BuildCacheKey("propietario", parameters);
            Console.WriteLine(cacheKey);
            IEnumerable<clsEncontradas>? models = (IEnumerable<clsEncontradas>?)_cache.Get(cacheKey);
            try
            {
                if (models is null)
                {
                    models = await _service.Properties.SearchPropiedadPorPropietario(
                        parameters.Name,
                        parameters.Identification,
                        parameters.InitialFiscalYear,
                        parameters.FinalFiscalYear,
                        parameters.StateId,
                        ""
                    );
                    _cache.Add(cacheKey, models);
                }
                return Ok(models);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Something went wrong inside Propietario action");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet]
        [Route("propietario-contribuyente")]
        public async Task<IActionResult> ContribyenteORPropietario([FromQuery] SearchByContributorOrOwnerParameters parameters)
        {
            var cacheKey = CacheKeyBuilder.BuildCacheKey("propietario-contribuyente", parameters);
            Console.WriteLine(cacheKey);
            IEnumerable<clsEncontradas>? models = (IEnumerable<clsEncontradas>?)_cache.Get(cacheKey);
            try
            {
                if (models is null)
                {
                    models = await _service.Properties.SearchPropiedadPorContribyenteORPropietario(
                        parameters.Name,
                        parameters.Identification,
                        parameters.InitialFiscalYear,
                        parameters.FinalFiscalYear,
                        parameters.StateId,
                        ""
                    );
                    _cache.Add(cacheKey, models);
                }
                return Ok(models);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Something went wrong inside ContribyenteORPropietario action");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet]
        [Route("properties/{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var cacheKey = CacheKeyBuilder.BuildCacheKey("preview_propiedad", new { id });
            clsPreviewPropiedad? models = (clsPreviewPropiedad?)_cache.Get(cacheKey);
            try
            {
                if (models is null)
                {
                    models = await _service.Properties.GetPropiedadPreview(id, "");
                    _cache.Add(cacheKey, models);
                }
                return Ok(models);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Something went wrong inside Get action");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost]
        [Route("Map")]
        public async Task<IActionResult> GetMap([FromBody] MapParams map)
        {
            try
            {
                int currentYear = DateTime.Now.Year;
                int previousYear = currentYear - 1;

                var cacheKey = CacheKeyBuilder.BuildCacheKey("map", new { map.ids, currentYear, previousYear });

                var models = (IEnumerable<clsEncontradas>?)_cache.Get(cacheKey);
                if (models is null)
                {
                    models = await _service.Properties.SearchPropiedadesPorLtnId(map.ids, previousYear, currentYear, "");
                    _cache.Add(cacheKey, models);
                }
                return Ok(models);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Something went wrong inside GetMap action");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet]
        [Route("neighborhood")]
        public async Task<IActionResult> Neighborhood([FromQuery] SearchByBarrioParameters parameters)
        {
            var cacheKey = CacheKeyBuilder.BuildCacheKey("neighborhood", parameters);
            Console.WriteLine(cacheKey);
            IEnumerable<clsEncontradas>? models = (IEnumerable<clsEncontradas>?)_cache.Get(cacheKey);
            try
            {
                if (models is null)
                {
                    models = await _service.Properties.SearchPropiedadPorBarrio(
                        parameters.NeighborhoodId,
                        parameters.InitialFiscalYear,
                        parameters.FinalFiscalYear ?? DateTime.Now.Year,
                        parameters.StateId,
                        ""
                    );
                    _cache.Add(cacheKey, models);
                }
                return Ok(models);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Something went wrong inside Neighborhood action");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost]
        [Route("advanced-search")]
        public async Task<IActionResult> AdvancedSearch([FromBody] AdvancedSearchParameters parameters)
        {
            var cacheKey = CacheKeyBuilder.BuildCacheKey("advanced-search", parameters);
            Console.WriteLine(cacheKey);
            IEnumerable<clsEncontradas>? models = (IEnumerable<clsEncontradas>?)_cache.Get(cacheKey);
            try
            {
                if (models is null)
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

                    models = await _service.Properties.SearchPropiedadesAvanzado(
                        parameters.Criteria1,
                        parameters.Criteria2,
                        parameters.LogicalOperator,
                        parameters.NeighborhoodId,
                        parameters.StateId,
                        parameters.InitialFiscalYear,
                        parameters.FinalFiscalYear,
                        ""
                    );
                    _cache.Add(cacheKey, models);
                }
                else
                {
                    Console.WriteLine("En Caché" + cacheKey);
                }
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
