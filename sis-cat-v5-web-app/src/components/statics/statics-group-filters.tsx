/* eslint-disable @typescript-eslint/no-explicit-any */
import { FormEvent, useState } from 'react';
import { 
  Grid, TextField, Button, Paper, Typography, Box, Chip, Stack, 
  useTheme, useMediaQuery 
} from '@mui/material';
import { useQueryStates } from 'nuqs';
import { motion } from 'framer-motion';
import { BarChart3, Calendar, MapPin, TrendingUp } from 'lucide-react';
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
  
  const theme = useTheme();
  const isMobile = useMediaQuery(theme.breakpoints.down('md'));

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
    <Paper 
      elevation={3}
      sx={{ 
        borderRadius: 3, 
        overflow: 'hidden',
        background: 'linear-gradient(135deg, rgb(6, 32, 96) 0%, rgb(86, 179, 172) 100%)',
        color: 'white',
        mb: 3
      }}
    >
      {/* Header */}
      <Box sx={{ p: 3, pb: 2 }}>
        <Stack direction="row" spacing={2} alignItems="center" sx={{ mb: 1 }}>
          <BarChart3 size={28} />
          <Typography variant="h5" fontWeight="bold">
            Estadísticas Grupales
          </Typography>
          <Chip 
            label="Análisis" 
            size="small" 
            sx={{ 
              bgcolor: 'rgba(255,255,255,0.2)', 
              color: 'white',
              fontWeight: 'bold'
            }} 
          />
        </Stack>
        <Typography variant="body1" sx={{ opacity: 0.9 }}>
          Configure los filtros para generar estadísticas comparativas por grupos
        </Typography>
      </Box>

      {/* Form */}
      <Paper 
        component={motion.form}
        onSubmit={onSubmit}
        initial={{ y: 20, opacity: 0 }}
        animate={{ y: 0, opacity: 1 }}
        transition={{ delay: 0.2, duration: 0.5 }}
        sx={{ 
          p: 3, 
          m: 3, 
          borderRadius: 2,
          background: 'rgba(255,255,255,0.95)',
          backdropFilter: 'blur(10px)'
        }}
      >
        <Grid container spacing={3}>
          {/* Años Fiscales */}
          <Grid item xs={12}>
            <Stack direction="row" spacing={1} alignItems="center" sx={{ mb: 2 }}>
              <Calendar size={20} color="#1976d2" />
              <Typography variant="subtitle1" fontWeight="bold" color="primary.main">
                Período de Análisis
              </Typography>
            </Stack>
          </Grid>
          
          <Grid item xs={12} sm={6} md={3}>
            <TextField
              name="InitialFiscalYear"
              size="small"
              label="Año Inicial"
              defaultValue={query.InitialFiscalYear}
              fullWidth
              variant="outlined"
              InputLabelProps={{ shrink: true }}
              sx={{
                '& .MuiOutlinedInput-root': {
                  borderRadius: 2,
                }
              }}
            />
          </Grid>
          
          <Grid item xs={12} sm={6} md={3}>
            <TextField
              size="small"
              label="Año Final"
              name="FinalFiscalYear"
              defaultValue={query.FinalFiscalYear}
              fullWidth
              variant="outlined"
              InputLabelProps={{ shrink: true }}
              sx={{
                '& .MuiOutlinedInput-root': {
                  borderRadius: 2,
                }
              }}
            />
          </Grid>

          {/* Filtros Adicionales */}
          <Grid item xs={12}>
            <Stack direction="row" spacing={1} alignItems="center" sx={{ mb: 2, mt: 2 }}>
              <MapPin size={20} color="#1976d2" />
              <Typography variant="subtitle1" fontWeight="bold" color="primary.main">
                Filtros Estado y Barrio
              </Typography>
            </Stack>
          </Grid>
          
          <Grid item xs={12} sm={6} md={3}>
            <CustomAutocomplete
              label="Estado de la Propiedad"
              id="StateId"
              options={uniqueStates.map((item) => ({ id: item.id, label: item.descripcion }))}
              loading={loadingStates}
              value={stateValue}
              onChange={setStateValue}
            />
          </Grid>
          
          <Grid item xs={12} sm={6} md={3}>
            <CustomAutocomplete
              label="Barrio"
              id="NeighborhoodId"
              options={uniqueNeighborhoods.map((item) => ({ id: item.id, label: item.nombre }))}
              loading={loadingNeighborhoods}
              value={neighborhoodValue}
              onChange={setNeighborhoodValue}
            />
          </Grid>

          {/* Botón de búsqueda */}
          <Grid item xs={12}>
            <Box sx={{ display: 'flex', justifyContent: 'flex-end', pt: 2 }}>
              <Button 
                type="submit" 
                variant="contained"
                size="large"
                startIcon={<TrendingUp size={20} />}
                sx={{
                  px: 4,
                  py: 1.5,
                  borderRadius: 2,
                  background: 'linear-gradient(135deg, rgb(6, 32, 96) 0%, rgb(4, 22, 66) 100%)',
                  color: 'white',
                  fontWeight: 'bold',
                  textShadow: '1px 1px 2px rgba(0, 0, 0, 0.3)',
                  boxShadow: '0 4px 15px rgba(6, 32, 96, 0.3)',
                  '&:hover': {
                    background: 'linear-gradient(135deg, rgb(46, 60, 71) 0%, rgba(255, 255, 255, 0.2) 100%)',
                    color: 'white',
                    boxShadow: '0 6px 20px rgba(6, 32, 96, 0.4)',
                    transform: 'translateY(-2px)',
                  }
                }}
              >
                Generar Estadísticas
              </Button>
            </Box>
          </Grid>
        </Grid>
      </Paper>
    </Paper>
  );
}