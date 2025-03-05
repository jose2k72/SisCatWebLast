import { parseAsString, parseAsInteger, parseAsBoolean, parseAsStringLiteral } from "nuqs"
import { isNotEmpty } from "@/lib/utils/is-not-empty"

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

const searchType = ["exact", "person", "neighborhood"] as const
 
type SearchType = (typeof searchType)[number]

// Parámetros de la UI (para nuqs)
export interface UISearchParams {
  // Parámetros comunes
  InitialFiscalYear: number | null
  FinalFiscalYear: number | null

  // Parámetros específicos para búsqueda exacta
  SisCat: string | null
  Siscat4: string | null
  Ineter: string | null
  Address: string | null
  StateId: number | null
  NeighborhoodId: number | null

  // Parámetros para búsqueda por persona
  Name: string | null
  Identification: string | null
  
  // Control de UI
  SearchType: SearchType | null
  IsContributor: boolean | null
  IsOwner: boolean | null
}

// Configuración para nuqs con los parsers adecuados
export const propertySearchParams = {
  InitialFiscalYear: parseAsInteger.withDefault(new Date().getFullYear() - 1),
  FinalFiscalYear: parseAsInteger.withDefault(new Date().getFullYear()),
  SisCat: parseAsString,
  Siscat4: parseAsString,
  Ineter: parseAsString,
  Address: parseAsString,
  Name: parseAsString,
  Identification: parseAsString,
  StateId: parseAsInteger,
  NeighborhoodId: parseAsInteger,
  SearchType: parseAsStringLiteral(searchType),
  IsContributor: parseAsBoolean.withDefault(true),
  IsOwner: parseAsBoolean.withDefault(false),
}

// Función para mapear los parámetros de la UI a los del backend
export function mapToBackendParams(
  params: UISearchParams,
): SearchPropertiesParams | SearchByContribuyenteParams | SearchByPropietarioParams | SearchByContribuyenteOrPropietarioParams | NeighborhoodPropertiesParams {
  // Parámetros base (años fiscales)
  const baseParams: FiscalYearParams = {
    InitialFiscalYear: params.InitialFiscalYear,
    FinalFiscalYear: params.FinalFiscalYear,
  }

  // Determinar tipo de búsqueda basado en SearchType y los campos disponibles
  const type = getEndpointType(params);

  switch (type) {
    case "contribuyente":
      return {
        ...baseParams,
        Name: params.Name,
        Identification: params.Identification,
        StateId: params.StateId,
      } as SearchByContribuyenteParams;

    case "propietario":
      return {
        ...baseParams,
        Name: params.Name,
        Identification: params.Identification,
        StateId: params.StateId,
      } as SearchByPropietarioParams;

    case "propietario-contribuyente":
      return {
        ...baseParams,
        Name: params.Name,
        Identification: params.Identification,
        StateId: params.StateId,
      } as SearchByContribuyenteOrPropietarioParams;

    case "neighborhood":
      return {
        ...baseParams,
        NeighborhoodId: params.NeighborhoodId,
        StateId: params.StateId,
      } as NeighborhoodPropertiesParams;

    default:
      // Por defecto, tratamos como búsqueda exacta (properties)
      return {
        ...baseParams,
        SisCat: params.SisCat,
        Siscat4: params.Siscat4,
        Ineter: params.Ineter,
        Address: params.Address,
        StateId: params.StateId,
        NeighborhoodId: params.NeighborhoodId,
      } as SearchPropertiesParams;
  }
}

// Determinar el tipo de endpoint a usar basado en los parámetros
export function getEndpointType(params: UISearchParams): 'properties' | 'contribuyente' | 'propietario' | 'propietario-contribuyente' | 'neighborhood' {
  if (params.SearchType === "neighborhood") {
    return "neighborhood";
  }
  
  if (params.SearchType === "person" || isNotEmpty(params.Name) || isNotEmpty(params.Identification)) {
    if (params.IsContributor && params.IsOwner) {
      return "propietario-contribuyente";
    }
    if (params.IsContributor) {
      return "contribuyente";
    }
    if (params.IsOwner) {
      return "propietario";
    }
    // Por defecto, buscar en ambos
    return "propietario-contribuyente";
  }
  
  // Por defecto, búsqueda exacta
  return "properties";
}

// Helper para determinar si hay parámetros de búsqueda activos
export function hasActiveSearchParams(params: UISearchParams): boolean {
  return Object.entries(params).some(([key, value]) => {
    if (key === "SearchType" || key === "IsContributor" || key === "IsOwner") return false;
    return value !== null;
  });
}

// Obtener un label amigable para el tipo de búsqueda
export function getSearchTypeLabel(type: SearchType | null): string {
  switch (type) {
    case "exact":
      return "Búsqueda Exacta";
    case "person":
      return "Búsqueda por Contribuyente/Propietario";
    case "neighborhood":
      return "Búsqueda por Barrio";
    default:
      return "Búsqueda de Propiedades";
  }
}

export type PropertySearchParams = UISearchParams;

