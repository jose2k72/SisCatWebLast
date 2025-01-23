import MapSearchTable from '@/components/property/map-search-table';
import Grid from '@mui/material/Grid';
import { createLazyFileRoute } from '@tanstack/react-router'

export const Route = createLazyFileRoute('/_privates/map-search')({
  component: RouteComponent,
})

function RouteComponent() {
  return (
    <Grid container sx={{ height: '100vh' }}>
      <Grid item xs={12}>
        <MapSearchTable />
      </Grid>
    </Grid>
  );
}
