import React, { FormEvent } from 'react';
import Grid from '@mui/material/Grid';
import TextField from '@mui/material/TextField';
import Button from '@mui/material/Button';
import { useQueryStates } from 'nuqs';
import { motion } from 'framer-motion';
import Paper from '@mui/material/Paper';
import Typography from '@mui/material/Typography';
import { propertyStaticsSearchParams, PropertyStaticsSearchParams } from '@/lib/api/services/statics/statics-search-params';

/**
 * Component for rendering property statics filters.
 * 
 * This component provides a form with various filters that can be applied to property statics.
 * It uses the `useQueryStates` hook to manage query state and updates the query state upon form submission.
 * 
 * @component
 * @example
 * return (
 *   <PropertyStaticsFilters />
 * )
 * 
 * @returns {JSX.Element} The rendered component.
 * 
 * @remarks
 * The form includes fields for SisCat, FinalFiscalYear, and AnalysisStartYear.
 * The SisCat and FinalFiscalYear fields are disabled and display the current query values.
 * The AnalysisStartYear field is editable and allows the user to input a new value.
 * 
 * @function
 * @name PropertyStaticsFilters
 */
const PropertyStaticsFilters = () => {
  const [query, setQuery] = useQueryStates(propertyStaticsSearchParams);

  const onSubmit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();

    const formData = new FormData(event.currentTarget);
    const newQuery: Partial<PropertyStaticsSearchParams> = {};

    for (const [key, value] of formData.entries()) {
        // eslint-disable-next-line @typescript-eslint/no-explicit-any
        (newQuery as any)[key] = value;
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
            <Grid item xs={4}>
              <TextField
                size="small"
                defaultValue={query.SisCat}
                disabled
                fullWidth
                label="SisCat"
                InputLabelProps={{
                  shrink: true,
                }}
              />
            </Grid>
            <Grid item xs={2}>
              <TextField
                size="small"
                defaultValue={query.FinalFiscalYear}
                disabled
                fullWidth
                label="Año Fiscal Propiedad"
                InputLabelProps={{
                  shrink: true,
                }}
              />
            </Grid>
            <Grid item xs={2}>
              <TextField
                size="small"
                name="AnalysisStartYear"
                defaultValue={query.InitialFiscalYear}
                fullWidth
                label="Analizar Desde"
                InputLabelProps={{
                  shrink: true,
                }}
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
};

export default PropertyStaticsFilters;