import { useQueries, UseQueryOptions } from "@tanstack/react-query";
import { StaticsService } from "./statics-service";
import { clsEstadisticasResumen, clsCBUEdifHelpInfo, clsPropiedadCBU, clsPropiedadValoresCatastrales, V_SUAM_Deudas, VCalc_IBI } from "./types";
import { StaticsGroupSearchParams, PropertyStaticsSearchParams } from "./statics-search-params";

export const IBI_QUERY_KEY = "IBI_QUERY_KEY";
export const DEUDAS_QUERY_KEY = "DEUDAS_QUERY_KEY";
export const CBU_TERRENO_HELP_QUERY_KEY = "CBU_TERRENO_HELP_QUERY_KEY";
export const CBU_EDIF_HELP_QUERY_KEY = "CBU_EDIF_HELP_QUERY_KEY";
export const PROPIEDAD_IBI_QUERY_KEY = "PROPIEDAD_IBI_QUERY_KEY";
export const PROPIEDAD_DEUDAS_QUERY_KEY = "PROPIEDAD_DEUDAS_QUERY_KEY";
export const PROPIEDAD_CATASTRALES_QUERY_KEY = "PROPIEDAD_CATASTRALES_QUERY_KEY";
export const PROPIEDAD_EVOLUCION_CBU_QUERY_KEY = "PROPIEDAD_EVOLUCION_CBU_QUERY_KEY";

/**
 * Custom hook to fetch multiple static groups queries using `useQueries`.
 * 
 * @param {StaticsGroupSearchParams} params - The parameters for the static group search.
 * An array of query results.
 * 
 * The hook fetches data for the following queries:
 * - IBI static group
 * - Deudas static group
 * - CBU Terreno Help
 * - CBU Edif Help
 * 
 * Each query sorts the fetched data before returning it:
 * - IBI and Deudas data are sorted by `annoFiscal` in ascending order.
 * - CBU Terreno Help and CBU Edif Help data are sorted by `orden` in ascending order.
 */
export function useStaticsGroupsQueries(params: StaticsGroupSearchParams) {
  return useQueries({ 
    queries: [
      {
        queryKey: [IBI_QUERY_KEY, params],
        queryFn: async () => await StaticsService.getStaticsGroupIBI(params),
        select: (data: clsEstadisticasResumen[]) => data
        .sort((a, b) => (a.annoFiscal ?? 0) - (b.annoFiscal ?? 0))
        .map((item) => ({
          'Item': item.item,
          'Año': item.annoFiscal,
          'Cantidad': item.cantidad,
          'Total': item.total,
          'Min': item.minimo,
          'Max': item.maximo,
          'Promedio': item.promedio,
          'DevEstandar': item.devEstandar,
          'Varianza': item.varianza,
        })),
      },
      {
        queryKey: [DEUDAS_QUERY_KEY, params],
        queryFn: async () => await StaticsService.getStaticsGroupsDeudas(params),
        select: (data: clsEstadisticasResumen[]) => data
        .sort((a, b) => (a.annoFiscal ?? 0) - (b.annoFiscal ?? 0))
        .map((item) => ({
          'Item': item.item,
          'Año': item.annoFiscal,
          'Cantidad': item.cantidad,
          'Total': item.total,
          'Min': item.minimo,
          'Max': item.maximo,
          'Promedio': item.promedio,
          'DevEstandar': item.devEstandar,
          'Varianza': item.varianza,
        })),
      },
      {
        queryKey: [CBU_TERRENO_HELP_QUERY_KEY, params],
        queryFn: async () => await StaticsService.getCBUTerrenoHelp(params),
        select: (data: clsCBUEdifHelpInfo[]) => data
        .sort((a, b) => a.orden - b.orden)
        .map((item) => ({
          'Orden': item.orden.toString(),
          'Cantidad': item.cantidad,
          'CBU': item.cbu,
        })),
      },
      {
        queryKey: [CBU_EDIF_HELP_QUERY_KEY, params],
        queryFn: async () => await StaticsService.getCBUEdifHelp(params),
        select: (data: clsCBUEdifHelpInfo[]) => data
        .sort((a, b) => a.orden - b.orden)
        .map((item) => ({
          'Orden': item.orden.toString(),
          'Cantidad': item.cantidad,
          'CBU': item.cbu,
        })),
      },
    ]
   });
}

/**
 * Custom hook to fetch and manage multiple static property queries.
 *
 * @param {PropertyStaticsSearchParams} params - The parameters for the static property search.
 * An array of query results, each containing the data and status of the respective query.
 *
 * The hook performs the following queries:
 * - `PROPIEDAD_IBI_QUERY_KEY`: Fetches property IBI data and maps it to an array of objects containing 'Año', 'IBI', and 'IBI Potencial'.
 * - `PROPIEDAD_DEUDAS_QUERY_KEY`: Fetches property debts data and maps it to an array of objects containing 'Año', 'Deuda', and 'Multa'.
 * - `PROPIEDAD_CATASTRALES_QUERY_KEY`: Fetches property cadastral values data and maps it to an array of objects containing 'Año', 'Valor Catastral', 'Valor Terreno', 'Valor Mejoras', 'Valor Edificaciones', and 'Valor Mejoras Edificaciones'.
 * - `PROPIEDAD_EVOLUCION_CBU_QUERY_KEY`: Fetches property CBU evolution data and maps it to an array of objects containing 'Año', 'CBU Terreno', and 'CBU Edif'.
 *
 * Each query result is sorted by the fiscal year (`annoFiscal`) in ascending order.
 */
export function useStaticsPropertyQueries(params: PropertyStaticsSearchParams) {
  return useQueries({
    queries: [
      {
        queryKey: [PROPIEDAD_IBI_QUERY_KEY, params],
        queryFn: async () => await StaticsService.getPropiedadIBI(params),
        select: (data: VCalc_IBI[]) => data
        .sort((a, b) => (a.annoFiscal ?? 0) - (b.annoFiscal ?? 0))
        .map((item) => ({
          'Año': item.annoFiscal,
          'IBI': item.ibi,
          'IBI Potencial': Number(item?.valor_Catastral) * 0.8 * 0.8,
        })),
      },
      {
        queryKey: [PROPIEDAD_DEUDAS_QUERY_KEY, params],
        queryFn: async () => await StaticsService.getPropiedadDeudas(params),
        select: (data: V_SUAM_Deudas[]) => data
          .sort((a, b) => (a.annoFiscal ?? 0) - (b.annoFiscal ?? 0))
          .map((item) => ({
            'Año': item.annoFiscal,
            'Deuda': item.deuda,
            'Multa': item.multa,
          })),
      },
      {
        queryKey: [PROPIEDAD_CATASTRALES_QUERY_KEY, params],
        queryFn: async () => await StaticsService.getPropiedadCatastrales(params),
        select: (data: clsPropiedadValoresCatastrales[]) => data
          .sort((a, b) => (a.annoFiscal ?? 0) - (b.annoFiscal ?? 0))
          .map((item) => ({
            'Año': item.annoFiscal,
            'Valor Catastral': item.valorCatastral,
            'Valor Terreno': item.valorTerreno,
            'Valor Mejoras': item.valorMejoras,
            'Valor Edificaciones': item.valorEdificaciones,
            'Valor Mejoras Edificaciones': item.valorMejorasEdficiaciones,
          })),
      },
      {
        queryKey: [PROPIEDAD_EVOLUCION_CBU_QUERY_KEY, params],
        queryFn: async () => await StaticsService.getPropiedadEvolucionCBU(params),
        select: (data: clsPropiedadCBU[]) => data
          .sort((a, b) => (a.annoFiscal ?? 0) - (b.annoFiscal ?? 0))
          .map((item) => ({
            'Año': item.annoFiscal,
            'CBU Terreno': item.cbuTerreno,
            'CBU Edif': item.cbuEdificacion,
          })),
      },
    ],
  });
}