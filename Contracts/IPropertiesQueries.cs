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
        Task<IEnumerable<myTypes.clsEncontradas>> LikeSearchPropiedad(
            //Codigos a buscar
            string? siscat, string? siscat4, string? MP, string? NC, string? NAP, string? direccion
            //Condiciones de filtro para delimitar espacio de busqueda
            , int? annoFiscalInicial, int? annoFiscalFinal, int? distrito, int? barrio
            // para bitacora y permisos
            , string? userId);
        Task<IEnumerable<myTypes.clsEncontradas>> SearchPropiedadPorContribuyente(
            //contrib a buscar
            string? nombre, string? identificacion
            //Condiciones de filtro para delimitar espacio de busqueda
            , int? annoFiscalInicial, int? annoFiscalFinal, int? estado
            // para bitacora y permisos
            , string? userId);

        Task<IEnumerable<myTypes.clsEncontradas>> SearchPropiedadesPorLtnId(string? ltnids, int aInicial, int aFinal, string? userId);
        Task<IEnumerable<myTypes.clsEncontradas>> SearchPropiedadPorPropietario(
                //contrib a buscar
                string? nombre, string? identificacion
                //Condiciones de filtro para delimitar espacio de busqueda
                , int? annoFiscalInicial, int? annoFiscalFinal, int? estado
                // para bitacora y permisos
                , string? userId);

        Task<IEnumerable<myTypes.clsEncontradas>> SearchPropiedadPorContribyenteORPropietario(
        //contrib a buscar
        string? nombre, string? identificacion
        //Condiciones de filtro para delimitar espacio de busqueda
        , int? annoFiscalInicial, int? annoFiscalFinal, int? estado
        // para bitacora y permisos
        , string? userId);

        Task<myTypes.clsPreviewPropiedad>? GetPropiedadPreview(int id, string? userId);
    }
}
