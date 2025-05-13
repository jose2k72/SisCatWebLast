import { createLazyFileRoute, useNavigate } from '@tanstack/react-router';
import { useState, useRef } from 'react'; // Added useRef
import { Button, Typography, Grid, Stack, Paper } from '@mui/material';
import { Search, AddLocation, LocationDisabled } from '@mui/icons-material';
import { motion } from 'framer-motion';
import { SaveIcon } from 'lucide-react';
import MapPane, { MapPaneHandles } from '@/components/map/components/MapPane'; // Updated import
import { useLocalStorage } from 'usehooks-ts';

export const Route = createLazyFileRoute('/_privates/map')({
  component: RouteComponent,
})

function RouteComponent() {
  const navigate = useNavigate();
  const [isLoading, setIsLoading] = useState(false);
  const [isMapReady, setIsMapReady] = useState(false);
  const [, setLocationIdentifiers] = useLocalStorage<number[]>(
    'locationIdentifiers',
    [],
  );
  const mapPaneRef = useRef<MapPaneHandles>(null); // Ref for MapPane

  const handleMapReady = (ready: boolean) => {
    setIsMapReady(ready);
  };

  const handleAddFence = () => {
    mapPaneRef.current?.addFence();
  };

  const handleRemoveFence = () => {
    mapPaneRef.current?.removeFence();
  };

  const findLocationIds = async () => {
    if (!mapPaneRef.current) return;
    setIsLoading(true);
    const ids = await mapPaneRef.current.fetchDataFromFence();
    setIsLoading(false);
    if (!ids) {
      alert('Error obteniendo las propiedades o no se encontraron elementos.'); // Adjusted message
      return;
    }
    if (ids.length === 0) {
      alert('No se encontraron elementos dentro del cercado.');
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
              onClick={handleAddFence} // Use handler
              variant="contained"
              color="primary"
              disabled={!isMapReady || isLoading}
            >
              Poner Cercado
            </Button>
            <Button
              startIcon={<LocationDisabled />}
              onClick={handleRemoveFence} // Use handler
              variant="contained"
              color="secondary"
              disabled={!isMapReady || isLoading}
            >
              Quitar Cercado
            </Button>
            <Button
              color="primary"
              disabled={!isMapReady || isLoading}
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
        {/* Pass ref and onMapReady to MapPane */}
        <MapPane ref={mapPaneRef} onMapReady={handleMapReady} />
      </Grid>
    </Grid>
  );
}
