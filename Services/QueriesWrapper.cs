using Contracts;
using DapperQueries;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class QueriesWrapper: IQueriesWrapper
    {
        private readonly string? _connectionString;
        private IStaticsQueries _staticsQueries;
        private IPropertiesQueries _propertiesService;
        private readonly ILogger _logger;

        public QueriesWrapper(IConfiguration configuration, ILogger<QueriesWrapper> logger)
        {
            _connectionString = configuration.GetConnectionString("SQLDB");
            _logger = logger;
        }

        public IStaticsQueries Statics
        {
            get
            {
                if (_staticsQueries == null)
                {
                    _staticsQueries = new StaticsQueriess(_connectionString, _logger);
                }
                return _staticsQueries;
            }
        }

        public IPropertiesQueries Properties
        {
            get
            {
                if (_propertiesService == null)
                {
                    _propertiesService = new PropertiesQueries(_connectionString, _logger);
                }
                return _propertiesService;
            }
        }
    }
}
