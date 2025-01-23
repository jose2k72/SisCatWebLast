import { parseAsInteger, parseAsString, type inferParserType } from 'nuqs';

export const staticsGroupSearchParams = {
  InitialFiscalYear: parseAsInteger,
  FinalFiscalYear: parseAsInteger,
  BlockId: parseAsInteger,
  StateId: parseAsInteger,
  NeighborhoodId: parseAsInteger,
};

export type StaticsGroupSearchParams = inferParserType<typeof staticsGroupSearchParams>;

export const propertyStaticsSearchParams = {
  InitialFiscalYear: parseAsInteger,
  FinalFiscalYear: parseAsInteger,
  SisCat: parseAsString,
};


export type PropertyStaticsSearchParams = inferParserType<typeof propertyStaticsSearchParams>;