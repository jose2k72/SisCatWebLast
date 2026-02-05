import React, { useState } from 'react';
import {
  Dialog, DialogTitle, DialogContent, DialogActions, Button, Tabs, Tab, Box,
  Typography, Paper, Grid, Stack, Chip, IconButton, useTheme, useMediaQuery
} from '@mui/material';
import {
  BarChart, Bar, XAxis, YAxis, CartesianGrid, Tooltip, Legend, ResponsiveContainer, 
  LineChart, Line, AreaChart, Area,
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

const COLORS = [
  'url(#gradient1)', 'url(#gradient2)', 'url(#gradient3)', 'url(#gradient4)', 
  'url(#gradient5)', 'url(#gradient6)', 'url(#gradient7)', 'url(#gradient8)',
  'url(#gradient9)', 'url(#gradient10)', 'url(#gradient11)', 'url(#gradient12)'
];

const SOLID_COLORS = [
  'rgb(6, 32, 96)',      // Azul oscuro principal
  'rgb(72, 209, 204)',   // Verde azulado (muy diferente)
  'rgb(65, 105, 225)',   // Azul real (contraste fuerte)
  'rgb(32, 178, 170)',   // Verde mar
  'rgb(106, 90, 205)',   // Azul pizarra (violáceo)
  'rgb(0, 206, 209)',    // Cian brillante
  'rgb(86, 179, 172)',   // Turquesa principal
  'rgb(70, 130, 180)',   // Azul acero
  'rgb(107, 224, 215)',  // Turquesa claro
  'rgb(0, 139, 139)',    // Turquesa oscuro
  'rgb(0, 51, 102)',     // Azul marino
  'rgb(135, 206, 235)'   // Azul celeste
];

const COMBINED_COLORS = [
  'url(#combinedGradient1)', 'url(#combinedGradient2)', 'url(#combinedGradient3)', 'url(#combinedGradient4)', 
  'url(#combinedGradient5)', 'url(#combinedGradient6)', 'url(#combinedGradient7)', 'url(#combinedGradient8)',
  'url(#combinedGradient9)', 'url(#combinedGradient10)', 'url(#combinedGradient11)', 'url(#combinedGradient12)'
];

// Para ejes Y - valores abreviados
const formatValue = (value: any): string => {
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

// Para tooltips - valores exactos detallados
const formatTooltipValue = (value: any): string => {
  if (value === null || value === undefined || isNaN(Number(value))) {
    return '-';
  }
  
  const numValue = Number(value);
  return numValue.toLocaleString('es-NI', { 
    minimumFractionDigits: 2, 
    maximumFractionDigits: 2 
  });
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
    const ChartComponent = chartType === 'bar' ? BarChart : AreaChart;
    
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
            <defs>
              <linearGradient id="gradient1" x1="0" y1="0" x2="0" y2="1">
                <stop offset="0%" stopColor="rgb(6, 32, 96)" />
                <stop offset="100%" stopColor="rgb(4, 22, 66)" />
              </linearGradient>
              <linearGradient id="gradient2" x1="0" y1="0" x2="0" y2="1">
                <stop offset="0%" stopColor="rgb(72, 209, 204)" />
                <stop offset="100%" stopColor="rgb(32, 178, 170)" />
              </linearGradient>
              <linearGradient id="gradient3" x1="0" y1="0" x2="0" y2="1">
                <stop offset="0%" stopColor="rgb(65, 105, 225)" />
                <stop offset="100%" stopColor="rgb(0, 51, 102)" />
              </linearGradient>
              <linearGradient id="gradient4" x1="0" y1="0" x2="0" y2="1">
                <stop offset="0%" stopColor="rgb(32, 178, 170)" />
                <stop offset="100%" stopColor="rgb(0, 139, 139)" />
              </linearGradient>
              <linearGradient id="gradient5" x1="0" y1="0" x2="0" y2="1">
                <stop offset="0%" stopColor="rgb(106, 90, 205)" />
                <stop offset="100%" stopColor="rgb(70, 130, 180)" />
              </linearGradient>
              <linearGradient id="gradient6" x1="0" y1="0" x2="0" y2="1">
                <stop offset="0%" stopColor="rgb(0, 206, 209)" />
                <stop offset="100%" stopColor="rgb(0, 139, 139)" />
              </linearGradient>
              <linearGradient id="gradient7" x1="0" y1="0" x2="0" y2="1">
                <stop offset="0%" stopColor="rgb(86, 179, 172)" />
                <stop offset="100%" stopColor="rgb(32, 178, 170)" />
              </linearGradient>
              <linearGradient id="gradient8" x1="0" y1="0" x2="0" y2="1">
                <stop offset="0%" stopColor="rgb(70, 130, 180)" />
                <stop offset="100%" stopColor="rgb(0, 51, 102)" />
              </linearGradient>
              <linearGradient id="gradient9" x1="0" y1="0" x2="0" y2="1">
                <stop offset="0%" stopColor="rgb(107, 224, 215)" />
                <stop offset="100%" stopColor="rgb(86, 179, 172)" />
              </linearGradient>
              <linearGradient id="gradient10" x1="0" y1="0" x2="0" y2="1">
                <stop offset="0%" stopColor="rgb(0, 139, 139)" />
                <stop offset="100%" stopColor="rgb(0, 51, 102)" />
              </linearGradient>
              <linearGradient id="gradient11" x1="0" y1="0" x2="0" y2="1">
                <stop offset="0%" stopColor="rgb(0, 51, 102)" />
                <stop offset="100%" stopColor="rgb(6, 32, 96)" />
              </linearGradient>
              <linearGradient id="gradient12" x1="0" y1="0" x2="0" y2="1">
                <stop offset="0%" stopColor="rgb(135, 206, 235)" />
                <stop offset="100%" stopColor="rgb(70, 130, 180)" />
              </linearGradient>
            </defs>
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
              formatter={(value: any) => [formatTooltipValue(value), property]}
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
              <Area 
                type="monotone"
                dataKey={property} 
                stroke={SOLID_COLORS[index % SOLID_COLORS.length]}
                strokeWidth={3}
                fill={COLORS[index % COLORS.length]}
                dot={{ fill: SOLID_COLORS[index % SOLID_COLORS.length], strokeWidth: 2, r: 5 }}
                activeDot={{ r: 7, stroke: SOLID_COLORS[index % SOLID_COLORS.length], strokeWidth: 2 }}
              />
            )}
          </ChartComponent>
        </ResponsiveContainer>
      </Paper>
    );
  };

  const createCombinedChart = () => {
    const ChartComponent = chartType === 'bar' ? BarChart : AreaChart;
    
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
            <defs>
              <linearGradient id="combinedGradient1" x1="0" y1="0" x2="0" y2="1">
                <stop offset="0%" stopColor="rgb(6, 32, 96)" />
                <stop offset="100%" stopColor="rgb(4, 22, 66)" />
              </linearGradient>
              <linearGradient id="combinedGradient2" x1="0" y1="0" x2="0" y2="1">
                <stop offset="0%" stopColor="rgb(72, 209, 204)" />
                <stop offset="100%" stopColor="rgb(32, 178, 170)" />
              </linearGradient>
              <linearGradient id="combinedGradient3" x1="0" y1="0" x2="0" y2="1">
                <stop offset="0%" stopColor="rgb(65, 105, 225)" />
                <stop offset="100%" stopColor="rgb(0, 51, 102)" />
              </linearGradient>
              <linearGradient id="combinedGradient4" x1="0" y1="0" x2="0" y2="1">
                <stop offset="0%" stopColor="rgb(32, 178, 170)" />
                <stop offset="100%" stopColor="rgb(0, 139, 139)" />
              </linearGradient>
              <linearGradient id="combinedGradient5" x1="0" y1="0" x2="0" y2="1">
                <stop offset="0%" stopColor="rgb(106, 90, 205)" />
                <stop offset="100%" stopColor="rgb(70, 130, 180)" />
              </linearGradient>
              <linearGradient id="combinedGradient6" x1="0" y1="0" x2="0" y2="1">
                <stop offset="0%" stopColor="rgb(0, 206, 209)" />
                <stop offset="100%" stopColor="rgb(0, 139, 139)" />
              </linearGradient>
              <linearGradient id="combinedGradient7" x1="0" y1="0" x2="0" y2="1">
                <stop offset="0%" stopColor="rgb(86, 179, 172)" />
                <stop offset="100%" stopColor="rgb(32, 178, 170)" />
              </linearGradient>
              <linearGradient id="combinedGradient8" x1="0" y1="0" x2="0" y2="1">
                <stop offset="0%" stopColor="rgb(70, 130, 180)" />
                <stop offset="100%" stopColor="rgb(0, 51, 102)" />
              </linearGradient>
              <linearGradient id="combinedGradient9" x1="0" y1="0" x2="0" y2="1">
                <stop offset="0%" stopColor="rgb(107, 224, 215)" />
                <stop offset="100%" stopColor="rgb(86, 179, 172)" />
              </linearGradient>
              <linearGradient id="combinedGradient10" x1="0" y1="0" x2="0" y2="1">
                <stop offset="0%" stopColor="rgb(0, 139, 139)" />
                <stop offset="100%" stopColor="rgb(0, 51, 102)" />
              </linearGradient>
              <linearGradient id="combinedGradient11" x1="0" y1="0" x2="0" y2="1">
                <stop offset="0%" stopColor="rgb(0, 51, 102)" />
                <stop offset="100%" stopColor="rgb(6, 32, 96)" />
              </linearGradient>
              <linearGradient id="combinedGradient12" x1="0" y1="0" x2="0" y2="1">
                <stop offset="0%" stopColor="rgb(135, 206, 235)" />
                <stop offset="100%" stopColor="rgb(70, 130, 180)" />
              </linearGradient>
            </defs>
            <CartesianGrid strokeDasharray="3 3" stroke="#e0e0e0" />
            <XAxis dataKey="Año" stroke="#666" fontSize={12} />
            <YAxis stroke="#666" fontSize={12} tickFormatter={formatValue} />
            <Tooltip 
              formatter={(value: any, name: string) => [formatTooltipValue(value), name]}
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
                  fill={COMBINED_COLORS[index % COMBINED_COLORS.length]}
                  radius={[2, 2, 0, 0]}
                />
              ) : (
                <Area 
                  key={column}
                  type="monotone" 
                  dataKey={column} 
                  stroke={SOLID_COLORS[index % SOLID_COLORS.length]}
                  strokeWidth={2}
                  fill={COMBINED_COLORS[index % COMBINED_COLORS.length]}
                  dot={{ fill: SOLID_COLORS[index % SOLID_COLORS.length], strokeWidth: 2, r: 4 }}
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
          background: 'linear-gradient(135deg, rgb(6, 32, 96) 0%, rgb(86, 179, 172) 100%)',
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