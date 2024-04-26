using Entities.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts
{
    public interface INomenclators
    {
        Task<IEnumerable<MZ_Barrios>> GetNeighborhoods();
        Task<IEnumerable<MZ_Manzanas>> GetBlocks();
        Task<IEnumerable<REF_EstadoPropiedad>> GetStates();
    }
}
