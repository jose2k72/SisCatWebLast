/**
 * A collection of endpoint functions for the Neighborhood Statics service.
 * Each function returns the corresponding API endpoint URL as a string.
 */
export const NeighborhoodStaticsEndpoints = {
  // Endpoints para estadísticas de barrio
  getBarrioResumen: () => "/BarrioStatics/GetBarrioResumen",
  getBarriosGenerales: () => "/BarrioStatics/GetBarriosGenerales",
  getBarrioIBIInfo: () => "/BarrioStatics/GetBarrioIBIInfo",
  getBarrioTerrenoInfo: () => "/BarrioStatics/GetBarrioTerrenoInfo",
  getBarrioEdificaciones1Info: () => "/BarrioStatics/GetBarrioEdificaciones1Info",
  getBarrioEdificaciones2Info: () => "/BarrioStatics/GetBarrioEdificaciones2Info",
  getBarrioEdificaciones3Info: () => "/BarrioStatics/GetBarrioEdificaciones3Info",
  getBarrioEdificaciones4Info: () => "/BarrioStatics/GetBarrioEdificaciones4Info",
  getBarrioDeudasInfo: () => "/BarrioStatics/GetBarrioDeudasInfo",
  getBarrioDeudores: () => "/BarrioStatics/GetBarrioDeudores",
  getBarrioSolventes: () => "/BarrioStatics/GetBarrioSolventes",
  getBarrioPropsAltoValor: () => "/BarrioStatics/GetBarrioPropsAltoValor",
};