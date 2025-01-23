import { createLazyFileRoute } from '@tanstack/react-router'
import Grid from '@mui/material/Grid'
import Divider from '@mui/material/Divider'
import Typography from '@mui/material/Typography'
import { Suspense } from 'react'
import { useQueryStates } from 'nuqs'
import { staticsGroupSearchParams } from '@/lib/api/services/statics/statics-search-params'
import { GroupStaticsTable } from '@/components/statics/statics-group-tables'
import StaticsGroupFilters from '@/components/statics/statics-group-filters'

export const Route = createLazyFileRoute('/_privates/group-statics')({
  component: RouteComponent,
})

function RouteComponent() {
  const [queryParams] = useQueryStates(staticsGroupSearchParams)
  
  const allParamsAreNull = Object.values(queryParams).every((value) => value === null);
  return (
    <Grid item xs={12} container spacing={3}>
      <Grid item xs={12}>
        <Suspense fallback="Cargando...">
          <StaticsGroupFilters />
        </Suspense>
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
          <GroupStaticsTable />
        )}
      </Grid>
    </Grid>
  )
}
