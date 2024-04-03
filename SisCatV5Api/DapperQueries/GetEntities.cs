namespace SisCatV5Api.DapperQueries
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Dapper;
    using Microsoft.Data.SqlClient;
    using System.Configuration;
    using Entities.Models;
    using Entities.NonPersistentTypes;

    /// <summary>
    /// Querys para leer entidades SisCat completas usando Dapper "R" de CRUD
    /// </summary>
    public static partial class GetEntities
    {
        #region PROPIEDADES
        public static PD_Propiedades? GetPropiedad(int id, int userId)
        {
            try
            {
                PD_Propiedades? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<PD_Propiedades?>(string.Format("SELECT * FROM PD_Propiedades WHERE id = {0}", id)).FirstOrDefault();
                }
                return result;
            }
            catch (Exception ex)
            {
                MiscelaneousQueries.write2SisCatLog("GetPropiedad", string.Format(@"Falló al leer propiedad {0}. Error {1}", id, ex.Message), userId.ToString());
                return null;
            }
        }

        public static PD_Propiedades? GetPropiedad(string siscat, int annoFiscal, int userId)
        {
            try
            {
                PD_Propiedades? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<PD_Propiedades?>(string.Format(
                        @"SELECT * FROM PD_Propiedades WHERE codigosiscat = '{0}' AND annoFiscal = {1} AND EsIndemnizacion = 0", siscat, annoFiscal)).FirstOrDefault();
                }
                return result;
            }
            catch (Exception ex)
            {
                MiscelaneousQueries.write2SisCatLog("GetPropiedad", string.Format(@"Falló al leer propiedad {0}. Error {1}", siscat, ex.Message), userId.ToString());
                return null;
            }
        }

        public static IEnumerable<PD_Propiedades>? GetPropiedades(string siscat, int annoInicial, int annoFinal, int userId)
        {
            try
            {
                IEnumerable<PD_Propiedades>? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<PD_Propiedades>(string.Format(
                        @"SELECT * FROM PD_Propiedades WHERE codigosiscat = '{0}' AND AnnoFiscal BETWEEN {1} AND {2} AND EsIndemnizacion = 0", siscat, annoInicial, annoFinal));
                }
                return result;
            }
            catch (Exception ex)
            {
                MiscelaneousQueries.write2SisCatLog("GetPropiedades", string.Format(@"Falló al leer propiedades {0}. Error {1}", siscat, ex.Message), userId.ToString());
                return null;
            }
        }

        public static PD_Propiedades? GetPropiedadFull(int id, int userId)
        {
            try
            {
                PD_Propiedades? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<PD_Propiedades?>(string.Format("SELECT * FROM PD_Propiedades WHERE id = {0}", id)).FirstOrDefault();
                    if (result == null) return null;

                    result.PD_DatosTerreno = sqlConnection.Query<PD_DatosTerreno>(string.Format("SELECT * FROM PD_DatosTerreno WHERE IdPropiedad = {0}", id)).FirstOrDefault();
                    result.ED_Edificaciones = sqlConnection.Query<ED_Edificaciones>(string.Format("SELECT * FROM ED_Edificaciones WHERE IdPropiedad = {0}", id)).ToList();
                    result.PD_Mejoras = sqlConnection.Query<PD_Mejoras>(string.Format("SELECT * FROM PD_Mejoras WHERE IdPropiedad = {0}", id)).ToList();
                    result.PD_Maquinarias = sqlConnection.Query<PD_Maquinarias>(string.Format("SELECT * FROM PD_Maquinarias WHERE IdPropiedad = {0}", id)).ToList();
                    result.ED_Mejoras = sqlConnection.Query<ED_Mejoras>(string.Format("SELECT * FROM ED_Mejoras WHERE IdPropiedad = {0}", id)).ToList();
                    result.PD_ExencionesTributarias = sqlConnection.Query<PD_ExencionesTributarias>(string.Format("SELECT * FROM PD_ExencioneTributarias WHERE IdPropiedad = {0}", id)).ToList();
                    result.LNK_Propiedades_Propietarios = sqlConnection.Query<LNK_Propiedades_Propietarios>(string.Format("SELECT * FROM LNK_Propiedades_Propietarios WHERE IdPropiedad = {0}", id)).ToList();
                    result.PD_ParticionesRurales = sqlConnection.Query<PD_ParticionesRurales>(string.Format("SELECT * FROM PD_ParticionesRurales WHERE IdPropiedad = {0}", id)).ToList();
                    // Solo las entidades catastrales principales se leen en profundidad, el resto -colindancias, BCC, historia, vcalc, etc- se leen por demanda
                }
                return result;
            }
            catch (Exception ex)
            {
                MiscelaneousQueries.write2SisCatLog("GetPropiedadFull", string.Format(@"Falló al leer propiedad {0}. Error {1}", id, ex.Message), userId.ToString());
                return null;
            }
        }

        public static IEnumerable<PD_Historia>? GetPropiedadHistoria(string siscat, int annoFiscal, int userId)
        {
            try
            {
                IEnumerable<PD_Historia>? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<PD_Historia>(string.Format(
                        @"SELECT * FROM PD_Historia PH INNER JOIN PD_Propiedades P ON P.Id = PH.IdPropiedad WHERE codigosiscat = '{0}' AND AnnoFiscal = {1} AND EsIndemnizacion = 0"
                        , siscat, annoFiscal));
                    if (result == null) return null;
                }
                return result;
            }
            catch (Exception ex)
            {
                MiscelaneousQueries.write2SisCatLog("GetPropiedadHistoria", string.Format(@"Falló al leer historia de la propiedad {0}. Error {1}", siscat, ex.Message), userId.ToString());
                return null;
            }
        }

        public static IEnumerable<PD_Historia>? GetPropiedadHistoria(int idPropiedad, int userId)
        {
            try
            {
                IEnumerable<PD_Historia>? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<PD_Historia>(string.Format("SELECT * FROM PD_Historia WHERE Id = {0}", idPropiedad));
                    if (result == null) return null;
                }
                return result;
            }
            catch (Exception ex)
            {
                MiscelaneousQueries.write2SisCatLog("GetPropiedadHistoria", string.Format(@"Falló al leer historia de la propiedad {0}. Error {1}", idPropiedad, ex.Message), userId.ToString());
                return null;
            }
        }

        public static IEnumerable<PD_Historia>? GetPropiedadHistoriaFull(string siscat, int annoFiscal, int userId)
        {
            try
            {
                IEnumerable<PD_Historia>? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<PD_Historia>(string.Format(
                        @"SELECT * FROM PD_Historia PH INNER JOIN PD_Propiedades P ON P.Id = PH.IdPropiedad WHERE codigosiscat = '{0}' AND AnnoFiscal = {1} AND EsIndemnizacion = 0"
                        , siscat, annoFiscal));
                    if (result == null) return null;

                    foreach (var ph in result)
                    {
                        ph.PD_HistoriaDetalle = sqlConnection.Query<PD_HistoriaDetalle>(string.Format("SELECT * FROM PD_HistoriaDetalle HD WHERE IdTransaccion = {0}", ph.Id)).ToList();
                    }
                }
                return result;
            }
            catch (Exception ex)
            {
                MiscelaneousQueries.write2SisCatLog("GetPropiedadHistoriaFull", string.Format(@"Falló al leer historia de la propiedad {0}. Error {1}", siscat, ex.Message), userId.ToString());
                return null;
            }
        }

        public static IEnumerable<PD_Historia>? GetPropiedadHistoriaFull(int idPropiedad, int userId)
        {
            try
            {
                IEnumerable<PD_Historia>? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<PD_Historia>(string.Format("SELECT * FROM PD_Historia WHERE Id = {0}"
                        , idPropiedad));
                    if (result == null) return null;

                    foreach (var ph in result)
                    {
                        ph.PD_HistoriaDetalle = sqlConnection.Query<PD_HistoriaDetalle>(string.Format("SELECT * FROM PD_HistoriaDetalle HD WHERE IdTransaccion = {0}", ph.Id)).ToList();
                    }
                }
                return result;
            }
            catch (Exception ex)
            {
                MiscelaneousQueries.write2SisCatLog("GetPropiedadHistoriaFull", string.Format(@"Falló al leer historia de la propiedad {0}. Error {1}", idPropiedad, ex.Message), userId.ToString());
                return null;
            }
        }

        public static double? GetTotalAreaEdificada(int IdProp)
        {
            try
            {
                double? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<double?>(string.Format(@"SELECT SUM(SuperficieConstruida) FROM ED_Edificaciones E WHERE E.IdPropiedad = {0} ", IdProp)).FirstOrDefault();
                }
                return result;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        #endregion PROPIEDADES

        #region EDIFICACIONES
        public static ED_Edificaciones? GetEdificacion(int idPropiedad, string siscatcode, int userId)
        {
            if (string.IsNullOrEmpty(siscatcode)) return null;
            try
            {
                ED_Edificaciones? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<ED_Edificaciones?>(string.Format("SELECT * FROM ED_Edificaciones WHERE IdPropiedad = {0} AND CodigoSisCat = '{1}'", idPropiedad, siscatcode)).FirstOrDefault();
                }
                return result;
            }
            catch (Exception ex)
            {
                MiscelaneousQueries.write2SisCatLog("GetEdificacion", string.Format(@"Falló al leer edificación de la propiedad {0}. Error {1}", idPropiedad, ex.Message), userId.ToString());
                return null;
            }
        }

        public static ED_Edificaciones? GetEdificacion(int IdEdificacion, int userId)
        {
            try
            {
                ED_Edificaciones? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<ED_Edificaciones?>(string.Format("SELECT * FROM ED_Edificaciones WHERE Id = {0} ", IdEdificacion)).FirstOrDefault();
                }
                return result;
            }
            catch (Exception ex)
            {
                MiscelaneousQueries.write2SisCatLog("GetEdificacion", string.Format(@"Falló al leer edificación {0}. Error {1}", IdEdificacion, ex.Message), userId.ToString());
                return null;
            }
        }

        public static IEnumerable<ED_Edificaciones>? GetEdificacionesPropiedad(string siscat, int annoFiscal, int userId)
        {
            try
            {
                IEnumerable<ED_Edificaciones>? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<ED_Edificaciones>(string.Format(
                            @"SELECT * FROM ed_edificaciones E INNER JOIN PD_Propiedades P ON P.Id = E.IdPropiedad WHERE P.codigosiscat = '{0}' AND P.AnnoFiscal = {1} AND EsIndemnizacion = 0", siscat, annoFiscal));
                }
                return result;
            }
            catch (Exception ex)
            {
                MiscelaneousQueries.write2SisCatLog("GetEdificacionesPropiedad", string.Format(@"Falló al leer edificaciones de propiedad {0}. Error {1}", siscat, ex.Message), userId.ToString());
                return null;
            }
        }

        public static IEnumerable<ED_Edificaciones>? GetEdificacionesPropiedad(int idPropiedad, int userId)
        {
            try
            {
                IEnumerable<ED_Edificaciones>? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<ED_Edificaciones>(string.Format(@"SELECT * FROM ed_edificaciones E WHERE e.IdPropiedad = {0} AND EsIndemnizacion = 0", idPropiedad));
                }
                return result;
            }
            catch (Exception ex)
            {
                MiscelaneousQueries.write2SisCatLog("GetEdificacionesPropiedad", string.Format(@"Falló al leer edificaciones de propiedad {0}. Error {1}", idPropiedad, ex.Message), userId.ToString());
                return null;
            }
        }

        #endregion EDIFICACIONES

        #region MEJORAS AL TERRENO
        public static IEnumerable<PD_Mejoras>? GetMejorasPropiedad(string siscat, int annoFiscal, int userId)
        {
            try
            {
                IEnumerable<PD_Mejoras>? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<PD_Mejoras>(string.Format(
                            @"SELECT * FROM PD_Mejoras E INNER JOIN PD_Propiedades P ON P.Id = E.IdPropiedad WHERE P.codigosiscat = '{0}' AND P.AnnoFiscal = {1} AND EsIndemnizacion = 0", siscat, annoFiscal));
                }
                return result;
            }
            catch (Exception ex)
            {
                MiscelaneousQueries.write2SisCatLog("GetMejorasPropiedad", string.Format(@"Falló al leer mejoras de propiedad {0}. Error {1}", siscat, ex.Message), userId.ToString());
                return null;
            }
        }

        public static IEnumerable<PD_Mejoras>? GetMejorasPropiedad(int idPropiedad, int userId)
        {
            try
            {
                IEnumerable<PD_Mejoras>? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<PD_Mejoras>(string.Format(@"SELECT * FROM PD_Mejoras E WHERE e.IdPropiedad = {0} AND EsIndemnizacion = 0", idPropiedad));
                }
                return result;
            }
            catch (Exception ex)
            {
                MiscelaneousQueries.write2SisCatLog("GetMejorasPropiedad", string.Format(@"Falló al leer mejoras de propiedad {0}. Error {1}", idPropiedad, ex.Message), userId.ToString());
                return null;
            }
        }

        #endregion MEJORAS AL TERRENO

        #region MAQUINARIAS
        public static IEnumerable<PD_Maquinarias>? GetMaquinariasPropiedad(string siscat, int annoFiscal, int userId)
        {
            try
            {
                IEnumerable<PD_Maquinarias>? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<PD_Maquinarias>(string.Format(
                            @"SELECT * FROM PD_Maquinarias E INNER JOIN PD_Propiedades P ON P.Id = E.IdPropiedad WHERE P.codigosiscat = '{0}' AND P.AnnoFiscal = {1} AND EsIndemnizacion = 0", siscat, annoFiscal));
                }
                return result;
            }
            catch (Exception ex)
            {
                MiscelaneousQueries.write2SisCatLog("GetMaquinariasPropiedad", string.Format(@"Falló al leer Maquinarias de propiedad {0}. Error {1}", siscat, ex.Message), userId.ToString());
                return null;
            }
        }

        public static IEnumerable<PD_Maquinarias>? GetMaquinariasPropiedad(int idPropiedad, int userId)
        {
            try
            {
                IEnumerable<PD_Maquinarias>? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<PD_Maquinarias>(string.Format(@"SELECT * FROM PD_Maquinarias E WHERE e.IdPropiedad = {0} AND EsIndemnizacion = 0", idPropiedad));
                }
                return result;
            }
            catch (Exception ex)
            {
                MiscelaneousQueries.write2SisCatLog("GetMaquinariasPropiedad", string.Format(@"Falló al leer Maquinarias de propiedad {0}. Error {1}", idPropiedad, ex.Message), userId.ToString());
                return null;
            }
        }

        #endregion MEJORAS AL TERRENO

        #region DASHBOARD DE UNA PROPIEDAD

        // Button Fisico
        public static IEnumerable<Entities.NonPersistentTypes.myTypes.clsCambioFisico>? GetPropiedadCambiosFisicos(string siscat, int annoFiscal, int userId)
        {
            try
            {
                IEnumerable<myTypes.clsCambioFisico>? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<myTypes.clsCambioFisico>(string.Format(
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
                        , siscat, annoFiscal));
                    if (result == null) return null;
                }
                return result;
            }
            catch (Exception ex)
            {
                MiscelaneousQueries.write2SisCatLog("GetPropiedadCambios", string.Format(@"Falló al determinar cambios fisicos en la propiedad {0}. Error {1}", siscat, ex.Message), userId.ToString());
                return null;
            }
        }

        //Button Recaudatorio
        public static IEnumerable<VCalc_Propiedades>? GetPropiedadValoresCatastrales(string siscat, int annoInicial, int annoFinal, int userId)
        {
            try
            {
                IEnumerable<VCalc_Propiedades>? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<VCalc_Propiedades>(string.Format(
                            @"SELECT * FROM VCalc_Propiedades V INNER JOIN PD_Propiedades P ON P.Id = V.IdPropiedad WHERE P.codigosiscat = '{0}' AND P.AnnoFiscal BETWEEN {1} AND {2} AND EsIndemnizacion = 0"
                            , siscat, annoInicial, annoFinal));
                }
                return result;
            }
            catch (Exception ex)
            {
                MiscelaneousQueries.write2SisCatLog("GetPropiedades", string.Format(@"Falló al leer propiedades {0}. Error {1}", siscat, ex.Message), userId.ToString());
                return null;
            }
        }

        public static IEnumerable<VCalc_IBI>? GetPropiedadIBI(string siscat, int annoInicial, int annoFinal, int userId)
        {
            try
            {
                IEnumerable<VCalc_IBI>? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<VCalc_IBI>(string.Format(
                            @"SELECT * FROM Vcalc_IBI I INNER JOIN PD_Propiedades P ON P.Id = I.IdPropiedad WHERE P.codigosiscat = '{0}' AND P.AnnoFiscal BETWEEN {1} AND {2} AND EsIndemnizacion = 0"
                            , siscat, annoInicial, annoFinal));
                }
                return result;
            }
            catch (Exception ex)
            {
                MiscelaneousQueries.write2SisCatLog("GetPropiedades", string.Format(@"Falló al leer propiedades {0}. Error {1}", siscat, ex.Message), userId.ToString());
                return null;
            }
        }

        public static IEnumerable<V_SUAM_Deudas>? GetPropiedadDeudas(string siscat, int annoInicial, int annoFinal, int userId)
        {
            try
            {
                IEnumerable<V_SUAM_Deudas>? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<V_SUAM_Deudas>(string.Format(
                            @"SELECT * FROM V_SUAM_Deudas SD WHERE SD.codigosiscat = '{0}' AND SD.AnnoFiscal BETWEEN {1} AND {2}", siscat, annoInicial, annoFinal));
                }
                return result;
            }
            catch (Exception ex)
            {
                MiscelaneousQueries.write2SisCatLog("GetPropiedadDeudas", string.Format(@"Falló al leer deudas de propiedad {0}. Error {1}", siscat, ex.Message), userId.ToString());
                return null;
            }
        }

        //Button Legales
        public static IEnumerable<myTypes.clsCambioLegal>? GetPropiedadCambiosLegales(string siscat, int annoFiscal, int userId)
        {
            try
            {
                IEnumerable<myTypes.clsCambioLegal>? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<myTypes.clsCambioLegal>(string.Format(
                        @"  SELECT 'CONTRIBUYENTE' AS Entidad, CONVERT, VARCHAR(36), P.IdContribuyente) AS entidadId, P.CodigoSisCat AS entidadDescip, 'MODIFICADA(IdContribuyente)'
                            FROM PD_PROPIEDADES P INNER JOIN PD_Propiedades P1 ON P.CodigoSisCat = P1.CodigoSisCat AND P1.AnnoFiscal = P.AnnoFiscal-1
	                            INNER JOIN PD_DatosTerreno DT ON DT.IdPropiedad = P.ID INNER JOIN PD_DatosTerreno DT1 ON DT1.IdPropiedad = P1.ID 
                            WHERE P.CodigoSisCat = '{0}' AND P.AnnoFiscal = {1}
	                            AND (DT.Superficie_Cartografica <> DT1.Superficie_Cartografica OR DT.Superficie_Legal <> DT1.Superficie_Legal)
                            -- PROPIETARIOS
                            SELECT 'PROPIETS' AS Entidad, CONVERT, VARCHAR(36), LP.IdPropietario), RC.PROPIETARIO AS entidadDescip, 'NUEVA'
                            FROM LNK_Propiedades_Propietarios LP INNER JOIN PD_Propiedades P ON P.ID = LP.IdPropiedad
	                            INNER JOIN SUAM.V_SUAM_REGISTRO_CONBTRIBUYENTES RC ON RC.IDPROPIETARIO = LP.IdPropietario
                            WHERE P.CodigoSisCat = '{0}' AND P.AnnoFiscal = {1}
	                            AND NOT EXISTS(SELECT 1 FROM LNK_Propiedades_Propietarios LP1 INNER JOIN PD_Propiedades P1 ON P1.ID = LP1.IdPropiedad 
					                            WHERE P1.CodigoSisCat = P.CodigoSisCat AND P1.AnnoFiscal = P.AnnoFiscal - 1 AND LP.IdPropietario = LP1.IdPropietario)
                            UNION
                            SELECT 'PROPIETS' AS Entidad, CONVERT, VARCHAR(36), LP.IdPropietario) AS entidadId, RC.PROPIETARIO AS entidadDescip, 'BORRADA'
                            FROM LNK_Propiedades_Propietarios LP INNER JOIN PD_Propiedades P ON P.ID = LP.IdPropiedad
	                            INNER JOIN SUAM.V_SUAM_REGISTRO_CONBTRIBUYENTES RC ON RC.IDPROPIETARIO = LP.IdPropietario
                            WHERE P.CodigoSisCat = '{0}' AND P.AnnoFiscal = {1}-1
	                            AND NOT EXISTS(SELECT 1 FROM LNK_Propiedades_Propietarios LP1 INNER JOIN PD_Propiedades P1 ON P1.ID = LP1.IdPropiedad 
					                            WHERE P1.CodigoSisCat = P.CodigoSisCat AND P1.AnnoFiscal = {1} AND LP.IdPropietario = LP1.IdPropietario)
                            UNION
                            SELECT 'PROPIETS' AS Entidad, CONVERT, VARCHAR(36), LP.IdPropietario), RC.PROPIETARIO AS entidadDescip, 'MODIFICADA(Porcentaje)'
                            FROM LNK_Propiedades_Propietarios LP INNER JOIN PD_Propiedades P ON P.ID = LP.IdPropiedad
	                            INNER JOIN SUAM.V_SUAM_REGISTRO_CONBTRIBUYENTES RC ON RC.IDPROPIETARIO = LP.IdPropietario
                            WHERE P.CodigoSisCat = '{0}' AND P.AnnoFiscal = {1}
	                            AND EXISTS(SELECT 1 FROM LNK_Propiedades_Propietarios LP1 INNER JOIN PD_Propiedades P1 ON P1.ID = LP1.IdPropiedad 
					                            WHERE P1.CodigoSisCat = P.CodigoSisCat AND P1.AnnoFiscal = P.AnnoFiscal - 1 AND LP.IdPropietario = LP1.IdPropietario
						                            AND LP.PorcentajeParticipacion <> LP1.PorcentajeParticipacion)
                            UNION
                            -- PROPIETARIOS
                            SELECT 'EXENCIONES' AS Entidad, RX.Siglas AS entidadId, RX.Descripcion AS entidadDescip, 'NUEVA'
                            FROM PD_ExencionesTributarias X INNER JOIN PD_Propiedades P ON P.ID = X.IdPropiedad
	                            INNER JOIN REF_Exenciones_Propiedad_335 RX ON RX.ID = X.Ref_Beneficio
                            WHERE P.CodigoSisCat = '{0}' AND P.AnnoFiscal = {1}
	                            AND NOT EXISTS(SELECT 1 FROM PD_ExencionesTributarias X1 INNER JOIN PD_Propiedades P1 ON P1.ID = X1.IdPropiedad 
					                            WHERE P1.CodigoSisCat = P.CodigoSisCat AND P1.AnnoFiscal = P.AnnoFiscal - 1 AND X.Ref_Beneficio = X1.Ref_Beneficio)
                            UNION
                            SELECT 'EXENCIONES' AS Entidad, RX.Siglas AS entidadId, RX.Descripcion AS entidadDescip, 'BORRADA'
                            FROM PD_ExencionesTributarias X INNER JOIN PD_Propiedades P ON P.ID = X.IdPropiedad
	                            INNER JOIN REF_Exenciones_Propiedad_335 RX ON RX.ID = X.Ref_Beneficio
                            WHERE P.CodigoSisCat = '{0}' AND P.AnnoFiscal = {1}-1
	                            AND NOT EXISTS(SELECT 1 FROM PD_ExencionesTributarias X1 INNER JOIN PD_Propiedades P1 ON P1.ID = X1.IdPropiedad 
					                            WHERE P1.CodigoSisCat = P.CodigoSisCat AND P1.AnnoFiscal = {1} AND X.Ref_Beneficio = X1.Ref_Beneficio)
                            UNION
                            SELECT 'EXENCIONES' AS Entidad, RX.Siglas AS entidadId, RX.Descripcion AS entidadDescip, 'MODIFICADA(Fecha_Fin_Beneficio)'
                            FROM PD_ExencionesTributarias X INNER JOIN PD_Propiedades P ON P.ID = X.IdPropiedad
	                            INNER JOIN REF_Exenciones_Propiedad_335 RX ON RX.ID = X.Ref_Beneficio
                            WHERE P.CodigoSisCat = '{0}' AND P.AnnoFiscal = {1}
	                            AND EXISTS(SELECT 1 FROM PD_ExencionesTributarias X1 INNER JOIN PD_Propiedades P1 ON P1.ID = X1.IdPropiedad 
					                            WHERE P1.CodigoSisCat = P.CodigoSisCat AND P1.AnnoFiscal = P.AnnoFiscal - 1 AND X.Ref_Beneficio = X1.Ref_Beneficio
						                            AND X.Fecha_Fin_Beneficio <> X1.Fecha_Fin_Beneficio)"
                        , siscat, annoFiscal));
                    if (result == null) return null;
                }
                return result;
            }
            catch (Exception ex)
            {
                MiscelaneousQueries.write2SisCatLog("GetPropiedadCambios", string.Format(@"Falló al determinar cambios fisicos en la propiedad {0}. Error {1}", siscat, ex.Message), userId.ToString());
                return null;
            }
        }

        #endregion DASHBOARD DE UNA PROPIEDAD

        #region DASHBOARD DE GRUPOS

        // Button Valoracion: HELPERS PARA DETERMINACION DE CBU DEL ENTORNO
        public static IEnumerable<myTypes.clsCBUEdifHelpInfo>? GetCBUEdifHelp(int idBarrio, int? idManzana, string interval, int tipo, int annoFiscal)
        {
            try
            {
                IEnumerable<myTypes.clsCBUEdifHelpInfo>? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    var minmax = sqlConnection.Query<myTypes.clsCBUEdifHelpInfo>(
                                    string.Format(@"SELECT CAST(0 AS INT) AS Orden, COUNT(*) AS Cantidad, AVG(ValorEdificaciones/Superficie_Edificada) AS CBU
                                                        , MIN(ValorEdificaciones/Superficie_Edificada) AS Min, MAX(ValorEdificaciones/Superficie_Edificada) AS Max
                                                    FROM VCalc_Propiedades V INNER JOIN PD_Propiedades  P ON P.Id = V.IdPropiedad
                                                    WHERE {0} AND AnnoFiscal = {1} AND ValorEdificaciones > 0 AND Superficie_Edificada > 0"
                                    , (idManzana == null ? "idBarrio = " + idBarrio.ToString() : "idManzana = " + idManzana.ToString()), annoFiscal)).FirstOrDefault();
                    if (minmax == null) return null;

                    result = sqlConnection.Query<myTypes.clsCBUEdifHelpInfo>(
                        string.Format(@"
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
                            , minmax.Min, minmax.Max, interval, (idManzana == null ? "idBarrio = " + idBarrio.ToString() : "idManzana = " + idManzana.ToString()))).AsEnumerable();
                }
                return result;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public static IEnumerable<myTypes.clsCBUEdifHelpInfo>? GetCBUEdifHelpPorBarrio(int barrio, string interval, int tipo, double amplitud, int annoFiscal)
        {
            try
            {
                IEnumerable<myTypes.clsCBUEdifHelpInfo>? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    var minmax = sqlConnection.Query<myTypes.clsCBUEdifHelpInfo>(
                            string.Format(@"SELECT CAST(0 AS INT) AS Orden, COUNT(*) AS Cantidad, AVG(ValorEdificaciones/Superficie_Edificada) AS CBU
                                                , MIN(ValorEdificaciones/Superficie_Edificada) AS Min, MAX(ValorEdificaciones/Superficie_Edificada) AS Max
                                            FROM VCalc_Propiedades V INNER JOIN PD_Propiedades  P ON P.Id = V.IdPropiedad
                                            WHERE P.idBarrio = {0} AND P.AnnoFiscal = {1} AND ValorEdificaciones > 0 AND Superficie_Edificada > 0", barrio, annoFiscal)).FirstOrDefault();
                    if (minmax == null) return null;

                    if (amplitud == -1) amplitud = 10.0 / minmax.Cantidad; //forzar 1 en caso de barrios

                    result = sqlConnection.Query<myTypes.clsCBUEdifHelpInfo>(
                        string.Format(@"
                            DECLARE @start INT = {0}
                            DECLARE @end INT = {1}
                            DECLARE @increment INT = {2}
	                        DECLARE @clusternumber INT = CAST({3} * {4} AS INT)

                            ;WITH RANGES
                            AS
                            (
                                SELECT @start [From], @start + @increment [To] 
                                UNION ALL 
                                SELECT [To], [To] + @increment 
                                FROM   [RANGES]  WHERE  [To] < @end 
                            )
                            SELECT CAST(0 AS INT) AS Orden, COUNT(*) AS Cantidad, AVG(ValorEdificaciones/Superficie_Edificada) AS CBU
                                , MIN(ValorEdificaciones/Superficie_Edificada) AS Min, MAX(ValorEdificaciones/Superficie_Edificada) AS Max
                            FROM VCalc_Propiedades V INNER JOIN PD_Propiedades  P ON P.Id = V.IdPropiedad
                            WHERE P.idBarrio = {5} AND P.AnnoFiscal = {6} AND ValorEdificaciones > 0  AND Superficie_Edificada > 0
                            UNION
                            SELECT 1, COUNT(*) [RecordCount], R.[To], R.[From], NULL
                            FROM [RANGES] R
	                            LEFT JOIN VCalc_Propiedades V ON ValorEdificaciones/Superficie_Edificada >= R.[From] AND ValorEdificaciones/Superficie_Edificada < R.[To]
	                            INNER JOIN PD_Propiedades  P ON P.Id = V.IdPropiedad
                            WHERE P.idBarrio = {5} AND P.AnnoFiscal = {6} AND ValorEdificaciones > 0  AND Superficie_Edificada > 0
                            GROUP BY R.[From], R.[To] HAVING COUNT(*) > @clusternumber
                            ORDER BY 2 DESC
                            OPTION (maxrecursion 0)", minmax.Min, minmax.Max, interval, minmax.Cantidad, amplitud, barrio, annoFiscal)).AsEnumerable();
                }
                return result;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public static IEnumerable<myTypes.clsTypeEdifHelpInfo>? GetTypeEdifHelp(int idBarrio, int? idManzana, int tipo, double amplitud, int annoFiscal)
        {
            try
            {
                IEnumerable<myTypes.clsTypeEdifHelpInfo>? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    var minmax = sqlConnection.Query<myTypes.clsTypeEdifHelpInfo>(
                        string.Format(@" SELECT CAST(0 AS INT) AS Orden, COUNT(*) AS Cantidad
                                            , AVG(CAST(dbo.udf_GetTipologiaFromCBU(ValorEdificaciones/Superficie_Edificada, {1}) AS FLOAT)) AS Promedio
                                            , MIN(dbo.udf_GetTipologiaFromCBU(ValorEdificaciones/Superficie_Edificada, {1})) AS Min
                                            , MAX(dbo.udf_GetTipologiaFromCBU(ValorEdificaciones/Superficie_Edificada, {1})) AS Max
                            FROM VCalc_Propiedades V INNER JOIN PD_Propiedades  P ON P.Id = V.IdPropiedad
                            WHERE {0} AND AnnoFiscal = {1} AND ValorEdificaciones > 0 AND Superficie_Edificada > 0"
                            , (idManzana == null ? "idBarrio = " + idBarrio.ToString() : "idManzana = " + idManzana.ToString()), annoFiscal)).FirstOrDefault();
                    if (minmax == null) return null;

                    if (amplitud == -1) amplitud = 10 / minmax.Cantidad; //forzar 1 en caso de barrios

                    result = sqlConnection.Query<myTypes.clsTypeEdifHelpInfo>(
                       string.Format(@"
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
                        END", minmax.Min, minmax.Max, minmax.Cantidad, amplitud, (idManzana == null ? "idBarrio = " + idBarrio.ToString() : "idManzana = " + idManzana.ToString()), annoFiscal)).AsEnumerable();
                }
                return result;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public static IEnumerable<myTypes.clsTypeEdifHelpInfo>? GetTypeEdifHelpPorBarrio(int barrio, int tipo, double amplitud, int annoFiscal)
        {
            try
            {
                IEnumerable<myTypes.clsTypeEdifHelpInfo>? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    var minmax = sqlConnection.Query<myTypes.clsTypeEdifHelpInfo>(
                        string.Format(@" SELECT CAST(0 AS INT) AS Orden, COUNT(*) AS Cantidad
                                , AVG(CAST(dbo.udf_GetTipologiaFromCBU(ValorEdificaciones/Superficie_Edificada, {1}) AS FLOAT)) AS Promedio
                                , MIN(dbo.udf_GetTipologiaFromCBU(ValorEdificaciones/Superficie_Edificada, {1})) AS Min
                                , MAX(dbo.udf_GetTipologiaFromCBU(ValorEdificaciones/Superficie_Edificada, {1})) AS Max
                            FROM VCalc_Propiedades V INNER JOIN PD_Propiedades  P ON P.Id = V.IdPropiedad
                            WHERE P.idBarrio = {0} AND P.AnnoFiscal = {1} AND ValorEdificaciones > 0 AND Superficie_Edificada > 0"
                        , barrio, annoFiscal)).FirstOrDefault();
                    if (minmax == null) return null;

                    if (amplitud == -1) amplitud = 10.0 / minmax.Cantidad; //forzar 5 en caso de barrios

                    result = sqlConnection.Query<myTypes.clsTypeEdifHelpInfo>(
                       string.Format(@"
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
		                        , MAX(dbo.udf_GetTipologiaFromCBU(ValorEdificaciones/Superficie_Edificada, {5})) AS MaxFROM VCalc_Propiedades V INNER JOIN PD_Propiedades  P ON P.Id = V.IdPropiedad
	                        WHERE P.idBarrio = {4} AND P.AnnoFiscal = {5} AND ValorEdificaciones > 0 AND Superficie_Edificada > 0
	                        UNION
	                        SELECT 1, COUNT(*) [RecordCount], R.[To], R.[From], NULL
	                        FROM [RANGES] R
		                        LEFT JOIN VCalc_Propiedades V ON dbo.udf_GetTipologiaFromCBU(ValorEdificaciones/Superficie_Edificada, {5}) >= R.[From] 
										                        AND dbo.udf_GetTipologiaFromCBU(ValorEdificaciones/Superficie_Edificada, {5}) < R.[To]
		                        INNER JOIN PD_Propiedades  P ON P.Id = V.IdPropiedad
	                        WHERE P.idBarrio = {4} AND P.AnnoFiscal = {5} AND ValorEdificaciones > 0  AND Superficie_Edificada > 0
	                        GROUP BY R.[From], R.[To] HAVING COUNT(*) >= @clusternumber
	                        ORDER BY 2 DESC
	                        OPTION (maxrecursion 0)
                        END", minmax.Min, minmax.Max, minmax.Cantidad, amplitud, barrio, annoFiscal)).AsEnumerable();
                }
                return result;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public static IEnumerable<myTypes.clsCBUEdifHelpInfo>? GetCBUNetoHelp(int idBarrio, int? idManzana, string interval, int tipo, int annoFiscal)
        {
            try
            {
                IEnumerable<myTypes.clsCBUEdifHelpInfo>? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    var minmax = sqlConnection.Query<myTypes.clsCBUEdifHelpInfo>(
                                    string.Format(@"SELECT CAST(0 AS INT) AS Orden, COUNT(*) AS Cantidad, AVG(ValorNeto/Superficie) AS CBU
                                                        , MIN(ValorNeto/Superficie) AS Min, MAX(ValorNeto/Superficie) AS Max
                                                    FROM VCalc_Propiedades V INNER JOIN PD_Propiedades  P ON P.Id = V.IdPropiedad
                                                    WHERE {0} AND P.AnnoFiscal = {1} AND ValorNeto > 0"
                                    , (idManzana == null ? "idBarrio = " + idBarrio.ToString() : "idManzana = " + idManzana.ToString()), annoFiscal)).FirstOrDefault();
                    if (minmax == null) return null;

                    result = sqlConnection.Query<myTypes.clsCBUEdifHelpInfo>(
                        string.Format(@"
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
                                    , AVG(ValorNeto/Superficie) AS CBU
                                    , MIN(ValorNeto/Superficie) AS Min
                                    , MAX(ValorNeto/Superficie) AS Max
                            FROM VCalc_Propiedades V INNER JOIN PD_Propiedades  P ON P.Id = V.IdPropiedad
                            WHERE {3} AND P.AnnoFiscal = {4} AND ValorNeto > 0
                            UNION
                            SELECT 1, COUNT(*) [RecordCount], R.[To], R.[From], NULL
                            FROM [RANGES] R
	                            LEFT JOIN VCalc_Propiedades V ON ValorNeto/Superficie >= R.[From] AND ValorNeto/Superficie < R.[To]
	                            INNER JOIN PD_Propiedades  P ON P.Id = V.IdPropiedad
                            WHERE {3} AND P.AnnoFiscal = {4} AND ValorNeto > 0
                            GROUP BY R.[From], R.[To] HAVING COUNT(*) > 2
                            ORDER BY 2 DESC
                            OPTION (maxrecursion 0)", minmax.Min, minmax.Max, interval, (idManzana == null ? "idBarrio = " + idBarrio.ToString() : "idManzana = " + idManzana.ToString()), annoFiscal)).AsEnumerable();
                }
                return result;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        #endregion DASHBOARD DE GRUPOS

    }
}
