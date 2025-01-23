import React from 'react';
import Table from '@mui/material/Table';
import TableBody from '@mui/material/TableBody';
import TableCell from '@mui/material/TableCell';
import TableContainer from '@mui/material/TableContainer';
import TableHead from '@mui/material/TableHead';
import TableRow from '@mui/material/TableRow';
import Paper from '@mui/material/Paper';
import Typography from '@mui/material/Typography';
import { useMapProperties } from '@/lib/api/services/property-service/queries';
import { PropertiesTableSkeleton, Row } from './properties-table';

export default function MapSearchTable() {
  const queries = useMapProperties();

  const isLoading = queries.some(query => query.isLoading);
  const error = queries.find(query => query.error);

  if (error) {
    return <Typography color="error">Error al cargar los datos</Typography>;
  }

  if (isLoading) {
    return <PropertiesTableSkeleton />;
  }

  const rows = queries.every(query => query.isSuccess) && queries.flatMap(query => query.data || []);

  return (
    <TableContainer component={Paper} sx={{ maxHeight: 680, overflow: 'auto' }}>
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
          {rows && rows.map((row) => <Row key={row.id} row={row} />)}
        </TableBody>
      </Table>
    </TableContainer>
  );
}