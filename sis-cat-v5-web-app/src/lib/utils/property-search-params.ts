import { parseAsString, parseAsInteger, createSerializer, type inferParserType, parseAsBoolean } from 'nuqs';

export const propertySearchParams = {
    InitialFiscalYear: parseAsInteger,
    FinalFiscalYear: parseAsInteger,
    BlockId: parseAsInteger,
    StateId: parseAsInteger,
    NeighborhoodId: parseAsInteger,
    SisCat: parseAsString,
    Siscat4: parseAsString,
    NC: parseAsString,
    MP: parseAsString,
    NAP: parseAsString,
    Name: parseAsString,
    ID: parseAsString,
    Contrib: parseAsBoolean,
    Propiet: parseAsBoolean,
  };

  // Create a serializer function by passing the description of the search params to accept
export const serialize = createSerializer(propertySearchParams)

export type PropertySearchParams = inferParserType<typeof propertySearchParams>;

export type SearchPropertiesParams = Omit<PropertySearchParams, 'SisCat' | 'SCN4' | 'NC' | 'MP' | 'NAP' | 'Contribuyente' | 'ID' | 'Contrib' | 'Propiet'>;

export type LikeSearchPropertiesParams = Omit<PropertySearchParams, 'blocks' | 'states' | 'Contribuyente' | 'ID' | 'Contrib' | 'Propiet'>;

export type SearchByContribuyenteParams = Omit<PropertySearchParams, 'blocks' | 'states' | 'neighborhood' | 'SisCat' | 'SCN4' | 'NC' | 'MP' | 'NAP' | 'Contrib' | 'Propiet'>;

export type SearchByPropietarioParams = Omit<PropertySearchParams, 'blocks' | 'states' | 'neighborhood' | 'SisCat' | 'SCN4' | 'NC' | 'MP' | 'NAP' | 'Contrib' | 'Propiet'>;

export type SearchByContribuyenteOrPropietarioParams = Omit<PropertySearchParams, 'blocks' | 'states' | 'neighborhood' | 'SisCat' | 'SCN4' | 'NC' | 'MP' | 'NAP'>;