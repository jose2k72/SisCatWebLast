import { createLazyFileRoute } from '@tanstack/react-router';
import Grid from '@mui/material/Grid';
import Divider from '@mui/material/Divider';
import Typography from '@mui/material/Typography';
import { Suspense } from 'react';
import { useQueryStates } from 'nuqs';
import { propertyStaticsSearchParams } from '@/lib/api/services/statics/statics-search-params';
import PropertyStaticsFilters from '@/components/statics/property-statics-filters';
import { PropertyStaticsTable } from '@/components/statics/property-statics-table';

export const Route = createLazyFileRoute('/_privates/statics-property')({
  component: RouteComponent,
});

function RouteComponent() {
  const [queryParams] = useQueryStates(propertyStaticsSearchParams);

  const allParamsAreNull = Object.values(queryParams).every((value) => value === null);

  return (
    <Grid item xs={12} container spacing={3}>
      <Grid item xs={12}>
        <PropertyStaticsFilters />
      </Grid>
      <Grid item xs={12}>
        <Divider />
      </Grid>
      <Grid item xs={12}>
        {allParamsAreNull ? (
          <Typography variant="h6" component="div">
            Por favor haga una consulta para buscar resultados
          </Typography>
        ) : (
          <PropertyStaticsTable searchParams={queryParams} />
        )}
      </Grid>
    </Grid>
  );
}