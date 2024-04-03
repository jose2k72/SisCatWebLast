namespace SisCatV5Api.DapperQueries
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Dapper;
    using System.Data;
    using Microsoft.Data.SqlClient;
    using Entities.Models;

    public static partial class GetData4Caculations
    {
        public static VCalc_Propiedades? GetPropiedadValoresCatastrales(string siscat, int annoFiscal, int userId)
        {
            try
            {
                VCalc_Propiedades? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<VCalc_Propiedades?>(string.Format(
                            @"SELECT * FROM VCalc_Propiedades V INNER JOIN PD_Propiedades P ON P.Id = V.IdPropiedad WHERE codigosiscat = '{0}' AND annoFiscal = {1} AND EsIndemnizacion = 0"
                            , siscat, annoFiscal)).FirstOrDefault();
                }
                return result;
            }
            catch (Exception ex)
            {
                MiscelaneousQueries.write2SisCatLog("GetPropiedad", string.Format(@"Falló al leer propiedad {0}. Error {1}", siscat, ex.Message), userId.ToString());
                throw ex;
            }
        }

        public static VCalc_Propiedades? GetPropiedadValoresCatastrales(int idPropiedad, int userId)
        {
            try
            {
                VCalc_Propiedades? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<VCalc_Propiedades?>(string.Format(
                            @"SELECT * FROM VCalc_Propiedades V INNER JOIN PD_Propiedades P ON P.Id = V.IdPropiedad WHERE P.Id = {0}", idPropiedad)).FirstOrDefault();
                }
                return result;
            }
            catch (Exception ex)
            {
                MiscelaneousQueries.write2SisCatLog("GetPropiedad", string.Format(@"Falló al leer propiedad {0}. Error {1}", idPropiedad, ex.Message), userId.ToString());
                throw ex;
            }
        }

        public static VCalc_IBI? GetPropiedadIBI(string siscat, int annoFiscal, int userId)
        {
            try
            {
                VCalc_IBI? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<VCalc_IBI?>(string.Format(
                            @"SELECT * FROM VCalc_IBI I INNER JOIN PD_Propiedades P ON P.Id = I.IdPropiedad WHERE codigosiscat = '{0}' AND annoFiscal = {1} AND EsIndemnizacion = 0", siscat, annoFiscal)).FirstOrDefault();
                }
                return result;
            }
            catch (Exception ex)
            {
                MiscelaneousQueries.write2SisCatLog("GetPropiedad", string.Format(@"Falló al leer propiedad {0}. Error {1}", siscat, ex.Message), userId.ToString());
                throw ex;
            }
        }

        public static VCalc_IBI? GetPropiedadIBI(int idPropiedad, int userId)
        {
            try
            {
                VCalc_IBI? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<VCalc_IBI?>(string.Format(
                            @"SELECT * FROM VCalc_IBI I INNER JOIN PD_Propiedades P ON P.Id = I.IdPropiedad WHERE P.Id = {0}", idPropiedad)).FirstOrDefault();
                }
                return result;
            }
            catch (Exception ex)
            {
                MiscelaneousQueries.write2SisCatLog("GetPropiedad", string.Format(@"Falló al leer propiedad {0}. Error {1}", idPropiedad, ex.Message), userId.ToString());
                throw ex;
            }
        }
    }
}
