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
        public async Task<IActionResult> SearchPropiedades([FromQuery] SearchPropertiesParameters parameters)
        {
            var cacheKey = CacheKeyBuilder.BuildCacheKey("properties", parameters);
            Console.WriteLine(cacheKey);
            IEnumerable<clsEncontradas>? models = (IEnumerable<clsEncontradas>?)_cache.Get(cacheKey);
            try
            {
                if (models is null)
                {
                    models = await _service.Properties.SearchPropiedades(
                        parameters.Address,
                        parameters.InitialFiscalYear,
                        parameters.FinalFiscalYear,
                        parameters.District,
                        parameters.NeighborhoodId,
                        parameters.BlockId,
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
                _logger.Error(ex, "Something went wrong inside SearchPropiedades action");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet]
        [Route("like-properties")]
        public async Task<IActionResult> LikeSearchPropiedades([FromQuery] LikeSearchPropertiesParameters parameters)
        {
            var cacheKey = CacheKeyBuilder.BuildCacheKey("like-properties", parameters);
            Console.WriteLine(cacheKey);
            IEnumerable<clsEncontradas>? models = (IEnumerable<clsEncontradas>?)_cache.Get(cacheKey);
            try
            {
                if (models is null)
                {
                    models = await _service.Properties.LikeSearchPropiedad(
                        parameters.SisCat,
                        parameters.Siscat4,
                        parameters.MP,
                        parameters.NC,
                        parameters.NAP,
                        parameters.Address,
                        parameters.InitialFiscalYear,
                        parameters.FinalFiscalYear,
                        parameters.District,
                        parameters.NeighborhoodId,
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
                        parameters.ContributorId,
                        parameters.InitialFiscalYear.Value,
                        parameters.FinalFiscalYear.Value,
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
                        parameters.OwnerId,
                        parameters.InitialFiscalYear.Value,
                        parameters.FinalFiscalYear.Value,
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
                    models = await _service.Properties.SearchPropiedadesPorLtnId(map.ids, currentYear, currentYear, "");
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
    }
}
