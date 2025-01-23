import { useMutation, useQueries, useQuery } from "@tanstack/react-query";
import { PropertyService } from "./property-service";
import { 
  SearchPropertiesParams, 
  LikeSearchPropertiesParams, 
  SearchByContribuyenteParams, 
  SearchByPropietarioParams, 
  SearchByContribuyenteOrPropietarioParams, 
  propertySearchParams
} from '../../../utils/property-search-params';
import { getPropertyQueryType } from "../../../utils/get-property-query-type";
import { isNotEmpty } from "../../../utils/is-not-empty";
import { useQueryStates } from "nuqs";
import { useLocalStorage } from "usehooks-ts";

export const PROPERTIES_QUERY_KEY = "PROPERTIES_QUERY_KEY";
export const PROPERTY_PREVIEW_QUERY_KEY = "PROPERTY_PREVIEW_QUERY_KEY";
export const MAP_QUERY_KEY = "MAP_QUERY_KEY";

/**
 * Custom hook to fetch properties based on the provided search parameters.
 *
 * @param propertyParams - The search parameters for querying properties.
 * @returns The result of the query, including the fetched data and query status.
 *
 * The function determines the type of query to perform based on the provided parameters
 * and executes the corresponding search function from the PropertyService.
 *
 * The query will only be executed if the necessary parameters are provided and valid.
 *
 * Query types and their required parameters:
 * - 'like-properties': Requires `params.SisCat` to be non-empty.
 * - 'contribuyente': Requires `params.Contribuyente` to be non-empty.
 * - 'propietario': Requires `params.ID` to be non-empty.
 * - 'propietario-contribuyente': Requires both `params.Contribuyente` and `params.ID` to be non-empty.
 * - Default: Requires `params.InitialFiscalYear` to be non-empty.
 *
 * The query key is composed of `PROPERTIES_QUERY_KEY`, the search parameters, and the determined query type.
 */
export function useProperties() {
  const [propertyParams] = useQueryStates(propertySearchParams)
  const { type: queryType, params: queryParams } = getPropertyQueryType(propertyParams);

  console.log(queryType);
  const queryFn = () => {
    switch (queryType) {
      case 'like-properties':
        return PropertyService.likeSearchProperties(queryParams as LikeSearchPropertiesParams);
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
    if (queryType === 'like-properties' && !isNotEmpty(queryParams.SisCat)) return false;
    if (queryType === 'contribuyente' && !isNotEmpty(queryParams.Name)) return false;
    if (queryType === 'propietario' && !isNotEmpty(queryParams.ID)) return false;
    if (queryType === 'propietario-contribuyente' && !isNotEmpty(queryParams.Name) && !isNotEmpty(queryParams.ID)) return false;
    return true;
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