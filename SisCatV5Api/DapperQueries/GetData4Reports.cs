namespace SisCatV5Api.DapperQueries
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Dapper;
    using System.Data;
    using Microsoft.Data.SqlClient;
    using Entities.Models;

    /// <summary>
    /// Querys para leer entidades SisCat completas usando Dapper "R" de CRUD
    /// </summary>
    public static partial class GetData4Reports
    {
        #region PROPIEDADES

        public static VR_PREDIOS? GetPropiedad4Report(int id, int userId)
        {
            try
            {
                VR_PREDIOS? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<VR_PREDIOS?>(string.Format("SELECT * FROM VR_PREDIOS WHERE idpropiedad = {0}", id)).FirstOrDefault();
                }
                return result;
            }
            catch (Exception ex)
            {
                MiscelaneousQueries.write2SisCatLog("GetPropiedad4Report", string.Format(@"Falló al leer propiedad {0}. Error {1}", id, ex.Message), userId.ToString());
                return null;
            }
        }

        public static VR_PREDIOS? GetPropiedad4Report(string siscat, int annoFiscal, int userId)
        {
            try
            {
                VR_PREDIOS? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<VR_PREDIOS?>(string.Format(
                        @"SELECT * FROM VR_PREDIOS WHERE codigosiscat = '{0}' AND annoFiscal = {1} AND EsIndemnizacion = 0", siscat, annoFiscal)).FirstOrDefault();
                }
                return result;
            }
            catch (Exception ex)
            {
                MiscelaneousQueries.write2SisCatLog("GetPropiedad4Reports", string.Format(@"Falló al leer propiedad {0}. Error {1}", siscat, ex.Message), userId.ToString());
                return null;
            }
        }

        public static IEnumerable<VR_PREDIOS>? GetPropiedades4Report(string siscat, int annoInicial, int annoFinal, int userId)
        {
            try
            {
                IEnumerable<VR_PREDIOS>? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<VR_PREDIOS>(string.Format(
                        @"SELECT * FROM VR_PREDIOS WHERE codigosiscat = '{0}' AND AnnoFiscal BETWEEN {1} AND {2} AND EsIndemnizacion = 0", siscat, annoInicial, annoFinal));
                }
                return result;
            }
            catch (Exception ex)
            {
                MiscelaneousQueries.write2SisCatLog("GetPropiedades4Report", string.Format(@"Falló al leer propiedades {0}. Error {1}", siscat, ex.Message), userId.ToString());
                return null;
            }
        }

        public static IEnumerable<VR_PREDIOS>? GetPropiedadesManzana4Report(int idManzana, int annoFiscal, int userId)
        {
            try
            {
                IEnumerable<VR_PREDIOS>? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<VR_PREDIOS>(string.Format(
                        @"SELECT * FROM VR_PREDIOS WHERE IdManzana = {0} AND AnnoFiscal = {1} AND EsIndemnizacion = 0", idManzana, annoFiscal));
                }
                return result;
            }
            catch (Exception ex)
            {
                MiscelaneousQueries.write2SisCatLog("GetPropiedadesManzana4Report", string.Format(@"Falló al leer propiedades de manzana {0}. Error {1}", idManzana, ex.Message), userId.ToString());
                return null;
            }
        }

        public static IEnumerable<VR_PREDIOS>? GetPropiedadesBarrio4Report(int idBarrio, int annoFiscal, int userId)
        {
            try
            {
                IEnumerable<VR_PREDIOS>? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<VR_PREDIOS>(string.Format(
                        @"SELECT * FROM VR_PREDIOS WHERE IdBarrio = {0} AND AnnoFiscal = {1} AND EsIndemnizacion = 0", idBarrio, annoFiscal));
                }
                return result;
            }
            catch (Exception ex)
            {
                MiscelaneousQueries.write2SisCatLog("GetPropiedadesBarrio4Report", string.Format(@"Falló al leer propiedades de barrio {0}. Error {1}", idBarrio, ex.Message), userId.ToString());
                return null;
            }
        }

        #endregion PROPIEDADES

        #region EDIFICACIONES
        public static VR_EDIFICACIONES? GetEdificacion4Report(int id, int userId)
        {
            try
            {
                VR_EDIFICACIONES? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<VR_EDIFICACIONES?>(string.Format("SELECT * FROM VR_EDIFICACIONES WHERE IDEDIFICACION = {0}", id)).FirstOrDefault();
                }
                return result;
            }
            catch (Exception ex)
            {
                MiscelaneousQueries.write2SisCatLog("GetEdificacion4Report", string.Format(@"Falló al leer propiedad {0}. Error {1}", id, ex.Message), userId.ToString());
                return null;
            }
        }

        public static VR_EDIFICACIONES? GetEdificacion4Report(string prop_siscat, int annoFiscal, string edif_siscat, int userId)
        {
            try
            {
                VR_EDIFICACIONES? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<VR_EDIFICACIONES?>(string.Format(
                        @"SELECT * FROM VR_EDIFICACIONES VE INNER JOIN PD_PROPIEDADES P ON P.ID = VE.IDPROPIEDAD  WHERE P.codigosiscat = '{0}' AND P.annoFiscal = {1} 
                                AND E.CODIGOSISCAT = {2} AND P.EsIndemnizacion = 0", prop_siscat, annoFiscal, edif_siscat)).FirstOrDefault();
                }
                return result;
            }
            catch (Exception ex)
            {
                MiscelaneousQueries.write2SisCatLog("GetEdificacion4Reports", string.Format(@"Falló al leer propiedad {0}. Error {1}", prop_siscat, ex.Message), userId.ToString());
                return null;
            }
        }
        public static VR_EDIFICACIONES? GetEdificacion4Report(int idpropiedad, string edif_siscat, int userId)
        {
            try
            {
                VR_EDIFICACIONES? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<VR_EDIFICACIONES?>(string.Format(
                        @"SELECT * FROM VR_EDIFICACIONES VE WHERE E.IdPropiedad = '{0}' AND E.CODIGOSISCAT = {1} AND P.EsIndemnizacion = 0", idpropiedad, edif_siscat)).FirstOrDefault();
                }
                return result;
            }
            catch (Exception ex)
            {
                MiscelaneousQueries.write2SisCatLog("GetEdificacion4Reports", string.Format(@"Falló al leer propiedad {0}. Error {1}", idpropiedad, ex.Message), userId.ToString());
                return null;
            }
        }

        public static IEnumerable<VR_EDIFICACIONES>? GetEdificaciones4Report(string siscat, int annoInicial, int annoFinal, int userId)
        {
            try
            {
                IEnumerable<VR_EDIFICACIONES>? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<VR_EDIFICACIONES>(string.Format(
                        @"SELECT * FROM VR_EDIFICACIONES WHERE codigosiscat = '{0}' AND AnnoFiscal BETWEEN {1} AND {2} AND EsIndemnizacion = 0", siscat, annoInicial, annoFinal));
                }
                return result;
            }
            catch (Exception ex)
            {
                MiscelaneousQueries.write2SisCatLog("GetEdificaciones4Report", string.Format(@"Falló al leer propiedades {0}. Error {1}", siscat, ex.Message), userId.ToString());
                return null;
            }
        }

        public static IEnumerable<VR_EDIFICACIONES>? GetEdificacionesManzana4Report(int idManzana, int annoFiscal, int userId)
        {
            try
            {
                IEnumerable<VR_EDIFICACIONES>? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<VR_EDIFICACIONES>(string.Format(
                        @"SELECT * FROM VR_EDIFICACIONES WHERE IdManzana = {0} AND AnnoFiscal = {1} AND EsIndemnizacion = 0", idManzana, annoFiscal));
                }
                return result;
            }
            catch (Exception ex)
            {
                MiscelaneousQueries.write2SisCatLog("GetEdificacionesManzana4Report", string.Format(@"Falló al leer edificaciones de manzana {0}. Error {1}", idManzana, ex.Message), userId.ToString());
                return null;
            }
        }

        public static IEnumerable<VR_EDIFICACIONES>? GetEdificacionesBarrio4Report(int idBarrio, int annoFiscal, int userId)
        {
            try
            {
                IEnumerable<VR_EDIFICACIONES>? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<VR_EDIFICACIONES>(string.Format(
                        @"SELECT * FROM VR_EDIFICACIONES WHERE IdBarrio = {0} AND AnnoFiscal = {1} AND EsIndemnizacion = 0", idBarrio, annoFiscal));
                }
                return result;
            }
            catch (Exception ex)
            {
                MiscelaneousQueries.write2SisCatLog("GetEdificacionesBarrio4Report", string.Format(@"Falló al leer edificaciones de bario {0}. Error {1}", idBarrio, ex.Message), userId.ToString());
                return null;
            }
        }

        #endregion EDIFICACIONES

        #region MEJORAS AL TERRENO

        public static VR_MEJORASTERRENO? GetMejoras4Report(string prop_siscat, int annoFiscal, int userId)
        {
            try
            {
                VR_MEJORASTERRENO? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<VR_MEJORASTERRENO?>(string.Format(
                        @"SELECT * FROM VR_MejorasTERRENO VE INNER JOIN PD_PROPIEDADES P ON P.ID = VE.IDPROPIEDAD  WHERE P.codigosiscat = '{0}' AND P.annoFiscal = {1} AND P.EsIndemnizacion = 0"
                        , prop_siscat, annoFiscal)).FirstOrDefault();
                }
                return result;
            }
            catch (Exception ex)
            {
                MiscelaneousQueries.write2SisCatLog("GetMejora4Reports", string.Format(@"Falló al leer mejoras a propiedad {0}. Error {1}", prop_siscat, ex.Message), userId.ToString());
                return null;
            }
        }
        public static VR_MEJORASTERRENO? GetMejoras4Report(int idpropiedad, int userId)
        {
            try
            {
                VR_MEJORASTERRENO? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<VR_MEJORASTERRENO?>(string.Format(
                        @"SELECT * FROM VR_MejorasTERRENO VE WHERE E.IdPropiedad = '{0}' AND P.EsIndemnizacion = 0", idpropiedad)).FirstOrDefault();
                }
                return result;
            }
            catch (Exception ex)
            {
                MiscelaneousQueries.write2SisCatLog("GetMejora4Reports", string.Format(@"Falló al leer mejoras de propiedad {0}. Error {1}", idpropiedad, ex.Message), userId.ToString());
                return null;
            }
        }

        public static IEnumerable<VR_MEJORASTERRENO>? GetMejoras4Report(string siscat, int annoInicial, int annoFinal, int userId)
        {
            try
            {
                IEnumerable<VR_MEJORASTERRENO>? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<VR_MEJORASTERRENO>(string.Format(
                        @"SELECT * FROM VR_MejorasTERRENO WHERE codigosiscat = '{0}' AND AnnoFiscal BETWEEN {1} AND {2} AND EsIndemnizacion = 0", siscat, annoInicial, annoFinal));
                }
                return result;
            }
            catch (Exception ex)
            {
                MiscelaneousQueries.write2SisCatLog("GetMejoras4Report", string.Format(@"Falló al leer mejoras de propiedad {0}. Error {1}", siscat, ex.Message), userId.ToString());
                return null;
            }
        }

        public static IEnumerable<VR_MEJORASTERRENO>? GetMejorasManzana4Report(int idManzana, int annoFiscal, int userId)
        {
            try
            {
                IEnumerable<VR_MEJORASTERRENO>? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<VR_MEJORASTERRENO>(string.Format(
                        @"SELECT * FROM VR_MejorasTERRENO MT INNER JOIN PD_PROPIEDADES P ON P.ID = MT.IDPROPIEDAD WHERE P.IdManzana = {0} AND P.AnnoFiscal = {1} AND P.EsIndemnizacion = 0", idManzana, annoFiscal));
                }
                return result;
            }
            catch (Exception ex)
            {
                MiscelaneousQueries.write2SisCatLog("GetMejorasManzana4Report", string.Format(@"Falló al leer mejoras de manzana {0}. Error {1}", idManzana, ex.Message), userId.ToString());
                return null;
            }
        }

        public static IEnumerable<VR_MEJORASTERRENO>? GetMejorasBarrio4Report(int idBarrio, int annoFiscal, int userId)
        {
            try
            {
                IEnumerable<VR_MEJORASTERRENO>? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<VR_MEJORASTERRENO>(string.Format(
                        @"SELECT * FROM VR_MejorasTERRENO MT INNER JOIN PD_PROPIEDADES P ON P.ID = MT.IDPROPIEDAD WHERE P.IdBarrio = {0} AND P.AnnoFiscal = {1} AND P.EsIndemnizacion = 0", idBarrio, annoFiscal));
                }
                return result;
            }
            catch (Exception ex)
            {
                MiscelaneousQueries.write2SisCatLog("GetMejorasBarrio4Report", string.Format(@"Falló al leer mejoras de bario {0}. Error {1}", idBarrio, ex.Message), userId.ToString());
                return null;
            }
        }

        #endregion MEJORAS AL TERRENO

        #region NOTIFICACIONES DE IBI
        public static V_NOTIFICACION? GetPropiedadNotificacionIBI(string siscat, int annoFiscal, int userId)
        {
            try
            {
                V_NOTIFICACION? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<V_NOTIFICACION?>(string.Format(
                            @"SELECT * FROM V_NOTIFICACION WHERE codigosiscat = '{0}' AND annoFiscal = {1} AND EsIndemnizacion = 0", siscat, annoFiscal)).FirstOrDefault();
                }
                return result;
            }
            catch (Exception ex)
            {
                MiscelaneousQueries.write2SisCatLog("GetPropiedad", string.Format(@"Falló al leer propiedad {0}. Error {1}", siscat, ex.Message), userId.ToString());
                return null;
            }
        }

        public static V_NOTIFICACION_MULTIANNO? GetPropiedadNotificacionIBIMultiAnno(string siscat, int annoFiscal, int userId)
        {
            try
            {
                V_NOTIFICACION_MULTIANNO? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<V_NOTIFICACION_MULTIANNO?>(string.Format(
                            @"SELECT * FROM V_NOTIFICACION_MULTIANNO WHERE codigosiscat = '{0}' AND annoFiscal = {1} AND EsIndemnizacion = 0", siscat, annoFiscal)).FirstOrDefault();
                }
                return result;
            }
            catch (Exception ex)
            {
                MiscelaneousQueries.write2SisCatLog("GetPropiedad", string.Format(@"Falló al leer propiedad {0}. Error {1}", siscat, ex.Message), userId.ToString());
                return null;
            }
        }

        public static V_NOTIFICACION? GetPropiedadNotificacionIBI(int idPropiedad, int userId)
        {
            try
            {
                V_NOTIFICACION? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<V_NOTIFICACION?>(string.Format(@"SELECT * FROM V_NOTIFICACION_MULTIANNO WHERE Id = {0} AND EsIndemnizacion = 0", idPropiedad)).FirstOrDefault();
                }
                return result;
            }
            catch (Exception ex)
            {
                MiscelaneousQueries.write2SisCatLog("GetPropiedadNotificacionIBI", string.Format(@"Falló al leer propiedad {0}. Error {1}", idPropiedad, ex.Message), userId.ToString());
                return null;
            }
        }

        public static V_NOTIFICACION_MULTIANNO? GetPropiedadNotificacionIBIMultiAnno(int idPropiedad, int userId)
        {
            try
            {
                V_NOTIFICACION_MULTIANNO? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<V_NOTIFICACION_MULTIANNO?>(string.Format(@"SELECT * FROM V_NOTIFICACION_MULTIANNO WHERE Id = {0} AND EsIndemnizacion = 0", idPropiedad)).FirstOrDefault();
                }
                return result;
            }
            catch (Exception ex)
            {
                MiscelaneousQueries.write2SisCatLog("GetPropiedadNotificacionIBIMultiAnno", string.Format(@"Falló al leer propiedad {0}. Error {1}", idPropiedad, ex.Message), userId.ToString());
                return null;
            }
        }

        #endregion
    }
}