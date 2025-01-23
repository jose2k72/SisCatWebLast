import React, { useState } from 'react';
import {
  Dialog, DialogTitle, DialogContent,
  DialogActions, Button, Tabs, Tab, Box
} from '@mui/material';
import {
  BarChart, Bar, XAxis, YAxis, CartesianGrid, Tooltip, Legend, ResponsiveContainer, LineChart, Line,
} from 'recharts';
import { clsCBUEdifHelpInfo, clsEstadisticasResumen } from '@/lib/api/services/statics/types';

interface IStaticTableData {
  'Año': number;
  [key: string]: number;
}

interface ChartDialogProps {
  open: boolean;
  onClose: () => void;
  data: clsEstadisticasResumen[] | clsCBUEdifHelpInfo[];
  columns: string[];
  name: string;
}

const COLORS = ['#0088FE', '#00C49F', '#FFBB28', '#FF8042', '#8884D8', '#82CA9D', '#A4DE6C', '#D0ED57'];

export const ChartDialog: React.FC<ChartDialogProps> = ({ open, onClose, data, columns, name }) => {
  const [tabValue, setTabValue] = useState(0);
  const properties = columns.filter((column) => column !== 'Año');

  const handleTabChange = (event: React.ChangeEvent<unknown>, newValue: number) => {
    setTabValue(newValue);
  };

  return (
    <Dialog open={open} onClose={onClose} maxWidth="md" fullWidth>
      <DialogTitle>{`Gráficos de ${name}`}</DialogTitle>
      <DialogContent>
        <Tabs value={tabValue} onChange={handleTabChange} centered>
          <Tab label="Gráfico de Barras" />
          <Tab label="Gráfico de Línea" />
        </Tabs>
        <Box sx={{ height: 400, mt: 2 }}>
          {tabValue === 0 ? (
            <ResponsiveContainer width="100%" height="100%">
              <BarChart data={data}>
                <CartesianGrid strokeDasharray="3 3" />
                <XAxis dataKey="Año" />
                <YAxis />
                <Tooltip />
                <Legend />
                {properties.map((column, index) => (
                  <Bar key={column} dataKey={column} fill={COLORS[index % COLORS.length]} />
                ))}
              </BarChart>
            </ResponsiveContainer>
          ) : (
            <ResponsiveContainer width="100%" height="100%">
              <LineChart data={data}>
                <CartesianGrid strokeDasharray="3 3" />
                <XAxis dataKey="Año" />
                <YAxis />
                <Tooltip />
                <Legend />
                {properties.map((column, index) => (
                  <Line type="monotone" key={column} dataKey={column} stroke={COLORS[index % COLORS.length]} />
                ))}
              </LineChart>
            </ResponsiveContainer>
          )}
        </Box>
      </DialogContent>
      <DialogActions>
        <Button onClick={onClose}>Cerrar</Button>
      </DialogActions>
    </Dialog>
  );
};

export default ChartDialog;