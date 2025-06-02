import React from 'react';
import { NeighborhoodStaticsSearchParams } from '@/lib/api/services/neighborhood-statics/search-params';
import { 
  useNeighborhoodGeneralDataQueries, 
  useBarrioDeudores, 
  useBarrioSolventes, 
  useBarrioPropsAltoValor 
} from '@/lib/api/services/neighborhood-statics/queries';
import StatisticsDialogBase from '../base/StatisticsDialogBase';
import GeneralesTab from '../tabs/GeneralesTab';
import DeudoresTab from '../tabs/DeudoresTab';
import SolventesTab from '../tabs/SolventesTab';
import AltoValorTab from '../tabs/AltoValorTab';
import { adaptNeighborhoodData } from '../adapters/dataAdapters';
import { 
  BarrioGenerales, 
  BarrioIBIInfo, 
  BarrioDeudasInfo, 
  BarrioTerrenoInfo, 
  BarrioEdificaciones1Info,
  BarrioEdificaciones2Info, 
  BarrioEdificaciones3Info,
  BarrioEdificaciones4Info 
} from '@/lib/api/services/shared/types';

interface NeighborhoodResumeDialogProps {
  open: boolean;
  onClose: () => void;
  params: NeighborhoodStaticsSearchParams;
  neighborhoodName: string;
}

export default function NeighborhoodResumeDialog({ 
  open, 
  onClose, 
  params, 
  neighborhoodName 
}: NeighborhoodResumeDialogProps) {
  // Fetch data using existing hooks
  const queries = useNeighborhoodGeneralDataQueries(params);
  const { data: deudoresData, isLoading: loadingDeudores, isError: errorDeudores } = useBarrioDeudores(params);
  const { data: solventesData, isLoading: loadingSolventes, isError: errorSolventes } = useBarrioSolventes(params);
  const { data: altoValorData, isLoading: loadingAltoValor, isError: errorAltoValor } = useBarrioPropsAltoValor(params);
  
  // Check loading and error states for general data
  const isGeneralDataLoading = queries.some(query => query.isLoading);
  const isGeneralDataError = queries.some(query => query.isError);
  
  // Cast data to their respective types
  const generalesData = (queries[0].data as BarrioGenerales[] | undefined)?.[0];
  const ibiData = (queries[1].data as BarrioIBIInfo[] | undefined)?.[0];
  const deudasData = (queries[2].data as BarrioDeudasInfo[] | undefined)?.[0];
  const terrenoData = (queries[3].data as BarrioTerrenoInfo[] | undefined)?.[0];
  const edificaciones1Data = (queries[4].data as BarrioEdificaciones1Info[] | undefined)?.[0];
  const edificaciones2Data = (queries[5].data as BarrioEdificaciones2Info[] | undefined)?.[0];
  const edificaciones3Data = (queries[6].data as BarrioEdificaciones3Info[] | undefined)?.[0];
  const edificaciones4Data = (queries[7].data as BarrioEdificaciones4Info[] | undefined)?.[0];
  
  // Adapt data for our common format
  const adaptedData = adaptNeighborhoodData(
    generalesData,
    ibiData,
    deudasData,
    terrenoData,
    edificaciones1Data,
    edificaciones2Data,
    edificaciones3Data,
    edificaciones4Data
  );

  return (
    <StatisticsDialogBase
      open={open}
      onClose={onClose}
      title="Resumen Estadístico de Barrio"
      subtitle={`Barrio ${neighborhoodName} - Año Fiscal ${params.AnnoFiscal}`}
      generalTabContent={
        <GeneralesTab 
          isLoading={isGeneralDataLoading} 
          isError={isGeneralDataError} 
          data={adaptedData}
        />
      }
      deudoresTabContent={
        <DeudoresTab 
          isLoading={loadingDeudores} 
          isError={errorDeudores} 
          data={deudoresData}
        />
      }
      solventesTabContent={
        <SolventesTab 
          isLoading={loadingSolventes} 
          isError={errorSolventes} 
          data={solventesData}
        />
      }
      altoValorTabContent={
        <AltoValorTab 
          isLoading={loadingAltoValor} 
          isError={errorAltoValor} 
          data={altoValorData}
        />
      }
    />
  );
}
