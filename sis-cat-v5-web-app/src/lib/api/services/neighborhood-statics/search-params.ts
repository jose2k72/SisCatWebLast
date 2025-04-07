import { parseAsInteger, parseAsString, type inferParserType } from 'nuqs';

export const neighborhoodStaticsSearchParams = {
  IdBarrio: parseAsInteger,
  AnnoFiscal: parseAsInteger.withDefault(new Date().getFullYear()),
};

export type NeighborhoodStaticsSearchParams = inferParserType<typeof neighborhoodStaticsSearchParams>;