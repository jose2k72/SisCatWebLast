import React from 'react';
import { IdsGroupStaticsSearchParams } from '@/lib/api/services/ids-group-statics/search-params';
import { 
  usePropertyGroupGeneralDataQueries,
  useGrupoDeudores,
  useGrupoSolventes,
  useGrupoPropsAltoValor
} from '@/lib/api/services/ids-group-statics/queries';
import StatisticsDialogBase from '../base/StatisticsDialogBase';
import GeneralesTab from '../tabs/GeneralesTab';
import DeudoresTab from '../tabs/DeudoresTab';
import SolventesTab from '../tabs/SolventesTab';
import AltoValorTab from '../tabs/AltoValorTab';
import { adaptIdsGroupData } from '../adapters/dataAdapters';
import { 
  BarrioGenerales, 
  BarrioIBIInfo, 
  BarrioDeudasInfo, 
  BarrioTerrenoInfo 
} from '@/lib/api/services/shared/types';
import { BarrioEdificacionesInfo } from '@/lib/api/services/ids-group-statics/types';

interface IdsGroupResumeDialogProps {
  open: boolean;
  onClose: () => void;
  params: IdsGroupStaticsSearchParams;
  title?: string;
}

export default function IdsGroupResumeDialog({ 
  open, 
  onClose, 
  params, 
  title = "Grupo de Propiedades"
}: IdsGroupResumeDialogProps) {
  // Fetch data using existing hooks
  const queries = usePropertyGroupGeneralDataQueries(params);
  const { data: deudoresData, isLoading: loadingDeudores, isError: errorDeudores } = useGrupoDeudores(params);
  const { data: solventesData, isLoading: loadingSolventes, isError: errorSolventes } = useGrupoSolventes(params);
  const { data: altoValorData, isLoading: loadingAltoValor, isError: errorAltoValor } = useGrupoPropsAltoValor(params);
  
  // Check loading and error states for general data
  const isGeneralDataLoading = queries.some(query => query.isLoading);
  const isGeneralDataError = queries.some(query => query.isError);
  
  // Cast data to their respective types
  const generalesData = queries[0].data as BarrioGenerales[];
  const ibiData = queries[1].data as BarrioIBIInfo[];
  const deudasData = queries[2].data as BarrioDeudasInfo[];
  const terrenoData = queries[3].data as BarrioTerrenoInfo[];
  const edificacionesData = queries[4].data as BarrioEdificacionesInfo[];

  // Get first item from each array
  const generalesItem = generalesData?.[0];
  const ibiItem = ibiData?.[0];
  const deudasItem = deudasData?.[0];
  const terrenoItem = terrenoData?.[0];
  const edificacionesItem = edificacionesData?.[0];
  
  // Adapt data for our common format
  const adaptedData = adaptIdsGroupData(
    generalesItem,
    ibiItem,
    deudasItem,
    terrenoItem,
    edificacionesItem
  );

  // Count properties if available
  const propertyCount = params.IdProps?.split(',').length || 0;
  const subtitle = `${propertyCount} propiedades seleccionadas - Año Fiscal ${params.AnnoFiscal}`;

  return (
    <StatisticsDialogBase
      open={open}
      onClose={onClose}
      title={`Resumen Estadístico: ${title}`}
      subtitle={subtitle}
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
