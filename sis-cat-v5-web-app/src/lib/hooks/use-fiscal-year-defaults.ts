import { useMemo } from 'react';
import { useAuthUtils } from './use-auth-utils';

/**
 * Hook que proporciona valores por defecto inteligentes para años fiscales
 * basados en el año fiscal del sistema y las mejores prácticas de búsqueda
 */
export function useFiscalYearDefaults() {
  const { getAnnoFiscal } = useAuthUtils();

  const defaults = useMemo(() => {
    const currentFiscalYear = getAnnoFiscal();
    
    return {
      /**
       * Año fiscal actual del sistema
       */
      currentFiscalYear,
      
      /**
       * Año fiscal anterior (útil para búsquedas que incluyen historial)
       */
      previousFiscalYear: currentFiscalYear - 1,
      
      /**
       * Rango por defecto para búsquedas: año anterior a actual
       * (cubre el período más común de consulta)
       */
      defaultInitialYear: currentFiscalYear - 1,
      defaultFinalYear: currentFiscalYear,
      
      /**
       * Rango extendido para búsquedas históricas (últimos 5 años)
       */
      historicalInitialYear: currentFiscalYear - 4,
      historicalFinalYear: currentFiscalYear,
      
      /**
       * Año mínimo razonable para el sistema (ajustar según necesidades)
       */
      minimumYear: 2000,
      
      /**
       * Año máximo (año fiscal actual + 1 para permitir planificación)
       */
      maximumYear: currentFiscalYear + 1,
    };
  }, [getAnnoFiscal]);

  return defaults;
}

/**
 * Hook que proporciona funciones de validación para años fiscales
 */
export function useFiscalYearValidation() {
  const { minimumYear, maximumYear, currentFiscalYear } = useFiscalYearDefaults();

  const validation = useMemo(() => ({
    /**
     * Valida que un año esté en el rango permitido
     */
    isValidYear: (year: number | null): boolean => {
      if (year === null) return true; // null es válido (opcional)
      return year >= minimumYear && year <= maximumYear;
    },

    /**
     * Valida que el rango de años sea lógico (inicial <= final)
     */
    isValidRange: (initialYear: number | null, finalYear: number | null): boolean => {
      if (initialYear === null || finalYear === null) return true;
      return initialYear <= finalYear;
    },

    /**
     * Obtiene mensaje de error para año inválido
     */
    getYearErrorMessage: (year: number | null): string | null => {
      if (year === null) return null;
      if (year < minimumYear) return `El año no puede ser menor a ${minimumYear}`;
      if (year > maximumYear) return `El año no puede ser mayor a ${maximumYear}`;
      return null;
    },

    /**
     * Obtiene mensaje de error para rango inválido
     */
    getRangeErrorMessage: (initialYear: number | null, finalYear: number | null): string | null => {
      if (!validation.isValidRange(initialYear, finalYear)) {
        return 'El año inicial debe ser menor o igual al año final';
      }
      return null;
    },

    /**
     * Sugiere valores por defecto si los valores actuales son inválidos
     */
    getSuggestedDefaults: (initialYear: number | null, finalYear: number | null) => {
      return {
        suggestedInitial: initialYear && validation.isValidYear(initialYear) 
          ? initialYear 
          : currentFiscalYear - 1,
        suggestedFinal: finalYear && validation.isValidYear(finalYear)
          ? finalYear
          : currentFiscalYear,
      };
    },

    // Constantes útiles
    minimumYear,
    maximumYear,
    currentFiscalYear,
  }), [minimumYear, maximumYear, currentFiscalYear]);

  return validation;
}

export default useFiscalYearDefaults;