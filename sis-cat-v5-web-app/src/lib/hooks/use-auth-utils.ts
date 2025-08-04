import { useMemo } from 'react';
import { useAuth } from '@/lib/contexts/auth-context';
import { 
  SisCatPermisos, 
  getPermissionName, 
  hasPermission, 
  isAdmin,
  hasAllPermissions,
  hasAnyPermission 
} from '@/lib/api/services/auth-service';

/**
 * Hook que proporciona utilidades adicionales para el manejo de autenticación
 * Complementa el hook useAuth del contexto con funciones de conveniencia
 * 
 * IMPORTANTE: Los administradores tienen TODOS los permisos automáticamente
 * 
 * @returns Objeto con utilidades para verificación de permisos y manejo de usuario
 */
export function useAuthUtils() {
  const { user, isAuthenticated } = useAuth();

  const utilities = useMemo(() => {
    return {
      /**
       * Verifica si el usuario actual es administrador
       * Los administradores tienen acceso completo a todo el sistema
       * 
       * @returns true si es administrador, false en caso contrario
       */
      isAdmin: () => {
        return user ? isAdmin(user.userPermissions) : false;
      },

      /**
       * Verifica si el usuario tiene un permiso específico
       * Los administradores automáticamente tienen todos los permisos
       * 
       * @param permission - Permiso específico a verificar
       * @returns true si tiene el permiso o es admin, false en caso contrario
       */
      hasSpecificPermission: (permission: SisCatPermisos) => {
        return user ? hasPermission(user.userPermissions, permission) : false;
      },

      /**
       * Obtiene el nombre del usuario actual
       * 
       * @returns Nombre del usuario o string vacío si no está autenticado
       */
      getUserName: () => {
        return user?.userName || '';
      },

      /**
       * Obtiene el año fiscal actual del sistema
       * 
       * @returns Año fiscal desde la configuración o año actual como fallback
       */
      getAnnoFiscal: () => {
        return user?.annoFiscal || new Date().getFullYear();
      },

      /**
       * Verifica si el usuario tiene AL MENOS UNO de los permisos especificados
       * Los administradores automáticamente cumplen esta condición
       * 
       * @param permissions - Array de permisos donde al menos uno es requerido
       * @returns true si tiene al menos uno de los permisos o es admin, false en caso contrario
       */
      hasAnyPermission: (permissions: SisCatPermisos[]) => {
        return user ? hasAnyPermission(user.userPermissions, permissions) : false;
      },

      /**
       * Verifica si el usuario tiene TODOS los permisos especificados
       * Los administradores automáticamente cumplen esta condición
       * 
       * @param permissions - Array de permisos requeridos
       * @returns true si tiene todos los permisos o es admin, false en caso contrario
       */
      hasAllPermissions: (permissions: SisCatPermisos[]) => {
        return user ? hasAllPermissions(user.userPermissions, permissions) : false;
      },

      /**
       * Obtiene la información completa del usuario autenticado
       * 
       * @returns Objeto con toda la información del usuario o null si no está autenticado
       */
      getUserInfo: () => {
        if (!user) return null;
        
        return {
          name: user.userName,
          permissions: user.userPermissions,
          permissionName: getPermissionName(user.userPermissions),
          isAdmin: isAdmin(user.userPermissions),
          annoFiscal: user.annoFiscal,
          dbVersion: user.dbVersion,
          webVersion: user.webVersion,
          isAuthenticated: user.isAuthenticated,
        };
      },

      /**
       * Formatea el nombre de usuario para mostrar en la interfaz
       * 
       * @returns Nombre formateado (primera letra mayúscula) o string vacío
       */
      getDisplayName: () => {
        return user?.userName ? user.userName.charAt(0).toUpperCase() + user.userName.slice(1).toLowerCase() : '';
      },

      /**
       * Obtiene una lista legible de todos los permisos que tiene el usuario
       * 
       * @returns Array de strings con los nombres de los permisos
       */
      getUserPermissionsList: () => {
        return user ? getUserPermissionsList(user.userPermissions) : [];
      },
    };
  }, [user]); // isAuthenticated es redundante ya que se deriva de user

  return utilities;
}

/**
 * Obtiene una lista legible de todos los permisos que tiene el usuario
 * Si es administrador, devuelve una lista especial indicando acceso total
 * 
 * @param userPermissions - Permisos del usuario
 * @returns Array de strings con los nombres de los permisos
 */
export function getUserPermissionsList(userPermissions: SisCatPermisos): string[] {
  // Si es administrador, devolver indicación especial
  if (isAdmin(userPermissions)) {
    return ['🔑 ADMINISTRADOR - Acceso completo a todo el sistema'];
  }

  const permissions: string[] = [];
  
  // Verificar cada permiso del enum (excluyendo Admin ya que se maneja arriba)
  for (const [key, value] of Object.entries(SisCatPermisos)) {
    if (typeof value === 'number' && value !== SisCatPermisos.Admin && hasPermission(userPermissions, value)) {
      permissions.push(getPermissionName(value));
    }
  }
  
  return permissions.length > 0 ? permissions : ['Sin permisos específicos'];
}

export default useAuthUtils;