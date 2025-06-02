import { IdsGroupStaticsEndpoints } from './config';
import request from '../../request';
import {
  IdsGroupStaticsSearchParams,
} from './search-params';
import { BarrioDeudasInfo, BarrioGenerales, BarrioIBIInfo, BarrioTerrenoInfo, Property } from '@/lib/api/services/shared/types';
import { BarrioEdificacionesInfo } from './types';

/**
 * Servicio para obtener estadísticas de grupos de propiedades identificadas por IDs.
 */
export class IdsGroupStaticsService {
  /**
   * Obtiene información general sobre un grupo de propiedades
   */
  public static readonly getGrupoGenerales = (params: IdsGroupStaticsSearchParams): Promise<BarrioGenerales[]> => {
    return request({
      url: IdsGroupStaticsEndpoints.getGrupoGenerales(),
      method: 'POST',
      data: params,
    });
  };

  /**
   * Obtiene información sobre el IBI para un grupo de propiedades
   */
  public static readonly getGrupoIBIInfo = (params: IdsGroupStaticsSearchParams): Promise<BarrioIBIInfo[]> => {
    return request({
      url: IdsGroupStaticsEndpoints.getGrupoIBIInfo(),
      method: 'POST',
      data: params,
    });
  };

  /**
   * Obtiene información sobre terrenos para un grupo de propiedades
   */
  public static readonly getGrupoTerrenoInfo = (params: IdsGroupStaticsSearchParams): Promise<BarrioTerrenoInfo[]> => {
    return request({
      url: IdsGroupStaticsEndpoints.getGrupoTerrenoInfo(),
      method: 'POST',
      data: params,
    });
  };

  /**
   * Obtiene información sobre edificaciones para un grupo de propiedades
   */
  public static readonly getGrupoEdificacionesInfo = (params: IdsGroupStaticsSearchParams): Promise<BarrioEdificacionesInfo[]> => {
    return request({
      url: IdsGroupStaticsEndpoints.getGrupoEdificacionesInfo(),
      method: 'POST',
      data: params,
    });
  };

  /**
   * Obtiene información sobre deudas para un grupo de propiedades
   */
  public static readonly getGrupoDeudasInfo = (params: IdsGroupStaticsSearchParams): Promise<BarrioDeudasInfo[]> => {
    return request({
      url: IdsGroupStaticsEndpoints.getGrupoDeudasInfo(),
      method: 'POST',
      data: params,
    });
  };

  /**
   * Obtiene lista de propiedades deudoras en un grupo
   */
  public static readonly getGrupoDeudores = (params: IdsGroupStaticsSearchParams): Promise<Property[]> => {
    return request({
      url: IdsGroupStaticsEndpoints.getGrupoDeudores(),
      method: 'POST',
      data: params,
    });
  };

  /**
   * Obtiene lista de propiedades solventes en un grupo
   */
  public static readonly getGrupoSolventes = (params: IdsGroupStaticsSearchParams): Promise<Property[]> => {
    return request({
      url: IdsGroupStaticsEndpoints.getGrupoSolventes(),
      method: 'POST',
      data: params,
    });
  };

  /**
   * Obtiene lista de propiedades de alto valor en un grupo
   */
  public static readonly getGrupoPropsAltoValor = (params: IdsGroupStaticsSearchParams): Promise<Property[]> => {
    return request({
      url: IdsGroupStaticsEndpoints.getGrupoPropsAltoValor(),
      method: 'POST',
      data: params,
    });
  };
}