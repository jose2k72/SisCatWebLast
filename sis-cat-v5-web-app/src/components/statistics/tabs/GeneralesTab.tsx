import React from 'react';
import { Grid, Box, CircularProgress, Typography } from '@mui/material';
import { StatisticsData } from '../adapters/dataAdapters';
import StatisticsInfoCard from '../base/StatisticsInfoCard';

interface GeneralesTabProps {
  isLoading: boolean;
  isError: boolean;
  data: StatisticsData;
}

export default function GeneralesTab({ isLoading, isError, data }: GeneralesTabProps) {
  if (isLoading) {
    return <Box display="flex" justifyContent="center" p={4}><CircularProgress /></Box>;
  }
  
  if (isError) {
    return <Typography color="error">Error al cargar los datos</Typography>;
  }

  const { generalesData, ibiData, deudasData, terrenoData, edificacionesData } = data;
  
  return (
    <Grid container spacing={3}>
      {/* Primera fila */}
      <Grid item xs={12} md={6}>
        <StatisticsInfoCard 
          title="Información General"
          items={[
            { label: "Total de propiedades:", value: generalesData?.cantTotal || 0 },
            { label: "Superficie total:", value: `${generalesData?.superficieTotal?.toLocaleString() || 0} m²` },
            { label: "Superficie promedio:", value: `${generalesData?.superficiePredioPromedio?.toLocaleString() || 0} m²` },
            { label: "Predio más pequeño:", value: `${generalesData?.superficiePredioMasPequenno?.toLocaleString() || 0} m²` },
            { label: "Predio más grande:", value: `${generalesData?.superficiePredioMasGrande?.toLocaleString() || 0} m²` },
          ]}
        />
      </Grid>
      
      <Grid item xs={12} md={6}>
        <StatisticsInfoCard 
          title="Distribución de Propiedades"
          items={[
            { label: "Total de viviendas:", value: generalesData?.cantViviendas || 0 },
            { label: "No determinados:", value: generalesData?.cantUnknown || 0 },
            { label: "Otros usos:", value: generalesData?.cantOtrosUsos || 0 },
            { divider: true, label: "", value: "" },
            { subtitle: "Exenciones", label: "", value: "" },
            { label: "Jubilados:", value: generalesData?.cantJubilados || 0 },
            { label: "Casa habitación:", value: generalesData?.cantCasaHabitacion || 0 },
            { label: "Otros exentos:", value: generalesData?.cantExentos || 0 },
          ]}
        />
      </Grid>

      {/* Segunda fila */}
      <Grid item xs={12} md={6}>
        <StatisticsInfoCard 
          title="Información de IBI"
          items={[
            { label: "Valor total IBI:", value: `C$ ${ibiData?.valorTotalIBI?.toLocaleString() || 0}` },
            { label: "IBI potencial:", value: `C$ ${ibiData?.valorTotalIBIPotencial?.toLocaleString() || 0}` },
            { label: "Valor total terreno:", value: `C$ ${ibiData?.valorTotalTerreno?.toLocaleString() || 0}` },
            { label: "Valor total edificaciones:", value: `C$ ${ibiData?.valorTotalEdificaciones?.toLocaleString() || 0}` },
            { label: "Valor total maquinarias:", value: `C$ ${ibiData?.valorTotalMaquinarias?.toLocaleString() || 0}` },
          ]}
        />
      </Grid>
      
      <Grid item xs={12} md={6}>
        <StatisticsInfoCard 
          title="Información de Deudas"
          items={[
            { label: "Deuda total:", value: `C$ ${deudasData?.deudaTotal?.toLocaleString() || 0}` },
            { label: "Cantidad de deudores:", value: deudasData?.cantDeudores || 0 },
            { label: "Cantidad de solventes:", value: deudasData?.cantSolventes || 0 },
            { label: "Porcentaje de deudores:", value: deudasData?.cantDeudores && generalesData?.cantTotal ? 
              `${((deudasData.cantDeudores / generalesData.cantTotal) * 100).toFixed(1)}%` : '0%'
            },
          ]}
        />
      </Grid>
      
      {/* Tercera fila */}
      <Grid item xs={12} md={6}>
        <StatisticsInfoCard 
          title="Información de Terreno (CBU)"
          items={[
            { label: "CBU predominante:", value: terrenoData?.cbuPredominante ? 
              `C$ ${terrenoData.cbuPredominante?.toLocaleString()}` : 'No disponible'
            },
            { label: "Propiedades con CBU predominante:", value: terrenoData?.cbuPredominanteCant || 'No disponible' },
            { divider: true, label: "", value: "" },
            { subtitle: "Distribución por CBU", label: "", value: "" },
            { label: "CBU bajo (menos de 5 USD):", value: terrenoData?.cbuTerrenoBajo || 0 },
            { label: "CBU medio (5-20 USD):", value: terrenoData?.cbuTerrenoMedio || 0 },
            { label: "CBU alto (más de 20 USD):", value: terrenoData?.cbuTerrenoAlto || 0 },
            { label: "Terrenos baldíos:", value: terrenoData?.baldios || 0 },
          ]}
        />
      </Grid>
      
      <Grid item xs={12} md={6}>
        <StatisticsInfoCard 
          title="Información de Edificaciones"
          items={[
            { label: "CBU predominante:", value: edificacionesData?.cbuEdifPredominante ? 
              `C$ ${edificacionesData.cbuEdifPredominante?.toLocaleString()}` : 'No disponible'
            },
            { label: "Edificaciones con CBU predominante:", value: edificacionesData?.cbuEdifPredominanteCant || 'No disponible' },
            { divider: true, label: "", value: "" },
            { subtitle: "Distribución por Tipología", label: "", value: "" },
            { label: "Tipología baja (menos de C$ 2,500):", value: edificacionesData?.cbuEdificioBajo || 0 },
            { label: "Tipología media (C$ 2,500 - 5,074):", value: edificacionesData?.cbuEdificioMedio || 0 },
            { label: "Tipología alta (más de C$ 5,074):", value: edificacionesData?.cbuEdificioAlto || 0 },
          ]}
        />
      </Grid>
    </Grid>
  );
}
