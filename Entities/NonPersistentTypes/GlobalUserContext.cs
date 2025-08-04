using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Entities.NonPersistentTypes.myTypes;

namespace Entities.NonPersistentTypes
{
    // Clase estática global para acceso directo (simple y práctica)
    public static class GlobalUserContext
    {
        private static cls_Configuracion? _globalConfig;

        public static cls_Configuracion GetCurrentConfig()
        {
            if (_globalConfig == null)
            {
                _globalConfig = new cls_Configuracion
                {
                    userName = "DefaultAdmin",
                    userPermissions = SisCatPermisos.Admin, // SIEMPRE Admin por ahora
                    isAuthenticated = true,
                    annoFiscal = DateTime.Now.Year // Default fallback
                };
            }
            return _globalConfig;
        }

        // CORRECCIÓN: Método mejorado que acepta año fiscal
        public static void SetUserContext(string userName, SisCatPermisos permissions, int? annoFiscal = null)
        {
            if (_globalConfig == null) _globalConfig = new cls_Configuracion();

            _globalConfig.userName = userName;
            _globalConfig.userPermissions = permissions;
            _globalConfig.isAuthenticated = true;
            // CORRECCIÓN: Usar año fiscal proporcionado o actual como fallback
            _globalConfig.annoFiscal = annoFiscal ?? DateTime.Now.Year;
        }

        // CORRECCIÓN: Método para limpiar contexto en logout
        public static void ClearUserContext()
        {
            _globalConfig = null;
        }

        // CORRECCIÓN: Método para actualizar solo el año fiscal
        public static void UpdateAnnoFiscal(int annoFiscal)
        {
            var config = GetCurrentConfig();
            config.annoFiscal = annoFiscal;
        }

        public static bool HasPermission(SisCatPermisos permission)
        {
            var config = GetCurrentConfig();
            // Si es Admin, tiene todos los permisos
            if (FlagsHelper.IsSet(config.userPermissions, SisCatPermisos.Admin)) return true;

            return FlagsHelper.IsSet(config.userPermissions, permission);
        }

        public static bool IsAdmin()
        {
            var config = GetCurrentConfig();
            return FlagsHelper.IsSet(config.userPermissions, SisCatPermisos.Admin);
        }

        public static string GetCurrentUser()
        {
            return GetCurrentConfig().userName ?? "Usuario";
        }

        // CORRECCIÓN: Método para obtener año fiscal actual
        public static int GetCurrentAnnoFiscal()
        {
            return GetCurrentConfig().annoFiscal ?? DateTime.Now.Year;
        }
    }

    // Helper class para manejo de permisos
    public static class FlagsHelper
    {
        public static byte[] ToByteArray(this SisCatPermisos p_permiso)
        {
            var p_array = p_permiso.ToString().ToCharArray();
            var result = new byte[p_array.Length];
            for (int i = 0; i < p_array.Length; i++)
            {
                result[i] = (byte)p_array[i];
            }
            return result;
        }

        public static SisCatPermisos FromByteArray(this byte[] array)
        {
            if (array == null) return SisCatPermisos.None;
            var charArray = new char[array.Length];
            for (int i = 0; i < charArray.Length; i++)
            {
                charArray[i] = (char)array[i];
            }
            try
            {
                var _perm = new string(charArray);
                return (SisCatPermisos)Enum.Parse(typeof(SisCatPermisos), _perm);
            }
            catch (Exception)
            {
                return SisCatPermisos.None;
            }
        }

        public static string Name(this SisCatPermisos p_permiso)
        {
            return Enum.GetName(typeof(SisCatPermisos), p_permiso);
        }

        public static bool IsSet<T>(T flags, T flag) where T : struct
        {
            var flagsValue = (int)(object)flags;
            var flagValue = (int)(object)flag;
            return (flagsValue & flagValue) != 0;
        }

        public static void Set<T>(ref T flags, T flag) where T : struct
        {
            var flagsValue = (int)(object)flags;
            var flagValue = (int)(object)flag;
            flags = (T)(object)(flagsValue | flagValue);
        }

        public static void Unset<T>(ref T flags, T flag) where T : struct
        {
            var flagsValue = (int)(object)flags;
            var flagValue = (int)(object)flag;
            flags = (T)(object)(flagsValue & (~flagValue));
        }
    }
}