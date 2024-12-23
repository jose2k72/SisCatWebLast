import { isNotEmpty } from "./is-not-empty";
import { PropertySearchParams } from "./property-search-params";

export type PropertyQueryType = 'properties' | 'like-properties' | 'contribuyente' | 'propietario' | 'propietario-contribuyente';

interface QueryResult {
  type: PropertyQueryType;
  params: Partial<PropertySearchParams>;
}

export function getPropertyQueryType(searchParams: PropertySearchParams): QueryResult {
  if (isNotEmpty(searchParams.SisCat)) {
    if (!isNotEmpty(searchParams.BlockId)) {
      return {
        type: 'like-properties',
        params: {
          SisCat: searchParams.SisCat,
          Siscat4: searchParams.Siscat4,
          MP: searchParams.MP,
          NC: searchParams.NC,
          NAP: searchParams.NAP,
          InitialFiscalYear: searchParams.InitialFiscalYear,
          FinalFiscalYear: searchParams.FinalFiscalYear,
          NeighborhoodId: searchParams.NeighborhoodId,
        }
      };
    }
  } else {
    if (searchParams.Contrib === true && searchParams.Propiet === true) {
      return {
        type: 'propietario-contribuyente',
        params: {
          Name: searchParams.Name,
          ID: searchParams.ID,
          InitialFiscalYear: searchParams.InitialFiscalYear,
          FinalFiscalYear: searchParams.FinalFiscalYear,
          StateId: searchParams.StateId,
        }
      };
    }
    if (searchParams.Contrib === true) {
      return {
        type: 'contribuyente',
        params: {
          Name: searchParams.Name,
          ID: searchParams.ID,
          InitialFiscalYear: searchParams.InitialFiscalYear,
          FinalFiscalYear: searchParams.FinalFiscalYear,
          StateId: searchParams.StateId,
        }
      };
    }
    if (searchParams.Propiet === true) {
      return {
        type: 'propietario',
        params: {
          Name: searchParams.Name,
          ID: searchParams.ID,
          InitialFiscalYear: searchParams.InitialFiscalYear,
          FinalFiscalYear: searchParams.FinalFiscalYear,
          StateId: searchParams.StateId,
        }
      };
    }
  }
  return {
    type: 'properties',
    params: {
      InitialFiscalYear: searchParams.InitialFiscalYear,
      FinalFiscalYear: searchParams.FinalFiscalYear,
      NeighborhoodId: searchParams.NeighborhoodId,
      BlockId: searchParams.BlockId,
    }
  };
}