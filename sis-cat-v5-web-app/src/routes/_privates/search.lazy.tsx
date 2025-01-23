import { createLazyFileRoute } from '@tanstack/react-router'
import { useQueryStates } from 'nuqs'
import { Box, Grid, Paper, Typography } from '@mui/material'
import { motion } from 'framer-motion'
import { DrawerFilters } from '../../components/property/drawer-filters'
import PropertiesTable from '../../components/property/properties-table'
import {
  PropertySearchParams,
  propertySearchParams,
} from '../../lib/utils/property-search-params'
import SearchIcon from '@mui/icons-material/Search'

export const Route = createLazyFileRoute('/_privates/search')({
  component: RouteComponent,
})

function RouteComponent() {
  const [propertyParams] = useQueryStates(propertySearchParams)

  const hasSearchParams = Object.keys(propertyParams).some(
    (key) => propertyParams[key as keyof PropertySearchParams] !== null,
  )

  return (
    <Box component="main">
      <Paper elevation={3} sx={{ p: 2, mb: 3, borderRadius: 3 }}>
        <Grid container spacing={2}>
          <Grid item xs={12}>
            {!hasSearchParams ? (
              <Box
                component={motion.div}
                initial={{ y: 20, opacity: 0 }}
                animate={{ y: 0, opacity: 1 }}
                transition={{ delay: 0.2, duration: 0.5 }}
                sx={{
                  textAlign: 'center',
                  py: 8,
                  display: 'flex',
                  flexDirection: 'column',
                  alignItems: 'center',
                }}
              >
                <SearchIcon
                  sx={{ fontSize: 60, color: 'primary.main', mb: 2 }}
                />
                <Typography variant="h5" gutterBottom>
                  Bienvenido al Sistema de Búsqueda de Propiedades
                </Typography>
                <Typography variant="body1" color="text.secondary" paragraph>
                  Utilice los filtros para iniciar una búsqueda de propiedades.
                </Typography>
                <DrawerFilters />
              </Box>
            ) : (
              <PropertiesTable />
            )}
          </Grid>
        </Grid>
      </Paper>
    </Box>
  )
}
