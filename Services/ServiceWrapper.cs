using Contracts;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class ServiceWrapper: IServiceWrapper
    {
        private readonly string? _connectionString;
        private ITestServcie _testService;
        private IPropertiesServices _propertiesService;

        public ServiceWrapper(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("SQLDB");
        }

        public ITestServcie Test
        {
            get
            {
                if (_testService == null)
                {
                    _testService = new TestService(_connectionString);
                }
                return _testService;
            }
        }

        public IPropertiesServices Properties
        {
            get
            {
                if (_propertiesService == null)
                {
                    _propertiesService = new PropertiesServices(_connectionString);
                }
                return _propertiesService;
            }
        }
    }
}
