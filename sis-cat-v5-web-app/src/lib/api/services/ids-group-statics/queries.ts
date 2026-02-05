import { useQuery, useQueries } from "@tanstack/react-query";
import { IdsGroupStaticsService } from "./service";
import { IdsGroupStaticsSearchParams } from './search-params';

// Query keys para grupo de propiedades
export const GRUPO_GENERALES_QUERY_KEY = "GRUPO_GENERALES_QUERY_KEY";
export const GRUPO_IBI_INFO_QUERY_KEY = "GRUPO_IBI_INFO_QUERY_KEY";
export const GRUPO_TERRENO_INFO_QUERY_KEY = "GRUPO_TERRENO_INFO_QUERY_KEY";
export const GRUPO_EDIFICACIONES_INFO_QUERY_KEY = "GRUPO_EDIFICACIONES_INFO_QUERY_KEY";
export const GRUPO_DEUDAS_INFO_QUERY_KEY = "GRUPO_DEUDAS_INFO_QUERY_KEY";
export const GRUPO_DEUDORES_QUERY_KEY = "GRUPO_DEUDORES_QUERY_KEY";
export const GRUPO_SOLVENTES_QUERY_KEY = "GRUPO_SOLVENTES_QUERY_KEY";
export const GRUPO_PROPS_ALTO_VALOR_QUERY_KEY = "GRUPO_PROPS_ALTO_VALOR_QUERY_KEY";


export function useGrupoDeudores(params: IdsGroupStaticsSearchParams) {
  return useQuery({
    queryKey: [GRUPO_DEUDORES_QUERY_KEY, params],
    queryFn: () => IdsGroupStaticsService.getGrupoDeudores(params),
    enabled: Boolean(params.IdProps && params.IdProps.length > 0),
  });
}

export function useGrupoSolventes(params: IdsGroupStaticsSearchParams) {
  return useQuery({
    queryKey: [GRUPO_SOLVENTES_QUERY_KEY, params],
    queryFn: () => IdsGroupStaticsService.getGrupoSolventes(params),
    enabled: Boolean(params.IdProps && params.IdProps.length > 0),
  });
}

export function useGrupoPropsAltoValor(params: IdsGroupStaticsSearchParams) {
  return useQuery({
    queryKey: [GRUPO_PROPS_ALTO_VALOR_QUERY_KEY, params],
    queryFn: () => IdsGroupStaticsService.getGrupoPropsAltoValor(params),
    enabled: Boolean(params.IdProps && params.IdProps.length > 0),
  });
}

/**
 * Custom hook para obtener datos generales de un grupo de propiedades
 */
export function usePropertyGroupGeneralDataQueries(params: IdsGroupStaticsSearchParams) {
  return useQueries({
    queries: [
      {
        queryKey: [GRUPO_GENERALES_QUERY_KEY, params],
        queryFn: () => IdsGroupStaticsService.getGrupoGenerales(params),
        enabled: Boolean(params.IdProps && params.IdProps.length > 0),
      },
      {
        queryKey: [GRUPO_IBI_INFO_QUERY_KEY, params],
        queryFn: () => IdsGroupStaticsService.getGrupoIBIInfo(params),
        enabled: Boolean(params.IdProps && params.IdProps.length > 0),
      },
      {
        queryKey: [GRUPO_DEUDAS_INFO_QUERY_KEY, params],
        queryFn: () => IdsGroupStaticsService.getGrupoDeudasInfo(params),
        enabled: Boolean(params.IdProps && params.IdProps.length > 0),
      },
      {
        queryKey: [GRUPO_TERRENO_INFO_QUERY_KEY, params],
        queryFn: () => IdsGroupStaticsService.getGrupoTerrenoInfo(params),
        enabled: Boolean(params.IdProps && params.IdProps.length > 0),
      },
      {
        queryKey: [GRUPO_EDIFICACIONES_INFO_QUERY_KEY, params],
        queryFn: () => IdsGroupStaticsService.getGrupoEdificacionesInfo(params),
        enabled: Boolean(params.IdProps && params.IdProps.length > 0),
      }
    ]
  });
}