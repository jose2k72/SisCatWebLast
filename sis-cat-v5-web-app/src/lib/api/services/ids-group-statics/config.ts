/**
 * A collection of endpoint functions for the Ids Group Statics service.
 * Each function returns the corresponding API endpoint URL as a string.
 */
export const IdsGroupStaticsEndpoints = {
  getGrupoGenerales: () => "/IdsGroupStatics/GetGrupoGenerales",
  getGrupoIBIInfo: () => "/IdsGroupStatics/GetGrupoIBIInfo",
  getGrupoTerrenoInfo: () => "/IdsGroupStatics/GetGrupoTerrenoInfo",
  getGrupoEdificacionesInfo: () => "/IdsGroupStatics/GetGrupoEdificacionesInfo",
  getGrupoDeudasInfo: () => "/IdsGroupStatics/GetGrupoDeudasInfo",
  getGrupoDeudores: () => "/IdsGroupStatics/GetGrupoDeudores",
  getGrupoSolventes: () => "/IdsGroupStatics/GetGrupoSolventes",
  getGrupoPropsAltoValor: () => "/IdsGroupStatics/GetGrupoPropsAltoValor",
};