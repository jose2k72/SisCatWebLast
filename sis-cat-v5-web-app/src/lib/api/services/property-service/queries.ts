import { useMutation, useQueries, useQuery } from "@tanstack/react-query";
import { PropertyService } from "./property-service";
import { 
  SearchPropertiesParams, 
  NeighborhoodPropertiesParams, 
  SearchByContribuyenteParams, 
  SearchByPropietarioParams, 
  SearchByContribuyenteOrPropietarioParams, 
  propertySearchParams,
  getEndpointType
} from '../../../utils/property-search-params';
import { isNotEmpty } from "../../../utils/is-not-empty";
import { useQueryStates } from "nuqs";
import { useLocalStorage } from "usehooks-ts";

export const PROPERTIES_QUERY_KEY = "PROPERTIES_QUERY_KEY";
export const PROPERTY_PREVIEW_QUERY_KEY = "PROPERTY_PREVIEW_QUERY_KEY";
export const MAP_QUERY_KEY = "MAP_QUERY_KEY";

/**
 * Custom hook to fetch properties based on the provided search parameters.
 *
 * @returns The result of the query, including the fetched data and query status.
 */
export function useProperties() {
  const [propertyParams] = useQueryStates(propertySearchParams);
  const queryType = getEndpointType(propertyParams);

  console.log({ propertyParams, queryType });
  // Preparamos los parámetros según el tipo de consulta
  const queryParams = (() => {
    switch (queryType) {
      case 'properties':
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
        return {} as SearchPropertiesParams;
    }
  })();

  const queryFn = () => {
    switch (queryType) {
      case 'properties':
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
        return PropertyService.searchProperties(queryParams as SearchPropertiesParams);
    }
  };

  const shouldFetch = () => {
    if (!isNotEmpty(queryParams.InitialFiscalYear)) return false;
    
    switch (queryType) {
      case 'properties':
        return isNotEmpty(propertyParams.SisCat) || isNotEmpty(propertyParams.Siscat4) || 
               isNotEmpty(propertyParams.Ineter) || isNotEmpty(propertyParams.Address);
      case 'neighborhood':
        return isNotEmpty(propertyParams.NeighborhoodId);
      case 'contribuyente':
      case 'propietario':
      case 'propietario-contribuyente':
        return isNotEmpty(propertyParams.Name) || isNotEmpty(propertyParams.Identification);
      default:
        return false;
    }
  };

  return useQuery({
    queryKey: [PROPERTIES_QUERY_KEY, queryParams, queryType],
    queryFn,
    enabled: shouldFetch(),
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
 * @returns The result of the query, including the
 * property preview data, loading state, and error state.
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
 * @returns {Array} An array of query results, each corresponding to a batch of location identifiers.
 * 
 * @example
 * ```typescript
 * const queries = useMapProperties();
 * 
 * queries.forEach(query => {
 *   if (query.isSuccess) {
 *     console.log(query.data);
 *   }
 * });
 * ```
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