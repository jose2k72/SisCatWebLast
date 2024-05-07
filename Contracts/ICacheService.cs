using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts
{
    public interface ICacheService
    {
        object Get(string key);
        void Add(string key, object value);
        void Remove(string key);
    }

}
