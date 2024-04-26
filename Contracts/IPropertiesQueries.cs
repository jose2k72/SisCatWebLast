using Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities.NonPersistentTypes;

namespace Contracts
{
    public interface IPropertiesQueries : IQueriesBase<myTypes.clsEncontradas>
    {
        Task<IEnumerable<myTypes.clsEncontradas>> SearchPropiedades(string? direccion, int? annoFiscalInicial, int? annoFiscalFinal, int? distrito, int? barrio, int? manzana, string? userId);
        Task<myTypes.clsPreviewPropiedad>? GetPropiedadPreview(int id, string? userId);
    }
}
