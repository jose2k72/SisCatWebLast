/* eslint-disable @typescript-eslint/no-explicit-any */
import { FormEvent, useState } from 'react';
import Grid from '@mui/material/Grid';
import TextField from '@mui/material/TextField';
import Button from '@mui/material/Button';
import { useQueryStates } from 'nuqs';
import { motion } from 'framer-motion';
import Paper from '@mui/material/Paper';
import Typography  from '@mui/material/Typography';
import { isNotEmpty } from '@/lib/utils/is-not-empty';
import { CustomAutocomplete } from '@/components/custom-autocomplete';
import { staticsGroupSearchParams, StaticsGroupSearchParams } from '@/lib/api/services/statics/statics-search-params';
import { useNomenclatorStates, useNomenclatorNeighborhoods } from '@/lib/api/services/nomenclator-service/queries';
import { uniqueBy } from 'remeda';


/**
 * A React functional component that renders a form with various filters for querying static groups.
 * 
 * @remarks
 * This component uses several hooks and custom components:
 * - `useQueryStates` to manage query state.
 * - `useState` to manage local state for state and neighborhood values.
 * - `useNomenclatorStates` and `useNomenclatorNeighborhoods` to fetch state and neighborhood data.
 * - `uniqueBy` to filter unique states and neighborhoods.
 * 
 * The form includes fields for initial and final fiscal years, state, and neighborhood.
 * On form submission, it prevents the default form submission behavior, collects form data, and updates the query state.
 * 
 * @returns The rendered form component.
 */
export default function StaticsGroupFilters() {
  const [query, setQuery] = useQueryStates(staticsGroupSearchParams);
  const [stateValue, setStateValue] = useState<number | null>(query.StateId);
  const [neighborhoodValue, setNeighborhoodValue] = useState<number | null>(query.NeighborhoodId);

  const { data: states, isLoading: loadingStates } = useNomenclatorStates();
  const { data: neighborhoods, isLoading: loadingNeighborhoods } = useNomenclatorNeighborhoods();

  const uniqueStates = uniqueBy(states || [], item => item.id);
  const uniqueNeighborhoods = uniqueBy(neighborhoods || [], item => item.id);

  const onSubmit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();

    const formData = new FormData(event.currentTarget);
    const newQuery: Partial<StaticsGroupSearchParams> = {};

    for (const [key, value] of formData.entries()) {
      if (isNotEmpty(value as string)) {
        (newQuery as any)[key] = value;
      } else {
        (newQuery as any)[key] = null;
      }
    }

    setQuery(newQuery);
  };

  return (
    <form onSubmit={onSubmit}>
      <Grid item container spacing={2} alignItems='center' justifyContent='center'>
        <Paper
          component={motion.div}
          elevation={3}
          initial={{ y: 50, opacity: 0 }}
          animate={{ y: 0, opacity: 1 }}
          transition={{ delay: 0.2, duration: 0.5 }}
          sx={{
            maxWidth: 950,
            width: '100%',
            padding: 1,
          }}
        >
          <Grid item container spacing={2}>
            <Grid item xs={12}>
              <Typography variant="h6" gutterBottom>
                Filtros Aplicados:
              </Typography>
            </Grid>
            <Grid item xs={2}>
              <TextField
                name="InitialFiscalYear"
                size="small"
                label="Año inicial"
                defaultValue={query.InitialFiscalYear}
                InputLabelProps={{
                  shrink: true,
                }}
              />
            </Grid>
            <Grid item xs={2}>
              <TextField
                size="small"
                label="Año Final"
                name="FinalFiscalYear"
                defaultValue={query.FinalFiscalYear}
                InputLabelProps={{
                  shrink: true,
                }}
              />
            </Grid>
            <Grid item xs={2}>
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
            <Grid item xs={2} alignSelf="center">
              <Button type="submit" variant="contained">
                Buscar
              </Button>
            </Grid>
          </Grid>
        </Paper>
      </Grid>
    </form>
  );
}