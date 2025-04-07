import { useQuery, useQueries } from "@tanstack/react-query";
import { NeighborhoodStaticsService } from "./service";

import { NeighborhoodStaticsSearchParams } from './search-params';

// Query keys para barrio
export const BARRIO_RESUMEN_QUERY_KEY = "BARRIO_RESUMEN_QUERY_KEY";
export const BARRIO_GENERALES_QUERY_KEY = "BARRIO_GENERALES_QUERY_KEY";
export const BARRIO_IBI_INFO_QUERY_KEY = "BARRIO_IBI_INFO_QUERY_KEY";
export const BARRIO_TERRENO_INFO_QUERY_KEY = "BARRIO_TERRENO_INFO_QUERY_KEY";
export const BARRIO_EDIFICACIONES1_INFO_QUERY_KEY = "BARRIO_EDIFICACIONES1_INFO_QUERY_KEY";
export const BARRIO_EDIFICACIONES2_INFO_QUERY_KEY = "BARRIO_EDIFICACIONES2_INFO_QUERY_KEY";
export const BARRIO_EDIFICACIONES3_INFO_QUERY_KEY = "BARRIO_EDIFICACIONES3_INFO_QUERY_KEY";
export const BARRIO_EDIFICACIONES4_INFO_QUERY_KEY = "BARRIO_EDIFICACIONES4_INFO_QUERY_KEY";
export const BARRIO_DEUDAS_INFO_QUERY_KEY = "BARRIO_DEUDAS_INFO_QUERY_KEY";
export const BARRIO_DEUDORES_QUERY_KEY = "BARRIO_DEUDORES_QUERY_KEY";
export const BARRIO_SOLVENTES_QUERY_KEY = "BARRIO_SOLVENTES_QUERY_KEY";
export const BARRIO_PROPS_ALTO_VALOR_QUERY_KEY = "BARRIO_PROPS_ALTO_VALOR_QUERY_KEY";

// Query keys para grupo de propiedades
export const GRUPO_GENERALES_QUERY_KEY = "GRUPO_GENERALES_QUERY_KEY";
export const GRUPO_IBI_INFO_QUERY_KEY = "GRUPO_IBI_INFO_QUERY_KEY";
export const GRUPO_TERRENO_INFO_QUERY_KEY = "GRUPO_TERRENO_INFO_QUERY_KEY";
export const GRUPO_EDIFICACIONES_INFO_QUERY_KEY = "GRUPO_EDIFICACIONES_INFO_QUERY_KEY";
export const GRUPO_DEUDAS_INFO_QUERY_KEY = "GRUPO_DEUDAS_INFO_QUERY_KEY";


// Hooks para consultas de barrio
export function useBarrioResumen(params: NeighborhoodStaticsSearchParams) {
  return useQuery({
    queryKey: [BARRIO_RESUMEN_QUERY_KEY, params],
    queryFn: () => NeighborhoodStaticsService.getBarrioResumen(params),
    enabled: Boolean(params.IdBarrio) && Boolean(params.AnnoFiscal),
  });
}

export function useBarrioGenerales(params: NeighborhoodStaticsSearchParams) {
  return useQuery({
    queryKey: [BARRIO_GENERALES_QUERY_KEY, params],
    queryFn: () => NeighborhoodStaticsService.getBarriosGenerales(params),
    enabled: Boolean(params.IdBarrio) && Boolean(params.AnnoFiscal),
  });
}

export function useBarrioIBIInfo(params: NeighborhoodStaticsSearchParams) {
  return useQuery({
    queryKey: [BARRIO_IBI_INFO_QUERY_KEY, params],
    queryFn: () => NeighborhoodStaticsService.getBarrioIBIInfo(params),
    enabled: Boolean(params.IdBarrio) && Boolean(params.AnnoFiscal),
  });
}

export function useBarrioTerrenoInfo(params: NeighborhoodStaticsSearchParams) {
  return useQuery({
    queryKey: [BARRIO_TERRENO_INFO_QUERY_KEY, params],
    queryFn: () => NeighborhoodStaticsService.getBarrioTerrenoInfo(params),
    enabled: Boolean(params.IdBarrio) && Boolean(params.AnnoFiscal),
  });
}

export function useBarrioEdificaciones1Info(params: NeighborhoodStaticsSearchParams) {
  return useQuery({
    queryKey: [BARRIO_EDIFICACIONES1_INFO_QUERY_KEY, params],
    queryFn: () => NeighborhoodStaticsService.getBarrioEdificaciones1Info(params),
    enabled: Boolean(params.IdBarrio) && Boolean(params.AnnoFiscal),
  });
}

export function useBarrioEdificaciones2Info(params: NeighborhoodStaticsSearchParams) {
  return useQuery({
    queryKey: [BARRIO_EDIFICACIONES2_INFO_QUERY_KEY, params],
    queryFn: () => NeighborhoodStaticsService.getBarrioEdificaciones2Info(params),
    enabled: Boolean(params.IdBarrio) && Boolean(params.AnnoFiscal),
  });
}

export function useBarrioEdificaciones3Info(params: NeighborhoodStaticsSearchParams) {
  return useQuery({
    queryKey: [BARRIO_EDIFICACIONES3_INFO_QUERY_KEY, params],
    queryFn: () => NeighborhoodStaticsService.getBarrioEdificaciones3Info(params),
    enabled: Boolean(params.IdBarrio) && Boolean(params.AnnoFiscal),
  });
}

export function useBarrioEdificaciones4Info(params: NeighborhoodStaticsSearchParams) {
  return useQuery({
    queryKey: [BARRIO_EDIFICACIONES4_INFO_QUERY_KEY, params],
    queryFn: () => NeighborhoodStaticsService.getBarrioEdificaciones4Info(params),
    enabled: Boolean(params.IdBarrio) && Boolean(params.AnnoFiscal),
  });
}

export function useBarrioDeudasInfo(params: NeighborhoodStaticsSearchParams) {
  return useQuery({
    queryKey: [BARRIO_DEUDAS_INFO_QUERY_KEY, params],
    queryFn: () => NeighborhoodStaticsService.getBarrioDeudasInfo(params),
    enabled: Boolean(params.IdBarrio) && Boolean(params.AnnoFiscal),
  });
}

export function useBarrioDeudores(params: NeighborhoodStaticsSearchParams) {
  return useQuery({
    queryKey: [BARRIO_DEUDORES_QUERY_KEY, params],
    queryFn: () => NeighborhoodStaticsService.getBarrioDeudores(params),
    enabled: Boolean(params.IdBarrio) && Boolean(params.AnnoFiscal),
  });
}

export function useBarrioSolventes(params: NeighborhoodStaticsSearchParams) {
  return useQuery({
    queryKey: [BARRIO_SOLVENTES_QUERY_KEY, params],
    queryFn: () => NeighborhoodStaticsService.getBarrioSolventes(params),
    enabled: Boolean(params.IdBarrio) && Boolean(params.AnnoFiscal),
  });
}

export function useBarrioPropsAltoValor(params: NeighborhoodStaticsSearchParams) {
  return useQuery({
    queryKey: [BARRIO_PROPS_ALTO_VALOR_QUERY_KEY, params],
    queryFn: () => NeighborhoodStaticsService.getBarrioPropsAltoValor(params),
    enabled: Boolean(params.IdBarrio) && Boolean(params.AnnoFiscal),
  });
}


/**
 * Custom hook para obtener todos los datos estadísticos de un barrio
 */
export function useNeighborhoodAllStaticsQueries(params: NeighborhoodStaticsSearchParams) {
  return useQueries({
    queries: [
      {
        queryKey: [BARRIO_GENERALES_QUERY_KEY, params],
        queryFn: () => NeighborhoodStaticsService.getBarriosGenerales(params),
        enabled: Boolean(params.IdBarrio) && Boolean(params.AnnoFiscal),
      },
      {
        queryKey: [BARRIO_IBI_INFO_QUERY_KEY, params],
        queryFn: () => NeighborhoodStaticsService.getBarrioIBIInfo(params),
        enabled: Boolean(params.IdBarrio) && Boolean(params.AnnoFiscal),
      },
      {
        queryKey: [BARRIO_TERRENO_INFO_QUERY_KEY, params],
        queryFn: () => NeighborhoodStaticsService.getBarrioTerrenoInfo(params),
        enabled: Boolean(params.IdBarrio) && Boolean(params.AnnoFiscal),
      },
      {
        queryKey: [BARRIO_EDIFICACIONES1_INFO_QUERY_KEY, params],
        queryFn: () => NeighborhoodStaticsService.getBarrioEdificaciones1Info(params),
        enabled: Boolean(params.IdBarrio) && Boolean(params.AnnoFiscal),
      },
      {
        queryKey: [BARRIO_EDIFICACIONES2_INFO_QUERY_KEY, params],
        queryFn: () => NeighborhoodStaticsService.getBarrioEdificaciones2Info(params),
        enabled: Boolean(params.IdBarrio) && Boolean(params.AnnoFiscal),
      },
      {
        queryKey: [BARRIO_EDIFICACIONES3_INFO_QUERY_KEY, params],
        queryFn: () => NeighborhoodStaticsService.getBarrioEdificaciones3Info(params),
        enabled: Boolean(params.IdBarrio) && Boolean(params.AnnoFiscal),
      },
      {
        queryKey: [BARRIO_EDIFICACIONES4_INFO_QUERY_KEY, params],
        queryFn: () => NeighborhoodStaticsService.getBarrioEdificaciones4Info(params),
        enabled: Boolean(params.IdBarrio) && Boolean(params.AnnoFiscal),
      },
      {
        queryKey: [BARRIO_DEUDAS_INFO_QUERY_KEY, params],
        queryFn: () => NeighborhoodStaticsService.getBarrioDeudasInfo(params),
        enabled: Boolean(params.IdBarrio) && Boolean(params.AnnoFiscal),
      }
    ]
  });
}

/**
 * Custom hook para obtener datos generales de un barrio
 */
export function useNeighborhoodGeneralDataQueries(params: NeighborhoodStaticsSearchParams) {
  return useQueries({
    queries: [
      {
        queryKey: [BARRIO_GENERALES_QUERY_KEY, params],
        queryFn: () => NeighborhoodStaticsService.getBarriosGenerales(params),
        enabled: Boolean(params.IdBarrio) && Boolean(params.AnnoFiscal),
      },
      {
        queryKey: [BARRIO_IBI_INFO_QUERY_KEY, params],
        queryFn: () => NeighborhoodStaticsService.getBarrioIBIInfo(params),
        enabled: Boolean(params.IdBarrio) && Boolean(params.AnnoFiscal),
      }
    ]
  });
}

/**
 * Custom hook para obtener datos catastrales de un barrio
 */
export function useNeighborhoodCatastralDataQueries(params: NeighborhoodStaticsSearchParams) {
  return useQueries({
    queries: [
      {
        queryKey: [BARRIO_TERRENO_INFO_QUERY_KEY, params],
        queryFn: () => NeighborhoodStaticsService.getBarrioTerrenoInfo(params),
        enabled: Boolean(params.IdBarrio) && Boolean(params.AnnoFiscal),
      },
      {
        queryKey: [BARRIO_EDIFICACIONES1_INFO_QUERY_KEY, params],
        queryFn: () => NeighborhoodStaticsService.getBarrioEdificaciones1Info(params),
        enabled: Boolean(params.IdBarrio) && Boolean(params.AnnoFiscal),
      },
      {
        queryKey: [BARRIO_EDIFICACIONES2_INFO_QUERY_KEY, params],
        queryFn: () => NeighborhoodStaticsService.getBarrioEdificaciones2Info(params),
        enabled: Boolean(params.IdBarrio) && Boolean(params.AnnoFiscal),
      },
      {
        queryKey: [BARRIO_EDIFICACIONES3_INFO_QUERY_KEY, params],
        queryFn: () => NeighborhoodStaticsService.getBarrioEdificaciones3Info(params),
        enabled: Boolean(params.IdBarrio) && Boolean(params.AnnoFiscal),
      },
      {
        queryKey: [BARRIO_EDIFICACIONES4_INFO_QUERY_KEY, params],
        queryFn: () => NeighborhoodStaticsService.getBarrioEdificaciones4Info(params),
        enabled: Boolean(params.IdBarrio) && Boolean(params.AnnoFiscal),
      }
    ]
  });
}
