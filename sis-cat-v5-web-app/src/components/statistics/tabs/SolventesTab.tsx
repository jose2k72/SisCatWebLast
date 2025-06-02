import React from 'react';
import { Box, CircularProgress, Typography, TableContainer, Table, TableHead, TableRow, TableCell, TableBody, Paper } from '@mui/material';
import { Property } from '@/lib/api/services/shared/types';

interface SolventesTabProps {
  isLoading: boolean;
  isError: boolean;
  data: Property[] | undefined;
}

export default function SolventesTab({ isLoading, isError, data }: SolventesTabProps) {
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
