using Microsoft.AspNetCore.Mvc;
using SisCatV5Api.DapperQueries;

namespace SisCatV5Api.Controllers
{
    [Route("[controller]")]
    public class StaticsController : ControllerBase
    {
        private readonly string? _connectionString;

        public StaticsController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("SQLDB");
        }


        [HttpGet(Name = "NeighborhoodStatics")]
        public IEnumerable<Entities.NonPersistentTypes.myTypes.clsEncontradas> Get()
        {
            var asd = SearchQueries.SearchPropiedades(_connectionString, null, 2023, null, null, 4, null, "");
            return asd;
        }
    }
}
