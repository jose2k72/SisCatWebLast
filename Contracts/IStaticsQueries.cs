using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities.NonPersistentTypes;

namespace Contracts
{
    public interface IStaticsQueries: IQueriesBase<myTypes.clsEstadisticasResumen>
    {
        Task<IEnumerable<myTypes.clsEstadisticasResumen>>? GetEstadisticasIBI(List<string> propiedades, int annoInicial, int? annoFinal, string? userId);
        Task<IEnumerable<myTypes.clsEstadisticasResumen>>? GetEstadisticasIBI(List<int> propiedades, string? userId);
        Task<IEnumerable<myTypes.clsEstadisticasResumen>>? GetEstadisticasIBI(int? barrio, int? manzana, int? annoFiscalInicial, int? annoFiscalFinal, int? estado, string? userId);
        Task<IEnumerable<myTypes.clsEstadisticasResumen>>? GetEstadisticasDeudas(List<string> propiedades, int annoInicial, int? annoFinal, string? userId);
        Task<IEnumerable<myTypes.clsEstadisticasResumen>>? GetEstadisticasDeudas(List<int> propiedades, string? userId);
        Task<IEnumerable<myTypes.clsEstadisticasResumen>>? GetEstadisticasDeudas(int? barrio, int? manzana, int? annoFiscalInicial, int? annoFiscalFinal, int? estado, string? userId);
    }
}
