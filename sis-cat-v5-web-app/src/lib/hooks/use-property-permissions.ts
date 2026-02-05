import { useMemo } from 'react';
import { useAuthUtils } from './use-auth-utils';
import { SisCatPermisos } from '@/lib/api/services/auth-service';

/**
 * Hook que maneja los permisos específicos para operaciones de propiedades
 * Basado en el enum real SisCatPermisos del backend
 */
export function usePropertyPermissions() {
  const { isAdmin, hasSpecificPermission, hasAnyPermission } = useAuthUtils();

  const permissions = useMemo(() => ({
    /**
     * Verifica si puede realizar búsquedas básicas de propiedades
     * Los administradores siempre pueden, otros usuarios necesitan ConsultaAlfanumerica
     */
    canSearchProperties: (): boolean => {
      return isAdmin() || hasSpecificPermission(SisCatPermisos.ConsultaAlfanumerica);
    },

    /**
     * Verifica si puede realizar búsquedas avanzadas
     * Requiere permisos de consulta alfanumérica o reportes
     */
    canAdvancedSearch: (): boolean => {
      return isAdmin() || hasAnyPermission([
        SisCatPermisos.ConsultaAlfanumerica,
        SisCatPermisos.Reportes
      ]);
    },

    /**
     * Verifica si puede ver detalles completos de propiedades
     * Incluye información sensible como deudas, valores catastrales
     */
    canViewPropertyDetails: (): boolean => {
      return isAdmin() || hasAnyPermission([
        SisCatPermisos.ConsultaAlfanumerica,
        SisCatPermisos.Reportes,
        SisCatPermisos.CalculoIBI
      ]);
    },

    /**
     * Verifica si puede acceder a datos de recaudación/deudas
     */
    canViewDebtInfo: (): boolean => {
      return isAdmin() || hasAnyPermission([
        SisCatPermisos.Recaudacion,
        SisCatPermisos.Reportes
      ]);
    },

    /**
     * Verifica si puede ver información de valores catastrales
     */
    canViewCatastralValues: (): boolean => {
      return isAdmin() || hasAnyPermission([
        SisCatPermisos.CalculoIBI,
        SisCatPermisos.EditarCamposAlteranIBI,
        SisCatPermisos.EditarCamposAlteranIBI_Nivel2,
        SisCatPermisos.Reportes
      ]);
    },

    /**
     * Verifica si puede buscar en datos históricos
     */
    canSearchHistoricalData: (): boolean => {
      return isAdmin() || hasSpecificPermission(SisCatPermisos.ManejoHistoricos);
    },

    /**
     * Verifica si puede acceder a información de cartografía/mapa
     */
    canViewMapData: (): boolean => {
      return isAdmin() || hasSpecificPermission(SisCatPermisos.Cartografia);
    },

    /**
     * Verifica si puede ver datos con acceso restringido
     */
    canViewRestrictedAccess: (): boolean => {
      return isAdmin() || hasSpecificPermission(SisCatPermisos.VerAccesoRestringido);
    },

    /**
     * Obtiene una lista de restricciones activas para el usuario actual
     */
    getActiveRestrictions: (): string[] => {
      const restrictions: string[] = [];
      
      if (!permissions.canSearchProperties()) {
        restrictions.push('Búsquedas básicas de propiedades');
      }
      if (!permissions.canAdvancedSearch()) {
        restrictions.push('Búsqueda avanzada');
      }
      if (!permissions.canViewPropertyDetails()) {
        restrictions.push('Detalles completos de propiedades');
      }
      if (!permissions.canViewDebtInfo()) {
        restrictions.push('Información de deudas');
      }
      if (!permissions.canViewCatastralValues()) {
        restrictions.push('Valores catastrales');
      }
      if (!permissions.canSearchHistoricalData()) {
        restrictions.push('Datos históricos');
      }
      if (!permissions.canViewMapData()) {
        restrictions.push('Información cartográfica');
      }
      
      return restrictions;
    },

    /**
     * Verifica si el usuario tiene permisos suficientes para una operación
     */
    hasMinimumPermissions: (): boolean => {
      return permissions.canSearchProperties();
    },

    /**
     * Obtiene el nivel de acceso del usuario (básico, intermedio, completo)
     */
    getAccessLevel: (): 'none' | 'basic' | 'intermediate' | 'full' => {
      if (isAdmin()) return 'full';
      
      if (permissions.canAdvancedSearch() && permissions.canViewPropertyDetails()) {
        return 'full';
      }
      
      if (permissions.canSearchProperties() && permissions.canViewPropertyDetails()) {
        return 'intermediate';
      }
      
      if (permissions.canSearchProperties()) {
        return 'basic';
      }
      
      return 'none';
    },
  }), [isAdmin, hasSpecificPermission, hasAnyPermission]);

  return permissions;
}

export default usePropertyPermissions;