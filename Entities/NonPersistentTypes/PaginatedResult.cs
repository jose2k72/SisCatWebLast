using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.NonPersistentTypes
{
    public class PaginatedResult<T>
    {
        public int TotalRowCount { get; set; }
        public ICollection<T> Rows { get; set; }
    }
}
