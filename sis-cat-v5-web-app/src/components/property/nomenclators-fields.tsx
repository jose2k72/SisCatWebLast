import { useNomenclatorStates, useNomenclatorNeighborhoods, useNomenclatorBlocks } from '../../lib/api/services/nomenclator-service/queries';
import Grid from '@mui/material/Grid';
import { CustomAutocomplete } from '../custom-autocomplete';
import { useState } from 'react';
import { useQueryStates } from 'nuqs';
import { propertySearchParams } from '../../lib/utils/property-search-params';
import { uniqueBy } from 'remeda';

export function NomenclatorsFields() {
  const [query] = useQueryStates(propertySearchParams);
  const [stateValue, setStateValue] = useState<number | null>(query.StateId);
  const [neighborhoodValue, setNeighborhoodValue] = useState<number | null>(query.NeighborhoodId);
  const [blockValue, setBlockValue] = useState<number | null>(query.BlockId);

  const { data: states, isLoading: loadingStates } = useNomenclatorStates();
  const { data: neighborhoods, isLoading: loadingNeighborhoods } = useNomenclatorNeighborhoods();
  const { data: blocks, isLoading: loadingBlocks } = useNomenclatorBlocks();

  const uniqueStates = uniqueBy(states || [], item => item.id);
  const uniqueNeighborhoods = uniqueBy(neighborhoods || [], item => item.id);
  const uniqueBlocks = uniqueBy(blocks || [], item => item.id);

  return (
    <Grid item container spacing={2}>
      <Grid item xs={12}>
        <CustomAutocomplete
          label="Estado"
          id="StateId"
          options={uniqueStates.map((item) => ({ id: item.id, label: item.descripcion }))}
          loading={loadingStates}
          value={stateValue}
          onChange={setStateValue}
        />
      </Grid>
      <Grid item xs={12}>
        <CustomAutocomplete
          label="Barrio"
          id="NeighborhoodId"
          options={uniqueNeighborhoods.map((item) => ({ id: item.id, label: item.nombre }))}
          loading={loadingNeighborhoods}
          value={neighborhoodValue}
          onChange={setNeighborhoodValue}
        />
      </Grid>
      <Grid item xs={12}>
        <CustomAutocomplete
          label="Manzana"
          id="BlockId"
          options={uniqueBlocks.map((item) => ({ id: item.id, label: item.codigoSisCat }))}
          loading={loadingBlocks}
          value={blockValue}
          onChange={setBlockValue}
        />
      </Grid>
    </Grid>
  );
}