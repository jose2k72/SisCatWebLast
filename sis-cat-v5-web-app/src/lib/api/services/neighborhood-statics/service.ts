import { NeighborhoodStaticsEndpoints } from './config';
import request from '../../request';
import {
  BarrioGenerales,
  BarrioIBIInfo,
  BarrioTerrenoInfo,
  BarrioEdificaciones1Info,
  BarrioEdificaciones2Info,
  BarrioEdificaciones3Info,
  BarrioEdificaciones4Info,
  BarrioDeudasInfo,
  Property
} from '@/lib/api/services/shared/types';
import { NeighborhoodStaticsSearchParams } from './search-params';

export class NeighborhoodStaticsService {
    /**
   * Obtiene resumen de información para un barrio
   */
    public static readonly getBarrioResumen = (params: NeighborhoodStaticsSearchParams): Promise<unknown> => {
      return request({
        url: NeighborhoodStaticsEndpoints.getBarrioResumen(),
        method: 'GET',
        params,
      });
    };

    
  public static readonly getBarriosGenerales = (params: NeighborhoodStaticsSearchParams): Promise<BarrioGenerales[]> => {
    return request({
      url: NeighborhoodStaticsEndpoints.getBarriosGenerales(),
      method: 'GET',
      params,
    });
  };

  public static readonly getBarrioIBIInfo = (params: NeighborhoodStaticsSearchParams): Promise<BarrioIBIInfo[]> => {
    return request({
      url: NeighborhoodStaticsEndpoints.getBarrioIBIInfo(),
      method: 'GET',
      params,
    });
  };

  public static readonly getBarrioTerrenoInfo = (params: NeighborhoodStaticsSearchParams): Promise<BarrioTerrenoInfo[]> => {
    return request({
      url: NeighborhoodStaticsEndpoints.getBarrioTerrenoInfo(),
      method: 'GET',
      params,
    });
  };

  public static readonly getBarrioEdificaciones1Info = (params: NeighborhoodStaticsSearchParams): Promise<BarrioEdificaciones1Info[]> => {
    return request({
      url: NeighborhoodStaticsEndpoints.getBarrioEdificaciones1Info(),
      method: 'GET',
      params,
    });
  };

  public static readonly getBarrioEdificaciones2Info = (params: NeighborhoodStaticsSearchParams): Promise<BarrioEdificaciones2Info[]> => {
    return request({
      url: NeighborhoodStaticsEndpoints.getBarrioEdificaciones2Info(),
      method: 'GET',
      params,
    });
  };

  public static readonly getBarrioEdificaciones3Info = (params: NeighborhoodStaticsSearchParams): Promise<BarrioEdificaciones3Info[]> => {
    return request({
      url: NeighborhoodStaticsEndpoints.getBarrioEdificaciones3Info(),
      method: 'GET',
      params,
    });
  };

  public static readonly getBarrioEdificaciones4Info = (params: NeighborhoodStaticsSearchParams): Promise<BarrioEdificaciones4Info[]> => {
    return request({
      url: NeighborhoodStaticsEndpoints.getBarrioEdificaciones4Info(),
      method: 'GET',
      params,
    });
  };

  public static readonly getBarrioDeudasInfo = (params: NeighborhoodStaticsSearchParams): Promise<BarrioDeudasInfo[]> => {
    return request({
      url: NeighborhoodStaticsEndpoints.getBarrioDeudasInfo(),
      method: 'GET',
      params,
    });
  };

  public static readonly getBarrioDeudores = (params: NeighborhoodStaticsSearchParams): Promise<Property[]> => {
    return request({
      url: NeighborhoodStaticsEndpoints.getBarrioDeudores(),
      method: 'GET',
      params,
    });
  };

  public static readonly getBarrioSolventes = (params: NeighborhoodStaticsSearchParams): Promise<Property[]> => {
    return request({
      url: NeighborhoodStaticsEndpoints.getBarrioSolventes(),
      method: 'GET',
      params,
    });
  };

  public static readonly getBarrioPropsAltoValor = (params: NeighborhoodStaticsSearchParams): Promise<Property[]> => {
    return request({
      url: NeighborhoodStaticsEndpoints.getBarrioPropsAltoValor(),
      method: 'GET',
      params,
    });
  };
}