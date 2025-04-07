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
    }
}
