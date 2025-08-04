import { useMemo } from 'react';
import { useFiscalYearValidation } from './use-fiscal-year-defaults';

/**
 * Hook que proporciona validaciones robustas para formularios de propiedades
 */
export function usePropertyValidation() {
  const { isValidYear, isValidRange, getYearErrorMessage, getRangeErrorMessage } = useFiscalYearValidation();

  const validators = useMemo(() => ({
    /**
     * Valida códigos SisCat (formato específico)
     */
    validateSisCat: (value: string): { isValid: boolean; error?: string } => {
 /*      if (value.length < 3 || value.length > 20) {
        return { 
          isValid: false, 
          error: 'El código SisCat debe tener entre 3 y 20 caracteres' 
        };
      } */
      
      return { isValid: true };
    },

    /**
     * Valida códigos INETER (MP o NC)
     */
    validateIneter: (value: string): { isValid: boolean; error?: string } => {
      if (!value?.trim()) return { isValid: true }; // Opcional
      
      const trimmed = value.trim();
      
      // MP: Inicia con 29 y tiene 15 dígitos
      if (trimmed.startsWith('29')) {
        if (trimmed.length !== 15) {
          return { 
            isValid: false, 
            error: 'Código MP debe tener exactamente 15 dígitos' 
          };
        }
        if (!/^\d+$/.test(trimmed)) {
          return { 
            isValid: false, 
            error: 'Código MP debe contener solo números' 
          };
        }
        return { isValid: true };
      }
      
      // NC: Inicia con 53 y tiene 14 dígitos
      if (trimmed.startsWith('53')) {
        if (trimmed.length !== 14) {
          return { 
            isValid: false, 
            error: 'Código NC debe tener exactamente 14 dígitos' 
          };
        }
        if (!/^\d+$/.test(trimmed)) {
          return { 
            isValid: false, 
            error: 'Código NC debe contener solo números' 
          };
        }
        return { isValid: true };
      }
      
      // Otros formatos INETER generales
      if (!/^[\d-]+$/.test(trimmed)) {
        return { 
          isValid: false, 
          error: 'Código INETER debe contener solo números y guiones' 
        };
      }
      
      if (trimmed.length < 5 || trimmed.length > 20) {
        return { 
          isValid: false, 
          error: 'Código INETER debe tener entre 5 y 20 caracteres' 
        };
      }
      
      return { isValid: true };
    },

    /**
     * Valida nombres de personas (contribuyentes/propietarios)
     */
    validatePersonName: (value: string): { isValid: boolean; error?: string } => {
      if (!value?.trim()) return { isValid: true }; // Opcional en algunos contextos
      
      const trimmed = value.trim();
      
      if (trimmed.length < 2) {
        return { 
          isValid: false, 
          error: 'El nombre debe tener al menos 2 caracteres' 
        };
      }
      
      if (trimmed.length > 100) {
        return { 
          isValid: false, 
          error: 'El nombre no puede exceder 100 caracteres' 
        };
      }
      
      // Permitir letras, espacios, acentos, ñ, apostrofes, guiones
      const namePattern = /^[a-zA-ZÀ-ÿñÑ\s'-.]+$/;
      if (!namePattern.test(trimmed)) {
        return { 
          isValid: false, 
          error: 'El nombre contiene caracteres no válidos' 
        };
      }
      
      return { isValid: true };
    },

    /**
     * Valida cédulas/identificaciones
     */
    validateIdentification: (value: string): { isValid: boolean; error?: string } => {
      if (!value?.trim()) return { isValid: true }; // Opcional
      
      const trimmed = value.replace(/-/g, '').trim(); // Remover guiones
      
      // Cédula nicaragüense: 14 dígitos o menos para casos especiales
      if (!/^\d+$/.test(trimmed)) {
        return { 
          isValid: false, 
          error: 'La identificación debe contener solo números (sin guiones)' 
        };
      }
      
      if (trimmed.length < 6) {
        return { 
          isValid: false, 
          error: 'La identificación debe tener al menos 6 dígitos' 
        };
      }
      
      if (trimmed.length > 16) {
        return { 
          isValid: false, 
          error: 'La identificación no puede exceder 16 dígitos' 
        };
      }
      
      return { isValid: true };
    },

    /**
     * Valida direcciones
     */
    validateAddress: (value: string): { isValid: boolean; error?: string } => {
      if (!value?.trim()) return { isValid: true }; // Opcional
      
      const trimmed = value.trim();
      
      if (trimmed.length < 5) {
        return { 
          isValid: false, 
          error: 'La dirección debe tener al menos 5 caracteres' 
        };
      }
      
      if (trimmed.length > 200) {
        return { 
          isValid: false, 
          error: 'La dirección no puede exceder 200 caracteres' 
        };
      }
      
      return { isValid: true };
    },

    /**
     * Valida valores numéricos para búsquedas avanzadas
     */
    validateNumericValue: (value: string, fieldName: string): { isValid: boolean; error?: string } => {
      if (!value?.trim()) return { isValid: true }; // Opcional
      
      const numericValue = parseFloat(value);
      
      if (isNaN(numericValue)) {
        return { 
          isValid: false, 
          error: `${fieldName} debe ser un número válido` 
        };
      }
      
      if (numericValue < 0) {
        return { 
          isValid: false, 
          error: `${fieldName} no puede ser negativo` 
        };
      }
      
      // Límites específicos por tipo
      if (fieldName.toLowerCase().includes('superficie') && numericValue > 1000000) {
        return { 
          isValid: false, 
          error: 'La superficie parece demasiado grande (máximo 1,000,000 m²)' 
        };
      }
      
      if (fieldName.toLowerCase().includes('ibi') && numericValue > 100000000) {
        return { 
          isValid: false, 
          error: 'El valor de IBI parece demasiado grande' 
        };
      }
      
      return { isValid: true };
    },

    /**
     * Valida formularios completos
     */
    validateExactSearchForm: (formData: {
      sisCat?: string;
      siscat4?: string;
      ineter?: string;
      address?: string;
      initialYear?: number | null;
      finalYear?: number | null;
    }): { isValid: boolean; errors: string[] } => {
      const errors: string[] = [];
      
      // Validar que al menos un criterio esté presente
      const hasCriteria = Boolean(
        formData.sisCat?.trim() || 
        formData.siscat4?.trim() || 
        formData.ineter?.trim() || 
        formData.address?.trim()
      );
      
      if (!hasCriteria) {
        errors.push('Debe especificar al menos un criterio de búsqueda');
      }
      
      // Validar códigos específicos
      if (formData.sisCat) {
        const sisCatValidation = validators.validateSisCat(formData.sisCat);
        if (!sisCatValidation.isValid && sisCatValidation.error) {
          errors.push(sisCatValidation.error);
        }
      }
      
      if (formData.ineter) {
        const ineterValidation = validators.validateIneter(formData.ineter);
        if (!ineterValidation.isValid && ineterValidation.error) {
          errors.push(ineterValidation.error);
        }
      }
      
      if (formData.address) {
        const addressValidation = validators.validateAddress(formData.address);
        if (!addressValidation.isValid && addressValidation.error) {
          errors.push(addressValidation.error);
        }
      }
      
      // Validar años (convertir undefined a null para compatibilidad)
      const initialYear = formData.initialYear ?? null;
      const finalYear = formData.finalYear ?? null;
      
      if (!isValidYear(initialYear)) {
        const yearError = getYearErrorMessage(initialYear);
        if (yearError) errors.push(yearError);
      }
      
      if (!isValidYear(finalYear)) {
        const yearError = getYearErrorMessage(finalYear);
        if (yearError) errors.push(yearError);
      }
      
      if (!isValidRange(initialYear, finalYear)) {
        const rangeError = getRangeErrorMessage(initialYear, finalYear);
        if (rangeError) errors.push(rangeError);
      }
      
      return { isValid: errors.length === 0, errors };
    },

    /**
     * Valida formularios de búsqueda por persona
     */
    validatePersonSearchForm: (formData: {
      name?: string;
      identification?: string;
      initialYear?: number | null;
      finalYear?: number | null;
    }): { isValid: boolean; errors: string[] } => {
      const errors: string[] = [];
      
      // Validar que al menos nombre o identificación esté presente
      if (!formData.name?.trim() && !formData.identification?.trim()) {
        errors.push('Debe especificar nombre o identificación');
      }
      
      if (formData.name) {
        const nameValidation = validators.validatePersonName(formData.name);
        if (!nameValidation.isValid && nameValidation.error) {
          errors.push(nameValidation.error);
        }
      }
      
      if (formData.identification) {
        const idValidation = validators.validateIdentification(formData.identification);
        if (!idValidation.isValid && idValidation.error) {
          errors.push(idValidation.error);
        }
      }
      
      // Validar años (convertir undefined a null para compatibilidad)
      const initialYear = formData.initialYear ?? null;
      const finalYear = formData.finalYear ?? null;
      
      if (!isValidYear(initialYear)) {
        const yearError = getYearErrorMessage(initialYear);
        if (yearError) errors.push(yearError);
      }
      
      if (!isValidYear(finalYear)) {
        const yearError = getYearErrorMessage(finalYear);
        if (yearError) errors.push(yearError);
      }
      
      if (!isValidRange(initialYear, finalYear)) {
        const rangeError = getRangeErrorMessage(initialYear, finalYear);
        if (rangeError) errors.push(rangeError);
      }
      
      return { isValid: errors.length === 0, errors };
    },
  }), [isValidYear, isValidRange, getYearErrorMessage, getRangeErrorMessage]);

  return validators;
}

export default usePropertyValidation;