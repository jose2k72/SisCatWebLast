import { useQuery, useQueries } from "@tanstack/react-query";
import { parseAsInteger, parseAsString } from "nuqs";
import { IdsGroupStaticsService } from "./service";
import {
  PropertyGroupQueryParams,
} from './types';

// Query keys para grupo de propiedades
export const GRUPO_GENERALES_QUERY_KEY = "GRUPO_GENERALES_QUERY_KEY";
export const GRUPO_IBI_INFO_QUERY_KEY = "GRUPO_IBI_INFO_QUERY_KEY";
export const GRUPO_TERRENO_INFO_QUERY_KEY = "GRUPO_TERRENO_INFO_QUERY_KEY";
export const GRUPO_EDIFICACIONES_INFO_QUERY_KEY = "GRUPO_EDIFICACIONES_INFO_QUERY_KEY";
export const GRUPO_DEUDAS_INFO_QUERY_KEY = "GRUPO_DEUDAS_INFO_QUERY_KEY";
export const GRUPO_DEUDORES_QUERY_KEY = "GRUPO_DEUDORES_QUERY_KEY";
export const GRUPO_SOLVENTES_QUERY_KEY = "GRUPO_SOLVENTES_QUERY_KEY";
export const GRUPO_PROPS_ALTO_VALOR_QUERY_KEY = "GRUPO_PROPS_ALTO_VALOR_QUERY_KEY";

// Parámetros para consultas de grupo de propiedades
export const propertyGroupStaticsParams = {
  IdProps: parseAsString, // Lista de IDs separados por coma
  AnnoFiscal: parseAsInteger.withDefault(new Date().getFullYear()),
};

// Hooks para consultas individuales
export function useGrupoGenerales(params: PropertyGroupQueryParams) {
  return useQuery({
    queryKey: [GRUPO_GENERALES_QUERY_KEY, params],
    queryFn: () => IdsGroupStaticsService.getGrupoGenerales(params),
    enabled: Boolean(params.IdProps),
  });
}

export function useGrupoIBIInfo(params: PropertyGroupQueryParams) {
  return useQuery({
    queryKey: [GRUPO_IBI_INFO_QUERY_KEY, params],
    queryFn: () => IdsGroupStaticsService.getGrupoIBIInfo(params),
    enabled: Boolean(params.IdProps),
  });
}

export function useGrupoTerrenoInfo(params: PropertyGroupQueryParams) {
  return useQuery({
    queryKey: [GRUPO_TERRENO_INFO_QUERY_KEY, params],
    queryFn: () => IdsGroupStaticsService.getGrupoTerrenoInfo(params),
    enabled: Boolean(params.IdProps),
  });
}

export function useGrupoEdificacionesInfo(params: PropertyGroupQueryParams) {
  return useQuery({
    queryKey: [GRUPO_EDIFICACIONES_INFO_QUERY_KEY, params],
    queryFn: () => IdsGroupStaticsService.getGrupoEdificacionesInfo(params),
    enabled: Boolean(params.IdProps),
  });
}

export function useGrupoDeudasInfo(params: PropertyGroupQueryParams) {
  return useQuery({
    queryKey: [GRUPO_DEUDAS_INFO_QUERY_KEY, params],
    queryFn: () => IdsGroupStaticsService.getGrupoDeudasInfo(params),
    enabled: Boolean(params.IdProps),
  });
}

export function useGrupoDeudores(params: PropertyGroupQueryParams) {
  return useQuery({
    queryKey: [GRUPO_DEUDORES_QUERY_KEY, params],
    queryFn: () => IdsGroupStaticsService.getGrupoDeudores(params),
    enabled: Boolean(params.IdProps),
  });
}

export function useGrupoSolventes(params: PropertyGroupQueryParams) {
  return useQuery({
    queryKey: [GRUPO_SOLVENTES_QUERY_KEY, params],
    queryFn: () => IdsGroupStaticsService.getGrupoSolventes(params),
    enabled: Boolean(params.IdProps),
  });
}

export function useGrupoPropsAltoValor(params: PropertyGroupQueryParams) {
  return useQuery({
    queryKey: [GRUPO_PROPS_ALTO_VALOR_QUERY_KEY, params],
    queryFn: () => IdsGroupStaticsService.getGrupoPropsAltoValor(params),
    enabled: Boolean(params.IdProps),
  });
}

/**
 * Custom hook para obtener todos los datos estadísticos de un grupo de propiedades
 */
export function usePropertyGroupAllStaticsQueries(params: PropertyGroupQueryParams) {
  return useQueries({
    queries: [
      {
        queryKey: [GRUPO_GENERALES_QUERY_KEY, params],
        queryFn: () => IdsGroupStaticsService.getGrupoGenerales(params),
        enabled: Boolean(params.IdProps),
      },
      {
        queryKey: [GRUPO_IBI_INFO_QUERY_KEY, params],
        queryFn: () => IdsGroupStaticsService.getGrupoIBIInfo(params),
        enabled: Boolean(params.IdProps),
      },
      {
        queryKey: [GRUPO_TERRENO_INFO_QUERY_KEY, params],
        queryFn: () => IdsGroupStaticsService.getGrupoTerrenoInfo(params),
        enabled: Boolean(params.IdProps),
      },
      {
        queryKey: [GRUPO_EDIFICACIONES_INFO_QUERY_KEY, params],
        queryFn: () => IdsGroupStaticsService.getGrupoEdificacionesInfo(params),
        enabled: Boolean(params.IdProps),
      },
      {
        queryKey: [GRUPO_DEUDAS_INFO_QUERY_KEY, params],
        queryFn: () => IdsGroupStaticsService.getGrupoDeudasInfo(params),
        enabled: Boolean(params.IdProps),
      }
    ]
  });
}

/**
 * Custom hook para obtener datos generales de un grupo de propiedades
 * Similar a GetDatosGenerales en el código C#
 */
export function usePropertyGroupGeneralDataQueries(params: PropertyGroupQueryParams) {
  return useQueries({
    queries: [
      {
        queryKey: [GRUPO_GENERALES_QUERY_KEY, params],
        queryFn: () => IdsGroupStaticsService.getGrupoGenerales(params),
        enabled: Boolean(params.IdProps),
      },
      {
        queryKey: [GRUPO_IBI_INFO_QUERY_KEY, params],
        queryFn: () => IdsGroupStaticsService.getGrupoIBIInfo(params),
        enabled: Boolean(params.IdProps),
      }
    ]
  });
}

/**
 * Custom hook para obtener datos catastrales de un grupo de propiedades
 * Similar a GetCatastrales en el código C#
 */
export function usePropertyGroupCatastralDataQueries(params: PropertyGroupQueryParams) {
  return useQueries({
    queries: [
      {
        queryKey: [GRUPO_TERRENO_INFO_QUERY_KEY, params],
        queryFn: () => IdsGroupStaticsService.getGrupoTerrenoInfo(params),
        enabled: Boolean(params.IdProps),
      },
      {
        queryKey: [GRUPO_EDIFICACIONES_INFO_QUERY_KEY, params],
        queryFn: () => IdsGroupStaticsService.getGrupoEdificacionesInfo(params),
        enabled: Boolean(params.IdProps),
      }
    ]
  });
}

/**
 * Custom hook para obtener datos de propiedades especiales (deudores, solventes, alto valor)
 */
export function usePropertyGroupSpecialPropertiesQueries(params: PropertyGroupQueryParams) {
  return useQueries({
    queries: [
      {
        queryKey: [GRUPO_DEUDORES_QUERY_KEY, params],
        queryFn: () => IdsGroupStaticsService.getGrupoDeudores(params),
        enabled: Boolean(params.IdProps),
      },
      {
        queryKey: [GRUPO_SOLVENTES_QUERY_KEY, params],
        queryFn: () => IdsGroupStaticsService.getGrupoSolventes(params),
        enabled: Boolean(params.IdProps),
      },
      {
        queryKey: [GRUPO_PROPS_ALTO_VALOR_QUERY_KEY, params],
        queryFn: () => IdsGroupStaticsService.getGrupoPropsAltoValor(params),
        enabled: Boolean(params.IdProps),
      }
    ]
  });
}