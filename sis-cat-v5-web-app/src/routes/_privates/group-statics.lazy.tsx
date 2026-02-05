import { createLazyFileRoute } from '@tanstack/react-router'
import { Grid, Typography, Box, Paper, Fade } from '@mui/material'
import { Suspense } from 'react'
import { useQueryStates } from 'nuqs'
import { TrendingUp, BarChart3 } from 'lucide-react'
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
    <Box sx={{ 
      p: { xs: 2, sm: 3 }, 
      height: '100%', 
      width: '100%',
      maxWidth: { xs: '100%', xl: 1400 },
      margin: '0 auto'
    }}>
      <Grid container spacing={3}>
        <Grid item xs={12}>
          <Suspense fallback="Cargando...">
            <StaticsGroupFilters />
          </Suspense>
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
                  background: 'linear-gradient(135deg, rgba(255, 255, 255, 0.95) 0%, rgba(107, 224, 215, 0.05) 100%)',
                  backdropFilter: 'blur(10px)',
                  border: '1px solid',
                  borderColor: 'divider',
                  minHeight: '300px',
                  display: 'flex',
                  flexDirection: 'column',
                  justifyContent: 'center',
                  alignItems: 'center'
                }}
              >
                <TrendingUp size={64} color="#ccc" style={{ marginBottom: '24px' }} />
                <Typography variant="h5" color="text.secondary" gutterBottom>
                  Configure los filtros para generar estadísticas
                </Typography>
                <Typography variant="body1" color="text.secondary" sx={{ maxWidth: 500 }}>
                  Seleccione el período de análisis y los filtros geográficos para generar 
                  estadísticas comparativas por grupos de propiedades
                </Typography>
              </Paper>
            </Fade>
          ) : (
            <Fade in={true} timeout={600}>
              <Box>
                <GroupStaticsTable />
              </Box>
            </Fade>
          )}
        </Grid>
      </Grid>
    </Box>
  )
}
