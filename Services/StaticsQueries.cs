using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities.NonPersistentTypes;
using Contracts;
using Services;
using Dapper;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.EntityFrameworkCore.Metadata;

namespace DapperQueries
{
    public class StaticsQueriess : QueriesBase<myTypes.clsEstadisticasResumen>, IStaticsQueries
    {
        public StaticsQueriess(string? connectionString) : base(connectionString)
        {
        }

        public async Task<IEnumerable<myTypes.clsEstadisticasResumen>>? GetEstadisticasIBI(List<string> propiedades, int annoInicial, int? annoFinal, string? userId)
        {
            // Estadisticas del IBI de una lista de codigos siscat de propiedades en un rango de annos
            if (propiedades == null) return null;

            var csvProps = string.Join("','", propiedades);
            try
            {
                    var sqlQuery = string.Format(@"
                            SELECT D.D AS Item, P.AnnoFiscal, COUNT(*) AS Cantidad, SUM(IBI) AS Total, MIN(IBI) AS Minimo, MAX(IBI) AS Maximo
                                , AVG(IBI) AS Promedio, STDEV(IBI) AS DevEstandar, VAR(IBI) AS Varianza
                            FROM VCALC_IBI I INNER JOIN PD_PROPIEDADES P ON P.ID = I.IDPROPIEDAD
                                CROSS APPLY (SELECT 'IBI' AS D) D 
                            WHERE P.CodigoSisCat IN ( {0} ) AND I.AnnoFiscal BETWEEN {1} AND {2}
                            GROUP BY D.D, P.AnnoFiscal
                            UNION
                            SELECT D.D AS Item, P.AnnoFiscal, COUNT(*) AS Cantidad, SUM(Valor_Catastral*0.8*0.01) AS Total, MIN(Valor_Catastral*0.8*0.01) AS Minimo, MAX(Valor_Catastral*0.8*0.01) AS Maximo
                                , AVG(Valor_Catastral*0.8*0.01) AS Promedio, STDEV(Valor_Catastral*0.8*0.01) AS DevEstandar, VAR(Valor_Catastral*0.8*0.01) AS Varianza
                            FROM VCALC_IBI I INNER JOIN PD_PROPIEDADES P ON P.ID = I.IDPROPIEDAD
                                CROSS APPLY (SELECT 'IBI Potencial' AS D) D 
                            WHERE P.CodigoSisCat IN ( {0} ) AND I.AnnoFiscal BETWEEN {1} AND {2}
                            GROUP BY D.D, P.AnnoFiscal", csvProps, annoInicial, annoFinal);
               return await this.ExecuteQueryAsync(sqlQuery, null);
            }
            catch (Exception ex)
            {
                // MiscelaneousQueries.write2SisCatLog("GetEstadisticasIBI", string.Format(@"Falló al calcular estadisticas de IBI de propiedades. Error {0}", ex.Message), userId.ToString());
                return null;
            }
        }

        public async Task<IEnumerable<myTypes.clsEstadisticasResumen>>? GetEstadisticasIBI(List<int> propiedades, string? userId)
        {
            // Estadisticas de una lista de Id de propiedades. No se especifican años fiscales, porqe una propiedad especificada por Id ya incluye el año específico. El resultado es unificado, no por anno
            // El parametro "potencial" indica si se toma en cuenta el IBI real o el potencial para los calculos

            if (propiedades == null) return null;

            var csvProps = string.Join("','", propiedades); //EN ESTE CASO NO HAY ' INTERNOS, SI LO HUBIESE string.Join("','", propiedades.Select(p => p.Replace("'", "''")));
            try
            {
                    var sqlQuery = string.Format(@"
                            SELECT D.D AS Item, P.AnnoFiscal, COUNT(*) AS Cantidad, SUM(IBI) AS Total, MIN(IBI) AS Minimo, MAX(IBI) AS Maximo
                                , AVG(IBI) AS Promedio, STDEV(IBI) AS DevEstandar, VAR(IBI) AS Varianza
                            FROM VCALC_IBI I INNER JOIN PD_PROPIEDADES P ON P.ID = I.IDPROPIEDAD
                                CROSS APPLY (SELECT 'IBI' AS D) D 
                            WHERE P.CodigoSisCat IN ( {0} ) 
                            GROUP BY D.D, P.AnnoFiscal
                            UNION
                            SELECT D.D AS Item, P.AnnoFiscal, COUNT(*) AS Cantidad, SUM(Valor_Catastral*0.8*0.01) AS Total, MIN(Valor_Catastral*0.8*0.01) AS Minimo, MAX(Valor_Catastral*0.8*0.01) AS Maximo
                                , AVG(Valor_Catastral*0.8*0.01) AS Promedio, STDEV(Valor_Catastral*0.8*0.01) AS DevEstandar, VAR(Valor_Catastral*0.8*0.01) AS Varianza
                            FROM VCALC_IBI I INNER JOIN PD_PROPIEDADES P ON P.ID = I.IDPROPIEDAD
                                CROSS APPLY (SELECT 'IBI Potencial' AS D) D 
                            WHERE P.CodigoSisCat IN ( {0} ) 
                            GROUP BY D.D, P.AnnoFiscal", csvProps);
                    return await this.ExecuteQueryAsync(sqlQuery, null);
            }
            catch (Exception ex)
            {
                // MiscelaneousQueries.write2SisCatLog("GetEstadisticasIBI", string.Format(@"Falló al calcular estadisticas del IBI de propiedades. Error {0}", ex.Message), userId.ToString());
                return null;
            }
        }

        // Restriccion: barrio y manzana, ambos NO PUEDEN SER NULL simultaneamente
        public async Task<IEnumerable<myTypes.clsEstadisticasResumen>>? GetEstadisticasIBI(int? barrio, int? manzana, int? annoFiscalInicial, int? annoFiscalFinal, int? estado, string? userId)
        {
            // Esatdisticas de todas las propiedades de un barrio o manzana en un intervalo de annos fiscales

            string sqlFilter = string.Empty;

            if (barrio == null && manzana == null) return null;  //Sin el barrio se estaria consultando la estadistica de TODA la BD y eso no es necesario

            if (barrio != null) { sqlFilter += string.Format(@" AND P.IdBarrio = {0}", barrio); }
            if (manzana != null) { sqlFilter += string.Format(@" AND P.IdManzana = {0}", manzana); }
            if (estado != null) { sqlFilter += string.Format(@" AND P.REF_Estado = {0}", estado); }
            if (annoFiscalInicial != null && annoFiscalFinal != null && annoFiscalFinal != annoFiscalInicial) //hay dos annos!
            {
                sqlFilter += string.Format(@" AND P.AnnoFiscal BETWEEN {0} AND {1}", annoFiscalInicial, annoFiscalFinal);
            }
            else if (annoFiscalInicial != null) { sqlFilter += string.Format(@" AND P.AnnoFiscal = {0}", annoFiscalInicial); }
            if (!string.IsNullOrEmpty(sqlFilter))
            {
                if (sqlFilter.Substring(0, 4) == " AND") sqlFilter = sqlFilter.Substring(4, sqlFilter.Length - 4);
            }
            else return null; //Sin filtros no hace nada

            try
            {
               var sqlQuery = string.Format(@"
                        SELECT D.D AS Item, P.AnnoFiscal, COUNT(*) AS Cantidad, SUM(IBI) AS Total, MIN(IBI) AS Minimo, MAX(IBI) AS Maximo
                            , AVG(IBI) AS Promedio, STDEV(IBI) AS DevEstandar, VAR(IBI) AS Varianza
                        FROM PD_PROPIEDADES P
                            INNER JOIN VCALC_IBI I ON I.IDPropiedad = P.Id
	                        CROSS JOIN (SELECT 'IBI' AS D) D
                        WHERE {0} AND I.IBI > 0
                        GROUP BY D.D, P.AnnoFiscal
                        UNION
                        SELECT D.D AS Item, P.AnnoFiscal, COUNT(*) AS Cantidad, SUM(Valor_Catastral*0.8*0.01) AS Total, MIN(Valor_Catastral*0.8*0.01) AS Minimo, MAX(Valor_Catastral*0.8*0.01) AS Maximo
                            , AVG(Valor_Catastral*0.8*0.01) AS Promedio, STDEV(Valor_Catastral*0.8*0.01) AS DevEstandar, VAR(Valor_Catastral*0.8*0.01) AS Varianza
                        FROM PD_PROPIEDADES P
                            INNER JOIN VCALC_IBI I ON I.IDPropiedad = P.Id
	                        CROSS JOIN (SELECT 'IBI Potencial' AS D) D
                        WHERE {0}
                        GROUP BY D.D, P.AnnoFiscal ", sqlFilter);
                return await this.ExecuteQueryAsync(sqlQuery, null);

            }
            catch (Exception ex)
            {
               // MiscelaneousQueries.write2SisCatLog("GetEstadisticasIBI", string.Format(@"Falló al buscar estadísticas de barrio/manzana {0} {1}. Error {2}", barrio, manzana, ex.Message), userId);
                return null;
            }
        }

        public async Task<IEnumerable<myTypes.clsEstadisticasResumen>>? GetEstadisticasDeudas(List<string> propiedades, int annoInicial, int? annoFinal, string? userId)
        {
            // Estadisticas del IBI de una lista de codigos siscat de propiedades en un rango de annos. El parametro "potencial" indica si se toma en cuenta el IBI real o el potencial para los calculos
            if (propiedades == null) return null;

            var csvProps = string.Join("','", propiedades);
            try
            {
                    var sqlQuery = string.Format(@"
                            SELECT D.D AS Item, P.AnnoFiscal, COUNT(*) AS Cantidad, SUM(I.deuda) AS Total, MIN(deuda) AS Minimo, MAX(deuda) AS Maximo
                                , AVG(deuda) AS Promedio, STDEV(deuda) AS DevEstandar, VAR(deuda) AS Varianza
                            FROM PD_PROPIEDADES P
                                INNER JOIN SUAM.V_IBI_DEUDAS I ON I.CodigoSisCat = P.CodigoSisCat COLLATE SQL_Latin1_General_CP1_CI_AI AND P.AnnoFiscal = I.annoFiscal
	                            CROSS JOIN (SELECT 'Deuda' AS D) D
                            WHERE {0} AND P.AnnoFiscal BETWEEN {1} AND {2}
                            GROUP BY D.D, P.AnnoFiscal
                            UNION
                            SELECT D.D AS Item, P.AnnoFiscal, COUNT(*) AS Cantidad, SUM(I.multa) AS Total, MIN(multa) AS Minimo, MAX(multa) AS Maximo
                                , AVG(multa) AS Promedio, STDEV(multa) AS DevEstandar, VAR(multa) AS Varianza
                            FROM PD_PROPIEDADES P
                                INNER JOIN SUAM.V_IBI_DEUDAS I ON I.CodigoSisCat = P.CodigoSisCat COLLATE SQL_Latin1_General_CP1_CI_AI AND P.AnnoFiscal = I.annoFiscal
	                            CROSS JOIN (SELECT 'Multa' AS D) D
                            WHERE {0} AND P.AnnoFiscal BETWEEN {1} AND {2}
                            GROUP BY D.D, P.AnnoFiscal
                            UNION
                            SELECT D.D AS Item, P.AnnoFiscal, COUNT(*) AS Cantidad, SUM(I.deuda+multa) AS Total, MIN(deuda+multa) AS Minimo, MAX(deuda+multa) AS Maximo
                                , AVG(deuda+multa) AS Promedio, STDEV(deuda+multa) AS DevEstandar, VAR(deuda+multa) AS Varianza
                            FROM PD_PROPIEDADES P
                                INNER JOIN SUAM.V_IBI_DEUDAS I ON I.CodigoSisCat = P.CodigoSisCat COLLATE SQL_Latin1_General_CP1_CI_AI AND P.AnnoFiscal = I.annoFiscal
	                            CROSS JOIN (SELECT 'Deuda Total' AS D) D
                            WHERE {0} AND P.AnnoFiscal BETWEEN {1} AND {2}
                            GROUP BY D.D, P.AnnoFiscal", csvProps, annoInicial, annoFinal);
                    return await this.ExecuteQueryAsync(sqlQuery, null);
            }
            catch (Exception ex)
            {
                // MiscelaneousQueries.write2SisCatLog("GetEstadisticasDeudas", string.Format(@"Falló al calcular estadisticas de las deudas de IBI de propiedades. Error {0}", ex.Message), userId.ToString());
                return null;
            }
        }

        public async Task<IEnumerable<myTypes.clsEstadisticasResumen>>? GetEstadisticasDeudas(List<int> propiedades, string? userId)
        {
            // Estadisticas de una lista de Id de propiedades. No se especifican años fiscales, porqe una propiedad especificada por Id ya incluye el año específico. El resultado es unificado, no por anno
            // El parametro "potencial" indica si se toma en cuenta el IBI real o el potencial para los calculos

            if (propiedades == null) return null;

            var csvProps = string.Join(",", propiedades); //EN ESTE CASO NO HAY ' INTERNOS, SI LO HUBIESE string.Join("','", propiedades.Select(p => p.Replace("'", "''")));
            try
            {
                var sqlQuery = string.Format(@"
                            SELECT D.D AS Item, P.AnnoFiscal, COUNT(*) AS Cantidad, SUM(I.deuda) AS Total, MIN(deuda) AS Minimo, MAX(deuda) AS Maximo
                                , AVG(deuda) AS Promedio, STDEV(deuda) AS DevEstandar, VAR(deuda) AS Varianza
                            FROM PD_PROPIEDADES P
                                INNER JOIN SUAM.V_IBI_DEUDAS I ON I.CodigoSisCat = P.CodigoSisCat COLLATE SQL_Latin1_General_CP1_CI_AI AND P.AnnoFiscal = I.annoFiscal
	                            CROSS JOIN (SELECT 'Deuda' AS D) D
                            WHERE P.Id IN ( {0} )
                            GROUP BY D.D, P.AnnoFiscal
                            UNION
                            SELECT D.D AS Item, P.AnnoFiscal, COUNT(*) AS Cantidad, SUM(I.multa) AS Total, MIN(multa) AS Minimo, MAX(multa) AS Maximo
                                , AVG(multa) AS Promedio, STDEV(multa) AS DevEstandar, VAR(multa) AS Varianza
                            FROM PD_PROPIEDADES P
                                INNER JOIN SUAM.V_IBI_DEUDAS I ON I.CodigoSisCat = P.CodigoSisCat COLLATE SQL_Latin1_General_CP1_CI_AI AND P.AnnoFiscal = I.annoFiscal
	                            CROSS JOIN (SELECT 'Multa' AS D) D
                            WHERE P.Id IN ( {0} ) 
                            GROUP BY D.D, P.AnnoFiscal
                            UNION
                            SELECT D.D AS Item, P.AnnoFiscal, COUNT(*) AS Cantidad, SUM(I.deuda+multa) AS Total, MIN(deuda+multa) AS Minimo, MAX(deuda+multa) AS Maximo
                                , AVG(deuda+multa) AS Promedio, STDEV(deuda+multa) AS DevEstandar, VAR(deuda+multa) AS Varianza
                            FROM PD_PROPIEDADES P
                                INNER JOIN SUAM.V_IBI_DEUDAS I ON I.CodigoSisCat = P.CodigoSisCat COLLATE SQL_Latin1_General_CP1_CI_AI AND P.AnnoFiscal = I.annoFiscal
	                            CROSS JOIN (SELECT 'Deuda Total' AS D) D
                            WHERE P.Id IN ( {0} ) 
                            GROUP BY D.D, P.AnnoFiscal", csvProps);
                return await this.ExecuteQueryAsync(sqlQuery, null);
            }
            catch (Exception ex)
            {
                // MiscelaneousQueries.write2SisCatLog("GetEstadisticasDeudas", string.Format(@"Falló al calcular estadisticas de las deudas de IBI de propiedades. Error {0}", ex.Message), userId.ToString());
                return null;
            }
        }

        // Restriccion: barrio y manzana, ambos NO PUEDEN SER NULL simultaneamente
        public async Task<IEnumerable<myTypes.clsEstadisticasResumen>>? GetEstadisticasDeudas(int? barrio, int? manzana, int? annoFiscalInicial, int? annoFiscalFinal, int? estado, string? userId)
        {
            // Esatdisticas de todas las propiedades de un barrio o manzana en un intervalo de annos fiscales

            string sqlFilter = string.Empty;

            if (barrio == null && manzana == null) return null;  //Sin el barrio se estaria consultando la estadistica de TODA la BD y eso no es necesario

            if (barrio != null) { sqlFilter += string.Format(@" AND P.IdBarrio = {0}", barrio); }
            if (manzana != null) { sqlFilter += string.Format(@" AND P.IdManzana = {0}", manzana); }
            if (estado != null) { sqlFilter += string.Format(@" AND P.REF_Estado = {0}", estado); }
            if (annoFiscalInicial != null && annoFiscalFinal != null && annoFiscalFinal != annoFiscalInicial) //hay dos annos!
            {
                sqlFilter += string.Format(@" AND P.AnnoFiscal BETWEEN {0} AND {1}", annoFiscalInicial, annoFiscalFinal);
            }
            else if (annoFiscalInicial != null) { sqlFilter += string.Format(@" AND P.AnnoFiscal = {0}", annoFiscalInicial); }
            if (!string.IsNullOrEmpty(sqlFilter))
            {
                if (sqlFilter.Substring(0, 4) == " AND") sqlFilter = sqlFilter.Substring(4, sqlFilter.Length - 4);
            }
            else return null; //Sin filtros no hace nada

            try
            {
                var sqlQuery = string.Format(@"
                            SELECT D.D AS Item, P.AnnoFiscal, COUNT(*) AS Cantidad, SUM(I.deuda) AS Total, MIN(deuda) AS Minimo, MAX(deuda) AS Maximo
                                , AVG(deuda) AS Promedio, STDEV(deuda) AS DevEstandar, VAR(deuda) AS Varianza
                            FROM PD_PROPIEDADES P
                                INNER JOIN SUAM.V_IBI_DEUDAS I ON I.CodigoSisCat = P.CodigoSisCat COLLATE SQL_Latin1_General_CP1_CI_AI AND P.AnnoFiscal = I.annoFiscal
	                            CROSS JOIN (SELECT 'Deuda' AS D) D
                            WHERE {0}
                            GROUP BY D.D, P.AnnoFiscal
                            UNION
                            SELECT D.D AS Item, P.AnnoFiscal, COUNT(*) AS Cantidad, SUM(I.multa) AS Total, MIN(multa) AS Minimo, MAX(multa) AS Maximo
                                , AVG(multa) AS Promedio, STDEV(multa) AS DevEstandar, VAR(multa) AS Varianza
                            FROM PD_PROPIEDADES P
                                INNER JOIN SUAM.V_IBI_DEUDAS I ON I.CodigoSisCat = P.CodigoSisCat COLLATE SQL_Latin1_General_CP1_CI_AI AND P.AnnoFiscal = I.annoFiscal
	                            CROSS JOIN (SELECT 'Multa' AS D) D
                            WHERE {0}
                            GROUP BY D.D, P.AnnoFiscal
                            UNION
                            SELECT D.D AS Item, P.AnnoFiscal, COUNT(*) AS Cantidad, SUM(I.deuda+multa) AS Total, MIN(deuda+multa) AS Minimo, MAX(deuda+multa) AS Maximo
                                , AVG(deuda+multa) AS Promedio, STDEV(deuda+multa) AS DevEstandar, VAR(deuda+multa) AS Varianza
                            FROM PD_PROPIEDADES P
                                INNER JOIN SUAM.V_IBI_DEUDAS I ON I.CodigoSisCat = P.CodigoSisCat COLLATE SQL_Latin1_General_CP1_CI_AI AND P.AnnoFiscal = I.annoFiscal
	                            CROSS JOIN (SELECT 'Deuda Total' AS D) D
                            WHERE {0} 
                            GROUP BY D.D, P.AnnoFiscal", sqlFilter);
                return await this.ExecuteQueryAsync(sqlQuery, null);
            }
            catch (Exception ex)
            {
                // sMiscelaneousQueries.write2SisCatLog("GetEstadisticasDeudas", string.Format(@"Falló al buscar estadísticas de las deudas de IBI de barrio/manzana {0} {1}. Error {2}", barrio, manzana, ex.Message), userId);
                return null;
            }
        }
    }
}
