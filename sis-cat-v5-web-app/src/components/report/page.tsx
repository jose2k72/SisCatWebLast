import React, { Suspense, useState } from 'react';
import { ReportHeader } from './report-header';
import { AnimatePresence, motion } from 'framer-motion';
import {
  Alert,
  Grid,
  CircularProgress,
  Box,
  Container,
  IconButton,
  useTheme,
  useMediaQuery,
  Typography
} from '@mui/material';
import MenuIcon from '@mui/icons-material/Menu';
import CloseIcon from '@mui/icons-material/Close';
import { useGeneratePdf } from '../../lib/api/services/report/queries';
import { PdfViewer } from './pdf-viewer';
import { useConfig } from '@/lib/config';

function LoadingSpinner() {
  return (
    <Box
      display="flex"
      justifyContent="center"
      alignItems="center"
      flexDirection="column"
      height="100%"
    >
      <CircularProgress size={60} thickness={4} sx={{ color: 'primary.contrastText' }} />
      <Typography variant="body2" sx={{ mt: 2, color: 'text.secondary' }}>
        Cargando...
      </Typography>
    </Box>
  );
}

function ReportContent() {
  const { isError, data: fileName, isLoading: isPdfLoading } = useGeneratePdf();
  const { data: config, isLoading: isConfigLoading } = useConfig();
  const [isHeaderOpen, setIsHeaderOpen] = useState(true);
  const theme = useTheme();
  const isMobile = useMediaQuery(theme.breakpoints.down('md'));

  const toggleHeader = () => setIsHeaderOpen(!isHeaderOpen);
  
  // Estado de carga combinado
  const isLoading = isPdfLoading || isConfigLoading;

  return (
    <Container maxWidth={false} disableGutters sx={{ height: 'calc(100vh - 64px)', display: 'flex', flexDirection: 'column', overflow: 'hidden' }}>
      <Grid container sx={{ flex: 1, overflow: 'hidden' }}>
        <Grid
          item
          xs={12}
          md={isHeaderOpen ? 4 : 'auto'}
          lg={isHeaderOpen ? 3 : 'auto'}
          sx={{
            height: isMobile ? 'auto' : '100%',
            transition: 'all 0.3s ease-in-out',
            borderRight: `1px solid ${theme.palette.divider}`,
            backgroundColor: theme.palette.background.paper,
            zIndex: 1,
          }}
        >
          <Box sx={{
            p: 2,
            display: 'flex',
            flexDirection: 'column',
            height: '100%',
            overflow: 'auto'
          }}>
            <Box sx={{ display: 'flex', justifyContent: 'flex-end', mb: 2 }}>
              <IconButton onClick={toggleHeader} size="small">
                {isHeaderOpen ? <CloseIcon /> : <MenuIcon />}
              </IconButton>
            </Box>
            {isHeaderOpen && (
              <Suspense fallback={<LoadingSpinner />}>
                <ReportHeader />
              </Suspense>
            )}
          </Box>
        </Grid>
        <Grid
          item
          xs={12}
          md={isHeaderOpen ? 8 : 12}
          lg={isHeaderOpen ? 9 : 12}
          sx={{
            height: '100%',
            transition: 'all 0.3s ease-in-out',
            overflow: 'hidden',
            display: 'flex',
            flexDirection: 'column',
          }}
        >
          <Box sx={{ p: 2, flex: 1, display: 'flex', flexDirection: 'column', overflow: 'hidden' }}>
            <AnimatePresence>
              {isError && (
                <motion.div
                  initial={{ opacity: 0, y: 20 }}
                  animate={{ opacity: 1, y: 0 }}
                  exit={{ opacity: 0, y: -20 }}
                  transition={{ duration: 0.5 }}
                >
                  <Alert severity="error" sx={{ mb: 2 }}>
                    Ha ocurrido un error al generar el reporte. Por favor, intente nuevamente.
                  </Alert>
                </motion.div>
              )}
            </AnimatePresence>
            {isLoading ? (
              <LoadingSpinner />
            ) : fileName && config?.API_BASE_URL ? (
              <Box sx={{ flex: 1, overflow: 'hidden' }}>
                <PdfViewer fileUrl={`${config.API_BASE_URL}/Report/download/${fileName}`} />
              </Box>
            ) : (
              <Box display="flex" justifyContent="center" alignItems="center" height="100%">
                <Typography variant="body1" color="text.secondary">
                  {!config?.API_BASE_URL 
                    ? "Error al cargar la configuración." 
                    : "Seleccione un tipo de reporte para comenzar."}
                </Typography>
              </Box>
            )}
          </Box>
        </Grid>
      </Grid>
    </Container>
  );
}

export function ReportPage() {
  return (
    <Suspense fallback={<LoadingSpinner />}>
      <ReportContent />
    </Suspense>
  );
}