/**
 * Parámetros para consultas de grupo de propiedades por IDs
 */
export interface IdsGroupStaticsSearchParams {
  IdProps: number[]; // Array de IDs de propiedades
  AnnoFiscal: number; // Año fiscal
}

export const createIdsGroupStaticsSearchParams = (
  idProps: number[], 
  annoFiscal: number = new Date().getFullYear()
): IdsGroupStaticsSearchParams => ({
  IdProps: idProps,
  AnnoFiscal: annoFiscal,
});
