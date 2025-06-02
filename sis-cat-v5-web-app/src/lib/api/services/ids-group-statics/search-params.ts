import { parseAsInteger, parseAsString, type inferParserType } from 'nuqs';

/**
 * Parámetros para consultas de grupo de propiedades por IDs
 */
export const idsGroupStaticsSearchParams = {
  IdProps: parseAsString.withDefault(""), // Lista de IDs separada por comas
  AnnoFiscal: parseAsInteger.withDefault(new Date().getFullYear()),
};

export type IdsGroupStaticsSearchParams = inferParserType<typeof idsGroupStaticsSearchParams>;
