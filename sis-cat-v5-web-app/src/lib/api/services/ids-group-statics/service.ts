import { IdsGroupStaticsEndpoints } from './config';
import request from '../../request';
import {
  PropertyGroupQueryParams,
  GrupoGenerales,
  GrupoIBIInfo,
  GrupoTerrenoInfo,
  GrupoEdificacionesInfo,
  GrupoDeudasInfo,
  Property
} from './types';

/**
 * Servicio para obtener estadísticas de grupos de propiedades identificadas por IDs.
 */
export class IdsGroupStaticsService {
  /**
   * Obtiene información general sobre un grupo de propiedades
   */
  public static readonly getGrupoGenerales = (params: PropertyGroupQueryParams): Promise<GrupoGenerales> => {
    return request({
      url: IdsGroupStaticsEndpoints.getGrupoGenerales(),
      method: 'GET',
      params,
    });
  };

  /**
   * Obtiene información sobre el IBI para un grupo de propiedades
   */
  public static readonly getGrupoIBIInfo = (params: PropertyGroupQueryParams): Promise<GrupoIBIInfo> => {
    return request({
      url: IdsGroupStaticsEndpoints.getGrupoIBIInfo(),
      method: 'GET',
      params,
    });
  };

  /**
   * Obtiene información sobre terrenos para un grupo de propiedades
   */
  public static readonly getGrupoTerrenoInfo = (params: PropertyGroupQueryParams): Promise<GrupoTerrenoInfo> => {
    return request({
      url: IdsGroupStaticsEndpoints.getGrupoTerrenoInfo(),
      method: 'GET',
      params,
    });
  };

  /**
   * Obtiene información sobre edificaciones para un grupo de propiedades
   */
  public static readonly getGrupoEdificacionesInfo = (params: PropertyGroupQueryParams): Promise<GrupoEdificacionesInfo> => {
    return request({
      url: IdsGroupStaticsEndpoints.getGrupoEdificacionesInfo(),
      method: 'GET',
      params,
    });
  };

  /**
   * Obtiene información sobre deudas para un grupo de propiedades
   */
  public static readonly getGrupoDeudasInfo = (params: PropertyGroupQueryParams): Promise<GrupoDeudasInfo> => {
    return request({
      url: IdsGroupStaticsEndpoints.getGrupoDeudasInfo(),
      method: 'GET',
      params,
    });
  };

  /**
   * Obtiene lista de propiedades deudoras en un grupo
   */
  public static readonly getGrupoDeudores = (params: PropertyGroupQueryParams): Promise<Property[]> => {
    return request({
      url: IdsGroupStaticsEndpoints.getGrupoDeudores(),
      method: 'GET',
      params,
    });
  };

  /**
   * Obtiene lista de propiedades solventes en un grupo
   */
  public static readonly getGrupoSolventes = (params: PropertyGroupQueryParams): Promise<Property[]> => {
    return request({
      url: IdsGroupStaticsEndpoints.getGrupoSolventes(),
      method: 'GET',
      params,
    });
  };

  /**
   * Obtiene lista de propiedades de alto valor en un grupo
   */
  public static readonly getGrupoPropsAltoValor = (params: PropertyGroupQueryParams): Promise<Property[]> => {
    return request({
      url: IdsGroupStaticsEndpoints.getGrupoPropsAltoValor(),
      method: 'GET',
      params,
    });
  };
}