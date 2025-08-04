import { PropertyEndpoints } from './config';
import request from '../../request';
import { Property, PropertyPreview } from './types';
import { 
  SearchPropertiesParams, 
  NeighborhoodPropertiesParams, 
  SearchByContribuyenteParams, 
  SearchByPropietarioParams, 
  SearchByContribuyenteOrPropietarioParams,
  AdvancedSearchParams
} from '@/components/property/property-search-params';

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

  public static readonly advancedSearch = (params: AdvancedSearchParams): Promise<Property[]> => {
    // Convertir el objeto de búsqueda avanzada al formato esperado por el backend
    const backendParams = {
      InitialFiscalYear: params.InitialFiscalYear,
      FinalFiscalYear: params.FinalFiscalYear,
      StateId: params.StateId,
      NeighborhoodId: params.NeighborhoodId,
      
      // Criterio 1 (obligatorio)
      'Criteria1.Field': params.Criteria1.Field,
      'Criteria1.Operator': params.Criteria1.Operator,
      'Criteria1.Value1': params.Criteria1.Value1,
      'Criteria1.Value2': params.Criteria1.Value2,
      
      // Criterio 2 (opcional)
      ...params.Criteria2 && {
        'Criteria2.Field': params.Criteria2.Field,
        'Criteria2.Operator': params.Criteria2.Operator,
        'Criteria2.Value1': params.Criteria2.Value1,
        'Criteria2.Value2': params.Criteria2.Value2,
        'LogicalOperator': params.LogicalOperator
      }
    };

    return request({
      url: PropertyEndpoints.advancedSearch(),
      method: 'GET',
      params: backendParams,
    });
  };
}