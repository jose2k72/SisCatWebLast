import React from 'react';
import { Box, CircularProgress, Typography, TableContainer, Table, TableHead, TableRow, TableCell, TableBody, Paper } from '@mui/material';
import { Property } from '@/lib/api/services/shared/types';

interface AltoValorTabProps {
  isLoading: boolean;
  isError: boolean;
  data: Property[] | undefined;
}

export default function AltoValorTab({ isLoading, isError, data }: AltoValorTabProps) {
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
