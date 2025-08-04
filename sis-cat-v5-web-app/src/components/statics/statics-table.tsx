import React, { useState } from 'react';
import {
  Table, TableBody, TableCell, TableContainer, TableHead, TableRow, Paper,
  Typography, Skeleton, Button, Box, Stack, Chip
} from '@mui/material';
import { BarChart3 } from 'lucide-react';
import ChartDialog from './chart-dialog';

interface IStaticTableData {
  [key: string]: number | string | undefined;
}

export const StaticsTableSkeleton = ({ columns }: { columns: string[] }) => (
  <Paper 
    elevation={3} 
    sx={{ 
      borderRadius: 3, 
      overflow: 'hidden',
      background: 'linear-gradient(135deg, #f8f9fa 0%, #ffffff 100%)'
    }}
  >
    <Box sx={{ p: 3, borderBottom: '1px solid', borderColor: 'divider' }}>
      <Skeleton width="40%" height={32} />
      <Skeleton width="60%" height={20} sx={{ mt: 1 }} />
    </Box>
    <TableContainer>
      <Table sx={{ minWidth: 650 }}>
        <TableHead sx={{ bgcolor: 'grey.50' }}>
          <TableRow>
            {columns.map((column, index) => (
              <TableCell key={index} sx={{ fontWeight: 'bold' }}>
                <Skeleton width="80%" />
              </TableCell>
            ))}
          </TableRow>
        </TableHead>
        <TableBody>
          {[...Array(5)].map((_, rowIndex) => (
            <TableRow key={rowIndex} sx={{ '&:nth-of-type(even)': { bgcolor: 'grey.25' } }}>
              {columns.map((_, cellIndex) => (
                <TableCell key={cellIndex}>
                  <Skeleton width="60%" />
                </TableCell>
              ))}
            </TableRow>
          ))}
        </TableBody>
      </Table>
    </TableContainer>
  </Paper>
);

export const StaticsTable = ({ name, columns, data, onOpenChart }: {
  name: string;
  columns: string[];
  data: IStaticTableData[];
  onOpenChart: () => void;
}) => {
  const [openChart, setOpenChart] = useState(false);

  const handleOpenChart = () => {
    setOpenChart(true);
  };
  const handleCloseChart = () => setOpenChart(false);

  const formatCellValue = (value: any): string => {
    if (value === null || value === undefined) return '-';
    
    // Convertir a número si es posible
    const numValue = Number(value);
    if (!isNaN(numValue) && typeof value !== 'boolean') {
      // Si es un número entero (como años), no usar decimales
      if (Number.isInteger(numValue)) {
        return numValue.toLocaleString('es-NI', { 
          minimumFractionDigits: 0,
          maximumFractionDigits: 0 
        });
      }
      
      // Para números decimales, mostrar valores exactos sin abreviaciones
      return numValue.toLocaleString('es-NI', { 
        minimumFractionDigits: 2,
        maximumFractionDigits: 2 
      });
    }
    
    return String(value);
  };

  return (
    <>
      <Paper 
        elevation={3} 
        sx={{ 
          borderRadius: 3, 
          overflow: 'hidden',
          background: 'linear-gradient(135deg, #f8f9fa 0%, #ffffff 100%)',
          border: '1px solid',
          borderColor: 'divider'
        }}
      >
        {/* Header */}
        <Box sx={{ 
          p: 3, 
          borderBottom: '1px solid', 
          borderColor: 'divider',
          background: 'linear-gradient(135deg, rgb(6, 32, 96) 0%, rgb(86, 179, 172) 100%)',
          color: 'white'
        }}>
          <Stack direction="row" justifyContent="space-between" alignItems="center">
            <Box>
              <Typography variant="h6" fontWeight="bold">
                {name}
              </Typography>
              <Typography variant="body2" sx={{ opacity: 0.9 }}>
                {data.length} registros encontrados
              </Typography>
            </Box>
            
            {data?.length > 0 && data[0]['Año'] && (
              <Button
                onClick={handleOpenChart}
                variant="contained"
                size="small"
                startIcon={<BarChart3 size={16} />}
                sx={{
                  bgcolor: 'rgba(255,255,255,0.2)',
                  color: 'white',
                  '&:hover': {
                    bgcolor: 'rgba(255,255,255,0.3)',
                  }
                }}
              >
                Ver Gráficos
              </Button>
            )}
          </Stack>
        </Box>

        {/* Table */}
        <TableContainer sx={{ maxHeight: 440 }}>
          <Table sx={{ minWidth: 650 }} aria-label={name}>
            <TableHead>
              <TableRow sx={{ bgcolor: 'grey.50' }}>
                {columns.map((column) => (
                  <TableCell 
                    key={column}
                    sx={{ 
                      fontWeight: 'bold',
                      color: 'primary.main',
                      borderBottom: '2px solid',
                      borderColor: 'primary.light'
                    }}
                  >
                    {column}
                  </TableCell>
                ))}
              </TableRow>
            </TableHead>
            <TableBody>
              {data.map((row, index) => (
                <TableRow 
                  key={index}
                  sx={{ 
                    '&:nth-of-type(even)': { bgcolor: 'rgba(0,0,0,0.02)' },
                    '&:hover': { 
                      bgcolor: 'primary.50',
                      transform: 'scale(1.001)',
                      transition: 'all 0.2s ease-in-out'
                    }
                  }}
                >
                  {columns.map((column) => (
                    <TableCell 
                      key={column}
                      sx={{
                        fontFamily: 'monospace',
                        fontSize: '0.875rem'
                      }}
                    >
                      {formatCellValue(row[column])}
                    </TableCell>
                  ))}
                </TableRow>
              ))}
            </TableBody>
          </Table>
        </TableContainer>

        {/* Footer */}
        {data.length === 0 && (
          <Box sx={{ p: 4, textAlign: 'center' }}>
            <Typography variant="body1" color="text.secondary">
              No hay datos disponibles para mostrar
            </Typography>
          </Box>
        )}
      </Paper>

      <ChartDialog
        open={openChart}
        onClose={handleCloseChart}
        data={data}
        columns={columns}
        name={name}
      />
    </>
  );
};