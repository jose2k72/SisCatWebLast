import { parseAsString, parseAsInteger, parseAsBoolean, parseAsStringEnum, parseAsStringLiteral } from "nuqs"

// Interfaces base que reflejan exactamente las clases del backend (.NET)
export interface FiscalYearParams {
  InitialFiscalYear: number | null
  FinalFiscalYear: number | null
}

// Representa ExactSearchPropertiesParameters en el backend
export interface SearchPropertiesParams extends FiscalYearParams {
  SisCat?: string | null
  Siscat4?: string | null
  Ineter?: string | null
  Address?: string | null
  StateId?: number | null
  NeighborhoodId?: number | null
}

// Representa SearchByContributorParameters en el backend
export interface SearchByContribuyenteParams extends FiscalYearParams {
  Name?: string | null
  Identification?: string | null
  StateId?: number | null
}

// Representa SearchByOwnerParameters en el backend
export interface SearchByPropietarioParams extends FiscalYearParams {
  Name?: string | null
  Identification?: string | null
  StateId?: number | null
}

// Representa SearchByContributorOrOwnerParameters en el backend
export interface SearchByContribuyenteOrPropietarioParams extends FiscalYearParams {
  Name?: string | null
  Identification?: string | null
  StateId?: number | null
}

// Representa SearchByBarrioParameters en el backend
export interface NeighborhoodPropertiesParams extends FiscalYearParams {
  NeighborhoodId: number | null
  StateId?: number | null
}

// Importar enums y tipos desde el servicio de propiedades
import { 
  SearchField, 
  FilterOperator, 
  LogicalOperator,
  type AdvancedFilterCriteria
} from '@/lib/api/services/property-service/types';

// Re-exportar con nombres consistentes
export { 
  SearchField as FilterField, 
  FilterOperator, 
  LogicalOperator,
  type AdvancedFilterCriteria as SearchCriteria
};

export interface AdvancedSearchParams {
  Criteria1: AdvancedFilterCriteria;
  Criteria2?: AdvancedFilterCriteria;
  LogicalOperator?: LogicalOperator;
  StateId?: number | null;
  NeighborhoodId?: number | null;
  InitialFiscalYear: number;
  FinalFiscalYear?: number | null;
}

const searchType = ["exact", "contribuyente", "propietario", "propietario-contribuyente", "neighborhood", "advanced"] as const
 
export type SearchType = (typeof searchType)[number]

/**
 * Configuración para nuqs con los parsers adecuados.
 * NOTA: Los valores por defecto de años fiscales se establecen dinámicamente
 * desde el contexto de autenticación, no como valores estáticos aquí.
 */
export const propertySearchParams = {
  // Parámetros comunes - Sin valores por defecto estáticos para años fiscales
  InitialFiscalYear: parseAsInteger,
  FinalFiscalYear: parseAsInteger,
  StateId: parseAsInteger,
  NeighborhoodId: parseAsInteger,
  
  // Parámetros para búsqueda exacta
  SisCat: parseAsString,
  Siscat4: parseAsString,
  Ineter: parseAsString,
  Address: parseAsString,
  
  // Parámetros para búsqueda por persona
  Name: parseAsString,
  Identification: parseAsString,
  
  // Control de UI
  SearchType: parseAsStringLiteral(searchType),
  IsContributor: parseAsBoolean.withDefault(true),
  IsOwner: parseAsBoolean.withDefault(false),
  
  // Parámetros para búsqueda avanzada
  Field1: parseAsStringEnum<SearchField>(Object.values(SearchField)),
  Operator1: parseAsStringEnum<FilterOperator>(Object.values(FilterOperator)),
  Value1: parseAsString,
  Value1b: parseAsString,
  Field2: parseAsStringEnum<SearchField>(Object.values(SearchField)),
  Operator2: parseAsStringEnum<FilterOperator>(Object.values(FilterOperator)),
  Value2: parseAsString,
  Value2b: parseAsString,
  LogicalOp: parseAsStringEnum<LogicalOperator>(Object.values(LogicalOperator)),
}
