namespace SisCatV5Api.DapperQueries
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Dapper;
    using System.Data;
    using Microsoft.Data.SqlClient;
    using System.ComponentModel.DataAnnotations.Schema;
    using Entities.Models;
    using Entities.NonPersistentTypes;
    /// <summary>
    /// Querys usando Dapper
    /// </summary>
    public static partial class MiscelaneousQueries
    {
        //Metodo global para escribir en Log de procesos de SisCatNET 
        public static void write2SisCatLog(string processId, string msg, string siscatUser)
        {
            if (msg == null) return;
            if (msg.Length > 2000) msg = msg.PadLeft(2000);
            try
            {
                int result;
                using (var sqlConnection = new SqlConnection("Data Source = QUESADAE; User ID = SisCatNET5; Password = @C@d1cs@.2024; Connect Timeout = 30; Encrypt = False; Trust Server Certificate = False; Application Intent = ReadWrite; Multi Subnet Failover = False"))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Execute(string.Format(
                        @"INSERT INTO SCN4_LOG(processId, msg, siscatUser, sqlUser, crDate) VALUES( '{0}', '{1}', '{2}', CURRENT_USER + '/' + HOST_NAME(), GETDATE())",
                        processId, msg.Replace("'", "''"), siscatUser));
                }
                return;
            }
            catch (Exception exe)
            {
                var message = string.Format("Error al intentar registrar un evento en el Log  Error {1} {2}", processId, exe.Message, exe.StackTrace);
                //write to panic text file
                return;
            }
        }

        #region CONFIGURACION

        
        public static myTypes.cls_Configuracion? globalConfig = null;

        public static myTypes.cls_Configuracion? GetCONFIG(int id, int userId)
        {
            if (globalConfig != null) return globalConfig; //ya leida
            try
            {
                SCN5_CONFIG? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<SCN5_CONFIG?>(string.Format("SELECT * FROM SCN5_CONFIG WHERE id = {0}", id)).FirstOrDefault();
                    if (result == null) return null;
                    globalConfig = new myTypes.cls_Configuracion();
                    globalConfig.annoFiscal = result.ANNO_FISCAL;
                    globalConfig.dbVersion = result.DB_VERSION;
                    globalConfig.webVersion = result.WEB_VERSION;

                }
                return globalConfig;
            }
            catch (Exception ex)
            {
                MiscelaneousQueries.write2SisCatLog("GetCONFIG", string.Format(@"Falló al leer archivo de configuracion. Error {0}", ex.Message), userId.ToString());
                throw ex;
            }
        }

        #endregion CONFIGURACION

        #region GENERALES (SISCATENTITY Y SUS CODIGOS)

        /// <summary>
        /// Busca si existe el codigo siscat dada la entidad
        /// </summary>
        /// <param name="siscatcode"></param>
        /// <returns></returns>
        public static bool ExistPDSisCatCode(string siscatcode)
        {
            if (string.IsNullOrEmpty(siscatcode)) return false;
            try
            {
                int result = -1;
                using (var sqlConnection = new SqlConnection("Data Source = QUESADAE; User ID = SisCatNET5; Password = @C@d1cs@.2024; Connect Timeout = 30; Encrypt = False; Trust Server Certificate = False; Application Intent = ReadWrite; Multi Subnet Failover = False"))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<int>(string.Format("SELECT count(*) FROM PD_Propiedades WHERE CODIGOSISCAT = '{1}'", siscatcode)).FirstOrDefault();
                }
                return result > 0;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public static string? NonExistingSisCatCodeHistory(string siscatcode)
        {
            if (string.IsNullOrEmpty(siscatcode)) return String.Empty;
            try
            {
                string? result = String.Empty;
                using (var sqlConnection = new SqlConnection("Data Source = QUESADAE; User ID = SisCatNET5; Password = @C@d1cs@.2024; Connect Timeout = 30; Encrypt = False; Trust Server Certificate = False; Application Intent = ReadWrite; Multi Subnet Failover = False"))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<string>(string.Format("SELECT * FROM dbo.udf_NonExistingSisCatHistory('{0}')", siscatcode)).FirstOrDefault();
                }
                return result;
            }
            catch (Exception ex)
            {
                return string.Empty;
            }
        }

        //public static int HowManySisCatCode(string siscatcode, SisCatEntity entity)  DEPRECATED

        //public static int HowManyProperties(string newsiscatcode, string oldsiscatcode, SisCatEntity entity)  DEPRECATED

        //public static string? CodSisCatSufix(string codSisCat)

        //public static string? codSisCatWithoutSufix(string codSisCat)

        //public static string? GetTableFromSisCatEntity(SisCatEntity entity)

        public static int PDDelete(string siscatcode, int userid)
        {
            if (string.IsNullOrEmpty(siscatcode)) return -4;
            try
            {
                int result = -1;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Execute(string.Format("BORRAR_PROPIEDAD"), new { codigosiscat = siscatcode, userId = userid }, commandType: CommandType.StoredProcedure, commandTimeout: 1000);
                }
                return result;
            }
            catch (Exception exe)
            {
                var message = string.Format("Error BORRAR CodigoSiscat {0}  Error {1} {2}", siscatcode, exe.Message, exe.StackTrace);
                return -3;
            }
        }

        public static int ChangePDSisCatCode(string oldCode, string newCode, int userid)
        {
            if (string.IsNullOrEmpty(oldCode) || string.IsNullOrEmpty(newCode)) return -4;
            try
            {
                int result = -5;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Execute(string.Format("SP_CHANGE_CODSISCAT_PROPERTY"), new { oldsiscat = oldCode, newsiscat = newCode }, commandType: CommandType.StoredProcedure, commandTimeout: 1000);
                }
                return result;

            }
            catch (Exception exe)
            {
                var message = string.Format("Error al recodificar Entidad CodigoSiscat {0}  Error {1} {2}", oldCode, exe.Message, exe.StackTrace);
                return -6;
            }

        }

        #endregion  GENERALES (SISCATNENTITY Y SUS CODIGOS)

        #region PROPIEDADES
        /// <summary>
        /// Retorna el nuevo siscat correspondiente al viejo suministrado; si no existe retorna NULL
        /// </summary>
        /// <param name="oldSisCatCode"></param>
        public static string? FindPDByOldSisCatCode(string oldSisCatCode)
        {
            if (string.IsNullOrEmpty(oldSisCatCode)) return null;
            try
            {
                string? result = null;
                if (oldSisCatCode.Length < 14) return null;

                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<string>(string.Format(@"SELECT TOP 1 CODIGOSISCAT FROM PD_Propiedades WHERE CODIGOSISCAT_V4 = '{0}' ORDER BY RIGHT(CODIGOSISCAT, 4) DESC", oldSisCatCode)).FirstOrDefault();
                }
                return result;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        //public static PD_Propiedades? GetPredioBySisCat(string siscatcode) //DEPRECATED reemplazado por GetEntities

        public static List<uint>? GetLtnIdFromSisCatList(List<string> codesiscatlist)
        {
            if (codesiscatlist == null) return null;
            try
            {
                string strList = "";
                //Convert the codesiscat list to a comma separated string
                foreach (var e in codesiscatlist) { strList += "'" + e + "', "; }
                strList = strList.Substring(0, strList.Length - 2);

                List<uint>? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<uint>(string.Format("SELECT LtnId FROM PD_Propiedades WHERE CodigoSisCat IN ({0})", codesiscatlist)).ToList();
                }
                return result;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public static bool IneterExists(string MP)
        {
            //Returns true if exists a row with the given Ineter code
            if (string.IsNullOrEmpty(MP)) return false;
            try
            {
                int? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<int?>(
                        string.Format("SELECT TOP 1 Id FROM PD_Propiedades WHERE MPIneter ='{0}'", MP)).FirstOrDefault();
                }
                return result == null;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static string? IneterExistsOn(string codSisCat, int annoFiscal, string MP)
        {
            //Returns true if exists a row different from codSisCat with the given Ineter code withing given fiscal year
            if (string.IsNullOrEmpty(MP)) return string.Empty;

            try
            {
                string? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<string?>(
                        string.Format("SELECT TOP 1 CodigoSisCat FROM PD_Propiedades WHERE AnnoFiscal = {0} AND CodigoSisCat <> '{1}' AND MPIneter ='{2}'",
                        annoFiscal, codSisCat, MP)).FirstOrDefault();
                }
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static string? GetSisCatFromMP(string MP, int aFiscal)
        {
            //Returns the SisCat code with the given Ineter values for a specific year
            if (string.IsNullOrEmpty(MP)) return string.Empty;
            try
            {
                string? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<string>(
                        string.Format("SELECT CodigoSisCat FROM PD_Propiedades WHERE annoFiscal = {0} AND MP ='{1}'", aFiscal, MP)).FirstOrDefault();
                }
                return result;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public static string? GetSisCatFromNC(string NC, int aFiscal)
        {
            //Returns the SisCat code with the given Ineter values for a specific year
            if (string.IsNullOrEmpty(NC)) return string.Empty;
            try
            {
                string? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<string?>(
                        string.Format("SELECT CodigoSisCat FROM PD_Propiedades WHERE annoFiscal = {0} AND NCIneter = '{1}'", aFiscal, NC)).FirstOrDefault();
                }
                return result;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public static string? GetNewSisCatFromOld(string oldSisCat)
        {
            string? result = null;
            //Predio
            try
            {
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<string>(string.Format("SELECT CodigoSisCat FROM PD_Propiedades WHERE CodigoSisCat_SCN4 ='{0}'", oldSisCat)).FirstOrDefault();
                }
                return result;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    
        //public static string? GetOldSisCatFromNew(string newSisCat)

        public static string? GetSisCatPropiedadById(int? IdPropiedad)
        {
            if (IdPropiedad == null) return null;
            try
            {
                string? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<string>(string.Format(@"SELECT CODIGOSISCAT FROM PD_Propiedades WHERE Id = {0} ", IdPropiedad)).FirstOrDefault();
                }
                return result;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public static PD_DatosTerreno? GetPDTerrenoById(int idprop)
        {
            try
            {
                PD_DatosTerreno? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<PD_DatosTerreno?>(string.Format("SELECT * FROM PD_DATOSTERRENO WHERE IdPropiedad = {0} ", idprop)).FirstOrDefault();
                }
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //public static PD_DatosLegales GetPredioLegalesById(int idprop)

        public static PD_ExencionesTributarias? GetPredioExencionById(int idprop)
        {
            try
            {
                PD_ExencionesTributarias? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<PD_ExencionesTributarias?>(string.Format("SELECT * FROM PD_ExencionesTributarias WHERE IdPropiedad = {0} ", idprop)).FirstOrDefault();
                }
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //public static PD_Propiedades? GetPropiedadById(int IdPropiedad) //DEPRECATED reemplazado por GetEntities


        public static PD_Propiedades?  GetPropiedadByIdEdif(int IdEdificacion) //??????????? si tengo idedif, tengo probablemente idprop tambien
        {
            try
            {
                PD_Propiedades?  result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<PD_Propiedades?>(
                        string.Format("SELECT * FROM PD_Propiedades WHERE ID = (SELECT IdPropiedad FROM ED_Edificaciones WHERE Id = {0} )", IdEdificacion)).FirstOrDefault();
                }
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        } 

        /// <summary>
        /// Durante la creacion de una PH se heredan ciertas caracteristicas de la matriz
        /// </summary>
        /// <param name="matriz"></param>
        /// <param name="heredero"></param>
        /// <returns>true si pudo actualizar la PH, false en caso contrario</returns>
        public static bool PHInheritFeatures(int matriz, int heredero)
        {
            try
            {
                string sp_method = "SP_INHERIT_FEATURES";

                int result = -1;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Execute(string.Format("{0}", sp_method), new { idmatriz = matriz, idheredero = heredero }, commandType: CommandType.StoredProcedure,commandTimeout: 1000);
                }
                return result > 0;

            }
            catch (Exception exe)
            {
                var message = string.Format("Error al heredar de Propiedad {0} hacia {1}  Error {2} {3}", matriz, heredero, exe.Message, exe.StackTrace);
                return false;
            }

        }

        //public static int SetEntramiteState(string codSisCat, bool state)

        public static int SetCalcMethod(int IdPropiedad, int methodId)
        {
            try
            {
                int result;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Execute(string.Format("UPDATE PD_DATOSTERRENO SET Ref_TipoValoracion = {0} WHERE IdPropiedad = {1}", methodId, IdPropiedad));
                }
                return result;
            }
            catch (Exception exe)
            {
                var message = string.Format("Error al intentar definir Metodo de Valoracion para {0}  Error {1} {2}", IdPropiedad, exe.Message, exe.StackTrace);
                return -1;
            }

        }

        /// <summary>
        /// Determina si existe una exnecion aplicada a un cierto contribuyente sobre una cierta propiedad
        /// </summary>
        /// <param name="IdPropiedad"></param>
        /// <param name="IdPropietario"></param>
        /// <param name="annoFiscal"></param>
        /// <returns>
        /// </returns>
        //public static string? ExistsExencion(int? IdPropiedad, int? IdPropietario, int annoFiscal)

        public static string? ExistsExencion(int? IdPropiedad, Guid? IdPropietario, int annoFiscal)
        {
            //Returns a code if exists a diff property from the same owner with exencion applied (HAB or CHJ), otherwise return null
            if (IdPropiedad == null || IdPropietario == null) return null;
            try
            {
                string? result = null; int? idp = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    idp = sqlConnection.Query<int?>(
                        string.Format(@"SELECT P.Id 
                                            FROM PD_ExencionesTributarias E1 INNER JOIN PD_Propiedades P ON P.ID = E1.IdPropiedad INNER JOIN REF_Exenciones_Propiedad_335 R ON R.ID = E1.Ref_Beneficio
                                            WHERE E1.IdPropiedad <> {0} AND EsIndemnizacion = 0  AND R.SIGLAS IN ('HAB', 'CHJ') AND IdContribuyente = {1} AND AnnoFiscal = {2}"
                                       ,IdPropiedad, IdPropietario, annoFiscal)).FirstOrDefault();
                    if (idp == null) return null;
                }
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static List<string>? GetListCodesFromTable(string? table_name, string? filter)
        {
            if (string.IsNullOrEmpty(table_name)) return null;
            try
            {
                List<string>? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<string>(string.Format(@"SELECT CodigoSisCat FROM {0} WHERE CodigoSisCat IS NOT NULL () ORDER BY 1", table_name)).ToList();
                }
                return result;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public static bool HaveReplicationsPending(string sessionId)
        {
            //Returns true if exists a row with the given Ineter values
            if (string.IsNullOrEmpty(sessionId)) return false;
            try
            {
                string? result;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<string?>(string.Format(@"SELECT TOP 1 ENTIDAD FROM PD_UPDATE_LOGS WHERE IdSesion = '{0}' ORDER BY [DATE] DESC", sessionId)).FirstOrDefault();
                }
                if (string.IsNullOrEmpty(result)) return false;
                else return (result != "REPLICACION ACTIVADA");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static int SetRegimenPH(string codSisCat, bool matriz)  //NECESARIA?????????????????
        {
            if (string.IsNullOrEmpty(codSisCat)) return -1;
            try
            {
                int result;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Execute(string.Format("UPDATE PD_Propiedades  SET RegimenPH = {0} WHERE CODIGOSISCAT LIKE '{1}%'", matriz ? 1 : 0, codSisCat));
                }
                return result;
            }
            catch (Exception exe)
            {
                var message = string.Format("Error al intentar cambiar el régimen PH de CodigoSiscat {0} Error {1} {2}", codSisCat, exe.Message, exe.StackTrace);
                return -1;
            }
        }

        public static bool IsPropiedadMatriz(string codSisCat) //NECESARIA?????????????????
        {
            if (string.IsNullOrEmpty(codSisCat)) return false;
            int result = 0;
            try
            {
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<int>(
                        string.Format(@"SELECT (CASE WHEN RegimenPH IS NULL THEN 0 ELSE CONVERT(INT, RegimenPH) END) FROM PD_Propiedades WHERE CodigoSisCat = '{0}'", codSisCat)).FirstOrDefault();
                }
                return (result == 1 ? true : false);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static bool IsPropiedadMatriz(int idPropiedad) //NECESARIA?????????????????
        {
            int result = 0;
            try
            {
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<int>(string.Format(@"SELECT (CASE WHEN RegimenPH IS NULL THEN 0 ELSE CONVERT(INT, RegimenPH) END) FROM PD_Propiedades WHERE Id = {0}", idPropiedad)).FirstOrDefault();
                }
                return result == 1 ? true : false;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static string? GetAddressBySisCat(string newSisCat)  //NECESARIA?????????????????
        {
            if (!string.IsNullOrEmpty(newSisCat))
            {
                string? result = null;
                try
                {
                    using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                    {
                        sqlConnection.Open();
                        result = sqlConnection.Query<string>(string.Format("SELECT Direccion_Comun FROM PD_Propiedades WHERE CodigoSisCat LIKE '{0}%'", newSisCat)).FirstOrDefault();
                    }
                    return result;
                }
                catch (Exception ex)
                {
                    throw;
                }
            }
            return null;
        }

        //public static string? GetDocIdBySisCat(string newSisCat)

        public static string? GetDomFiscalBySisCat(string newSisCat)  //NECESARIA?????????????????
        {
            string? result = null;

            if (string.IsNullOrEmpty(newSisCat)) return null;

            try
            {
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<string?>(string.Format(@"SELECT Domicilio_Fiscal FROM PD_Propiedades P INNER JOIN PC_PropietariosContribuyentes PC ON PC.Id = L.IdContribuyente 
                                                                              WHERE CodigoSisCat = '{0}'", newSisCat)).FirstOrDefault();
                }
                return result;
            }
            catch (Exception ex)
            {
                throw;
            }

        }

        public static int? GetIdPredioBySisCat(string siscatcode)
        {
            if (string.IsNullOrEmpty(siscatcode)) return null;
            try
            {
                int? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<int?>(string.Format(@"SELECT Id FROM PD_Propiedades WHERE CodigoSisCat = '{0}'", siscatcode)).FirstOrDefault();
                }
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //public static int? GetIdPredioByBothSisCats(string siscatcode, string oldsiscatcode)

        #endregion PROPIEDADES

        #region VALORACION

        //public static bool ReadZoneValue(int idZone, int annoFiscal, ref double valPav, ref double valSue) DEPRECATED

        //public static bool IsCasoCadic(string oldsiscat) DEPRECATED

        public static IEnumerable<REF_Zonas_Valor_12>? GetZonesByCode(string codzone, int annofiscal = 2024)
        {
            if (string.IsNullOrEmpty(codzone)) return null;
            try
            {
                IEnumerable<REF_Zonas_Valor_12>? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<REF_Zonas_Valor_12>(string.Format(
                        @"SELECT ZV.Id, ZV.Codigo, ZV.Nombre, ZVV.ValorSuelo, ZVV.ValorPavimento FROM REF_Zonas_Valor_12 ZV 
                            INNER JOIN REFVAL_Zonas_Valor_12 ZVV ON ZV.Id = ZVV.Id AND AnnoFiscal = {0} WHERE ZV.Codigo = '{1}'", annofiscal, codzone)).AsEnumerable();
                }
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //public static Depreciacion.EdificioParams GetEdifParams(string ViejoCodigoSisCat) DEPRECATED???????????

        //public static Depreciacion.MejoraTerrenoParams GetMejoTerParams(string ViejoCodigoSisCat, int refMejora, int mejAnno) DEPRECATED???????????

        //public static Depreciacion.MejoraEdifParams GetMejoEdifParams(string ViejoCodigoSisCat, int refMejora, int mejAnno) DEPRECATED???????????

        public static bool ParalelValuesExists(int _idPropiedad, int _anno)
        {
            //Returns true if exists a row for IBI and values for this property in the given year
            try
            {
                int result = 0;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<int>(
                        string.Format("SELECT COUNT(*) FROM VCalc_IBI WHERE IdPropiedad = {0} AND AnnoFiscal = {1} AND IBI IS NOT NULL", _idPropiedad, _anno)).FirstOrDefault();
                    if (result == 0) return false;
                    result = sqlConnection.Query<int>(
                        string.Format("SELECT COUNT(*) FROM VCalc_Propiedades WHERE IdPropiedad = {0} AND AnnoFiscal = {1} AND ValorCatastral IS NOT NULL", _idPropiedad, _anno)).FirstOrDefault();
                    return (result != 0);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static VCalc_IBI? GetIBIBySisCat(string codsiscat)
        {
            try
            {
                VCalc_IBI? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<VCalc_IBI>(string.Format(
                        @"SELECT * FROM VCalc_IBI I INNER JOIN PD_Propiedades  P ON P.Id = I.IdPropiedad WHERE CodigoSisCat = '{0}' ", codsiscat)).FirstOrDefault();
                }
                return result;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        #endregion VALORACION

        #region MISCELANEAS (DE TODO UN POCO :)

        //public static IEnumerable<PropiedadesProcesadas> GetProductionByOperator(DateTime date1, DateTime date2)
        //{
        //    try
        //    {
        //        IEnumerable<PropiedadesProcesadas> result = null;
        //        using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
        //        {
        //            sqlConnection.Open();
        //            result = sqlConnection.Query<PropiedadesProcesadas>(
        //                string.Format(@"SELECT SUBSTRING(OPERATOR, CHARINDEX('/', OPERATOR,1)+2, 3) AS OPERATOR, COUNT(DISTINCT CODIGOSISCAT) AS CANTTOTAL 
        //                FROM F_PrediosAfectados({0}, {1}) WHERE OPERATOR NOT LIKE '%???%' AND CHARINDEX('/',OPERATOR,1) > 0 AND CHARINDEX('/',OPERATOR, 
        //                CHARINDEX('/',OPERATOR,1)+1) > 0  GROUP BY SUBSTRING(OPERATOR, CHARINDEX('/', OPERATOR,1)+2, 3) ", date1, date2)).ToList();
        //        }
        //        return result;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw;
        //    }
        //}

        //public static void WriteAriLog(ExpoAriLog log)
        //{
        //    if (log == null) return;
        //    try
        //    {
        //        int result;
        //        using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
        //        {
        //            sqlConnection.Open();
        //            result = sqlConnection.Execute(string.Format(
        //                @"INSERT INTO ExpoAriLog(UserSystem,OperationDate,SystemVersion,Description,DeletedCodes,InsertedCodes,AriResponse,Operation)
			     //           VALUES( '{0}', '{1}', '{2}', '{3}', '{4}', '{5}','{6}', '{7}')",
        //                log.UserSystem, log.OperationDate, log.SystemVersion, log.Description, log.DeletedCodes, log.InsertedCodes, log.AriResponse, log.Operation));
        //        }
        //        return;
        //    }
        //    catch (Exception exe)
        //    {
        //        throw;
        //    }
        //}

        //public static int CloneNewYear(string codFragment, string newSuffix, int userid)

        //public static int ClonePropertyToNewYear(int idPropiedad, string newSuffix, int userid)

        //public static IEnumerable<VR_VIASCOLINDANTES> GetZonasRuralesByIdProp(int idPropiedad)
        //{
        //    try
        //    {
        //        IEnumerable<VR_VIASCOLINDANTES> result = null;
        //        using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
        //        {
        //            sqlConnection.Open();
        //            result = sqlConnection.Query<VR_VIASCOLINDANTES>(
        //                string.Format("SELECT * FROM VR_VIASCOLINDANTES_RURALES WHERE IDpredio = {0}", idPropiedad)).AsEnumerable();
        //        }
        //        return result;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}

        public static DataTable? ExecuteSQL(string sqlStatement, DataTable? dt = null)
        {
            if (string.IsNullOrEmpty(sqlStatement)) return null;
            try
            {
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    var da = new SqlDataAdapter(sqlStatement, sqlConnection);
                    if (dt == null) dt = new DataTable();
                    da.Fill(dt);
                }
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static bool ExecuteSP_RestorePD(int pId)
        {
            try
            {
                int result = -1;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Execute("PD_RESTORE_DELETED", new { P_ID = pId }, commandType: CommandType.StoredProcedure, commandTimeout: 1000);
                }
                return result > 0;
            }
            catch (Exception exe)
            {
                var message = string.Format("Error al RESTAURAR propiedad {0}   Error {2} {3}", pId, exe.Message, exe.StackTrace);
                return false;
            }
        }

        //public static double GetValorArriendo(string zonaValor, int annoFiscal)

        public static void SetLoggedOPerator(string operatorName, string execPath)
        {
            if (string.IsNullOrEmpty(operatorName)) return;
            try
            {
                int result;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    //result = sqlConnection.Execute(string.Format("UPDATE OPR_Operadores_Alfanumericos SET Alfa_ConnectionString = '{0}' WHERE NOMBRE = '{1}'",
                    //    string.Format("Logged from {0} using app version {1} on date {2}", Environment.MachineName,
                    //       SCN5.AutoUpdate.AssemblyUtils.GetAssemblyInfo(execPath), DateTime.Today.ToString()), operatorName));
                }
                return;

            }
            catch (Exception exe)
            {
                var message = string.Format("Error al intentar registrar operador.  Error {1} {2}", operatorName, exe.Message, exe.StackTrace);
                return;
            }
        }

        public static void LogoutOperator(string operatorName, string execPath)
        {
            if (string.IsNullOrEmpty(operatorName))
                return;
            try
            {
                int result;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    //result = sqlConnection.Execute(string.Format("UPDATE OPR_Operadores_Alfanumericos SET Alfa_ConnectionString = '{0}' WHERE NOMBRE = '{1}'",
                    //    string.Format("Logged out from {0} using app version {1} on date {2}", Environment.MachineName,
                    //       SisCatNET4.AutoUpdate.AssemblyUtils.GetAssemblyInfo(execPath), DateTime.Today.ToString()), operatorName));
                }
                return;

            }
            catch (Exception exe)
            {
                var message = string.Format("Error al intentar registrar operador.  Error {1} {2}", operatorName, exe.Message, exe.StackTrace);
                return;
            }
        }

        #endregion  MISCELANEAS (DE TODO UN POCO :)

        #region MANEJO DE PROPIEDADES RESTRINGIDAS (EJ. LAS DEL COMANDANTE)
        private static List<int>? IdPropsWithRestrictedAccess = null; 

        public static bool IsAccessRestricted(int IdPropiedad)
        {
            //Returns true if exists a row with the given Ineter values
            try
            {
                if (IdPropsWithRestrictedAccess == null)
                {
                    using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                    {
                        sqlConnection.Open();
                        IdPropsWithRestrictedAccess = sqlConnection.Query<int>("SELECT IdPropiedad FROM PD_PropiedadesRestringidas").ToList();
                    }
                }
                return IdPropsWithRestrictedAccess.Contains(IdPropiedad);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private static List<string>? codPropsWithRestrictedAccess = null;

        public static bool IsAccessRestricted(string codSisCat)
        {
            if (string.IsNullOrEmpty(codSisCat)) return false;
            try
            {
                if (codPropsWithRestrictedAccess == null)
                {
                    using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                    {
                        sqlConnection.Open();
                        codPropsWithRestrictedAccess = sqlConnection.Query<string>("SELECT CodigoSisCat FROM PD_PropiedadesRestringidas").ToList();
                    }
                }
                // Eliminar el sufijo si lo tiene, antes de la consulta
                if (codSisCat.Contains("_20"))
                {
                    codSisCat = codSisCat.Substring(0, codSisCat.Length - 5); //Sufijo es el año fiscal
                }
                if (codSisCat.Contains("_I"))
                {
                    codSisCat = codSisCat.Substring(0, codSisCat.Length - 6); //Caso indemnización
                }

                bool b = codPropsWithRestrictedAccess.Contains(codSisCat);
                return b;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //public static bool IsAnyOfThemAccessRestricted(List<string> props)


        #endregion MANEJO DE PROPIEDADES RESTRINGIDAS (EJ. LAS DEL COMANDANTE)

        #region MANZANAS, VIAS, BARRIOS, ZONAS
        //public static MZ_Manzanas GetManzanaBySisCat(string siscatcode)

        public static IEnumerable<MZ_Barrios>? SearchBarrios(string text)
        {
            if (string.IsNullOrEmpty(text)) return null;
            try
            {
                string sp_method = "SearchBarrios";

                IEnumerable<MZ_Barrios>? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<MZ_Barrios>(string.Format("{0}", sp_method), new { text_to_search = text }, commandType: CommandType.StoredProcedure, commandTimeout: 1000);
                }
                return result;
            }
            catch (Exception exe)
            {
                var message = string.Format("Error buscando Barrios con criterio {1}.  Error {2} {3}", text, exe.Message, exe.StackTrace);
                return null;
            }
        }

        public static IEnumerable<REF_Zonas_Valor_12>? SearchZonas(string pattern)
        {
            if (string.IsNullOrEmpty(pattern)) return null;
            try
            {
                IEnumerable<REF_Zonas_Valor_12>? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<REF_Zonas_Valor_12>(string.Format("SELECT ID, NOMBRE, CODIGO FROM REF_Zonas_Valor_12 WHERE CODIGO LIKE '%{0}%' OR NOMBRE LIKE '%{0}%'", pattern));
                }
                return result;
            }
            catch (Exception exe)
            {
                var message = string.Format("Error buscando Zonas de Valor con criterio {1}.  Error {2} {3}", pattern, exe.Message, exe.StackTrace);
                return null;
            }
        }

        public static MZ_Vias_Lugares? GetViaBySisCat(string siscatVia)
        {
            if (string.IsNullOrEmpty(siscatVia)) return null;

            if (siscatVia.Substring(0, 4) != "1003") siscatVia = string.Format("1003{0}", siscatVia);
            try
            {
                MZ_Vias_Lugares? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    if (siscatVia.Length == 17) //nuevo codigo
                        result = sqlConnection.Query<MZ_Vias_Lugares?>(string.Format("SELECT TOP 1 * FROM MZ_Vias_Lugares WHERE CodigoSisCat ='{0}'", siscatVia)).FirstOrDefault();
                    else
                        result = sqlConnection.Query<MZ_Vias_Lugares?>(string.Format("SELECT TOP 1 * FROM MZ_Vias_Lugares WHERE ViejoCodigoSisCat ='{0}'", siscatVia)).FirstOrDefault();
                }
                return result;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public static string? GetSisCatViaById(int? IdVia)
        {
            if (IdVia == null) return null;
            try
            {
                string? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<string>(string.Format("SELECT CODIGOSISCAT FROM MZ_Vias_Lugares WHERE Id = {0} ", IdVia.ToString())).FirstOrDefault();
                }
                return result;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public static List<int>? GetIdViaList(string filterSQL)
        {
            if (!string.IsNullOrEmpty(filterSQL)) filterSQL = string.Format(" WHERE CodigoSisCat LIKE '%{0}%'", filterSQL); //  AND Ref_ZonaValor_12 IS NOT NULL
            try
            {
                List<int>? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<int>(string.Format(@"SELECT Id FROM MZ_Vias_Lugares {0}", filterSQL)).ToList();
                }
                return result;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        #endregion MANZANAS, VIAS, BARRIOS, ZONAS

        #region INDEMNIZACIONES

        public static IEnumerable<string>? GetCompensationList(string codSisCatBase, string userId)
        {
            if (string.IsNullOrEmpty(codSisCatBase)) return null;
            try
            {
                IEnumerable<string>? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<string>(
                        string.Format(@"SELECT CodigoSisCat FROM PD_Propiedades P WHERE P.CodigoSisCat = '{0}' AND P.esIndemnizacion = 1", codSisCatBase)).AsEnumerable();
                }
                return result;
            }
            catch (Exception ex)
            {
                write2SisCatLog("INDEMNIZACIONES", string.Format(@"Falló al leer lista de Indemnizaciones. Error {0}", ex.Message), userId);
                //throw ex;
                return null;
            }
        }

        public static bool CreateCompensation(string siscatcode, int consec, string observ, int userId)
        {
            if (string.IsNullOrEmpty(siscatcode)) return false;
            if (consec < 0) return false;

            try
            {
                int result = -1;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Execute(string.Format("CreaIndemnizacion")
                                , new { pCODSISCAT = siscatcode, CONSEC = consec.ToString(), OBSERV = observ, userId }, commandType: CommandType.StoredProcedure, commandTimeout: 1000);
                }
                return result > 0;
            }
            catch (Exception exe)
            {
                var message = string.Format("Error creando registro de indemnización {0} para CodigoSiscat {1}.  Error {2} {3}", consec, siscatcode, exe.Message, exe.StackTrace);
                write2SisCatLog("INDEMNIZACIONES", message, userId.ToString());
                return false;
            }
        }

        #endregion INDEMNIZACIONES

        //Esta seccion se reescribira para SUAM
        //#region PROPIETARIOS Y CONTRIBUYENTES
        //public static string? GetSisCatPropietarioById(int? IdPropietario)
        //{
        //    if (IdPropietario == null)
        //        return null;
        //    try
        //    {
        //        string? result = null;
        //        using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
        //        {
        //            sqlConnection.Open();
        //            result = sqlConnection.Query<string>(string.Format(@"
        //                 SELECT TOP (1) A.CodigoPropietario + ' / ' 
        //                    + 'C:' + (CASE WHEN CEDULA IS NULL THEN '' ELSE CEDULA END) 
        //                    + ' R:' + (CASE WHEN RUC IS NULL THEN '' ELSE RUC END)  
        //                    + ' / ' + PROPIETARIO AS Expr1 
        //                 FROM dbo.VR_PROPIETARIOS AS A 
        //                 WHERE (IDPROPIETARIO = {0})", IdPropietario.ToString())).FirstOrDefault();
        //        }
        //        return result;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}

        //public static string? GetNombrePropietarioById(int? IdPropietario)
        //{
        //    if (IdPropietario == null) return null;
        //    try
        //    {
        //        string? result = null;
        //        using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
        //        {
        //            sqlConnection.Open();
        //            result = sqlConnection.Query<string>(string.Format(@"
        //                 SELECT TOP 1 PROPIETARIO FROM dbo.VR_PROPIETARIOS AS A WHERE IDPROPIETARIO = {0}", IdPropietario)).FirstOrDefault();
        //        }
        //        return result;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}

        //public static IEnumerable<PC_PropietariosContribuyentes> SearchContribsByName(string text)
        //{
        //    if (string.IsNullOrEmpty(text))
        //        return null;
        //    try
        //    {
        //        string sp_method = "SearchContribuyentesPorNombre";

        //        IEnumerable<PC_PropietariosContribuyentes> result = null;
        //        using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
        //        {
        //            sqlConnection.Open();
        //            result = sqlConnection.Query<PC_PropietariosContribuyentes>(string.Format("{0}", sp_method),
        //                    new { text_to_search = text }, commandType: CommandType.StoredProcedure, commandTimeout: 1000);
        //        }
        //        return result;
        //    }
        //    catch (Exception exe)
        //    {
        //        var message = string.Format("Error buscando Propietarios por Nombre con criterio {0}.  Error {1} {2}", text, exe.Message, exe.StackTrace);
        //        Logger.Error(message, HttpContext.Current);
        //        return null;
        //    }
        //}

        ////public static int GetPropietarioByIdent(string identidad, ref PC_PropietariosContribuyentes propiet) //Puede ser cedula, RUC, pasaporte, etc
        ////{
        ////    try
        ////    {
        ////        if (identidad == null) return -1;
        ////        IEnumerable<PC_PropietariosContribuyentes> result = null;
        ////        using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
        ////        {
        ////            sqlConnection.Open();
        ////            result = sqlConnection.Query<PC_PropietariosContribuyentes>(string.Format(
        ////                @"SELECT * FROM PC_PropietariosContribuyentes WHERE CEDULA = '{0}' OR RUC = '{0}'"
        ////                , identidad));
        ////        }
        ////        if ((result == null) || (result.Count() == 0)) return -1;
        ////        else if (result.Count() > 1) return -1 * result.Count();
        ////        else
        ////        {
        ////            propiet = result.First();
        ////            return 0;
        ////        }
        ////    }
        ////    catch (Exception ex)
        ////    {
        ////        throw ex;
        ////    }
        ////}

        //public static int GetPropietarioByIdent(string identidad) //Puede ser cedula, RUC, pasaporte, etc
        //{
        //    try
        //    {
        //        if (identidad == null) return -1;
        //        IEnumerable<int> result = null;
        //        using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
        //        {
        //            sqlConnection.Open();
        //            result = sqlConnection.Query<int>(string.Format(@"SELECT Id FROM PC_PropietariosContribuyentes WHERE CEDULA = '{0}' OR RUC = '{0}'", identidad));
        //        }
        //        if (result == null || result.Count() == 0) return -1;
        //        else if (result.Count() > 1) return -1 * result.Count();
        //        else
        //        {
        //            return result.First();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}

        //public static string? GetNameFromId(int? idPropietario)
        //{
        //    if (idPropietario == null)
        //        return null;
        //    try
        //    {
        //        string? result = null;
        //        using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
        //        {
        //            sqlConnection.Open();
        //            result = sqlConnection.Query<string>(string.Format(@"
        //                SELECT PROPIETARIO FROM VR_PROPIETARIOS WHERE IDPROPIETARIO = {0}",
        //                idPropietario.ToString())).FirstOrDefault();
        //        }
        //        return result;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}

        //public static IEnumerable<PD_Propiedades?> GetPropiedadesByContrib(int idContrib, int annoFiscal = 2021)
        //{
        //    //if (!FlagsHelper.IsSet(Globals.Values.userPermissions, SisCatPermisos.Baja) &&
        //    //    !FlagsHelper.IsSet(Globals.Values.userPermissions, SisCatPermisos.BajaManzana) &&
        //    //    !FlagsHelper.IsSet(Globals.Values.userPermissions, SisCatPermisos.Admin))
        //    //{
        //    //    MessageBox.Show("No tiene permisos suficientes para realizar esta operación");
        //    //    return;
        //    //}
        //    try
        //    {
        //        IEnumerable<PD_Propiedades?> result = null;
        //        using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
        //        {
        //            sqlConnection.Open();
        //            result = sqlConnection.Query<PD_Propiedades?>(string.Format(@"SELECT * FROM PD_Propiedades 
        //                    WHERE RIGHT(CodigoSisCat,4) = '{0}' AND Id IN (SELECT IdPropiedad FROM PD_DatosLegales L WHERE L.IdContribuyente = {1})", annoFiscal, idContrib)).AsEnumerable();
        //        }
        //        return result;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}

        //public static IEnumerable<PD_Propiedades?> GetPropiedadesByPropiet(int idPropiet, int annoFiscal = 2021)
        //{
        //    try
        //    {
        //        IEnumerable<PD_Propiedades?> result = null;
        //        using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
        //        {
        //            sqlConnection.Open();
        //            result = sqlConnection.Query<PD_Propiedades?>(string.Format(@"SELECT * FROM PD_Propiedades 
        //                    WHERE RIGHT(CodigoSisCat,4) = '{0}' AND Id IN (SELECT IdPropiedad FROM LNK_Propiedades_Propietarios L WHERE L.IdPropietario = {1})", annoFiscal, idPropiet)).AsEnumerable();
        //        }
        //        return result;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}

        //public static IEnumerable<VR_PROPIETARIOS> GetPropietariosByCod(string _cod)
        //{
        //    if (string.IsNullOrEmpty(_cod)) return null;

        //    try
        //    {
        //        IEnumerable<VR_PROPIETARIOS> result = null;
        //        using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
        //        {
        //            sqlConnection.Open();
        //            result = sqlConnection.Query<VR_PROPIETARIOS>(string.Format(@"SELECT * FROM VR_PROPIETARIOS 
        //                    WHERE CodigoPropietario = '{0}'", _cod)).AsEnumerable();
        //        }
        //        return result;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}

        //public static IEnumerable<PC_PropietariosContribuyentes> GetPropietariosByCod_Table(string _cod)
        //{
        //    if (string.IsNullOrEmpty(_cod)) return null;

        //    try
        //    {
        //        IEnumerable<PC_PropietariosContribuyentes> result = null;
        //        using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
        //        {
        //            sqlConnection.Open();
        //            result = sqlConnection.Query<PC_PropietariosContribuyentes>(string.Format(
        //                    @"SELECT * FROM PC_PropietariosContribuyentes 
        //                    WHERE CodigoPropietario = '{0}'", _cod)).AsEnumerable();
        //        }
        //        return result;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}

        //public static IEnumerable<VR_PROPIETARIOS> GetPropietariosByCedulaRUC(string _docId)
        //{
        //    if (string.IsNullOrEmpty(_docId)) return null;

        //    try
        //    {
        //        IEnumerable<VR_PROPIETARIOS> result = null;
        //        using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
        //        {
        //            sqlConnection.Open();
        //            result = sqlConnection.Query<VR_PROPIETARIOS>(string.Format(@"SELECT * FROM VR_PROPIETARIOS 
        //                    WHERE Cedula = '{0}' OR RUC = '{0}'", _docId)).AsEnumerable();
        //        }
        //        return result;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}

        //public static IEnumerable<VR_PROPIETARIOS> GetPropietariosByName(string _name)
        //{
        //    if (string.IsNullOrEmpty(_name)) return null;

        //    try
        //    {
        //        IEnumerable<VR_PROPIETARIOS> result = null;
        //        using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
        //        {
        //            sqlConnection.Open();
        //            result = sqlConnection.Query<VR_PROPIETARIOS>(string.Format(@"SELECT * FROM VR_PROPIETARIOS 
        //                    WHERE PROPIETARIO LIKE '%{0}%'", _name)).AsEnumerable();
        //        }
        //        return result;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}

        //public static bool ExistPropietCode(string propietcode)
        //{
        //    if (string.IsNullOrEmpty(propietcode))
        //        return false;
        //    try
        //    {
        //        int result = -1;
        //        using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
        //        {
        //            sqlConnection.Open();
        //            result = sqlConnection.Query<int>(string.Format("SELECT count(*) FROM PC_PropietariosContribuyentes WHERE CODIGOPROPIETARIO = '{0}'", propietcode)).FirstOrDefault();
        //        }
        //        return result > 1;
        //    }
        //    catch (Exception ex)
        //    {
        //        return false;
        //    }

        //}

        //#endregion PROPIETRARIOS Y CONTRIBUYENTES

        #region BIENES COMUNES COMPARTIDOS (BCC)

        public static void DeletePH_BCC(int? IdBCC)
        {
            if (IdBCC == null) return;
            try
            {
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    sqlConnection.Query<string>(string.Format("DELETE LNK_PH_BCC WHERE IdBCC = {0}", IdBCC.ToString())).FirstOrDefault();
                }
                return;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public static int SetBCCValues(int IdBCC, double? _supTerreno, double? _supEdif, int _factor, double? _porciento)
        {
            try
            {
                int result;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Execute(string.Format(@"UPDATE PD_BienesComunes 
                        SET Superficie_Cartografica = {0}, Superficie_Edificada = {1}, REF_FactorDistribucion = {2}, PorcientoBCC = {3} WHERE Id = {4}", _supTerreno, _supEdif, _factor, _porciento, IdBCC));
                }
                return result;
            }
            catch (Exception exe)
            {
                var message = string.Format(@"Error al intentar actualizar BCC con Id {0}  Error {1} {2}", IdBCC, exe.Message, exe.StackTrace);
                return -1;
            }

        }

        public static void DeleteBCC_Mejoras(int? IdBCC, int IdPropiedad)
        {
            if (IdBCC == null) return;
            try
            {
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    sqlConnection.Query<string>(string.Format(@"DELETE PD_Mejoras WHERE IdBCC = {0} AND IdPropiedad = {1}", IdBCC, IdPropiedad));
                }
                return;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public static PD_BienesComunes? GetBCCByCode(int IdPropiedad, string bcccode)
        {
            if (string.IsNullOrEmpty(bcccode))
                return null;
            try
            {
                PD_BienesComunes? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<PD_BienesComunes>(string.Format(@"SELECT TOP 1 * FROM PD_BienesComunes WHERE IdPropiedad ={0} AND CodigoBCC = '{1}'", IdPropiedad, bcccode)).FirstOrDefault();
                }
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion  BIENES COMUNES COMPARTIDOS (BCC)

        #region ALERTAS POR VALOR IBI

        //public static double? GetValorIBI_SCN3(string viejocodigosiscat, int annoFiscal)

        //public static void PutAlert(PD_Propiedades?  propiedad, int annoCalculo, double IBI3, double IBI4, string userName)

        //public static int SetAlertFlag(string codSisCat, bool flag)

        //public static IEnumerable<Alertas.Alerts> GetAlerts()

        #endregion ALERTAS POR VALOR IBI

        public static bool MissingParalelValuesRestore(int _idPropiedad, int _anno, int _userid)
        {
            //Returns true if exists a row for IBI for this paralel property, but no vcalc_props and is capable of completing it
            try
            {
                int result = 0;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Execute(string.Format("{0}", "COMPLETA_PARALELA"), new
                    {
                        IdPropiedad = _idPropiedad,
                        annofiscal = _anno,
                        userId = _userid
                    }, commandType: CommandType.StoredProcedure, commandTimeout: 1000);
                    return result >= 0;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //public static IEnumerable<Notificacion2019> GetNotificaciones2019(string tabName, int idInicial, int IdFinal)
      
        //public static IEnumerable<Notificacion2020> GetNotificaciones2020(string tabName, int idInicial, int IdFinal)
 
        //public static IEnumerable<Notificacion2021> GetNotificaciones2021(string tabName, int idInicial, int IdFinal)
        
        //public static IEnumerable<Notificacion2022> GetNotificaciones2022(string tabName, int idInicial, int IdFinal)
       
        //public static IEnumerable<Notificacion2023> GetNotificaciones2023(string tabName, int idInicial, int IdFinal)

        //public static int GetCompatibilityStateDeprecated(int IdPropiedad, string external_app)


        //public static bool SetCompatibilityStateDeprecated(int IdPropiedad, byte state, string external_app)

        //public static int Parche2020Aplicable(int IdPropiedad)
        //{
        //    //Verifica si se cumplen las condiciones para aplicar parche 2020
        //    // 1. No es paralela
        //    // 2. No esta bloqueada por anno fiscal inicial
        //    // 3. Existe la propiedad en 2019 con 2

        //    //Retorna el id de la prop en 2019 si existe
        //    try
        //    {
        //        int result = 0;
        //        using (var sqlConnection = new SqlConnection("" + "Connection TimeOut=120;"))
        //        {
        //            sqlConnection.Open();
        //            int? prop = sqlConnection.Query<int>(string.Format(@"
        //                SELECT P19.Id
        //                FROM PD_Propiedades P
        //                    INNER JOIN PD_DatosFisicos DF ON DF.IdPropiedad = P.Id
        //                    LEFT OUTER JOIN MASIVA2020.MATRICES_ID2020 M ON M.ID2020 = P.Id
        //                    LEFT OUTER JOIN PD_Propiedades  P19 ON 
        //                     dbo.CODSISCAT_WITHOUT_SUFIX(P19.CodigoSisCat) =
	       //             	 dbo.CODSISCAT_WITHOUT_SUFIX(P.CodigoSisCat) 
        //                     AND RIGHT(P19.CodigoSisCat, 5) = '_2019'    
        //                WHERE P.ID = {0} AND
        //                    --NO ES PARALELA O SI ES PARALELA PERO NO DE LAS MATRICES 5 Y 6%
        //                    (DF.Ref_TipoValoracion <> 4 OR
        //                        (DF.Ref_TipoValoracion = 4 AND M.ID2020 IS NULL)) AND
        //                    --NO BLOQUEADA EN 2020
        //                    (P.Anno_Fiscal_Inicial IS NULL OR P.Anno_Fiscal_Inicial <= 2020) AND
        //                    -- EXISTE EN 2019
        //                    P19.Id IS NOT NULL AND
        //                    -- Y NO BLOQUEADA EN 2019
        //                    (P19.Anno_Fiscal_Inicial IS NULL OR P19.Anno_Fiscal_Inicial <= 2019)
        //                ", IdPropiedad)).FirstOrDefault();
        //            result = prop == null ? 0 : (int)prop;
        //        }
        //        return result;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}

        public static List<int> GetIdListFromSisCatList(string liststr)
        {
            using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
            {
                sqlConnection.Open();
                var propiedades = sqlConnection.Query<int>(string.Format(@"SELECT ID FROM PD_Propiedades WITH (NOLOCK) WHERE IdPropiedadMatriz IS NULL AND CodigoSisCat in ({0}) ", liststr), commandTimeout: 180).ToList();
                return propiedades;
            }
        }

        //public static string? GetStrategy(int IdPropiedad)

        public static string? GetInactiveOperatorAcronym(int idOper)
        {
            try
            {
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    var result = sqlConnection.Query<string>(string.Format(@"SELECT Siglas FROM OPR_Operadores_Alfanumericos WHERE Id = {0} AND Activo = 0", idOper)).FirstOrDefault();
                    return result;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //public static void CopyTo(Stream src, Stream dest)
        //{
        //    byte[] bytes = new byte[4096];

        //    int cnt;

        //    while ((cnt = src.Read(bytes, 0, bytes.Length)) != 0)
        //    {
        //        dest.Write(bytes, 0, cnt);
        //    }
        //}

        //public static byte[] Zip(string str)
        //{
        //    var bytes = Encoding.UTF8.GetBytes(str);

        //    using (var msi = new MemoryStream(bytes))
        //    using (var mso = new MemoryStream())
        //    {
        //        using (var gs = new GZipStream(mso, CompressionMode.Compress))
        //        {
        //            CopyTo(msi, gs);
        //        }
        //        return mso.ToArray();
        //    }
        //}

        //public static string? Unzip(byte[] bytes)
        //{
        //    using (var msi = new MemoryStream(bytes))
        //    using (var mso = new MemoryStream())
        //    {
        //        using (var gs = new GZipStream(msi, CompressionMode.Decompress))
        //        {
        //            CopyTo(gs, mso);
        //        }
        //        return Encoding.UTF8.GetString(mso.ToArray());
        //    }
        //}

        //public static string? WriteCC(int idPropiedad, clsCertificadoCatastral cc, int IdOperador = 0)

        /* Jose: MOD 20230215 */
        //public static clsCertificadoCatastral ReadCC(int idPropiedad, string numDoc = "", int consec = 0)

        //public static IEnumerable<infoCCList> GetCCList(int idPropiedad)

        //public static int UpdateContribData(int contribId, string cedula, string RUC, string nombreCompleto, string primNombre, string segNombre, string primApell, string segApell, string domFiscal)
       
        public static double? GetPredioSuperficieEdificadaById(int idprop)  // REPETIDA??????????????
        {
            try
            {
                double? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<double?>(string.Format(@"SELECT SUM(SuperficieConstruida) FROM ED_Edificaciones WHERE IdPropiedad = {0} ", idprop)).FirstOrDefault();
                }
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static int SetAppraiser(int idPropiedad, int idValuador, string fechaValuacion)
        {
            try
            {
                int result;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    var sql = string.Format(@"SET DATEFORMAT YMD; UPDATE PD_Propiedades SET IdValuador = {0}, FechaValuacion = '{1}' WHERE Id = {2}", idValuador, fechaValuacion, idPropiedad);
                    result = sqlConnection.Execute(sql);
                }
                return result;
            }
            catch (Exception exe)
            {
                var message = string.Format("Error al intentar cambiar el Valuador de paralela {0}  Error {1} {2}", idPropiedad, exe.Message, exe.StackTrace);
                return -1;
            }
        }

        public static myTypes.infoValuador? GetAppraiser(int idPropiedad)
        {
            try
            {
                var result = new myTypes.infoValuador();
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result.Id = sqlConnection.Query<int?>(string.Format(@"SELECT IdValuador FROM PD_Propiedades WHERE Id = {0}", idPropiedad)).FirstOrDefault();
                    result.Fecha = sqlConnection.Query<DateTime?>(string.Format(@"SELECT FechaValuacion FROM PD_Propiedades WHERE Id = {0}", idPropiedad)).FirstOrDefault();
                }
                return result;
            }
            catch (Exception exe)
            {
                var message = string.Format("Error al intentar recuperar el Valuador de paralela {0}  Error {1} {2}", idPropiedad, exe.Message, exe.StackTrace);
                return null;
            }
        }

        public static IEnumerable<dynamic> GetPropiedadesBySisCatFragment(string siscatFragment, int annoFiscal)
        {
            try
            {
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    var propiedades = sqlConnection.Query(string.Format(@"
                             SELECT Id, CodigoSisCat FROM PD_Propiedades WITH (NOLOCK) WHERE CodigoSisCat like '%{0}%' AND AnnoFiscal = {1} AND IdPropiedadMatriz IS NULL ORDER BY CodigoSisCat"
                            , siscatFragment, annoFiscal)).ToList();
                    return propiedades;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static IEnumerable<dynamic> GetPropiedadesBySisCatFragment_NoPH(string siscatFragment, int annoFiscal)
        {
            try
            {
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    var propiedades = sqlConnection.Query(string.Format(@"
                             SELECT Id, CodigoSisCat FROM PD_Propiedades WITH (NOLOCK) WHERE CodigoSisCat like '%{0}%' AND AnnoFiscal = {1} AND IdPropiedadMatriz IS NULL AND (RegimenPH IS NULL OR RegimenPH = 0)
                             ORDER BY CodigoSisCat", siscatFragment, annoFiscal)).ToList();
                    return propiedades;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static int IsChangeSuspected(int older, int newer, int propIdOlder, int propIdNewer, string userName) //PROBABLE DEPRECATED!!!!!!!!!!!
        {
            try
            {
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    // @IDOlder INT, @IDNewer INT, @OlderYear INT, @NewerYear INT, @Changed INT OUTPUT
                    var param = new { IDOlder = propIdOlder, IDNewer = propIdNewer, NewerYear = newer, OlderYear = older };
                    var dynParams = new DynamicParameters();
                    dynParams.AddDynamicParams(param);
                    dynParams.Add("Changed", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    sqlConnection.Query<int>("SP_PDChanged", dynParams, commandType: CommandType.StoredProcedure);
                    int hasChanged = dynParams.Get<int>("Changed");
                    return hasChanged;
                }
            }
            catch (Exception ex)
            {
                //write2SisCatLog("SCN4Data", string.Format(@"IsChangeSuspected Exception {0} Stack {1}", ex.Message, ex.StackTrace), userName);
                return -100;
            }
        }

        public static bool hasChanged(int idProp, string userName)
        { // Determina si fue modificada y no calculada
            try
            {
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    var result = sqlConnection.Query<DateTime?>(string.Format(@"SELECT MAX(Fecha) FROM SCN4_Control_Produccion WHERE IdPropiedad = {0} ", idProp)).FirstOrDefault();
                    if (result == null) return false;

                    var result1 = sqlConnection.Query<DateTime?>(string.Format(@"SELECT MAX(ACTIONDATE) FROM xH_VCalc_Propiedades WHERE IdPropiedad = {0} ", idProp)).FirstOrDefault();
                    if (result == null) return true;

                    return result1 < result;
                }
            }
            catch (Exception ex)
            {
                //write2SisCatLog("SCN4Data", string.Format(@"hasChanged Exception {0} Stack {1}", ex.Message, ex.StackTrace), userName);
                return false;
            }
        }

        /*            logRec["Date"] = DateTime.Now;
            logRec["IdSesion"] = Globals.Values.sessionId;
            logRec["IdPropiedad"] = IdPropiedad;
            logRec["Entidad"] = entidad;
            logRec["Modificacion"] = modificacion;
            logRec["Columnas"] = string.Format("{0}", columnas);
            logRec["IdOperador"] = Globals.Values.userId;
            logRec["Procesado"] = false;
        */
        public static void write2ReplicationLog(int propId, string sessionId, string entity, string updateType, string columns, int operatorId)
        {
            if (sessionId == null) return;
            try
            {
                int result;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Execute(string.Format(
                        @"INSERT INTO PD_UPDATE_LOGS( IdPropiedad, IdSesion, Entidad, Modificacion, Columnas, IdOperador, [Date], Procesado ) VALUES( {0}, '{1}', '{2}', '{3}', '{4}', {5}, GETDATE(), 0)",
                        propId, sessionId, entity, updateType, columns, operatorId));
                }
                return;
            }
            catch (Exception exe)
            {
                var message = string.Format("Error al intentar registrar un evento en el Log de Replicacion  Error {1} {2}", sessionId, exe.Message, exe.StackTrace);
                return;
            }
        }

        public static void DeleteIBI(int idpropiedad, bool both = false)
        {
            try
            {
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    sqlConnection.Query<string>(string.Format("DELETE VCALC_IBI WHERE IDPROPIEDAD = {0}", idpropiedad)).FirstOrDefault();
                    if (both) sqlConnection.Query<string>(string.Format("DELETE VCALC_Propiedades WHERE IDPROPIEDAD = {0}", idpropiedad)).FirstOrDefault();
                }
                return;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        //public static double GetApplicablePercent2021(int IdPropiedad, int? IdPropiedad2020, double? IBI2020, bool? altoValor)
 
        public static IEnumerable<myTypes.clsInfoReplicacion>? GetInfoReplicacion(int Idpropiedad, DateTime start)
        {
            IEnumerable<myTypes.clsInfoReplicacion>? result = null;
            try
            {
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<myTypes.clsInfoReplicacion>(string.Format(@"SET DATEFORMAT YMD; SELECT DISTINCT  
                                    P1.Id AS IdPropiedad, IdSesion, dbo.F_REPL_STATE(UL.IdSesion) AS Estado
                                    ,STUFF( (SELECT DISTINCT ', ' + UL.ENTIDAD FROM PD_UPDATE_LOGS UL WHERE UL.IdPropiedad = P1.Id  
			                                    AND Entidad NOT IN ('REPLICACION ACTIVADA', 'REPLICACION CONCLUIDA', 'REPLICACION RECUPERADA') 
			                                    AND UL.DATE BETWEEN '{1}' AND GETDATE()
			                                    ORDER BY 1 FOR XML PATH(''), TYPE).value('.','varchar(max)'),1,2, '') AS EntidadesAfectadas
                                    FROM PD_Propiedades P1 
                                    INNER JOIN PD_UPDATE_LOGS UL ON UL.IdPropiedad = P1.Id
                                    WHERE P1.Id = {0} AND UL.DATE BETWEEN '{1}' AND GETDATE()", Idpropiedad, start.ToString("yyyy/MM/dd"))).AsEnumerable();
                }
                return result;
            }
            catch (Exception ex)
            {
                var ret = new myTypes.clsInfoReplicacion();
                ret.IdPropiedad = -1; ret.EntidadesAfectadas = ex.Message + "\\" + ex.StackTrace;
                result = new List<myTypes.clsInfoReplicacion>(); ((List<myTypes.clsInfoReplicacion>)result).Add(ret);
                return result;
            }
        }

        public static void SetReplicationCompleted(int IdPropiedad, string sessionId, int userId)
        {
            try
            {
                int result;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Execute(string.Format(
                        @"INSERT INTO PD_Update_Logs(IdPropiedad, IdSesion, Date, Entidad, Modificacion, Columnas, IdOperador, Procesado) VALUES( {0}, '{1}', '{2}', '{3}', '{4}', '{5}', {6}, {7})"
                        , IdPropiedad, sessionId, DateTime.Now, "REPLICACION RECUPERADA", "NO ACTION", string.Empty, userId, 0));
                    result = sqlConnection.Execute(string.Format(
                        @"INSERT INTO PD_Update_Logs(IdPropiedad, IdSesion, Date, Entidad, Modificacion, Columnas, IdOperador, Procesado) VALUES( {0}, '{1}', '{2}', '{3}', '{4}', '{5}', {6}, {7})"
                        , IdPropiedad, sessionId, DateTime.Now, "REPLICACION CONCLUIDA", "NO ACTION", string.Empty, userId, 0));
                }
                return;
            }
            catch (Exception exe)
            {
                var message = string.Format("Error al intentar confirmar replicacion concluida {0}  Error {1} {2}", IdPropiedad, exe.Message, exe.StackTrace);
                return;
            }
        }

        //public static bool esJuridico(string codigosiscat, int idPropiedad) //DEPRECATED

        public static bool IsDeductible(string codSisCat) //lo asume SUAM, usar vista de personas
        {
            int? result = 0;
            try
            {
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<int?>(string.Format(@"...", codSisCat)).FirstOrDefault();
                }
                return (result != null);
            }
            catch (Exception ex)
            {
                return true;
            }
        }

        //public static int? GetIdByCodPropiet(string codPropiet) // DEPRECATED, no such as codpropiet

        //public static string? GetCodPropietById(int idPropiet) // DEPRECATED, no such as codpropie

        //public static int ExistCedulaOrRuc(string cedula, string RUC) // DEPRECATED  Retortna negativo si error, 1 si cedula existe, 2 si RUC existe, 0 si ninguno existe

        public static bool CreateEmptyCompensation(string codigoSisCat, int userId)
        {
            if (string.IsNullOrEmpty(codigoSisCat)) return false;
            try
            {
                int result;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Execute(string.Format(@"INSERT INTO PD_Propiedade(CodigoSisCat, IdOperador, FechaActualizacion) VALUES( '{0}', {1}, GETDATE())", codigoSisCat, userId));
                    return result > 0;
                }
            }
            catch (Exception exe)
            {
                var message = string.Format("Error al intentar registrar una nueva indemnización con CodigoSiscat {0}  Error {1} {2}", codigoSisCat, exe.Message, exe.StackTrace);
                return false;
            }
        }


        //public static double? GetCBU2022(int idPropiedad, int annofiscal)
        public static double? GetCBU(int idPropiedad, int annofiscal)
        { // 2022 Y SIGUIENTES
            double? result;
            try
            {
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<double?>(string.Format(
                            @"SELECT (CASE WHEN DF.Ref_Rendimiento_338 = -1 THEN CB.CBUNivelacion ELSE GV.CBU END)
                                FROM PD_DatosTerreno DF
	                                LEFT OUTER JOIN REF_GruposValorUniforme GV ON GV.Id = DF.Ref_Rendimiento_338
	                                INNER JOIN PD_CBUxPROP CB ON CB.IdPropiedad = DF.IdPropiedad
                                WHERE DF.IdPropiedad = {0} AND CB.AnnoFiscal = {1}", idPropiedad, annofiscal)).FirstOrDefault();
                }
                return result;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        //public static bool SetCBU2022(int idPropiedad, string CBUValue, int annofiscal = 2022)
        public static bool SetCBU(int idPropiedad, string CBUValue)
        {
            int? result;
            try
            {
                double CBU;
                if (!double.TryParse(CBUValue, out CBU)) return false;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Execute(string.Format(@"UPDATE PD_DatosTerreno SET Ref_GrupoValorUniforme = -1, CBUDirecto = {1} WHERE IdPropiedad = {0}", idPropiedad, CBU));
                    return (result > 0);
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        //public static double? GetCBUEdif2022(int idPropiedad, int annofiscal)
        public static double? GetCBUEdif(int idPropiedad, int annofiscal)
        {
            double? result;
            try
            {
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<double?>(string.Format(
                              @"SELECT CBU FROM ED_Edificaciones E INNER JOIN REF_GruposValorEdifUniforme GV ON GV.Id = E.Ref_GrupoValorEdifUniforme WHERE E.IdPropiedad = {0} AND GV.AnnoFiscal = {1}"
                              , idPropiedad, annofiscal)).FirstOrDefault();
                }
                return result;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        //public static bool SetCBUEdif2022(int idPropiedad, string CBUValue, int annofiscal)
        public static bool SetCBUEdif(int idPropiedad, string CBUValue, int annofiscal)
        {
            int? result;
            try
            {
                double CBU;
                if (!double.TryParse(CBUValue, out CBU)) return false;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<int?>(string.Format(
                                @"SELECT GVE.Id FROM REF_GruposValorEdifUniforme GVE WHERE {0} >= GVE.Min AND {0} < GVE.Max AND AnnoFiscal = {1}", CBU, annofiscal)).FirstOrDefault();
                    if (result == null)
                    {
                        result = sqlConnection.Query<int?>(string.Format(
                                    @"SELECT TOP 1 GVE.ID FROM REF_GruposValorEdifUniforme GVE WHERE {0} < Min ORDER BY Min  AND AnnoFiscal = {1}", CBU, annofiscal)).FirstOrDefault();
                    }

                    var result1 = sqlConnection.Execute(string.Format(
                                 @"UPDATE ED_Edificaciones SET REF_GruposValorEdifUniforme = {0} WHERE IdPropiedad = {1}", result, idPropiedad));

                    return result1 > 0;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        //public static bool updateCBUHistory(string codSisCat) //DEPRECATED

        public static List<myTypes.infoLastUpdates>? GetLastUpdates(int? idPropiedad, int desde)
        {
            if (idPropiedad == null) return null;
            try
            {
                List<myTypes.infoLastUpdates>? result = null;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<myTypes.infoLastUpdates>(string.Format(
                                      @"SELECT IdPropiedad, IdOperador, (SELECT SIGLAS FROM OPR_Operadores_Alfanumericos O WHERE O.Id = V.IdOperador) AS Operador, Fecha AS FechaUpdate, ACCION AS tipoUpdate
                                        FROM SCN4_Control_Produccion V 
                                        WHERE IdPropiedad = {0} AND YEAR(Fecha) >= {1} ORDER BY Fecha DESC", idPropiedad, desde)).ToList();
                }
                return result;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        //public static int ApplyTemporaryReliefPatch(int idProp, int userid) //DEPRECATED

        public static int IsCalculable(int idprop) //DEPRECATED ?????
        {
            //Determina si es calculable sin CBU History
            int result = 0;
            try
            {
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<int>(string.Format(@"SELECT dbo.udf_IsCalculable({0})", idprop)).FirstOrDefault();
                }
                return result;
            }
            catch (Exception exe)
            {
                var message = string.Format("Error al determinar si es calculable sin CBUHistory {0} Error {1} {2}", idprop, exe.Message, exe.StackTrace);
                return -100;
            }
        }

        public static int esAltoValor(int idprop, int annofiscal)
        {
            //Determina si tiene IBI >= 5000 o si otra propiedad del mismo propietario tiene ibi >= 5000
            int result = 0;
            try
            {
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<int>(string.Format(@"SELECT dbo.udf_esAltoValor({0}, {1})", idprop, annofiscal)).FirstOrDefault();
                }
                return result;
            }
            catch (Exception exe)
            {
                var message = string.Format("Error al determinar si propiedad es de alto valor {0} Error {1} {2}", idprop, exe.Message, exe.StackTrace);
                return -100;
            }
        }

        public static int esAltoValorCodSisCat(string codsiscat, int annofiscal)
        {
            //Determina si tiene IBI >= 5000 o si otra propiedad del mismo propietario tiene ibi >= 5000
            int result = 0;
            try
            {
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<int>(string.Format(@"SELECT dbo.udf_esAltoValorCodSisCat('{0}', {1})", codsiscat, annofiscal)).FirstOrDefault();
                }
                return result;
            }
            catch (Exception exe)
            {
                var message = string.Format("Error al determinar si propiedad es de alto valor {0} Error {1} {2}", codsiscat, exe.Message, exe.StackTrace);
                return -100;
            }
        }

        //public static int? GetIndemAFiscal(int? idPropiedad)
        //{
        //    if (idPropiedad == null) return null;
        //    try
        //    {
        //        int? result = null;
        //        using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
        //        {
        //            sqlConnection.Open();
        //            result = sqlConnection.Query<int?>(string.Format(
        //                           @"SELECT I.AnnoFiscal FROM (SELECT TOP 1 AnnoFiscal FROM VCALC_IBI WHERE IDPROPIEDAD = {0} ORDER BY AnnoFiscal DESC) I", idPropiedad)).FirstOrDefault();
        //        }
        //        return result;
        //    }
        //    catch (Exception ex)
        //    {
        //        return null;
        //    }
        //}

        //public static string? GetPropBarrio(string codSisCat) //DEPRECATED

        public static bool esCalculable(int idPropiedad) //????????????? hya un isCalculable y un esCalculable, cual se mantiene ... if any
        {
            try
            {
                int result = 0;
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Query<int>(string.Format("SELECT dbo.udf_esCalculable({0})", idPropiedad)).FirstOrDefault();
                }
                return result > 0;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public static int SetInfoModificacion(int p_idPropiedad, string p_modulo, string p_modificaciones, int p_idoper, DateTime p_fecha)
        {
            int result;
            try
            {
                using (var sqlConnection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SQLDB"].ConnectionString))
                {
                    sqlConnection.Open();
                    result = sqlConnection.Execute(string.Format("dbo.udp_RegistrarModificacionesPropiedad")
                            , new { idPropiedad = p_idPropiedad, modulo = p_modulo, modificaciones = p_modificaciones, fecha = p_fecha, oper = p_idoper }
                            , commandType: CommandType.StoredProcedure, commandTimeout: 1000);
                    return result;
                }
            }
            catch (Exception ex)
            {
                return -1;
            }
        }

    }
}

