import React from "react";
import { Grid, Typography, FormControl, InputLabel, Select, MenuItem, TextField, Divider } from "@mui/material";

interface AdditionalFiltersFieldsetProps {
  stateId: string;
  setStateId: (value: string) => void;
  neighborhoodId: string;
  setNeighborhoodId: (value: string) => void;
  initialFiscalYear: string;
  setInitialFiscalYear: (value: string) => void;
  finalFiscalYear: string;
  setFinalFiscalYear: (value: string) => void;
  states: any[] | undefined;
  loadingStates: boolean;
  neighborhoods: any[] | undefined;
  loadingNeighborhoods: boolean;
}

/**
 * Componente para los filtros adicionales de la búsqueda avanzada
 * @param {AdditionalFiltersFieldsetProps} props - Propiedades del componente
 */
export function AdditionalFiltersFieldset({
  stateId,
  setStateId,
  neighborhoodId,
  setNeighborhoodId,
  initialFiscalYear,
  setInitialFiscalYear,
  finalFiscalYear,
  setFinalFiscalYear,
  states,
  loadingStates,
  neighborhoods,
  loadingNeighborhoods
}: AdditionalFiltersFieldsetProps) {
  return (
    <>
      <Grid item xs={12}>
        <Divider sx={{ my: 1 }} />
        <Typography variant="subtitle1" fontWeight="bold" color="primary">
          Filtros Adicionales
        </Typography>
      </Grid>
      
      <Grid item xs={12} sm={6}>
        <FormControl fullWidth>
          <InputLabel>Estado</InputLabel>
          <Select
            value={stateId}
            onChange={(e) => setStateId(e.target.value)}
            label="Estado"
          >
            <MenuItem value="">
              <em>Ninguno</em>
            </MenuItem>
            {!loadingStates &&
              states?.map((state) => (
                <MenuItem key={state.id} value={state.id.toString()}>
                  {state.descripcion}
                </MenuItem>
              ))}
          </Select>
        </FormControl>
      </Grid>
      
      <Grid item xs={12} sm={6}>
        <FormControl fullWidth>
          <InputLabel>Barrio</InputLabel>
          <Select
            value={neighborhoodId}
            onChange={(e) => setNeighborhoodId(e.target.value)}
            label="Barrio"
          >
            <MenuItem value="">
              <em>Ninguno</em>
            </MenuItem>
            {!loadingNeighborhoods &&
              neighborhoods?.map((neighborhood) => (
                <MenuItem key={neighborhood.id} value={neighborhood.id.toString()}>
                  {neighborhood.nombre}
                </MenuItem>
              ))}
          </Select>
        </FormControl>
      </Grid>
      
      <Grid item xs={12} sm={6}>
        <TextField
          fullWidth
          label="Año Fiscal Inicial"
          type="number"
          value={initialFiscalYear}
          onChange={(e) => setInitialFiscalYear(e.target.value)}
          required
          helperText="Requerido para la búsqueda"
        />
      </Grid>
      
      <Grid item xs={12} sm={6}>
        <TextField
          fullWidth
          label="Año Fiscal Final"
          type="number"
          value={finalFiscalYear}
          onChange={(e) => setFinalFiscalYear(e.target.value)}
          helperText="Opcional, debe ser igual o mayor que el año inicial"
        />
      </Grid>
    </>
  );
}
