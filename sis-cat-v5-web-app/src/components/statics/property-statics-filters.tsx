import React, { FormEvent } from 'react';
import { 
  Grid, TextField, Button, Paper, Typography, Box, Chip, Stack 
} from '@mui/material';
import { useQueryStates } from 'nuqs';
import { motion } from 'framer-motion';
import { Home, Calendar, BarChart3, TrendingUp } from 'lucide-react';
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
          <Home size={28} />
          <Typography variant="h5" fontWeight="bold">
            Estadísticas de Propiedad Individual
          </Typography>
          <Chip 
            label="Histórico" 
            size="small" 
            sx={{ 
              bgcolor: 'rgba(255,255,255,0.2)', 
              color: 'white',
              fontWeight: 'bold'
            }} 
          />
        </Stack>
        <Typography variant="body1" sx={{ opacity: 0.9 }}>
          Analice la evolución histórica de una propiedad específica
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
          {/* Información de la Propiedad */}
          <Grid item xs={12}>
            <Stack direction="row" spacing={1} alignItems="center" sx={{ mb: 2 }}>
              <Home size={20} color="#2e7d32" />
              <Typography variant="subtitle1" fontWeight="bold" color="success.main">
                Propiedad Seleccionada
              </Typography>
            </Stack>
          </Grid>
          
          <Grid item xs={12} sm={6}>
            <TextField
              size="small"
              defaultValue={query.SisCat}
              disabled
              fullWidth
              label="Código SisCat"
              variant="filled"
              InputLabelProps={{ shrink: true }}
              sx={{
                '& .MuiFilledInput-root': {
                  borderRadius: 2,
                  backgroundColor: 'grey.100',
                  '&:hover': {
                    backgroundColor: 'grey.200',
                  }
                }
              }}
            />
          </Grid>
          
          <Grid item xs={12} sm={6}>
            <TextField
              size="small"
              defaultValue={query.FinalFiscalYear}
              disabled
              fullWidth
              label="Año Fiscal de la Propiedad"
              variant="filled"
              InputLabelProps={{ shrink: true }}
              sx={{
                '& .MuiFilledInput-root': {
                  borderRadius: 2,
                  backgroundColor: 'grey.100',
                  '&:hover': {
                    backgroundColor: 'grey.200',
                  }
                }
              }}
            />
          </Grid>

          {/* Configuración del Análisis */}
          <Grid item xs={12}>
            <Stack direction="row" spacing={1} alignItems="center" sx={{ mb: 2, mt: 2 }}>
              <Calendar size={20} color="#2e7d32" />
              <Typography variant="subtitle1" fontWeight="bold" color="success.main">
                Configuración del Análisis
              </Typography>
            </Stack>
          </Grid>
          
          <Grid item xs={12} sm={6}>
            <TextField
              size="small"
              name="AnalysisStartYear"
              defaultValue={query.InitialFiscalYear}
              fullWidth
              label="Analizar Desde (Año)"
              variant="outlined"
              type="number"
              inputProps={{ min: 2000, max: new Date().getFullYear() }}
              InputLabelProps={{ shrink: true }}
              sx={{
                '& .MuiOutlinedInput-root': {
                  borderRadius: 2,
                }
              }}
            />
          </Grid>

          {/* Botón de búsqueda */}
          <Grid item xs={12}>
            <Box sx={{ display: 'flex', justifyContent: 'flex-end', pt: 2 }}>
              <Button 
                type="submit" 
                variant="contained"
                size="large"
                startIcon={<BarChart3 size={20} />}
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
                Generar Análisis
              </Button>
            </Box>
          </Grid>
        </Grid>
      </Paper>
    </Paper>
  );
};

export default PropertyStaticsFilters;