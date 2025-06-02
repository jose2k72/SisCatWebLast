import { 
  BarrioGenerales, 
  BarrioIBIInfo, 
  BarrioDeudasInfo, 
  BarrioTerrenoInfo,
  BarrioEdificaciones1Info,
  BarrioEdificaciones2Info, 
  BarrioEdificaciones3Info,
  BarrioEdificaciones4Info,
  Property
} from '@/lib/api/services/shared/types';
import { BarrioEdificacionesInfo } from '@/lib/api/services/ids-group-statics/types';

// Common interface for both neighborhood and group statistics
export interface StatisticsData {
  generalesData?: {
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
  };
  ibiData?: {
    valorTotalIBI?: number;
    valorTotalIBIPotencial?: number;
    valorTotalTerreno?: number;
    valorTotalEdificaciones?: number;
    valorTotalMaquinarias?: number;
  };
  deudasData?: {
    deudaTotal?: number;
    cantDeudores?: number;
    cantSolventes?: number;
  };
  terrenoData?: {
    cbuPredominante?: number;
    cbuPredominanteCant?: number;
    cbuTerrenoBajo?: number;
    cbuTerrenoMedio?: number;
    cbuTerrenoAlto?: number;
    baldios?: number;
  };
  edificacionesData?: {
    cbuEdifPredominante?: number;
    cbuEdifPredominanteCant?: number;
    cbuEdificioBajo?: number;
    cbuEdificioMedio?: number;
    cbuEdificioAlto?: number;
  };
}

// Adapter for neighborhood data
export function adaptNeighborhoodData(
  generalesData?: BarrioGenerales,
  ibiData?: BarrioIBIInfo,
  deudasData?: BarrioDeudasInfo,
  terrenoData?: BarrioTerrenoInfo,
  edificaciones1Data?: BarrioEdificaciones1Info,
  edificaciones2Data?: BarrioEdificaciones2Info,
  edificaciones3Data?: BarrioEdificaciones3Info,
  edificaciones4Data?: BarrioEdificaciones4Info
): StatisticsData {
  return {
    generalesData,
    ibiData,
    deudasData,
    terrenoData,
    edificacionesData: edificaciones1Data && edificaciones2Data && edificaciones3Data && edificaciones4Data ? {
      cbuEdifPredominante: edificaciones1Data.cbuEdifPredominante,
      cbuEdifPredominanteCant: edificaciones1Data.cbuEdifPredominanteCant,
      cbuEdificioBajo: edificaciones2Data.cbuEdificioBajo,
      cbuEdificioMedio: edificaciones3Data.cbuEdificioMedio,
      cbuEdificioAlto: edificaciones4Data.cbuEdificioAlto,
    } : undefined
  };
}

// Adapter for IDs group data
export function adaptIdsGroupData(
  generalesData?: BarrioGenerales,
  ibiData?: BarrioIBIInfo,
  deudasData?: BarrioDeudasInfo,
  terrenoData?: BarrioTerrenoInfo,
  edificacionesData?: BarrioEdificacionesInfo
): StatisticsData {
  return {
    generalesData,
    ibiData,
    deudasData,
    terrenoData,
    edificacionesData: edificacionesData ? {
      cbuEdifPredominante: edificacionesData.cbuEdifPredominante,
      cbuEdifPredominanteCant: edificacionesData.cbuEdifPredominanteCant,
      cbuEdificioBajo: edificacionesData.cbuEdificioBajo,
      cbuEdificioMedio: edificacionesData.cbuEdificioMedio,
      cbuEdificioAlto: edificacionesData.cbuEdificioAlto,
    } : undefined
  };
}
