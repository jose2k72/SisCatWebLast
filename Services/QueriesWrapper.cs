using Contracts;
using DapperQueries;
using Microsoft.Extensions.Configuration;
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

        public QueriesWrapper(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("SQLDB");
        }

        public IStaticsQueries Statics
        {
            get
            {
                if (_staticsQueries == null)
                {
                    _staticsQueries = new StaticsQueriess(_connectionString);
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
                    _propertiesService = new PropertiesQueries(_connectionString);
                }
                return _propertiesService;
            }
        }
    }
}
