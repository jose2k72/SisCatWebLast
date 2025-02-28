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
using Entities.Models;
using Microsoft.Extensions.Logging;
using System.Threading;

namespace DapperQueries
{
    public class StaticsQueriess : QueriesBase<myTypes.clsEstadisticasResumen>, IStaticsQueries
    {

        public StaticsQueriess(string? connectionString)
            : base(connectionString)
        {
        }

        public async Task<IEnumerable<myTypes.clsEstadisticasResumen>>? GetEstadisticasIBI(List<string> propiedades, int annoInicial, int? annoFinal, string? userId)
        {
            // Estadisticas del IBI de una lista de codigos siscat de propiedades en un rango de annos
            if (propiedades == null) return null;

            var csvProps = string.Join("','", propiedades);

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

        public async Task<IEnumerable<myTypes.clsEstadisticasResumen>>? GetEstadisticasIBI(List<int> propiedades, string? userId)
        {
            // Estadisticas de una lista de Id de propiedades. No se especifican años fiscales, porqe una propiedad especificada por Id ya incluye el año específico. El resultado es unificado, no por anno
            // El parametro "potencial" indica si se toma en cuenta el IBI real o el potencial para los calculos

            if (propiedades == null) return null;

            var csvProps = string.Join("','", propiedades); //EN ESTE CASO NO HAY ' INTERNOS, SI LO HUBIESE string.Join("','", propiedades.Select(p => p.Replace("'", "''")));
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
            Console.WriteLine(sqlQuery);
            return await this.ExecuteQueryAsync(sqlQuery, null);

        }

        public async Task<IEnumerable<myTypes.clsEstadisticasResumen>>? GetEstadisticasDeudas(List<string> propiedades, int annoInicial, int? annoFinal, string? userId)
        {
            // Estadisticas del IBI de una lista de codigos siscat de propiedades en un rango de annos. El parametro "potencial" indica si se toma en cuenta el IBI real o el potencial para los calculos
            if (propiedades == null) return null;

            var csvProps = string.Join("','", propiedades);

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

        public async Task<IEnumerable<myTypes.clsEstadisticasResumen>>? GetEstadisticasDeudas(List<int> propiedades, string? userId)
        {
            // Estadisticas de una lista de Id de propiedades. No se especifican años fiscales, porqe una propiedad especificada por Id ya incluye el año específico. El resultado es unificado, no por anno
            // El parametro "potencial" indica si se toma en cuenta el IBI real o el potencial para los calculos

            if (propiedades == null) return null;

            var csvProps = string.Join(",", propiedades); //EN ESTE CASO NO HAY ' INTERNOS, SI LO HUBIESE string.Join("','", propiedades.Select(p => p.Replace("'", "''")));
 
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

        public async Task<IEnumerable<VCalc_IBI>>? GetPropiedadIBI(string siscat, int annoInicial, int annoFinal, string? userId)
        {
            var sqlQuery = string.Format(
                        @"SELECT I.* FROM VCalc_IBI I INNER JOIN PD_Propiedades P ON P.Id = I.IdPropiedad 
                            WHERE P.codigosiscat = '{0}' AND P.AnnoFiscal BETWEEN {1} AND {2} AND ISNULL(P.EsIndemnizacion, 0) = 0"
                        , siscat, annoInicial, annoFinal);
            return await this.ExecuteQueryAsync<VCalc_IBI>(sqlQuery, null);
        }

        public async Task<IEnumerable<V_SUAM_Deudas>>? GetPropiedadDeudas(string siscat, int annoInicial, int annoFinal, string? userId)
        {
            var sqlQuery = string.Format(
                        @"SELECT * FROM V_SUAM_Deudas SD WHERE SD.codigosiscat = '{0}' AND SD.AnnoFiscal BETWEEN {1} AND {2}", siscat, annoInicial, annoFinal);
            return await this.ExecuteQueryAsync<V_SUAM_Deudas>(sqlQuery, null);
        }

        public async Task<IEnumerable<myTypes.clsPropiedadValoresCatastrales>>? GetPropiedadCatastrales(string siscat, int annoInicial, int annoFinal, string? userId)
        {
            var sqlQuery = string.Format(@"                         
                            SELECT P.Id AS IdPropiedad, P.AnnoFiscal, V.ValorCatastral, V.ValorTerrenoNeto AS ValorTerreno, V.ValorMejoras, V.ValorEdificaciones, V.ValorMejoras_Edificaciones, V.ValorMaquinarias
                            FROM VCalc_Propiedades V INNER JOIN PD_Propiedades P ON P.Id = V.IdPropiedad 
                            WHERE P.codigosiscat = '{0}' AND P.AnnoFiscal BETWEEN {1} AND {2} AND P.EsIndemnizacion = 0"
                        , siscat, annoInicial, annoFinal);
            return await this.ExecuteQueryAsync<myTypes.clsPropiedadValoresCatastrales>(sqlQuery, null);
        }

        public async Task<IEnumerable<myTypes.clsPropiedadCBU>>? GetPropiedadEvolucionCBU(string siscat, int annoInicial, int annoFinal, string? userId)
        {
            var sqlQuery = string.Format(@"                         
                            SELECT P.Id AS IdPropiedad, P.AnnoFiscal
	                            , CASE WHEN V.SuperficieCalculo = 0 THEN 0 ELSE V.ValorTerrenoNeto/V.SuperficieCalculo END AS CBUTerreno
	                            , CASE WHEN V.Superficie_Edificada = 0 THEN 0 ELSE V.ValorEdificaciones/V.Superficie_Edificada END AS CBUEdificacion
                            FROM VCalc_Propiedades V INNER JOIN PD_Propiedades P ON P.Id = V.IdPropiedad 
                            WHERE P.codigosiscat = '{0}' AND P.AnnoFiscal BETWEEN {1} AND {2} AND P.EsIndemnizacion = 0"
                        , siscat, annoInicial, annoFinal);
            return await this.ExecuteQueryAsync<myTypes.clsPropiedadCBU>(sqlQuery, null);
        }

        public async Task<IEnumerable<PD_Historia>>? GetPropiedadHistoria(string siscat, int annoFiscal, string? userId)
        {
            var sqlQuery = string.Format(
                    @"SELECT * FROM PD_Historia PH INNER JOIN PD_Propiedades P ON P.Id = PH.IdPropiedad WHERE P.codigosiscat = '{0}' AND P.AnnoFiscal = {1} AND P.EsIndemnizacion = 0"
                    , siscat, annoFiscal);
            return await this.ExecuteQueryAsync<PD_Historia>(sqlQuery, null);
        }

        public async Task<IEnumerable<myTypes.clsCambioFisico>>? GetPropiedadCambiosFisicos(string siscat, int annoFiscal, string? userId)
        {
                var sqlQuery = string.Format(
                        @"  SELECT 'TERRENO' AS Entidad, P.Id AS entidadId, P.CodigoSisCat AS entidadDescip, 'NUEVA'
                            FROM PD_PROPIEDADES P LEFT OUTER JOIN PD_Propiedades P1 ON P.CodigoSisCat = P1.CodigoSisCat AND P1.AnnoFiscal = P.AnnoFiscal-1
                            WHERE P.CodigoSisCat = '{0}' AND P.AnnoFiscal = {1}
	                            AND P.ID IS NULL
                            --UNION  -- SI NO EXISTE NO SE PUDO LANZAR LA CONSULTA SOBRE ELLA
                            --SELECT 'TERRENO' AS Entidad, E.Id AS entidadId, E.CodigoSisCat AS entidadDescip, 'BORRADA'
                            --FROM PD_PROPIEDADES E INNER JOIN PD_Propiedades P ON P.ID = E.IdPropiedad
                            --WHERE P.CodigoSisCat = '{0}' AND P.AnnoFiscal = {1}-1
                            --	AND NOT EXISTS(SELECT 1 FROM PD_PROPIEDADES E1 INNER JOIN PD_Propiedades P1 ON P1.ID = E1.IdPropiedad 
                            --					WHERE P1.CodigoSisCat = P.CodigoSisCat AND P1.AnnoFiscal = {1} AND E.CodigoSisCat = E1.CodigoSisCat)
                            UNION
                            SELECT 'TERRENO' AS Entidad, P.Id AS entidadId, P.CodigoSisCat AS entidadDescip, 'MODIFICADA(Superficies)'
                            FROM PD_PROPIEDADES P INNER JOIN PD_Propiedades P1 ON P.CodigoSisCat = P1.CodigoSisCat AND P1.AnnoFiscal = P.AnnoFiscal-1
	                            INNER JOIN PD_DatosTerreno DT ON DT.IdPropiedad = P.ID INNER JOIN PD_DatosTerreno DT1 ON DT1.IdPropiedad = P1.ID 
                            WHERE P.CodigoSisCat = '{0}' AND P.AnnoFiscal = {1}
	                            AND (DT.Superficie_Cartografica <> DT1.Superficie_Cartografica OR DT.Superficie_Legal <> DT1.Superficie_Legal)
                            UNION
                            --EDIFICACIONES
                            SELECT 'EDIF' AS Entidad, E.Id AS entidadId, E.CodigoSisCat AS entidadDescip, 'NUEVA'
                            FROM ED_Edificaciones E INNER JOIN PD_Propiedades P ON P.ID = E.IdPropiedad
                            WHERE P.CodigoSisCat = '{0}' AND P.AnnoFiscal = {1}
	                            AND NOT EXISTS(SELECT 1 FROM ED_Edificaciones E1 INNER JOIN PD_Propiedades P1 ON P1.ID = E1.IdPropiedad 
					                            WHERE P1.CodigoSisCat = P.CodigoSisCat AND P1.AnnoFiscal = P.AnnoFiscal - 1 AND E.CodigoSisCat = E1.CodigoSisCat)
                            UNION
                            SELECT 'EDIF' AS Entidad, E.Id AS entidadId, E.CodigoSisCat AS entidadDescip, 'BORRADA'
                            FROM ED_Edificaciones E INNER JOIN PD_Propiedades P ON P.ID = E.IdPropiedad
                            WHERE P.CodigoSisCat = '{0}' AND P.AnnoFiscal = {1}-1
	                            AND NOT EXISTS(SELECT 1 FROM ED_Edificaciones E1 INNER JOIN PD_Propiedades P1 ON P1.ID = E1.IdPropiedad 
					                            WHERE P1.CodigoSisCat = P.CodigoSisCat AND P1.AnnoFiscal = {1} AND E.CodigoSisCat = E1.CodigoSisCat)
                            UNION
                            SELECT 'EDIF' AS Entidad, E.Id AS entidadId, E.CodigoSisCat AS entidadDescip, 'MODIFICADA(Superficie)'
                            FROM ED_Edificaciones E INNER JOIN PD_Propiedades P ON P.ID = E.IdPropiedad
                            WHERE P.CodigoSisCat = '{0}' AND P.AnnoFiscal = {1}
	                            AND EXISTS(SELECT 1 FROM ED_Edificaciones E1 INNER JOIN PD_Propiedades P1 ON P1.ID = E1.IdPropiedad 
					                            WHERE P1.CodigoSisCat = P.CodigoSisCat AND P1.AnnoFiscal = P.AnnoFiscal - 1 AND E.CodigoSisCat = E1.CodigoSisCat
						                            AND E.SuperficieConstruida <> E1.SuperficieConstruida)
                            UNION
                            -- MEJORAS AL TERRENO
                            SELECT 'MEJOTER' AS Entidad, E.Id AS entidadId, E.CodigoSisCat AS entidadDescip, 'NUEVA'
                            FROM PD_MEJORAS E INNER JOIN PD_Propiedades P ON P.ID = E.IdPropiedad
                            WHERE P.CodigoSisCat = '{0}' AND P.AnnoFiscal = {1}
	                            AND NOT EXISTS(SELECT 1 FROM PD_MEJORAS E1 INNER JOIN PD_Propiedades P1 ON P1.ID = E1.IdPropiedad 
					                            WHERE P1.CodigoSisCat = P.CodigoSisCat AND P1.AnnoFiscal = P.AnnoFiscal - 1 AND E.CodigoSisCat = E1.CodigoSisCat)
                            UNION
                            SELECT 'MEJOTER' AS Entidad, E.Id AS entidadId, E.CodigoSisCat AS entidadDescip, 'BORRADA'
                            FROM PD_MEJORAS E INNER JOIN PD_Propiedades P ON P.ID = E.IdPropiedad
                            WHERE P.CodigoSisCat = '{0}' AND P.AnnoFiscal = {1}-1
	                            AND NOT EXISTS(SELECT 1 FROM PD_MEJORAS E1 INNER JOIN PD_Propiedades P1 ON P1.ID = E1.IdPropiedad 
					                            WHERE P1.CodigoSisCat = P.CodigoSisCat AND P1.AnnoFiscal = {1} AND E.CodigoSisCat = E1.CodigoSisCat)
                            UNION
                            SELECT 'MEJOTER' AS Entidad, E.Id AS entidadId, E.CodigoSisCat AS entidadDescip, 'MODIFICADA(Cantidad)'
                            FROM PD_MEJORAS E INNER JOIN PD_Propiedades P ON P.ID = E.IdPropiedad
                            WHERE P.CodigoSisCat = '{0}' AND P.AnnoFiscal = {1}
	                            AND EXISTS(SELECT 1 FROM PD_MEJORAS E1 INNER JOIN PD_Propiedades P1 ON P1.ID = E1.IdPropiedad 
					                            WHERE P1.CodigoSisCat = P.CodigoSisCat AND P1.AnnoFiscal = P.AnnoFiscal - 1 AND E.CodigoSisCat = E1.CodigoSisCat
						                            AND E.Cantidad <> E1.Cantidad)
                            UNION
                            -- MAQUINARIAS
                            SELECT 'MAQUINAR' AS Entidad, E.Id AS entidadId, E.CodigoSisCat AS entidadDescip, 'NUEVA'
                            FROM PD_Maquinarias E INNER JOIN PD_Propiedades P ON P.ID = E.IdPropiedad
                            WHERE P.CodigoSisCat = '{0}' AND P.AnnoFiscal = {1}
	                            AND NOT EXISTS(SELECT 1 FROM PD_Maquinarias E1 INNER JOIN PD_Propiedades P1 ON P1.ID = E1.IdPropiedad 
					                            WHERE P1.CodigoSisCat = P.CodigoSisCat AND P1.AnnoFiscal = P.AnnoFiscal - 1 AND E.CodigoSisCat = E1.CodigoSisCat)
                            UNION
                            SELECT 'MAQUINAR' AS Entidad, E.Id AS entidadId, E.CodigoSisCat AS entidadDescip, 'BORRADA'
                            FROM PD_Maquinarias E INNER JOIN PD_Propiedades P ON P.ID = E.IdPropiedad
                            WHERE P.CodigoSisCat = '{0}' AND P.AnnoFiscal = {1}-1
	                            AND NOT EXISTS(SELECT 1 FROM PD_Maquinarias E1 INNER JOIN PD_Propiedades P1 ON P1.ID = E1.IdPropiedad 
					                            WHERE P1.CodigoSisCat = P.CodigoSisCat AND P1.AnnoFiscal = {1} AND E.CodigoSisCat = E1.CodigoSisCat)
                            UNION
                            SELECT 'MAQUINAR' AS Entidad, E.Id AS entidadId, E.CodigoSisCat AS entidadDescip, 'MODIFICADA(Costo)'
                            FROM PD_Maquinarias E INNER JOIN PD_Propiedades P ON P.ID = E.IdPropiedad
                            WHERE P.CodigoSisCat = '{0}' AND P.AnnoFiscal = {1}
	                            AND EXISTS(SELECT 1 FROM PD_Maquinarias E1 INNER JOIN PD_Propiedades P1 ON P1.ID = E1.IdPropiedad 
					                            WHERE P1.CodigoSisCat = P.CodigoSisCat AND P1.AnnoFiscal = P.AnnoFiscal - 1 AND E.CodigoSisCat = E1.CodigoSisCat
						                            AND E.Costo <> E1.Costo)
                            UNION
                            -- MEJORAS A LA EDIFICACION
                            SELECT 'MEJOEDIF' AS Entidad, E.Id AS entidadId, E.CodigoSisCat AS entidadDescip, 'NUEVA'
                            FROM ED_Mejoras E INNER JOIN PD_Propiedades P ON P.ID = E.IdPropiedad
                            WHERE P.CodigoSisCat = '{0}' AND P.AnnoFiscal = {1}
	                            AND NOT EXISTS(SELECT 1 FROM ED_Mejoras E1 INNER JOIN PD_Propiedades P1 ON P1.ID = E1.IdPropiedad 
					                            WHERE P1.CodigoSisCat = P.CodigoSisCat AND P1.AnnoFiscal = P.AnnoFiscal - 1 AND E.CodigoSisCat = E1.CodigoSisCat)
                            UNION
                            SELECT 'MEJOEDIF' AS Entidad, E.Id AS entidadId, E.CodigoSisCat AS entidadDescip, 'BORRADA'
                            FROM ED_Mejoras E INNER JOIN PD_Propiedades P ON P.ID = E.IdPropiedad
                            WHERE P.CodigoSisCat = '{0}' AND P.AnnoFiscal = {1}-1
	                            AND NOT EXISTS(SELECT 1 FROM ED_Mejoras E1 INNER JOIN PD_Propiedades P1 ON P1.ID = E1.IdPropiedad 
					                            WHERE P1.CodigoSisCat = P.CodigoSisCat AND P1.AnnoFiscal = {1} AND E.CodigoSisCat = E1.CodigoSisCat)
                            UNION
                            SELECT 'MEJOEDIF' AS Entidad, E.Id AS entidadId, E.CodigoSisCat AS entidadDescip, 'MODIFICADA(Cantidad)'
                            FROM ED_Mejoras E INNER JOIN PD_Propiedades P ON P.ID = E.IdPropiedad
                            WHERE P.CodigoSisCat = '{0}' AND P.AnnoFiscal = {1}
	                            AND EXISTS(SELECT 1 FROM ED_Mejoras E1 INNER JOIN PD_Propiedades P1 ON P1.ID = E1.IdPropiedad 
					                            WHERE P1.CodigoSisCat = P.CodigoSisCat AND P1.AnnoFiscal = P.AnnoFiscal - 1 AND E.CodigoSisCat = E1.CodigoSisCat
						                            AND E.Cantidad <> E1.Cantidad)"
                        , siscat, annoFiscal);
                return await this.ExecuteQueryAsync<myTypes.clsCambioFisico>(sqlQuery, null);
        }

        public async Task<IEnumerable<myTypes.clsCBUEdifHelpInfo>>? GetCBUTerrenoHelp(int idBarrio, int? idManzana, string interval, int annoFiscal)
        {
                var sqlQueryMinmax = string.Format(@"SELECT CAST(0 AS INT) AS Orden, COUNT(*) AS Cantidad
                                                        , AVG(ValorTerrenoNeto/SuperficieCalculo) AS CBU
                                                        , MIN(ValorTerrenoNeto/SuperficieCalculo) AS Min
                                                        , MAX(ValorTerrenoNeto/SuperficieCalculo) AS Max
                                                    FROM VCalc_Propiedades V INNER JOIN PD_Propiedades  P ON P.Id = V.IdPropiedad
                                                    WHERE {0} AND P.AnnoFiscal = {1} AND ValorTerrenoNeto > 0"
                                    , (idManzana == null ? "idBarrio = " + idBarrio.ToString() : "idManzana = " + idManzana.ToString()), annoFiscal);

                var minmax = await this.ExecuteQueryFirstAsync<myTypes.clsCBUEdifHelpInfo>(sqlQueryMinmax, null);
                if (minmax == null) return null;

                var sqlQuery = string.Format(@"
                            DECLARE @start INT = {0}
                            DECLARE @end INT = {1}
                            DECLARE @increment INT = {2}

                            ;WITH RANGES
                            AS
                            (
                                SELECT @start [From], @start + @increment [To] 
                                UNION ALL 
                                SELECT [To], [To] + @increment 
                                FROM   [RANGES]  WHERE  [To] < @end 
                            )
                            SELECT CAST(0 AS INT) AS Orden, COUNT(*) AS Cantidad
                                    , AVG(ValorTerrenoNeto/SuperficieCalculo) AS CBU
                                    , MIN(ValorTerrenoNeto/SuperficieCalculo) AS Min
                                    , MAX(ValorTerrenoNeto/SuperficieCalculo) AS Max
                            FROM VCalc_Propiedades V INNER JOIN PD_Propiedades  P ON P.Id = V.IdPropiedad
                            WHERE {3} AND P.AnnoFiscal = {4} AND ValorTerrenoNeto > 0
                            UNION
                            SELECT 1, COUNT(*) [RecordCount], R.[To], R.[From], NULL
                            FROM [RANGES] R
	                            LEFT JOIN VCalc_Propiedades V ON ValorTerrenoNeto/SuperficieCalculo >= R.[From] AND ValorTerrenoNeto/SuperficieCalculo < R.[To]
	                            INNER JOIN PD_Propiedades  P ON P.Id = V.IdPropiedad
                            WHERE {3} AND P.AnnoFiscal = {4} AND ValorTerrenoNeto > 0
                            GROUP BY R.[From], R.[To] HAVING COUNT(*) > 2
                            ORDER BY 2 DESC
                            OPTION (maxrecursion 0)", minmax.Min, minmax.Max, interval, (idManzana == null ? "idBarrio = " + idBarrio.ToString() : "idManzana = " + idManzana.ToString()), annoFiscal);
                return await this.ExecuteQueryAsync<myTypes.clsCBUEdifHelpInfo>(sqlQuery, null);
        }

        public async Task<IEnumerable<myTypes.clsCBUEdifHelpInfo>>? GetCBUTerrenoHelp(List<int> idList, string interval, int annoFiscal)
        {
                var sqlQueryMinmax = string.Format(@"SELECT CAST(0 AS INT) AS Orden, COUNT(*) AS Cantidad
                                                        , AVG(ValorTerrenoNeto/SuperficieCalculo) AS CBU
                                                        , MIN(ValorTerrenoNeto/SuperficieCalculo) AS Min
                                                        , MAX(ValorTerrenoNeto/SuperficieCalculo) AS Max
                                                    FROM VCalc_Propiedades V INNER JOIN PD_Propiedades  P ON P.Id = V.IdPropiedad
                                                    WHERE P.Id IN ({0}) AND ValorTerrenoNeto > 0 AND SuperficieCalculo > 0 AND ISNULL(P.EsIndemnizacion, 0) = 0 "
                                    , string.Join(",", idList));

                var minmax = await this.ExecuteQueryFirstAsync<myTypes.clsCBUEdifHelpInfo>(sqlQueryMinmax, null);
                if (minmax == null) return null;

                var sqlQuery = string.Format(@"
                            DECLARE @start INT = {0}
                            DECLARE @end INT = {1}
                            DECLARE @increment INT = {2}

                            ;WITH RANGES
                            AS
                            (
                                SELECT @start [From], @start + @increment [To] 
                                UNION ALL 
                                SELECT [To], [To] + @increment 
                                FROM   [RANGES]  WHERE  [To] < @end 
                            )
                            SELECT CAST(0 AS INT) AS Orden, COUNT(*) AS Cantidad
                                    , AVG(ValorTerrenoNeto/SuperficieCalculo) AS CBU
                                    , MIN(ValorTerrenoNeto/SuperficieCalculo) AS Min
                                    , MAX(ValorTerrenoNeto/SuperficieCalculo) AS Max
                            FROM VCalc_Propiedades V INNER JOIN PD_Propiedades  P ON P.Id = V.IdPropiedad
                            WHERE P.Id IN ({3}) AND V.ValorTerrenoNeto > 0  AND SuperficieCalculo > 0AND ISNULL(P.EsIndemnizacion, 0) = 0
                            UNION
                            SELECT TOP 5 1, COUNT(*) [RecordCount], R.[To], R.[From], NULL
                            FROM [RANGES] R
	                            LEFT JOIN VCalc_Propiedades V ON ValorTerrenoNeto/SuperficieCalculo >= R.[From] AND ValorTerrenoNeto/SuperficieCalculo < R.[To]
	                            INNER JOIN PD_Propiedades  P ON P.Id = V.IdPropiedad
                            WHERE P.Id IN ({3}) AND V.ValorTerrenoNeto > 0  AND SuperficieCalculo > 0AND ISNULL(P.EsIndemnizacion, 0) = 0
                            GROUP BY R.[From], R.[To] HAVING COUNT(*) > 2
                            ORDER BY 2 DESC
                            OPTION (maxrecursion 0)", minmax.Min, minmax.Max, interval, string.Join(",", idList));
                return await this.ExecuteQueryAsync<myTypes.clsCBUEdifHelpInfo>(sqlQuery, null);
        }

        public async Task<IEnumerable<myTypes.clsCBUEdifHelpInfo>>? GetCBUEdifHelp(int idBarrio, int? idManzana, string interval, int annoFiscal)
        {
                var sqlQueryMinmax = string.Format(@"SELECT CAST(0 AS INT) AS Orden, COUNT(*) AS Cantidad, AVG(ValorEdificaciones/Superficie_Edificada) AS CBU
                                                        , MIN(ValorEdificaciones/Superficie_Edificada) AS Min, MAX(ValorEdificaciones/Superficie_Edificada) AS Max
                                                    FROM VCalc_Propiedades V INNER JOIN PD_Propiedades  P ON P.Id = V.IdPropiedad
                                                    WHERE {0} AND P.AnnoFiscal = {1} AND ValorEdificaciones > 0 AND Superficie_Edificada > 0"
                                    , (idManzana == null ? "idBarrio = " + idBarrio.ToString() : "idManzana = " + idManzana.ToString()), annoFiscal);

                var minmax = await this.ExecuteQueryFirstAsync<myTypes.clsCBUEdifHelpInfo>(sqlQueryMinmax, null);
                if (minmax == null) return null;

                var sqlQuery = string.Format(@"
                            DECLARE @start INT = {0}
                            DECLARE @end INT = {1}
                            DECLARE @increment INT = {2}

                            ;WITH RANGES
                            AS
                            (
                                SELECT @start [From], @start + @increment [To] 
                                UNION ALL 
                                SELECT [To], [To] + @increment 
                                FROM   [RANGES]  WHERE  [To] < @end 
                            )
                            SELECT CAST(0 AS INT) AS Orden, COUNT(*) AS Cantidad
                                , AVG(ValorEdificaciones/Superficie_Edificada) AS CBU
                                , MIN(ValorEdificaciones/Superficie_Edificada) AS Min
                                , MAX(ValorEdificaciones/Superficie_Edificada) AS Max
                            FROM VCalc_Propiedades V INNER JOIN PD_Propiedades  P ON P.Id = V.IdPropiedad
                            WHERE {3} AND ValorEdificaciones > 0
                            UNION
                            SELECT 1, COUNT(*) [RecordCount], R.[To], R.[From], NULL
                            FROM [RANGES] R
	                            LEFT JOIN VCalc_Propiedades V ON ValorEdificaciones/Superficie_Edificada >= R.[From] AND ValorEdificaciones/Superficie_Edificada < R.[To]
	                            INNER JOIN PD_Propiedades  P ON P.Id = V.IdPropiedad
                            WHERE {3} AND ValorEdificaciones > 0  AND Superficie_Edificada > 0
                            GROUP BY R.[From], R.[To] HAVING COUNT(*) > 2
                            ORDER BY 2 DESC
                            OPTION (maxrecursion 0)"
                            , minmax.Min, minmax.Max, interval, (idManzana == null ? "idBarrio = " + idBarrio.ToString() : "idManzana = " + idManzana.ToString()));
                return await this.ExecuteQueryAsync<myTypes.clsCBUEdifHelpInfo>(sqlQuery, null);
        }

        public async Task<IEnumerable<myTypes.clsTypeEdifHelpInfo>>? GetTypeEdifHelp(int idBarrio, int? idManzana, double amplitud, int annoFiscal)
        {
                var sqlQueryMinmax = string.Format(@" SELECT CAST(0 AS INT) AS Orden, COUNT(*) AS Cantidad
                                            , AVG(CAST(dbo.udf_GetTipologiaFromCBU(ValorEdificaciones/Superficie_Edificada, {1}) AS FLOAT)) AS Promedio
                                            , MIN(dbo.udf_GetTipologiaFromCBU(ValorEdificaciones/Superficie_Edificada, {1})) AS Min
                                            , MAX(dbo.udf_GetTipologiaFromCBU(ValorEdificaciones/Superficie_Edificada, {1})) AS Max
                            FROM VCalc_Propiedades V INNER JOIN PD_Propiedades  P ON P.Id = V.IdPropiedad
                            WHERE {0} AND AnnoFiscal = {1} AND ValorEdificaciones > 0 AND Superficie_Edificada > 0"
                            , (idManzana == null ? "idBarrio = " + idBarrio.ToString() : "idManzana = " + idManzana.ToString()), annoFiscal);

                var minmax = await this.ExecuteQueryFirstAsync<myTypes.clsTypeEdifHelpInfo>(sqlQueryMinmax, null);

                if (minmax == null) return null;

                var sqlQuery = string.Format(@"
                        BEGIN
	                        DECLARE @start INT = {0}
	                        DECLARE @end INT = {1}
	                        DECLARE @increment INT = 1 -- valores discretos, el avance es de 1 en 1
	                        DECLARE @clusternumber INT = CAST({2} * {3} AS INT)

	                        ;WITH RANGES
	                        AS
	                        (
		                        SELECT @start [From], @start + @increment [To] 
		                        UNION ALL 
		                        SELECT [To], [To] + @increment 
		                        FROM   [RANGES]  WHERE  [To] < @end 
	                        )
	                        SELECT CAST(0 AS INT) AS Orden, COUNT(*) AS Cantidad
		                        , AVG(CAST(dbo.udf_GetTipologiaFromCBU(ValorEdificaciones/Superficie_Edificada, {5}) AS FLOAT)) AS Promedio
		                        , MIN(dbo.udf_GetTipologiaFromCBU(ValorEdificaciones/Superficie_Edificada, {5})) AS Min
		                        , MAX(dbo.udf_GetTipologiaFromCBU(ValorEdificaciones/Superficie_Edificada, {5})) AS Max
	                        FROM VCalc_Propiedades V INNER JOIN PD_Propiedades  P ON P.Id = V.IdPropiedad
	                        WHERE {4} AND AnnoFiscal = {5} AND ValorEdificaciones > 0 AND Superficie_Edificada > 0
	                        UNION
	                        SELECT 1, COUNT(*) [RecordCount], R.[To], R.[From], NULL
	                        FROM [RANGES] R
		                        LEFT JOIN VCalc_Propiedades V ON dbo.udf_GetTipologiaFromCBU(ValorEdificaciones/Superficie_Edificada, {5}) >= R.[From] 
										                        AND dbo.udf_GetTipologiaFromCBU(ValorEdificaciones/Superficie_Edificada, {5}) < R.[To]
		                        INNER JOIN PD_Propiedades  P ON P.Id = V.IdPropiedad
	                        WHERE {4} AND AnnoFiscal = {5} AND ValorEdificaciones > 0  AND Superficie_Edificada > 0
	                        GROUP BY R.[From], R.[To] HAVING COUNT(*) >= @clusternumber
	                        ORDER BY 2 DESC
	                        OPTION (maxrecursion 0)
                        END", minmax.Min, minmax.Max, minmax.Cantidad, amplitud, (idManzana == null ? "idBarrio = " + idBarrio.ToString() : "idManzana = " + idManzana.ToString()), annoFiscal);
                return await this.ExecuteQueryAsync<myTypes.clsTypeEdifHelpInfo>(sqlQuery, null);
        }


        #region BARRIOS
        public async Task<IEnumerable<myTypes.clsInfoResumenBarrio>>? GetBarrioGenerales(int idBarrio, int annoFiscal)
        {
                var sqlQuery = string.Format(
                        @"SELECT TOP 1 * FROM dbo.udtf_DatosGeneralesBarrio( {0}, {1} )", idBarrio, annoFiscal);
                return await this.ExecuteQueryAsync<myTypes.clsInfoResumenBarrio>(sqlQuery, null);
        }

        public async Task<IEnumerable<myTypes.clsInfoResumenBarrio>>? GetBarrioIBIInfo(int idBarrio, int annoFiscal)
        {
                var sqlQuery = string.Format(
                          @"SELECT TOP 1 * FROM dbo.udtf_DatosIBIBarrio( {0}, {1} )", idBarrio, annoFiscal);
                return await this.ExecuteQueryAsync<myTypes.clsInfoResumenBarrio>(sqlQuery, null);
        }

        public async Task<IEnumerable<myTypes.clsInfoResumenBarrio>>? GetBarrioTerrenoInfo(int idBarrio, int annoFiscal)
        {
                var sqlQuery = string.Format(
                          @"SELECT TOP 1 * FROM dbo.udtf_DatosCatastralesTerrenoBarrio( {0}, {1} )", idBarrio, annoFiscal);
                return await this.ExecuteQueryAsync<myTypes.clsInfoResumenBarrio>(sqlQuery, null);
        }

        // Para maximizar el rendimiento por ejecucion asincrona se separan las 4 consultas sobre edificios 
        public async Task<IEnumerable<myTypes.clsInfoResumenBarrio>>? GetBarrioEdificaciones1Info(int idBarrio, int annoFiscal)
        {
                var sqlQuery = string.Format(
                          @"SELECT TOP 1 * FROM dbo.udtf_DatosEdificacionesBarrio1( {0}, {1} )", idBarrio, annoFiscal);
                return await this.ExecuteQueryAsync<myTypes.clsInfoResumenBarrio>(sqlQuery, null);
        }

        public async Task<IEnumerable<myTypes.clsInfoResumenBarrio>>? GetBarrioEdificaciones2Info(int idBarrio, int annoFiscal)
        {
                var sqlQuery = string.Format(
                          @"SELECT TOP 1 * FROM dbo.udtf_DatosEdificacionesBarrio2( {0}, {1} )", idBarrio, annoFiscal);
                return await this.ExecuteQueryAsync<myTypes.clsInfoResumenBarrio>(sqlQuery, null);
        }

        public async Task<IEnumerable<myTypes.clsInfoResumenBarrio>>? GetBarrioEdificaciones3Info(int idBarrio, int annoFiscal)
        {
                var sqlQuery = string.Format(
                          @"SELECT TOP 1 * FROM dbo.udtf_DatosEdificacionesBarrio3( {0}, {1} )", idBarrio, annoFiscal);
                return await this.ExecuteQueryAsync<myTypes.clsInfoResumenBarrio>(sqlQuery, null);
        }

        public async Task<IEnumerable<myTypes.clsInfoResumenBarrio>>? GetBarrioEdificaciones4Info(int idBarrio, int annoFiscal)
        {
                var sqlQuery = string.Format(
                          @"SELECT TOP 1 * FROM dbo.udtf_DatosEdificacionesBarrio4( {0}, {1} )", idBarrio, annoFiscal);
                return await this.ExecuteQueryAsync<myTypes.clsInfoResumenBarrio>(sqlQuery, null);
        }

        public async Task<IEnumerable<myTypes.clsInfoResumenBarrio>>? GetBarrioDeudasInfo(int idBarrio, int annoFiscal)
        {
            var sqlQuery = string.Format(
                @"SELECT TOP 1 * FROM dbo.udtf_DatosDeudasBarrio( {0}, {1} )", idBarrio, annoFiscal);
            return await this.ExecuteQueryAsync<myTypes.clsInfoResumenBarrio>(sqlQuery, null);
        }

        public async Task<IEnumerable<myTypes.clsPropsBarrioInfo>>? GetBarrioDeudores(int idBarrio, int annoFiscal)
        {
                var sqlQuery = string.Format(
                    @"SELECT * FROM dbo.udtf_GetBarrioDeudores( {0}, {1} )", idBarrio, annoFiscal);
                return await this.ExecuteQueryAsync<myTypes.clsPropsBarrioInfo>(sqlQuery, null);
        }

        public async Task<IEnumerable<myTypes.clsPropsBarrioInfo>>? GetBarrioSolventes(int idBarrio, int annoFiscal)
        {
            var sqlQuery = string.Format(
                @"SELECT * FROM dbo.udtf_GetBarrioSolventes( {0}, {1} )", idBarrio, annoFiscal);

            return await this.ExecuteQueryAsync<myTypes.clsPropsBarrioInfo>(sqlQuery, null);
        }

        public async Task<IEnumerable<myTypes.clsPropsBarrioInfo>>? GetBarrioPropsAltoValor(int idBarrio, int annoFiscal)
        {
            var sqlQuery = string.Format(
                @"SELECT * FROM dbo.udtf_GetBarrioPrediosAltoValor( {0}, {1} )", idBarrio, annoFiscal);

            return await this.ExecuteQueryAsync<myTypes.clsPropsBarrioInfo>(sqlQuery, null);
        }
        #endregion

        #region Properties Ids
        public async Task<IEnumerable<myTypes.clsInfoResumenBarrio>>? GetBarrioResumen(List<int> idProps, int annoFiscal)
        {
            var sqlQuery = string.Format(
                @"SELECT TOP 1 * FROM dbo.udtf_DatosEstadisticosGrupo( '{0}', {1} )", string.Join(",", idProps), annoFiscal);

            return await this.ExecuteQueryAsync<myTypes.clsInfoResumenBarrio>(sqlQuery, null);
        }

        public async Task<IEnumerable<myTypes.clsInfoResumenBarrio>>? GetGrupoGenerales(List<int> idProps)
        {
            var sqlQuery = string.Format(
                @"SELECT TOP 1 * FROM dbo.udtf_DatosGeneralesGrupo( '{0}' )", string.Join(",", idProps));

            return await this.ExecuteQueryAsync<myTypes.clsInfoResumenBarrio>(sqlQuery, null);
        }

        public async Task<IEnumerable<myTypes.clsInfoResumenBarrio>>? GetGrupoIBIInfo(List<int> idProps)
        {
            var sqlQuery = string.Format(
                @"SELECT TOP 1 * FROM dbo.udtf_DatosIBIGrupo( '{0}' )", string.Join(",", idProps));

            return await this.ExecuteQueryAsync<myTypes.clsInfoResumenBarrio>(sqlQuery, null);
        }

        public async Task<IEnumerable<myTypes.clsInfoResumenBarrio>>? GetGrupoTerrenoInfo(List<int> idProps)
        {
            var sqlQuery = string.Format(
                @"SELECT TOP 1 * FROM dbo.udtf_DatosCatastralesTerrenoGrupo( '{0}' )", string.Join(",", idProps));

            return await this.ExecuteQueryAsync<myTypes.clsInfoResumenBarrio>(sqlQuery, null);
        }

        public async Task<IEnumerable<myTypes.clsInfoResumenBarrio>>? GetGrupoEdificacionesInfo(List<int> idProps)
        {
            var sqlQuery = string.Format(
                @"SELECT TOP 1 * FROM dbo.udtf_DatosEdificacionesGrupo( '{0}' )", string.Join(",", idProps));

            return await this.ExecuteQueryAsync<myTypes.clsInfoResumenBarrio>(sqlQuery, null);
        }

        public async Task<IEnumerable<myTypes.clsInfoResumenBarrio>>? GetGrupoDeudasInfo(List<int> idProps)
        {
            var sqlQuery = string.Format(
                @"SELECT TOP 1 * FROM dbo.udtf_DatosDeudasGrupo( '{0}' )", string.Join(",", idProps));

            return await this.ExecuteQueryAsync<myTypes.clsInfoResumenBarrio>(sqlQuery, null);
        }

        public async Task<IEnumerable<myTypes.clsPropsBarrioInfo>>? GetGrupoDeudores(List<int> idProps)
        {
            var sqlQuery = string.Format(
                @"SELECT * FROM dbo.udtf_GetGrupoDeudores( '{0}' )", string.Join(",", idProps));

            return await this.ExecuteQueryAsync<myTypes.clsPropsBarrioInfo>(sqlQuery, null);
        }

        public async Task<IEnumerable<myTypes.clsPropsBarrioInfo>>? GetGrupoSolventes(List<int> idProps)
        {
            var sqlQuery = string.Format(
                @"SELECT * FROM dbo.udtf_GetGrupoSolventes( '{0}' )", string.Join(",", idProps));

            return await this.ExecuteQueryAsync<myTypes.clsPropsBarrioInfo>(sqlQuery, null);
        }

        public async Task<IEnumerable<myTypes.clsPropsBarrioInfo>>? GetGrupoPropsAltoValor(List<int> idProps)
        {
            var sqlQuery = string.Format(
                @"SELECT * FROM dbo.udtf_GetGrupoPrediosAltoValor( '{0}' )", string.Join(",", idProps));

            return await this.ExecuteQueryAsync<myTypes.clsPropsBarrioInfo>(sqlQuery, null);
        }
        #endregion
    }
}
