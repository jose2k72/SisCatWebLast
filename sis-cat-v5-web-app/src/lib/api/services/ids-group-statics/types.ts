export interface PropertyGroupQueryParams {
  IdProps: string; // Lista de IDs separados por coma
  AnnoFiscal?: number;
}

// Interfaces para estadísticas de grupo de propiedades
export interface GrupoGenerales {
  // No tiene nombre a diferencia de BarrioGenerales
  cantTotal?: number;
  superficieTotal?: number;
  superficiePredioPromedio?: number;
  superficiePredioMasPequenno?: number;
  superficiePredioMasGrande?: number;
  cantViviendas?: number;
  cantUnknown?: number;
  cantOtrosUsos?: number;
  cantJubilados?: number;
  cantCasaHabitacion?: number;
  cantExentos?: number;
}

export interface GrupoIBIInfo {
  valorTotalIBI?: number;
  valorTotalIBIPotencial?: number;
  valorTotalTerreno?: number;
  valorTotalEdificaciones?: number;
  valorTotalMaquinarias?: number;
}

export interface GrupoTerrenoInfo {
  // No tiene cbuPredominante ni cbuPredominanteCant
  cbuTerrenoBajo?: number;
  cbuTerrenoMedio?: number;
  cbuTerrenoAlto?: number;
  baldios?: number;
}

export interface GrupoEdificacionesInfo {
  cbuEdificioBajo?: number;
  cbuEdificioMedio?: number;
  cbuEdificioAlto?: number;
}

export interface GrupoDeudasInfo {
  cbuNoCalculado?: number;
  deudaTotal?: number;
  cantDeudores?: number;
  cantSolventes?: number;
}

// Tipos para propiedades en listas
export interface Property {
  id: number;
  codigoSisCat?: string;
  codigoSisCat_SCN4?: string;
  mpIneter?: string;
  ncIneter?: string;
  annoFiscal?: number;
  estado?: string;
  nombreContribuyente?: string;
  // Campos adicionales para deudores/solventes
  deuda?: number;
  ibi?: number;
}