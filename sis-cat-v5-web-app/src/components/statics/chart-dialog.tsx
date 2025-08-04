import React, { useState } from 'react';
import {
  Dialog, DialogTitle, DialogContent, DialogActions, Button, Tabs, Tab, Box,
  Typography, Paper, Grid, Stack, Chip, IconButton, useTheme, useMediaQuery
} from '@mui/material';
import {
  BarChart, Bar, XAxis, YAxis, CartesianGrid, Tooltip, Legend, ResponsiveContainer, LineChart, Line,
} from 'recharts';
import { BarChart3, TrendingUp, X, Maximize2 } from 'lucide-react';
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

const COLORS = ['#1976d2', '#4caf50', '#ff9800', '#f44336', '#9c27b0', '#00bcd4', '#8bc34a', '#ffc107'];

const formatValue = (value: any): string => {
  // Validar que el valor sea un número válido
  if (value === null || value === undefined || isNaN(Number(value))) {
    return '-';
  }
  
  const numValue = Number(value);
  
  if (numValue >= 1000000) {
    return `${(numValue / 1000000).toFixed(1)}M`;
  } else if (numValue >= 1000) {
    return `${(numValue / 1000).toFixed(1)}K`;
  }
  return numValue.toFixed(2);
};

export const ChartDialog: React.FC<ChartDialogProps> = ({ open, onClose, data, columns, name }) => {
  const [chartMode, setChartMode] = useState<'combined' | 'individual'>('individual');
  const [chartType, setChartType] = useState<'bar' | 'line'>('bar');
  const [selectedMetric, setSelectedMetric] = useState(0);
  
  const theme = useTheme();
  const isMobile = useMediaQuery(theme.breakpoints.down('md'));
  
  const properties = columns.filter((column) => column !== 'Año');

  // Crear gráficos individuales para evitar problemas de escala
  const createIndividualChart = (property: string, index: number) => {
    const ChartComponent = chartType === 'bar' ? BarChart : LineChart;
    
    return (
      <Paper 
        key={property}
        elevation={2} 
        sx={{ 
          p: 2, 
          borderRadius: 2,
          height: 350,
          background: 'linear-gradient(135deg, #f8f9fa 0%, #ffffff 100%)'
        }}
      >
        <Stack direction="row" justifyContent="space-between" alignItems="center" sx={{ mb: 2 }}>
          <Typography variant="h6" color="primary" fontWeight="bold">
            {property}
          </Typography>
          <Chip 
            label={chartType === 'bar' ? 'Barras' : 'Líneas'} 
            size="small" 
            color="primary" 
            variant="outlined"
          />
        </Stack>
        
        <ResponsiveContainer width="100%" height={280}>
          <ChartComponent data={data}>
            <CartesianGrid strokeDasharray="3 3" stroke="#e0e0e0" />
            <XAxis 
              dataKey="Año" 
              stroke="#666"
              fontSize={12}
            />
            <YAxis 
              stroke="#666"
              fontSize={12}
              tickFormatter={formatValue}
            />
            <Tooltip 
              formatter={(value: any) => [formatValue(value), property]}
              labelStyle={{ color: '#666' }}
              contentStyle={{ 
                borderRadius: 8, 
                border: 'none', 
                boxShadow: '0 4px 12px rgba(0,0,0,0.1)' 
              }}
            />
            {chartType === 'bar' ? (
              <Bar 
                dataKey={property} 
                fill={COLORS[index % COLORS.length]}
                radius={[4, 4, 0, 0]}
              />
            ) : (
              <Line 
                type="monotone"
                dataKey={property} 
                stroke={COLORS[index % COLORS.length]}
                strokeWidth={3}
                dot={{ fill: COLORS[index % COLORS.length], strokeWidth: 2, r: 5 }}
                activeDot={{ r: 7, stroke: COLORS[index % COLORS.length], strokeWidth: 2 }}
              />
            )}
          </ChartComponent>
        </ResponsiveContainer>
      </Paper>
    );
  };

  const createCombinedChart = () => {
    const ChartComponent = chartType === 'bar' ? BarChart : LineChart;
    
    return (
      <Paper 
        elevation={2} 
        sx={{ 
          p: 2, 
          borderRadius: 2,
          height: 450,
          background: 'linear-gradient(135deg, #f8f9fa 0%, #ffffff 100%)'
        }}
      >
        <Stack direction="row" justifyContent="space-between" alignItems="center" sx={{ mb: 2 }}>
          <Typography variant="h6" color="primary" fontWeight="bold">
            Comparativa General
          </Typography>
          <Chip 
            label="Todas las métricas" 
            size="small" 
            color="warning" 
            variant="outlined"
          />
        </Stack>
        
        <ResponsiveContainer width="100%" height={380}>
          <ChartComponent data={data}>
            <CartesianGrid strokeDasharray="3 3" stroke="#e0e0e0" />
            <XAxis dataKey="Año" stroke="#666" fontSize={12} />
            <YAxis stroke="#666" fontSize={12} tickFormatter={formatValue} />
            <Tooltip 
              formatter={(value: any, name: string) => [formatValue(value), name]}
              contentStyle={{ 
                borderRadius: 8, 
                border: 'none', 
                boxShadow: '0 4px 12px rgba(0,0,0,0.1)' 
              }}
            />
            <Legend />
            {properties.map((column, index) => (
              chartType === 'bar' ? (
                <Bar 
                  key={column} 
                  dataKey={column} 
                  fill={COLORS[index % COLORS.length]}
                  radius={[2, 2, 0, 0]}
                />
              ) : (
                <Line 
                  key={column}
                  type="monotone" 
                  dataKey={column} 
                  stroke={COLORS[index % COLORS.length]}
                  strokeWidth={2}
                  dot={{ strokeWidth: 2, r: 4 }}
                />
              )
            ))}
          </ChartComponent>
        </ResponsiveContainer>
      </Paper>
    );
  };

  return (
    <Dialog 
      open={open} 
      onClose={onClose} 
      maxWidth="xl" 
      fullWidth
      PaperProps={{
        sx: {
          borderRadius: 3,
          minHeight: '70vh',
        }
      }}
    >
      <DialogTitle sx={{ 
        background: 'linear-gradient(135deg, #1976d2 0%, #42a5f5 100%)',
        color: 'white',
        p: 3
      }}>
        <Stack direction="row" justifyContent="space-between" alignItems="center">
          <Stack direction="row" spacing={2} alignItems="center">
            <BarChart3 size={28} />
            <Box>
              <Typography variant="h5" fontWeight="bold">
                {`Análisis Gráfico: ${name}`}
              </Typography>
              <Typography variant="body2" sx={{ opacity: 0.9 }}>
                Visualización mejorada con escalas independientes
              </Typography>
            </Box>
          </Stack>
          <IconButton onClick={onClose} sx={{ color: 'white' }}>
            <X size={24} />
          </IconButton>
        </Stack>
      </DialogTitle>
      
      <DialogContent sx={{ p: 3 }}>
        {/* Controles */}
        <Paper sx={{ p: 2, mb: 3, borderRadius: 2, bgcolor: 'grey.50' }}>
          <Stack direction={{ xs: 'column', sm: 'row' }} spacing={2} alignItems="center">
            <Tabs 
              value={chartMode} 
              onChange={(_, newValue) => setChartMode(newValue)}
              sx={{ minWidth: 'fit-content' }}
            >
              <Tab 
                value="individual" 
                label={
                  <Stack direction="row" spacing={1} alignItems="center">
                    <Maximize2 size={16} />
                    <span>Individual</span>
                  </Stack>
                } 
              />
              <Tab 
                value="combined" 
                label={
                  <Stack direction="row" spacing={1} alignItems="center">
                    <BarChart3 size={16} />
                    <span>Combinado</span>
                  </Stack>
                } 
              />
            </Tabs>
            
            <Tabs 
              value={chartType} 
              onChange={(_, newValue) => setChartType(newValue)}
              sx={{ minWidth: 'fit-content' }}
            >
              <Tab value="bar" label="Barras" />
              <Tab value="line" label="Líneas" />
            </Tabs>
          </Stack>
        </Paper>

        {/* Contenido */}
        <Box>
          {chartMode === 'individual' ? (
            <Grid container spacing={3}>
              {properties.map((property, index) => (
                <Grid item xs={12} md={6} xl={4} key={property}>
                  {createIndividualChart(property, index)}
                </Grid>
              ))}
            </Grid>
          ) : (
            createCombinedChart()
          )}
        </Box>
      </DialogContent>
    </Dialog>
  );
};

export default ChartDialog;