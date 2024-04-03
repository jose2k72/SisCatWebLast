using Contracts;
using Entities.Models;
using Microsoft.AspNetCore.Mvc;
using SisCatV5Api.DapperQueries;

namespace SisCatV5Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TestController : ControllerBase
    {
        private IServiceWrapper _service;

        public TestController(IServiceWrapper service)
        {
            _service = service;
        }

        [HttpGet(Name = "Test")]
        public async Task<IEnumerable<PD_Propiedades>> GetAsync()
        {
            return await _service.Test.GetTestSearch();
        }
    }
}
