using Contracts;
using Entities.NonPersistentTypes;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class PropertiesServices: ServiceBase<myTypes.clsEncontradas>, IPropertiesServices
    {
        public PropertiesServices(string? connectionString): base(connectionString)
        {
        }

        public async Task<IEnumerable<myTypes.clsEncontradas>> SearchPropiedades(string? direccion, int? annoFiscalInicial, int? annoFiscalFinal, int? distrito, int? barrio, int? manzana, string? userId)
        {
            // Retorna las propiedades que cumplan con el filtro de los años y un cierto estado (o todos) pertenecientes a un barrio, a una manzana y/o asociadas a una cierta direccion

            string sqlFilter = string.Empty;

            // Condicines de filtrado. Delimita espacio de busqueda y pueden combinarse todos
            if (distrito != null) { sqlFilter += string.Format(@" Distrito = {0}", distrito); }
            if (barrio != null) { sqlFilter += string.Format(@" AND IdBarrio = {0}", barrio); }
            if (manzana != null) { sqlFilter += string.Format(@" AND IdManzana = {0}", manzana); }
            if (annoFiscalInicial != null && annoFiscalFinal != null && annoFiscalFinal != annoFiscalInicial) //hay dos annos!
            {
                sqlFilter += string.Format(@" AND AnnoFiscal BETWEEN {0} AND {1}", annoFiscalInicial, annoFiscalFinal);
            }
            else if (annoFiscalInicial != null) { sqlFilter += string.Format(@" AND AnnoFiscal = {0}", annoFiscalInicial); }
            //else //anno final solo no tiene sentido , se ignora

            if (!string.IsNullOrEmpty(sqlFilter))
            {
                if (sqlFilter.Substring(0, 4) == " AND") sqlFilter = sqlFilter.Substring(4, sqlFilter.Length - 4);
            }

            // El tratamiento de la direccion puede ser mas sofisticado, por ejemplo buscando palabras aisladas y no todo con un LIKE
            // pero esperemos a presentarlo a los de ventanilla para pasar ese trabajo (YAGNI)
            sqlFilter += (direccion == null ? "" : string.Format(@" Direccion_comun LIKE '%{0}%' ", direccion));

            try
            {
                //if (sqlStmt.Substring(0, 4) == " AND") sqlStmt = sqlStmt.Substring(4, sqlStmt.Length - 4);
                //if (sqlStmt.Substring(sqlStmt.Length - 4, 4) == " AND") sqlStmt = sqlStmt.Substring(0, sqlStmt.Length - 4);
                if (string.IsNullOrEmpty(sqlFilter)) return null;

                string sqlStmt = string.Format(@"
                            SELECT P.Id, P.CodigoSisCat AS CodigoSisCat, P.AnnoFiscal, P.CodigoSisCat_SCN4 AS CodigoSisCat_SCN4, P.MPIneter, P.NCIneter, P.NAP
                                , (SELECT R.Descripcion FROM REF_EstadoPropiedad R WHERE R.ID = P.REF_Estado) AS Estado, C.PROPIETARIO AS NombreContribuyente
                            FROM PD_Propiedades P LEFT OUTER JOIN SUAM.V_SUAM_REGISTRO_CONBTRIBUYENTES C ON P.IdContribuyente = C.IDPROPIETARIO 
                            WHERE {0}", sqlFilter);

                // Console.WriteLine(sqlStmt);
                IEnumerable<myTypes.clsEncontradas>? result = null;
                result = await this.ExecuteQueryAsync(sqlStmt, null);
                return result;
            }
            catch (Exception ex) { 
                // TODO addd log de miscleaneos queries
                return null;
            }
        }
    }
}
