using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Parameters
{
    public class StaticsIBIParameters
    {
        public List<int>? IdList { get; set; }
        public string? SisCat {  get; set; }
        public int? InitialFiscalYear { get; set; }
        public int? FinalFiscalYear { get; set; }
        public int? StateId { get; set; }
        public int? NeighborhoodId { get; set; }
        public int? BlockId { get; set; }
        public string? UserId { get; set; }

        public string? Interval { get; set; }
        public int? Amplitud { get; set; }
    }

    public class NeighborhoodSummaryQueryParameters
    {
        public List<int>? IdProps { get; set; }
        public int? IdBarrio { get; set; }
        public int AnnoFiscal { get; set; }
    }
}
