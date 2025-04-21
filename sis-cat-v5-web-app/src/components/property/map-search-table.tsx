import React from 'react';
import Table from '@mui/material/Table';
import TableBody from '@mui/material/TableBody';
import TableCell from '@mui/material/TableCell';
import TableContainer from '@mui/material/TableContainer';
import TableHead from '@mui/material/TableHead';
import TableRow from '@mui/material/TableRow';
import Paper from '@mui/material/Paper';
import Typography from '@mui/material/Typography';
import Box from '@mui/material/Box';
import { useMapProperties } from '@/lib/api/services/property-service/queries';
import { PropertiesTableSkeleton, Row } from './properties-table';
import { AlertCircle, Map } from 'lucide-react';

export default function MapSearchTable() {
  const queries = useMapProperties();

  const isLoading = queries.some(query => query.isLoading);
  const error = queries.find(query => query.error);
  const rows = queries.every(query => query.isSuccess) && queries.flatMap(query => query.data || []);

  if (error) {
    return (
      <Paper elevation={2} sx={{ p: 4, backgroundColor: 'error.light', color: 'error.contrastText', borderRadius: 2, textAlign: 'center' }}>
        <AlertCircle size={48} style={{ marginBottom: 16 }} />
        <Typography variant="h6">Error al cargar los datos</Typography>
        <Typography variant="body1">Por favor, intente nuevamente más tarde.</Typography>
      </Paper>
    );
  }

  if (isLoading) {
    return <PropertiesTableSkeleton />;
  }

  return (
    <TableContainer component={Paper} sx={{ maxHeight: 680, overflow: 'auto', minHeight: 300 }}>
      <Table stickyHeader aria-label="properties table" size={"medium"}>
        <TableHead>
          <TableRow>
            <TableCell sx={{ backgroundColor: 'primary.main', color: 'primary.contrastText', width: '48px' }} />
            <TableCell sx={{ backgroundColor: 'primary.main', color: 'primary.contrastText' }}>SisCat</TableCell>
            <TableCell sx={{ backgroundColor: 'primary.main', color: 'primary.contrastText' }} align="right">SCN4</TableCell>
            <TableCell sx={{ backgroundColor: 'primary.main', color: 'primary.contrastText' }} align="right">MP</TableCell>
            <TableCell sx={{ backgroundColor: 'primary.main', color: 'primary.contrastText' }} align="right">NC</TableCell>
            <TableCell sx={{ backgroundColor: 'primary.main', color: 'primary.contrastText', width: 120 }} align="right">Año Fiscal</TableCell>
            <TableCell sx={{ backgroundColor: 'primary.main', color: 'primary.contrastText' }} align="right">Contribuyente</TableCell>
          </TableRow>
        </TableHead>
        <TableBody>
          {rows && rows.length > 0 ? (
            rows.map((row) => <Row key={row.id} row={row} />)
          ) : (
            <TableRow>
              <TableCell colSpan={7} align="center" sx={{ py: 6 }}>
                <Map size={48} color="#666" style={{ marginBottom: 16 }} />
                <Typography variant="h6" color="text.secondary">No hay propiedades seleccionadas en el mapa</Typography>
                <Typography variant="body2" color="text.secondary" sx={{ mt: 1 }}>
                  Seleccione propiedades en el mapa para verlas aquí
                </Typography>
              </TableCell>
            </TableRow>
          )}
        </TableBody>
      </Table>
    </TableContainer>
  );
}