import { createLazyFileRoute } from '@tanstack/react-router';
import { Grid, Typography, Box, Paper, Fade } from '@mui/material';
import { Suspense } from 'react';
import { useQueryStates } from 'nuqs';
import { Home, BarChart3 } from 'lucide-react';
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
    <Box sx={{ 
      p: { xs: 2, sm: 3 }, 
      height: '100%', 
      width: '100%',
      maxWidth: { xs: '100%', xl: 1400 },
      margin: '0 auto'
    }}>
      <Grid container spacing={3}>
        <Grid item xs={12}>
          <PropertyStaticsFilters />
        </Grid>
        
        <Grid item xs={12}>
          {allParamsAreNull ? (
            <Fade in={true} timeout={600}>
              <Paper 
                elevation={2}
                sx={{ 
                  p: 6, 
                  textAlign: 'center',
                  borderRadius: 3,
                  background: 'linear-gradient(135deg, rgba(255, 255, 255, 0.95) 0%, rgba(86, 179, 172, 0.05) 100%)',
                  backdropFilter: 'blur(10px)',
                  border: '1px solid',
                  borderColor: 'success.light',
                  minHeight: '300px',
                  display: 'flex',
                  flexDirection: 'column',
                  justifyContent: 'center',
                  alignItems: 'center'
                }}
              >
                <Home size={64} color="#4caf50" style={{ marginBottom: '24px' }} />
                <Typography variant="h5" color="text.secondary" gutterBottom>
                  Seleccione una propiedad para analizar
                </Typography>
                <Typography variant="body1" color="text.secondary" sx={{ maxWidth: 500 }}>
                  Navegue a la búsqueda de propiedades y use el botón "Estadísticas" 
                  para acceder al análisis histórico de una propiedad específica
                </Typography>
              </Paper>
            </Fade>
          ) : (
            <Fade in={true} timeout={600}>
              <Box>
                <PropertyStaticsTable searchParams={queryParams} />
              </Box>
            </Fade>
          )}
        </Grid>
      </Grid>
    </Box>
  );
}