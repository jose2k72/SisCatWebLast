export interface NeighborhoodSummaryQueryParams {
  idProps?: string;
  annoFiscal: number;
  idBarrio?: number;
}

// Interfaces para estadísticas de barrio
export interface BarrioGenerales {
  nombre?: string;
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

export interface BarrioIBIInfo {
  valorTotalIBI?: number;
  valorTotalIBIPotencial?: number;
  valorTotalTerreno?: number;
  valorTotalEdificaciones?: number;
  valorTotalMaquinarias?: number;
}

export interface BarrioTerrenoInfo {
  cbuPredominante?: number;
  cbuPredominanteCant?: number;
  cbuTerrenoBajo?: number;
  cbuTerrenoMedio?: number;
  cbuTerrenoAlto?: number;
  baldios?: number;
}

export interface BarrioEdificaciones1Info {
  cbuEdifPredominante?: number;
  cbuEdifPredominanteCant?: number;
}

export interface BarrioEdificaciones2Info {
  cbuEdificioBajo?: number;
}

export interface BarrioEdificaciones3Info {
  cbuEdificioMedio?: number;
}

export interface BarrioEdificaciones4Info {
  cbuEdificioAlto?: number;
}

export interface BarrioDeudasInfo {
  cbuNoCalculado?: number;
  deudaTotal?: number;
  cantDeudores?: number;
  cantSolventes?: number;
}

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