import { useMutation, useQueries, useQuery } from "@tanstack/react-query";
import { PropertyService } from "./property-service";
import { 
  SearchPropertiesParams, 
  NeighborhoodPropertiesParams, 
  SearchByContribuyenteParams, 
  SearchByPropietarioParams, 
  SearchByContribuyenteOrPropietarioParams, 
  propertySearchParams,
  AdvancedSearchParams,
  FilterOperator,
  FilterField,
  LogicalOperator,
  SearchCriteria
} from '../../../../components/property/property-search-params';
import { isNotEmpty } from "../../../utils/is-not-empty";
import { useQueryStates } from "nuqs";
import { useLocalStorage } from "usehooks-ts";

export const PROPERTIES_QUERY_KEY = "PROPERTIES_QUERY_KEY";
export const PROPERTY_PREVIEW_QUERY_KEY = "PROPERTY_PREVIEW_QUERY_KEY";
export const MAP_QUERY_KEY = "MAP_QUERY_KEY";

/**
 * Hook unificado que maneja todos los tipos de búsqueda de propiedades, 
 * incluyendo la búsqueda avanzada.
 * 
 * @returns El resultado de la consulta, incluidos los datos obtenidos y el estado de la consulta.
 */
export function useUnifiedPropertySearch() {
  const [propertyParams] = useQueryStates(propertySearchParams);
  const searchType = propertyParams.SearchType;
  
  // Preparar los parámetros según el tipo de consulta
  const queryParams = (() => {
    if (!searchType) return null;
    
    switch (searchType) {
      case 'advanced': {
        // Verificar requisitos mínimos para búsqueda avanzada
        if (!propertyParams.Field1 || !propertyParams.Operator1 || !propertyParams.Value1 || !propertyParams.InitialFiscalYear) {
          return null;
        }
        
        // Crear el primer criterio (obligatorio)
        const criteria1: SearchCriteria = {
          Field: propertyParams.Field1 as FilterField,
          Operator: propertyParams.Operator1 as FilterOperator,
          Value: propertyParams.Value1,
        };
        
        // Si el operador es Between, agregar Value2
        if (propertyParams.Operator1 === FilterOperator.Between && propertyParams.Value1b) {
          criteria1.Value2 = propertyParams.Value1b;
        }
        
        // Configuración básica de búsqueda avanzada
        const advancedParams: AdvancedSearchParams = {
          Criteria1: criteria1,
          InitialFiscalYear: propertyParams.InitialFiscalYear,
        };
        
        // Agregar el segundo criterio si está presente
        if (propertyParams.Field2 && propertyParams.Operator2 && propertyParams.Value2) {
          const criteria2: SearchCriteria = {
            Field: propertyParams.Field2 as FilterField,
            Operator: propertyParams.Operator2 as FilterOperator,
            Value: propertyParams.Value2,
          };
          
          if (propertyParams.Operator2 === FilterOperator.Between && propertyParams.Value2b) {
            criteria2.Value2 = propertyParams.Value2b;
          }
          
          advancedParams.Criteria2 = criteria2;
          advancedParams.LogicalOperator = propertyParams.LogicalOp as LogicalOperator || LogicalOperator.AND;
        }
        
        // Agregar parámetros opcionales si están presentes
        if (propertyParams.StateId) {
          advancedParams.StateId = propertyParams.StateId;
        }
        
        if (propertyParams.NeighborhoodId) {
          advancedParams.NeighborhoodId = propertyParams.NeighborhoodId;
        }
        
        if (propertyParams.FinalFiscalYear) {
          advancedParams.FinalFiscalYear = propertyParams.FinalFiscalYear;
        }
        
        return advancedParams;
      }
      
      case 'exact':
        return {
          SisCat: propertyParams.SisCat,
          Siscat4: propertyParams.Siscat4,
          Ineter: propertyParams.Ineter,
          Address: propertyParams.Address,
          InitialFiscalYear: propertyParams.InitialFiscalYear,
          FinalFiscalYear: propertyParams.FinalFiscalYear,
          NeighborhoodId: propertyParams.NeighborhoodId,
          StateId: propertyParams.StateId
        } as SearchPropertiesParams;
        
      case 'neighborhood':
        return {
          NeighborhoodId: propertyParams.NeighborhoodId,
          InitialFiscalYear: propertyParams.InitialFiscalYear,
          FinalFiscalYear: propertyParams.FinalFiscalYear,
          StateId: propertyParams.StateId
        } as NeighborhoodPropertiesParams;
        
      case 'contribuyente':
        return {
          Name: propertyParams.Name,
          Identification: propertyParams.Identification,
          InitialFiscalYear: propertyParams.InitialFiscalYear,
          FinalFiscalYear: propertyParams.FinalFiscalYear,
          StateId: propertyParams.StateId
        } as SearchByContribuyenteParams;
        
      case 'propietario':
        return {
          Name: propertyParams.Name,
          Identification: propertyParams.Identification,
          InitialFiscalYear: propertyParams.InitialFiscalYear,
          FinalFiscalYear: propertyParams.FinalFiscalYear,
          StateId: propertyParams.StateId
        } as SearchByPropietarioParams;
        
      case 'propietario-contribuyente':
        return {
          Name: propertyParams.Name,
          Identification: propertyParams.Identification,
          InitialFiscalYear: propertyParams.InitialFiscalYear,
          FinalFiscalYear: propertyParams.FinalFiscalYear,
          StateId: propertyParams.StateId
        } as SearchByContribuyenteOrPropietarioParams;
        
      default:
        return null;
    }
  })();

  // Función para ejecutar la consulta adecuada según el tipo
  const queryFn = async () => {
    if (!searchType || !queryParams) {
      return [];
    }
    
    if (searchType === 'advanced') {
      return PropertyService.advancedSearch(queryParams as AdvancedSearchParams);
    }
    
    // Para búsquedas regulares
    switch (searchType) {
      case 'exact':
        return PropertyService.searchProperties(queryParams as SearchPropertiesParams);
      case 'neighborhood':
        return PropertyService.searchNeighborhoodProperties(queryParams as NeighborhoodPropertiesParams);
      case 'contribuyente':
        return PropertyService.searchByContribuyente(queryParams as SearchByContribuyenteParams);
      case 'propietario':
        return PropertyService.searchByPropietario(queryParams as SearchByPropietarioParams);
      case 'propietario-contribuyente':
        return PropertyService.searchByContribuyenteOrPropietario(queryParams as SearchByContribuyenteOrPropietarioParams);
      default:
        return [];
    }
  };

  // Determinar si debemos ejecutar la consulta con validaciones específicas
  const shouldFetch = (() => {
    // Verificar si tenemos tipo de búsqueda y parámetros
    if (!searchType || !queryParams) return false;
    
    // Verificar año fiscal inicial (requerido para todas las búsquedas)
    if (!propertyParams.InitialFiscalYear) return false;
    
    // Validaciones específicas por tipo de búsqueda
    switch (searchType) {
      case 'advanced':
        // Para avanzada, validamos en la creación de parámetros (queryParams no sería null si es válido)
        return true;
        
      case 'exact':
        // Al menos uno de estos campos debe tener valor
        return Boolean(
          propertyParams.SisCat || 
          propertyParams.Siscat4 || 
          propertyParams.Ineter || 
          propertyParams.Address
        );
        
      case 'neighborhood':
        // Necesitamos ID de barrio
        return Boolean(propertyParams.NeighborhoodId);
        
      case 'contribuyente':
      case 'propietario':
      case 'propietario-contribuyente':
        // Necesitamos nombre o identificación
        return Boolean(propertyParams.Name || propertyParams.Identification);
        
      default:
        return false;
    }
  })();

  return useQuery({
    queryKey: [PROPERTIES_QUERY_KEY, queryParams, searchType],
    queryFn,
    enabled: shouldFetch,
  });
}

/**
 * Custom hook to fetch the preview of a property by its ID.
 *
 * This hook uses the `useQuery` hook from the React Query library to fetch
 * the property preview data. It constructs a query key using the provided
 * property ID and calls the `PropertyService.getPropertyById` function to
 * fetch the data.
 *
 * @param {number} id - The ID of the property to fetch the preview for.
 * @returns The result of the query, including the property preview data.
 */
export function usePropertyPreview(id: number) {
  return useQuery({
    queryKey: [PROPERTY_PREVIEW_QUERY_KEY, id],
    queryFn: () => PropertyService.getPropertyById(id),
  });
}

/**
 * Custom hook to fetch map properties in batches using React Query's `useQueries`.
 * 
 * This hook retrieves location identifiers from local storage and divides them into batches.
 * Each batch is then used to create a query to fetch map properties.
 * 
 * @returns An array of query results, each corresponding to a batch of location identifiers.
 */
export function useMapProperties() {
  const [locationLntdIds] = useLocalStorage<number[]>(
    'locationIdentifiers',
    [],
  )
  const batchSize = 100;

  const queries = useQueries({
    queries: Array.from({ length: Math.ceil(locationLntdIds.length / batchSize) }).map((_, index) => {
      const start = index * batchSize;
      const end = start + batchSize;
      const batchIds = locationLntdIds.slice(start, end).join(',');
      return {
        queryKey: [MAP_QUERY_KEY, batchIds],
        queryFn: () => PropertyService.getMapProperties(`(${batchIds})`),
        enabled: isNotEmpty(batchIds),
      };
    }),
  });

  return queries;
}