import { createLazyFileRoute, useNavigate } from '@tanstack/react-router'
import { useState } from 'react';
import { Button, Typography, Grid, Stack, Paper } from '@mui/material';
import { Search, AddLocation, LocationDisabled } from '@mui/icons-material';
import { motion } from 'framer-motion';
import { SaveIcon } from 'lucide-react';
import MapPane, { addFence, removeFence, fetchData } from '../../components/map/components/MapPane';
import useLocalStorage from '../../lib/hooks/use-local-storage';

export const Route = createLazyFileRoute('/_privates/map')({
  component: RouteComponent,
})

function RouteComponent() {
  const navigate = useNavigate();
  const [isLoading, setIsLoading] = useState(false);
  const [, setLocationIdentifiers] = useLocalStorage<number[]>('locationIdentifiers', []);

  const findLocationIds = async () => {
    setIsLoading(true);
    const ids = await fetchData();

    setIsLoading(false);
    if (!ids) {
      alert('Error obteniendo las propiedades');
      return;
    }
    setLocationIdentifiers(ids);
    navigate({ to: '/map-search' });
  };

  return (
    <Grid container sx={{ height: '100vh' }}>
      <Grid item xs={12}>
        <Paper
          component={motion.div}
          elevation={3}
          initial={{ y: 50, opacity: 0 }}
          animate={{ y: 0, opacity: 1 }}
          transition={{ delay: 0.2, duration: 0.5 }}
          sx={{
            maxWidth: 950,
            width: '100%',
            marginLeft: 5,
            overflow: 'hidden',
            padding: 1,
            position: 'absolute',
            top: 103,
            left: 30,
            zIndex: 1000,
          }}
        >
          <Stack direction="row" spacing={2} alignItems="center">
            <Typography variant="h6" gutterBottom>
              Gestión de Cercados:
            </Typography>
            <Button
              startIcon={<AddLocation />}
              onClick={addFence}
              variant="contained"
              color="primary"
            >
              Poner Cercado
            </Button>
            <Button
              startIcon={<LocationDisabled />}
              onClick={removeFence}
              variant="contained"
              color="secondary"
            >
              Quitar Cercado
            </Button>
            <Button
              color="primary"
              disabled={isLoading}
              onClick={findLocationIds}
              startIcon={isLoading ? <SaveIcon /> : <Search />}
              variant="outlined"
            >
              {isLoading ? 'Procesando...' : 'Retornar Elementos de Cercado'}
            </Button>
          </Stack>
        </Paper>
      </Grid>
      <Grid item xs={12}>
        <MapPane />
      </Grid>
    </Grid>
  );
}