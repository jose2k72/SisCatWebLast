using Contracts;
using Microsoft.AspNetCore.Mvc;
using Entities.NonPersistentTypes;
using Entities.Parameters;
using Dapper.Extensions;
using Entities.Models;
using static Slapper.AutoMapper;
using static Entities.NonPersistentTypes.myTypes;

namespace SisCatV5Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PropertyController : ControllerBase
    {
        private readonly ILoggerManager _logger;
        private IQueriesWrapper _service;
        private ICacheService _cache;

        public PropertyController(IQueriesWrapper serviceWrapper, ILoggerManager logger, ICacheService cache)
        {
            _logger = logger;
            _service = serviceWrapper;
            _cache = cache;
        }


        [HttpGet]
        [Route("properties")]
        public async Task<IActionResult> SearchPropiedades([FromQuery] PropertyParameters propertyParameters)
        {
            var joinedParams = "propiedades"
                + propertyParameters.InitialFiscalYear.ToString()
                + propertyParameters.FinalFiscalYear.ToString()
                + propertyParameters.BlockId.ToString()
                + propertyParameters.NeighborhoodId.ToString()
                + propertyParameters.District.ToString();
            Console.WriteLine(joinedParams);
            IEnumerable<clsEncontradas>? models = (IEnumerable<clsEncontradas>?)_cache.Get(joinedParams);
            try
            {
                if (models is null)
                {
                    models = await _service.Properties.SearchPropiedades(
                    propertyParameters.Address,
                    propertyParameters.InitialFiscalYear,
                    propertyParameters.FinalFiscalYear,
                    propertyParameters.District,
                    propertyParameters.NeighborhoodId,
                    propertyParameters.BlockId,
                    ""
                 );
                    _cache.Add(joinedParams, models);
                } else
                {
                    Console.WriteLine("En Caché" + joinedParams);
                }
                return Ok(models);
            }
            catch (Exception ex)
            {
                // TODO: add miscleaneous log
                _logger.LogError($"Something went wrong inside GetAllOwners action: {ex.Message}");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet]
        [Route("like-properties")]
        public async Task<IActionResult> LikeSearchPropiedades([FromQuery] PropertyParameters propertyParameters)
        {
            var joinedParams = "propiedades" + propertyParameters.SisCat + propertyParameters.Siscat4 + propertyParameters.NeighborhoodId.ToString() + propertyParameters.District.ToString();
            Console.WriteLine(joinedParams);
            IEnumerable<clsEncontradas>? models = (IEnumerable<clsEncontradas>?)_cache.Get(joinedParams);
            try
            {
                if (models is null)
                {
                    models = await _service.Properties.LikeSearchPropiedad(
                    propertyParameters.SisCat,
                    propertyParameters.Siscat4,
                    propertyParameters.MP,
                    propertyParameters.NC,
                    propertyParameters.NAP,
                    propertyParameters.Address,
                    propertyParameters.InitialFiscalYear,
                    propertyParameters.FinalFiscalYear,
                    propertyParameters.District,
                    propertyParameters.NeighborhoodId,
                    ""
                 );
                    _cache.Add(joinedParams, models);
                }
                else
                {
                    Console.WriteLine("En Caché" + joinedParams);
                }
                return Ok(models);
            }
            catch (Exception ex)
            {
                // TODO: add miscleaneous log
                _logger.LogError($"Something went wrong inside GetAllOwners action: {ex.Message}");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet]
        [Route("contribuyente")]
        public async Task<IActionResult> Contribuyente([FromQuery] PropertyParameters propertyParameters)
        {
            var joinedParams = "propiedades" + propertyParameters.Name;
            Console.WriteLine(joinedParams);
            IEnumerable<clsEncontradas>? models = (IEnumerable<clsEncontradas>?)_cache.Get(joinedParams);
            try
            {
                if (models is null)
                {
                    models = await _service.Properties.SearchPropiedadPorContribuyente(
                    propertyParameters.Name,
                    propertyParameters.Id,
                    propertyParameters.InitialFiscalYear,
                    propertyParameters.FinalFiscalYear,
                    propertyParameters.StateId,
                    ""
                 );
                    _cache.Add(joinedParams, models);
                }
                return Ok(models);
            }
            catch (Exception ex)
            {
                // TODO: add miscleaneous log
                _logger.LogError($"Something went wrong inside GetAllOwners action: {ex.Message}");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet]
        [Route("propietario")]
        public async Task<IActionResult> Propietario([FromQuery] PropertyParameters propertyParameters)
        {
            var joinedParams = "propiedades" + propertyParameters.Id;
            Console.WriteLine(joinedParams);
            IEnumerable<clsEncontradas>? models = (IEnumerable<clsEncontradas>?)_cache.Get(joinedParams);
            try
            {
                if (models is null)
                {
                    models = await _service.Properties.SearchPropiedadPorPropietario(
                    propertyParameters.Name,
                    propertyParameters.Id,
                    propertyParameters.InitialFiscalYear,
                    propertyParameters.FinalFiscalYear,
                    propertyParameters.StateId,
                    ""
                 );
                    _cache.Add(joinedParams, models);
                }
                return Ok(models);
            }
            catch (Exception ex)
            {
                // TODO: add miscleaneous log
                _logger.LogError($"Something went wrong inside GetAllOwners action: {ex.Message}");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet]
        [Route("propietario-contribuyente")]
        public async Task<IActionResult> ContribyenteORPropietario([FromQuery] PropertyParameters propertyParameters)
        {
            var joinedParams = "propiedades" + propertyParameters.Id;
            Console.WriteLine(joinedParams);
            IEnumerable<clsEncontradas>? models = (IEnumerable<clsEncontradas>?)_cache.Get(joinedParams);
            try
            {
                if (models is null)
                {
                    models = await _service.Properties.SearchPropiedadPorContribyenteORPropietario(
                    propertyParameters.Name,
                    propertyParameters.Id,
                    propertyParameters.InitialFiscalYear,
                    propertyParameters.FinalFiscalYear,
                    propertyParameters.StateId,
                    ""
                 );
                    _cache.Add(joinedParams, models);
                }
                return Ok(models);
            }
            catch (Exception ex)
            {
                // TODO: add miscleaneous log
                _logger.LogError($"Something went wrong inside GetAllOwners action: {ex.Message}");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet]
        [Route("properties/{id}")]
        public async Task<IActionResult> Get(int id)
        {
            clsPreviewPropiedad? models = (clsPreviewPropiedad?)_cache.Get("preview_propiedad"+id.ToString());
            try
            {
                if (models is null)
                {
                    models = await _service.Properties.GetPropiedadPreview(id, null);
                    _cache.Add("preview_propiedad" + id.ToString(), models);
                }
                return Ok(models);
            }
            catch (Exception ex)
            {
                // TODO: add miscleaneous log
                _logger.LogError($"Something went wrong inside GetAllOwners action: {ex.Message}");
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

                var models = await _service.Properties.SearchPropiedadesPorLtnId(map.ids, currentYear, currentYear, "0");
                return Ok(models);
            }
            catch (Exception ex)
            {
                // TODO: add miscleaneous log
                _logger.LogError($"Something went wrong inside GetMap action: {ex.Message}");
                return StatusCode(500, "Internal server error");
            }
        }


    }
}