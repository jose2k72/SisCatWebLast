import { PropertyEndpoints } from './config';
import request from '../../request';
import { Property, PropertyPreview } from './types';
import { 
  SearchPropertiesParams, 
  NeighborhoodPropertiesParams, 
  SearchByContribuyenteParams, 
  SearchByPropietarioParams, 
  SearchByContribuyenteOrPropietarioParams 
} from '@/lib/utils/property-search-params';

export class PropertyService {
  public static readonly searchProperties = (params: SearchPropertiesParams): Promise<Property[]> => {
    return request({
      url: PropertyEndpoints.searchProperties(),
      method: 'GET',
      params,
    });
  };

  public static readonly searchNeighborhoodProperties = (params: NeighborhoodPropertiesParams): Promise<Property[]> => {
    return request({
      url: PropertyEndpoints.getNeighborhoodProperties(),
      method: 'GET',
      params,
    });
  };

  public static readonly searchByContribuyente = (params: SearchByContribuyenteParams): Promise<Property[]> => {
    return request({
      url: PropertyEndpoints.searchByContribuyente(),
      method: 'GET',
      params,
    });
  };

  public static readonly searchByPropietario = (params: SearchByPropietarioParams): Promise<Property[]> => {
    return request({
      url: PropertyEndpoints.searchByPropietario(),
      method: 'GET',
      params,
    });
  };

  public static readonly searchByContribuyenteOrPropietario = (params: SearchByContribuyenteOrPropietarioParams): Promise<Property[]> => {
    return request({
      url: PropertyEndpoints.searchByContribuyenteOrPropietario(),
      method: 'GET',
      params,
    });
  };

  public static readonly getPropertyById = (id: number): Promise<PropertyPreview> => {
    return request({
      url: PropertyEndpoints.getPropertyById(id),
      method: 'GET',
    });
  };

  public static readonly getMapProperties = (ids: string): Promise<Property[]> => {
    return request({
      url: PropertyEndpoints.getMapProperties(),
      method: 'POST',
      data: { ids },
    });
  };
}