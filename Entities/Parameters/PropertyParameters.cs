using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Parameters
{
    public class PropertyParameters
    {
        const int maxPageSize = 50;
        public int PageNumber { get; set; } = 1;
        private int _pageSize = 10;
        public int PageSize
        {
            get
            {
                return _pageSize;
            }
            set
            {
                _pageSize = (value > maxPageSize) ? maxPageSize : value;
            }
        }

        public string? Address { get; set; }
        public int? InitialFiscalYear { get; set; }
        public int? FinalFiscalYear { get; set; }
        public int? District { get; set; }
        public int? NeighborhoodId { get; set; }
        public int? BlockId { get; set; }
        public string? UserId { get; set; }
        public string? Name { get; set; }
        public string? Id { get; set; }
        public int? StateId { get; set; }
        public string? SisCat { get; set; }
        public string? Siscat4 { get; set;}
        public string? MP {  get; set; }
        public string? NC{ get; set;}
        public string? NAP { get; set; }

    }

    public class MapParams
    {
        public string ids { get; set; }
    }
}
