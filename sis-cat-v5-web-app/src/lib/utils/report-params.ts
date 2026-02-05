import { parseAsInteger, parseAsString, parseAsStringLiteral} from "nuqs";

export const reportNames = [
  'rptNotificacion_IBI',
  'rptNotificacion_Dos_Años',
  'rptNotificacion_IBI_Multiples_Años',
  'rptCBU_TRERRENO_EDIFICIO_POR_PROPIEDAD',
  'rptInmueble_6_Años',
  'rptMora_Deudas_Por_Propiedad',
  'rptPropiedad',
  'rptPropiedades',
  'rptConsolidado_Barrio',
  'rptPredioIndemnizacion',
  'rptConsolidadoManzana',
  'rptMaquinarias',
  'rptEdificaciones',
] as const;

// Optional: extract the type from them
export type ReportType = (typeof reportNames)[number];


export const reportParams = {
  rptName: parseAsStringLiteral(reportNames),
  siscatcode: parseAsString,
  annoFiscal: parseAsInteger,
}