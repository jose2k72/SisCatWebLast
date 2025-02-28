using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities.Models;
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
        Task<IEnumerable<VCalc_IBI>>? GetPropiedadIBI(string siscat, int annoInicial, int annoFinal, string? userId);
        Task<IEnumerable<V_SUAM_Deudas>>? GetPropiedadDeudas(string siscat, int annoInicial, int annoFinal, string? userId);
        Task<IEnumerable<myTypes.clsPropiedadValoresCatastrales>>? GetPropiedadCatastrales(string siscat, int annoInicial, int annoFinal, string? userId);
        Task<IEnumerable<myTypes.clsPropiedadCBU>>? GetPropiedadEvolucionCBU(string siscat, int annoInicial, int annoFinal, string? userId);
        Task<IEnumerable<PD_Historia>>? GetPropiedadHistoria(string siscat, int annoFiscal, string? userId);
        Task<IEnumerable<myTypes.clsCambioFisico>>? GetPropiedadCambiosFisicos(string siscat, int annoFiscal, string? userId);
        Task<IEnumerable<myTypes.clsCBUEdifHelpInfo>>? GetCBUTerrenoHelp(int idBarrio, int? idManzana, string interval, int annoFiscal);
        Task<IEnumerable<myTypes.clsCBUEdifHelpInfo>>? GetCBUTerrenoHelp(List<int> idList, string interval, int annoFiscal);
        Task<IEnumerable<myTypes.clsCBUEdifHelpInfo>>? GetCBUEdifHelp(int idBarrio, int? idManzana, string interval, int annoFiscal);
        Task<IEnumerable<myTypes.clsTypeEdifHelpInfo>>? GetTypeEdifHelp(int idBarrio, int? idManzana, double amplitud, int annoFiscal);
        Task<IEnumerable<myTypes.clsInfoResumenBarrio>>? GetBarrioResumen(List<int> idProps, int annoFiscal);
        Task<IEnumerable<myTypes.clsInfoResumenBarrio>>? GetBarrioGenerales(int idBarrio, int annoFiscal);
        Task<IEnumerable<myTypes.clsInfoResumenBarrio>>? GetBarrioIBIInfo(int idBarrio, int annoFiscal);
        Task<IEnumerable<myTypes.clsInfoResumenBarrio>>? GetBarrioTerrenoInfo(int idBarrio, int annoFiscal);
        Task<IEnumerable<myTypes.clsInfoResumenBarrio>>? GetBarrioEdificaciones1Info(int idBarrio, int annoFiscal);
        Task<IEnumerable<myTypes.clsInfoResumenBarrio>>? GetBarrioEdificaciones2Info(int idBarrio, int annoFiscal);
        Task<IEnumerable<myTypes.clsInfoResumenBarrio>>? GetBarrioEdificaciones3Info(int idBarrio, int annoFiscal);
        Task<IEnumerable<myTypes.clsInfoResumenBarrio>>? GetBarrioEdificaciones4Info(int idBarrio, int annoFiscal);
        Task<IEnumerable<myTypes.clsInfoResumenBarrio>>? GetBarrioDeudasInfo(int idBarrio, int annoFiscal);
        Task<IEnumerable<myTypes.clsPropsBarrioInfo>>? GetBarrioDeudores(int idBarrio, int annoFiscal);
        Task<IEnumerable<myTypes.clsPropsBarrioInfo>>? GetBarrioSolventes(int idBarrio, int annoFiscal);
        Task<IEnumerable<myTypes.clsPropsBarrioInfo>>? GetBarrioPropsAltoValor(int idBarrio, int annoFiscal);

        #region Properties ids resumen
        Task<IEnumerable<myTypes.clsInfoResumenBarrio>>? GetGrupoGenerales(List<int> idProps);
        Task<IEnumerable<myTypes.clsInfoResumenBarrio>>? GetGrupoIBIInfo(List<int> idProps);
        Task<IEnumerable<myTypes.clsInfoResumenBarrio>>? GetGrupoTerrenoInfo(List<int> idProps);
        Task<IEnumerable<myTypes.clsInfoResumenBarrio>>? GetGrupoEdificacionesInfo(List<int> idProps);
        Task<IEnumerable<myTypes.clsInfoResumenBarrio>>? GetGrupoDeudasInfo(List<int> idProps);
        Task<IEnumerable<myTypes.clsPropsBarrioInfo>>? GetGrupoDeudores(List<int> idProps);
        Task<IEnumerable<myTypes.clsPropsBarrioInfo>>? GetGrupoSolventes(List<int> idProps);
        Task<IEnumerable<myTypes.clsPropsBarrioInfo>>? GetGrupoPropsAltoValor(List<int> idProps);
        #endregion
    }
}
