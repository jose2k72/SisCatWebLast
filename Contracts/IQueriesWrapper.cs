using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts
{
    public interface IQueriesWrapper
    {
        IPropertiesQueries Properties { get;  }
        IStaticsQueries Statics { get;  }
    }
}
