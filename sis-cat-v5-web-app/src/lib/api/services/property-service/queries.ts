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
import { useFiscalYearDefaults } from '@/lib/hooks/use-fiscal-year-defaults';
import { useAuthUtils } from '@/lib/hooks/use-auth-utils';
import { usePropertyPermissions } from '@/lib/hooks/use-property-permissions';

// Claves de query organizadas y con versionado
export const PROPERTIES_QUERY_KEY = "PROPERTIES_QUERY_KEY";
export const PROPERTY_PREVIEW_QUERY_KEY = "PROPERTY_PREVIEW_QUERY_KEY";
export const MAP_QUERY_KEY = "MAP_QUERY_KEY";

// Configuración de cache optimizada para diferentes tipos de queries
const QUERY_CONFIG = {
  // Búsquedas de propiedades - datos que cambian ocasionalmente
  properties: {
    staleTime: 1000 * 60 * 5, // 5 minutos
    gcTime: 1000 * 60 * 10,   // 10 minutos (antes cacheTime)
  },
  // Detalles de propiedad - datos más estables
  propertyPreview: {
    staleTime: 1000 * 60 * 10, // 10 minutos
    gcTime: 1000 * 60 * 30,    // 30 minutos
  },
  // Datos de mapa - generalmente estables
  map: {
    staleTime: 1000 * 60 * 15, // 15 minutos
    gcTime: 1000 * 60 * 60,    // 1 hora
  },
} as const;

/**
 * Hook unificado que maneja todos los tipos de búsqueda de propiedades, 
 * incluyendo la búsqueda avanzada.
 * 
 * Mejoras implementadas:
 * - Integra valores por defecto del año fiscal del sistema
 * - Optimiza configuración de cache por tipo de búsqueda
 * - Valida permisos de usuario para búsquedas específicas
 * 
 * @returns El resultado de la consulta, incluidos los datos obtenidos y el estado de la consulta.
 */
export function useUnifiedPropertySearch() {
  const [propertyParams] = useQueryStates(propertySearchParams);
  const { defaultInitialYear, defaultFinalYear } = useFiscalYearDefaults();
  const { canSearchProperties, canAdvancedSearch } = usePropertyPermissions();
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
          Value1: propertyParams.Value1,
        };
        
        // Si el operador es Between, agregar Value2
        if (propertyParams.Operator1 === FilterOperator.Between && propertyParams.Value1b) {
          criteria1.Value2 = propertyParams.Value1b;
        }
        
        // Configuración básica de búsqueda avanzada con valores por defecto inteligentes
        const advancedParams: AdvancedSearchParams = {
          Criteria1: criteria1,
          InitialFiscalYear: propertyParams.InitialFiscalYear || defaultInitialYear,
        };
        
        // Agregar el segundo criterio si está presente
        if (propertyParams.Field2 && propertyParams.Operator2 && propertyParams.Value2) {
          const criteria2: SearchCriteria = {
            Field: propertyParams.Field2 as FilterField,
            Operator: propertyParams.Operator2 as FilterOperator,
            Value1: propertyParams.Value2,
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
        
        // Usar año final del parámetro o valor por defecto del sistema
        advancedParams.FinalFiscalYear = propertyParams.FinalFiscalYear || defaultFinalYear;
        
        return advancedParams;
      }
      
      case 'exact':
        return {
          SisCat: propertyParams.SisCat,
          Siscat4: propertyParams.Siscat4,
          Ineter: propertyParams.Ineter,
          Address: propertyParams.Address,
          InitialFiscalYear: propertyParams.InitialFiscalYear || defaultInitialYear,
          FinalFiscalYear: propertyParams.FinalFiscalYear || defaultFinalYear,
          NeighborhoodId: propertyParams.NeighborhoodId,
          StateId: propertyParams.StateId
        } as SearchPropertiesParams;
        
      case 'neighborhood':
        return {
          NeighborhoodId: propertyParams.NeighborhoodId,
          InitialFiscalYear: propertyParams.InitialFiscalYear || defaultInitialYear,
          FinalFiscalYear: propertyParams.FinalFiscalYear || defaultFinalYear,
          StateId: propertyParams.StateId
        } as NeighborhoodPropertiesParams;
        
      case 'contribuyente':
        return {
          Name: propertyParams.Name,
          Identification: propertyParams.Identification,
          InitialFiscalYear: propertyParams.InitialFiscalYear || defaultInitialYear,
          FinalFiscalYear: propertyParams.FinalFiscalYear || defaultFinalYear,
          StateId: propertyParams.StateId
        } as SearchByContribuyenteParams;
        
      case 'propietario':
        return {
          Name: propertyParams.Name,
          Identification: propertyParams.Identification,
          InitialFiscalYear: propertyParams.InitialFiscalYear || defaultInitialYear,
          FinalFiscalYear: propertyParams.FinalFiscalYear || defaultFinalYear,
          StateId: propertyParams.StateId
        } as SearchByPropietarioParams;
        
      case 'propietario-contribuyente':
        return {
          Name: propertyParams.Name,
          Identification: propertyParams.Identification,
          InitialFiscalYear: propertyParams.InitialFiscalYear || defaultInitialYear,
          FinalFiscalYear: propertyParams.FinalFiscalYear || defaultFinalYear,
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

  // Determinar si debemos ejecutar la consulta (con verificaciones de permisos y validaciones)
  const shouldFetch = (() => {
    // Verificar si tenemos tipo de búsqueda y parámetros
    if (!searchType || !queryParams) return false;
    
    // Verificar permisos según el tipo de búsqueda PRIMERO
    switch (searchType) {
      case 'advanced':
        if (!canAdvancedSearch()) return false;
        break;
      case 'exact':
      case 'neighborhood':
      case 'contribuyente':
      case 'propietario':
      case 'propietario-contribuyente':
        if (!canSearchProperties()) return false;
        break;
      default:
        return false;
    }
    
    // Verificar año fiscal inicial (ahora se aplica el valor por defecto)
    const hasValidFiscalYear = Boolean(propertyParams.InitialFiscalYear || defaultInitialYear);
    if (!hasValidFiscalYear) return false;
    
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
    ...QUERY_CONFIG.properties, // Aplicar configuración optimizada de cache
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
/**
 * Hook para obtener el preview/detalle de una propiedad por su ID.
 * 
 * Optimizado con cache de larga duración ya que los detalles de propiedades
 * cambian con menos frecuencia que las listas de búsqueda.
 *
 * @param {number} id - ID de la propiedad a obtener
 * @returns El resultado de la query con los datos del preview de la propiedad
 */
export function usePropertyPreview(id: number) {
  const { canViewPropertyDetails } = usePropertyPermissions();
  
  return useQuery({
    queryKey: [PROPERTY_PREVIEW_QUERY_KEY, id],
    queryFn: () => PropertyService.getPropertyById(id),
    enabled: id > 0 && canViewPropertyDetails(), // Verificar permisos además del ID
    ...QUERY_CONFIG.propertyPreview, // Cache optimizado para detalles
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
  const { canViewMapData } = usePropertyPermissions();
  const batchSize = 100;

  const queries = useQueries({
    queries: Array.from({ length: Math.ceil(locationLntdIds.length / batchSize) }).map((_, index) => {
      const start = index * batchSize;
      const end = start + batchSize;
      const batchIds = locationLntdIds.slice(start, end).join(',');
      return {
        queryKey: [MAP_QUERY_KEY, batchIds],
        queryFn: () => PropertyService.getMapProperties(`(${batchIds})`),
        enabled: isNotEmpty(batchIds) && canViewMapData(), // Verificar permisos de mapa
        ...QUERY_CONFIG.map, // Cache optimizado para datos de mapa
      };
    }),
  });

  return queries;
}