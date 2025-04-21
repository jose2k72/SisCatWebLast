import React, { useState } from 'react';
import { 
  Dialog, 
  DialogTitle, 
  DialogContent,
  Box,
  Tabs,
  Tab,
  Typography,
  Paper,
  Grid,
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TableRow,
  CircularProgress,
  Divider,
  Card,
  CardContent,
  CardHeader
} from '@mui/material';
import { 
  useNeighborhoodGeneralDataQueries, 
  useBarrioDeudores, 
  useBarrioSolventes, 
  useBarrioPropsAltoValor 
} from '@/lib/api/services/neighborhood-statics/queries';
import { NeighborhoodStaticsSearchParams } from '@/lib/api/services/neighborhood-statics/search-params';
import { 
  BarrioGenerales, 
  BarrioIBIInfo, 
  BarrioDeudasInfo, 
  BarrioTerrenoInfo, 
  BarrioEdificaciones1Info,
  BarrioEdificaciones2Info,
  BarrioEdificaciones3Info,
  BarrioEdificaciones4Info
} from '@/lib/api/services/neighborhood-statics/types';

interface TabPanelProps {
  children?: React.ReactNode;
  index: number;
  value: number;
}

function TabPanel(props: TabPanelProps) {
  const { children, value, index, ...other } = props;

  return (
    <div
      role="tabpanel"
      hidden={value !== index}
      id={`tabpanel-${index}`}
      aria-labelledby={`tab-${index}`}
      {...other}
      style={{ marginTop: '16px' }}
    >
      {value === index && (
        <Box>
          {children}
        </Box>
      )}
    </div>
  );
}

interface NeighborhoodResumeDialogProps {
  open: boolean;
  onClose: () => void;
  params: NeighborhoodStaticsSearchParams;
  neighborhoodName: string;
}

export default function NeighborhoodResumeDialog({ 
  open, 
  onClose, 
  params, 
  neighborhoodName 
}: NeighborhoodResumeDialogProps) {
  const [tabValue, setTabValue] = useState(0);

  const handleTabChange = (event: React.SyntheticEvent, newValue: number) => {
    setTabValue(newValue);
  };

  return (
    <Dialog 
      open={open} 
      onClose={onClose}
      maxWidth="lg"
      fullWidth
    >
      <DialogTitle>
        <Typography variant="h5" component="div" fontWeight="bold">
          Resumen Estadístico de Barrio
        </Typography>
        <Typography variant="subtitle1" color="text.secondary">
          Barrio {neighborhoodName} - Año Fiscal {params.AnnoFiscal}
        </Typography>
      </DialogTitle>
      <DialogContent dividers>
        <Box sx={{ width: '100%' }}>
          <Box sx={{ borderBottom: 1, borderColor: 'divider' }}>
            <Tabs 
              value={tabValue} 
              onChange={handleTabChange} 
              variant="fullWidth"
            >
              <Tab label="Generales" />
              <Tab label="Deudores" />
              <Tab label="Solventes" />
              <Tab label="Alto Valor" />
            </Tabs>
          </Box>
          <TabPanel value={tabValue} index={0}>
            <GeneralesTab params={params} />
          </TabPanel>
          <TabPanel value={tabValue} index={1}>
            <DeudoresTab params={params} />
          </TabPanel>
          <TabPanel value={tabValue} index={2}>
            <SolventesTab params={params} />
          </TabPanel>
          <TabPanel value={tabValue} index={3}>
            <AltoValorTab params={params} />
          </TabPanel>
        </Box>
      </DialogContent>
    </Dialog>
  );
}

function GeneralesTab({ params }: { params: NeighborhoodStaticsSearchParams }) {
  const queries = useNeighborhoodGeneralDataQueries(params);
  
  // Check loading and error states
  const isLoading = queries.some(query => query.isLoading);
  const isError = queries.some(query => query.isError);
  
  if (isLoading) {
    return <Box display="flex" justifyContent="center" p={4}><CircularProgress /></Box>;
  }
  
  if (isError) {
    return <Typography color="error">Error al cargar los datos</Typography>;
  }
  
  const generalesData = (queries[0].data as BarrioGenerales[] | undefined)?.[0];
  const ibiData = (queries[1].data as BarrioIBIInfo[] | undefined)?.[0];
  const deudasData = (queries[2].data as BarrioDeudasInfo[] | undefined)?.[0];
  const terrenoData = (queries[3].data as BarrioTerrenoInfo[] | undefined)?.[0];
  const edificaciones1Data = (queries[4].data as BarrioEdificaciones1Info[] | undefined)?.[0];
  const edificaciones2Data = (queries[5].data as BarrioEdificaciones2Info[] | undefined)?.[0];
  const edificaciones3Data = (queries[6].data as BarrioEdificaciones3Info[] | undefined)?.[0];
  const edificaciones4Data = (queries[7].data as BarrioEdificaciones4Info[] | undefined)?.[0];
  
  return (
    <Grid container spacing={3}>
      {/* Primera fila */}
      <Grid item xs={12} md={6}>
        <Card elevation={2}>
          <CardHeader title="Información General" />
          <CardContent>
            <Grid container spacing={1}>
              <Grid item xs={7}>
                <Typography variant="body2">Total de propiedades:</Typography>
              </Grid>
              <Grid item xs={5}>
                <Typography variant="body2" fontWeight="bold" align="right">
                  {generalesData?.cantTotal || 0}
                </Typography>
              </Grid>
              
              <Grid item xs={7}>
                <Typography variant="body2">Superficie total:</Typography>
              </Grid>
              <Grid item xs={5}>
                <Typography variant="body2" fontWeight="bold" align="right">
                  {generalesData?.superficieTotal?.toLocaleString() || 0} m²
                </Typography>
              </Grid>
              
              <Grid item xs={7}>
                <Typography variant="body2">Superficie promedio:</Typography>
              </Grid>
              <Grid item xs={5}>
                <Typography variant="body2" fontWeight="bold" align="right">
                  {generalesData?.superficiePredioPromedio?.toLocaleString() || 0} m²
                </Typography>
              </Grid>
              
              <Grid item xs={7}>
                <Typography variant="body2">Predio más pequeño:</Typography>
              </Grid>
              <Grid item xs={5}>
                <Typography variant="body2" fontWeight="bold" align="right">
                  {generalesData?.superficiePredioMasPequenno?.toLocaleString() || 0} m²
                </Typography>
              </Grid>
              
              <Grid item xs={7}>
                <Typography variant="body2">Predio más grande:</Typography>
              </Grid>
              <Grid item xs={5}>
                <Typography variant="body2" fontWeight="bold" align="right">
                  {generalesData?.superficiePredioMasGrande?.toLocaleString() || 0} m²
                </Typography>
              </Grid>
            </Grid>
          </CardContent>
        </Card>
      </Grid>
      
      <Grid item xs={12} md={6}>
        <Card elevation={2}>
          <CardHeader title="Distribución de Propiedades" />
          <CardContent>
            <Grid container spacing={1}>
              <Grid item xs={7}>
                <Typography variant="body2">Total de viviendas:</Typography>
              </Grid>
              <Grid item xs={5}>
                <Typography variant="body2" fontWeight="bold" align="right">
                  {generalesData?.cantViviendas || 0}
                </Typography>
              </Grid>
              
              <Grid item xs={7}>
                <Typography variant="body2">No determinados:</Typography>
              </Grid>
              <Grid item xs={5}>
                <Typography variant="body2" fontWeight="bold" align="right">
                  {generalesData?.cantUnknown || 0}
                </Typography>
              </Grid>
              
              <Grid item xs={7}>
                <Typography variant="body2">Otros usos:</Typography>
              </Grid>
              <Grid item xs={5}>
                <Typography variant="body2" fontWeight="bold" align="right">
                  {generalesData?.cantOtrosUsos || 0}
                </Typography>
              </Grid>
              
              <Grid item xs={12}>
                <Divider sx={{ my: 1 }} />
                <Typography variant="subtitle2">Exenciones</Typography>
              </Grid>
              
              <Grid item xs={7}>
                <Typography variant="body2">Jubilados:</Typography>
              </Grid>
              <Grid item xs={5}>
                <Typography variant="body2" fontWeight="bold" align="right">
                  {generalesData?.cantJubilados || 0}
                </Typography>
              </Grid>
              
              <Grid item xs={7}>
                <Typography variant="body2">Casa habitación:</Typography>
              </Grid>
              <Grid item xs={5}>
                <Typography variant="body2" fontWeight="bold" align="right">
                  {generalesData?.cantCasaHabitacion || 0}
                </Typography>
              </Grid>
              
              <Grid item xs={7}>
                <Typography variant="body2">Otros exentos:</Typography>
              </Grid>
              <Grid item xs={5}>
                <Typography variant="body2" fontWeight="bold" align="right">
                  {generalesData?.cantExentos || 0}
                </Typography>
              </Grid>
            </Grid>
          </CardContent>
        </Card>
      </Grid>

      {/* Segunda fila */}
      <Grid item xs={12} md={6}>
        <Card elevation={2}>
          <CardHeader title="Información de IBI" />
          <CardContent>
            <Grid container spacing={1}>
              <Grid item xs={7}>
                <Typography variant="body2">Valor total IBI:</Typography>
              </Grid>
              <Grid item xs={5}>
                <Typography variant="body2" fontWeight="bold" align="right">
                  C$ {ibiData?.valorTotalIBI?.toLocaleString() || 0}
                </Typography>
              </Grid>
              
              <Grid item xs={7}>
                <Typography variant="body2">IBI potencial:</Typography>
              </Grid>
              <Grid item xs={5}>
                <Typography variant="body2" fontWeight="bold" align="right">
                  C$ {ibiData?.valorTotalIBIPotencial?.toLocaleString() || 0}
                </Typography>
              </Grid>
              
              <Grid item xs={7}>
                <Typography variant="body2">Valor total terreno:</Typography>
              </Grid>
              <Grid item xs={5}>
                <Typography variant="body2" fontWeight="bold" align="right">
                  C$ {ibiData?.valorTotalTerreno?.toLocaleString() || 0}
                </Typography>
              </Grid>
              
              <Grid item xs={7}>
                <Typography variant="body2">Valor total edificaciones:</Typography>
              </Grid>
              <Grid item xs={5}>
                <Typography variant="body2" fontWeight="bold" align="right">
                  C$ {ibiData?.valorTotalEdificaciones?.toLocaleString() || 0}
                </Typography>
              </Grid>
              
              <Grid item xs={7}>
                <Typography variant="body2">Valor total maquinarias:</Typography>
              </Grid>
              <Grid item xs={5}>
                <Typography variant="body2" fontWeight="bold" align="right">
                  C$ {ibiData?.valorTotalMaquinarias?.toLocaleString() || 0}
                </Typography>
              </Grid>
            </Grid>
          </CardContent>
        </Card>
      </Grid>
      
      <Grid item xs={12} md={6}>
        <Card elevation={2}>
          <CardHeader title="Información de Deudas" />
          <CardContent>
            <Grid container spacing={1}>
              <Grid item xs={7}>
                <Typography variant="body2">Deuda total:</Typography>
              </Grid>
              <Grid item xs={5}>
                <Typography variant="body2" fontWeight="bold" align="right">
                  C$ {deudasData?.deudaTotal?.toLocaleString() || 0}
                </Typography>
              </Grid>
              
              <Grid item xs={7}>
                <Typography variant="body2">Cantidad de deudores:</Typography>
              </Grid>
              <Grid item xs={5}>
                <Typography variant="body2" fontWeight="bold" align="right">
                  {deudasData?.cantDeudores || 0}
                </Typography>
              </Grid>
              
              <Grid item xs={7}>
                <Typography variant="body2">Cantidad de solventes:</Typography>
              </Grid>
              <Grid item xs={5}>
                <Typography variant="body2" fontWeight="bold" align="right">
                  {deudasData?.cantSolventes || 0}
                </Typography>
              </Grid>
              
              <Grid item xs={7}>
                <Typography variant="body2">Porcentaje de deudores:</Typography>
              </Grid>
              <Grid item xs={5}>
                <Typography variant="body2" fontWeight="bold" align="right">
                  {deudasData?.cantDeudores && generalesData?.cantTotal ? 
                    `${((deudasData.cantDeudores / generalesData.cantTotal) * 100).toFixed(1)}%` : 
                    '0%'}
                </Typography>
              </Grid>
            </Grid>
          </CardContent>
        </Card>
      </Grid>
      
      {/* Tercera fila */}
      <Grid item xs={12} md={6}>
        <Card elevation={2}>
          <CardHeader title="Información de Terreno (CBU)" />
          <CardContent>
            <Grid container spacing={1}>
              <Grid item xs={7}>
                <Typography variant="body2">CBU predominante:</Typography>
              </Grid>
              <Grid item xs={5}>
                <Typography variant="body2" fontWeight="bold" align="right">
                  C$ {terrenoData?.cbuPredominante?.toLocaleString() || 0}
                </Typography>
              </Grid>
              
              <Grid item xs={7}>
                <Typography variant="body2">Propiedades con CBU predominante:</Typography>
              </Grid>
              <Grid item xs={5}>
                <Typography variant="body2" fontWeight="bold" align="right">
                  {terrenoData?.cbuPredominanteCant || 0}
                </Typography>
              </Grid>
              
              <Grid item xs={12}>
                <Divider sx={{ my: 1 }} />
                <Typography variant="subtitle2">Distribución por CBU</Typography>
              </Grid>
              
              <Grid item xs={7}>
                <Typography variant="body2">CBU bajo (menos de 5 USD):</Typography>
              </Grid>
              <Grid item xs={5}>
                <Typography variant="body2" fontWeight="bold" align="right">
                  {terrenoData?.cbuTerrenoBajo || 0}
                </Typography>
              </Grid>
              
              <Grid item xs={7}>
                <Typography variant="body2">CBU medio (5-20 USD):</Typography>
              </Grid>
              <Grid item xs={5}>
                <Typography variant="body2" fontWeight="bold" align="right">
                  {terrenoData?.cbuTerrenoMedio || 0}
                </Typography>
              </Grid>
              
              <Grid item xs={7}>
                <Typography variant="body2">CBU alto (más de 20 USD):</Typography>
              </Grid>
              <Grid item xs={5}>
                <Typography variant="body2" fontWeight="bold" align="right">
                  {terrenoData?.cbuTerrenoAlto || 0}
                </Typography>
              </Grid>
              
              <Grid item xs={7}>
                <Typography variant="body2">Terrenos baldíos:</Typography>
              </Grid>
              <Grid item xs={5}>
                <Typography variant="body2" fontWeight="bold" align="right">
                  {terrenoData?.baldios || 0}
                </Typography>
              </Grid>
            </Grid>
          </CardContent>
        </Card>
      </Grid>
      
      <Grid item xs={12} md={6}>
        <Card elevation={2}>
          <CardHeader title="Información de Edificaciones" />
          <CardContent>
            <Grid container spacing={1}>
              <Grid item xs={7}>
                <Typography variant="body2">CBU predominante:</Typography>
              </Grid>
              <Grid item xs={5}>
                <Typography variant="body2" fontWeight="bold" align="right">
                  C$ {edificaciones1Data?.cbuEdifPredominante?.toLocaleString() || 0}
                </Typography>
              </Grid>
              
              <Grid item xs={7}>
                <Typography variant="body2">Edificaciones con CBU predominante:</Typography>
              </Grid>
              <Grid item xs={5}>
                <Typography variant="body2" fontWeight="bold" align="right">
                  {edificaciones1Data?.cbuEdifPredominanteCant || 0}
                </Typography>
              </Grid>
              
              <Grid item xs={12}>
                <Divider sx={{ my: 1 }} />
                <Typography variant="subtitle2">Distribución por Tipología</Typography>
              </Grid>
              
              <Grid item xs={7}>
                <Typography variant="body2">Tipología baja (menos de C$ 2,500):</Typography>
              </Grid>
              <Grid item xs={5}>
                <Typography variant="body2" fontWeight="bold" align="right">
                  {edificaciones2Data?.cbuEdificioBajo || 0}
                </Typography>
              </Grid>
              
              <Grid item xs={7}>
                <Typography variant="body2">Tipología media (C$ 2,500 - 5,074):</Typography>
              </Grid>
              <Grid item xs={5}>
                <Typography variant="body2" fontWeight="bold" align="right">
                  {edificaciones3Data?.cbuEdificioMedio || 0}
                </Typography>
              </Grid>
              
              <Grid item xs={7}>
                <Typography variant="body2">Tipología alta (más de C$ 5,074):</Typography>
              </Grid>
              <Grid item xs={5}>
                <Typography variant="body2" fontWeight="bold" align="right">
                  {edificaciones4Data?.cbuEdificioAlto || 0}
                </Typography>
              </Grid>
            </Grid>
          </CardContent>
        </Card>
      </Grid>
    </Grid>
  );
}

function DeudoresTab({ params }: { params: NeighborhoodStaticsSearchParams }) {
  const { data, isLoading, isError } = useBarrioDeudores(params);
  
  if (isLoading) {
    return <Box display="flex" justifyContent="center" p={4}><CircularProgress /></Box>;
  }
  
  if (isError) {
    return <Typography color="error">Error al cargar los datos</Typography>;
  }
  
  if (!data || data.length === 0) {
    return <Typography>No hay propiedades con deudas registradas</Typography>;
  }
  
  return (
    <Box>
      <Typography variant="h6" gutterBottom>
        Propiedades con Deuda
      </Typography>
      <TableContainer component={Paper} variant="outlined">
        <Table size="small">
          <TableHead>
            <TableRow>
              <TableCell>Código Catastral</TableCell>
              <TableCell>Contribuyente</TableCell>
              <TableCell>Cédula/RUC</TableCell>
              <TableCell>Dirección</TableCell>
              <TableCell align="right">Deuda (C$)</TableCell>
            </TableRow>
          </TableHead>
          <TableBody>
            {data.map((property, index) => (
              <TableRow key={property.id || index}>
                <TableCell>{property.codigoSisCat}</TableCell>
                <TableCell>{property.nombreContrib}</TableCell>
                <TableCell>{property.cedula || property.ruc}</TableCell>
                <TableCell>{property.direccion}</TableCell>
                <TableCell align="right">{property.ibiDeuda?.toLocaleString()}</TableCell>
              </TableRow>
            ))}
          </TableBody>
        </Table>
      </TableContainer>
    </Box>
  );
}

function SolventesTab({ params }: { params: NeighborhoodStaticsSearchParams }) {
  const { data, isLoading, isError } = useBarrioSolventes(params);
  
  if (isLoading) {
    return <Box display="flex" justifyContent="center" p={4}><CircularProgress /></Box>;
  }
  
  if (isError) {
    return <Typography color="error">Error al cargar los datos</Typography>;
  }
  
  if (!data || data.length === 0) {
    return <Typography>No hay propiedades solventes registradas</Typography>;
  }
  
  return (
    <Box>
      <Typography variant="h6" gutterBottom>
        Propiedades Solventes
      </Typography>
      <TableContainer component={Paper} variant="outlined">
        <Table size="small">
          <TableHead>
            <TableRow>
              <TableCell>Código Catastral</TableCell>
              <TableCell>Contribuyente</TableCell>
              <TableCell>Cédula/RUC</TableCell>
              <TableCell>Dirección</TableCell>
            </TableRow>
          </TableHead>
          <TableBody>
            {data.map((property, index) => (
              <TableRow key={property.id || index}>
                <TableCell>{property.codigoSisCat}</TableCell>
                <TableCell>{property.nombreContrib}</TableCell>
                <TableCell>{property.cedula || property.ruc}</TableCell>
                <TableCell>{property.direccion}</TableCell>
              </TableRow>
            ))}
          </TableBody>
        </Table>
      </TableContainer>
    </Box>
  );
}

function AltoValorTab({ params }: { params: NeighborhoodStaticsSearchParams }) {
  const { data, isLoading, isError } = useBarrioPropsAltoValor(params);
  
  if (isLoading) {
    return <Box display="flex" justifyContent="center" p={4}><CircularProgress /></Box>;
  }
  
  if (isError) {
    return <Typography color="error">Error al cargar los datos</Typography>;
  }
  
  if (!data || data.length === 0) {
    return <Typography>No hay propiedades de alto valor registradas</Typography>;
  }
  
  return (
    <Box>
      <Typography variant="h6" gutterBottom>
        Propiedades de Alto Valor
      </Typography>
      <TableContainer component={Paper} variant="outlined">
        <Table size="small">
          <TableHead>
            <TableRow>
              <TableCell>Código Catastral</TableCell>
              <TableCell>Contribuyente</TableCell>
              <TableCell>Cédula/RUC</TableCell>
              <TableCell>Dirección</TableCell>
              <TableCell align="right">IBI/Deuda (C$)</TableCell>
            </TableRow>
          </TableHead>
          <TableBody>
            {data.map((property, index) => (
              <TableRow key={property.id || index}>
                <TableCell>{property.codigoSisCat}</TableCell>
                <TableCell>{property.nombreContrib}</TableCell>
                <TableCell>{property.cedula || property.ruc}</TableCell>
                <TableCell>{property.direccion}</TableCell>
                <TableCell align="right">{property.ibiDeuda?.toLocaleString()}</TableCell>
              </TableRow>
            ))}
          </TableBody>
        </Table>
      </TableContainer>
    </Box>
  );
}
