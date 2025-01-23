import React, { useState } from 'react';
import {
  Table, TableBody, TableCell, TableContainer, TableHead, TableRow, Paper,
  Typography, Skeleton, Button,
} from '@mui/material';
import BarChartIcon from '@mui/icons-material/BarChart';
import ChartDialog from './chart-dialog';

interface IStaticTableData {
  [key: string]: number | string | undefined;
}

export const StaticsTableSkeleton = ({ columns }: { columns: string[] }) => (
  <TableContainer component={Paper}>
    <Typography variant="h6" gutterBottom component="div" sx={{ p: 2 }}>
      <Skeleton width="40%" />
    </Typography>
    <Table sx={{ minWidth: 650 }}>
      <TableHead>
        <TableRow>
          {columns.map((column, index) => (
            <TableCell key={index}><Skeleton /></TableCell>
          ))}
        </TableRow>
      </TableHead>
      <TableBody>
        {[...Array(5)].map((_, rowIndex) => (
          <TableRow key={rowIndex}>
            {columns.map((_, cellIndex) => (
              <TableCell key={cellIndex}><Skeleton /></TableCell>
            ))}
          </TableRow>
        ))}
      </TableBody>
    </Table>
  </TableContainer>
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

  return (
    <>
      <TableContainer sx={{ maxHeight: 440, marginBottom: 2 }} component={Paper}>
        <Typography variant="h6" gutterBottom component="div" sx={{ p: 2, display: 'flex', alignItems: 'center' }} justifyContent='space-between'>
          {name}
          {data?.length > 0 && data[0]['Año'] && (
            <Button
              onClick={handleOpenChart}
              size="small"
              sx={{ ml: 1 }}
              variant="outlined"
              startIcon={<BarChartIcon />}
              aria-label="Ver gráficos"
            >
              Gráficos
            </Button>
          )}
        </Typography>
        <Table sx={{ minWidth: 650 }} aria-label={name}>
          <TableHead>
            <TableRow>
              {columns.map((column) => (
                <TableCell key={column}>{column}</TableCell>
              ))}
            </TableRow>
          </TableHead>
          <TableBody>
            {data.map((row, index) => (
              <TableRow key={index}>
                {columns.map((column) => (
                  <TableCell key={column}>
                    {row[column] ?? '-'}
                  </TableCell>
                ))}
              </TableRow>
            ))}
          </TableBody>
        </Table>
      </TableContainer>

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