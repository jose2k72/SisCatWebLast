import React from "react";
import { Grid, FormControl, InputLabel, Select, MenuItem, TextField, Divider, Typography } from "@mui/material";
import { FilterField, FilterOperator } from "@/components/property/property-search-params";
import { FIELD_LABELS, OPERATOR_LABELS, isNumericField } from "./constants";

interface CriteriaFieldsetProps {
  title: string;
  fieldValue: FilterField;
  setFieldValue: (value: FilterField) => void;
  operatorValue: FilterOperator;
  setOperatorValue: (value: FilterOperator) => void;
  value: string;
  setValue: (value: string) => void;
  value2: string;
  setValue2: (value: string) => void;
  showDivider?: boolean;
}

/**
 * Componente reutilizable para criterios de búsqueda
 * @param {CriteriaFieldsetProps} props - Propiedades del componente
 * @returns {JSX.Element} Conjunto de campos para un criterio
 */
export function CriteriaFieldset({
  title,
  fieldValue,
  setFieldValue,
  operatorValue,
  setOperatorValue,
  value,
  setValue,
  value2,
  setValue2,
  showDivider = false
}: CriteriaFieldsetProps) {
  return (
    <>
      {showDivider && (
        <Grid item xs={12}>
          <Divider sx={{ my: 1 }} />
        </Grid>
      )}
      
      <Grid item xs={12}>
        <Typography variant="subtitle1" fontWeight="bold" color="primary">
          {title}
        </Typography>
      </Grid>
      
      <Grid item xs={12} md={4}>
        <FormControl fullWidth>
          <InputLabel>Campo</InputLabel>
          <Select
            value={fieldValue}
            onChange={(e) => setFieldValue(e.target.value as FilterField)}
            label="Campo"
          >
            {Object.values(FilterField).map((field) => (
              <MenuItem key={field} value={field}>
                {FIELD_LABELS[field]}
              </MenuItem>
            ))}
          </Select>
        </FormControl>
      </Grid>
      
      <Grid item xs={12} md={3}>
        <FormControl fullWidth>
          <InputLabel>Operador</InputLabel>
          <Select
            value={operatorValue}
            onChange={(e) => setOperatorValue(e.target.value as FilterOperator)}
            label="Operador"
          >
            {Object.values(FilterOperator).map((op) => (
              <MenuItem key={op} value={op}>
                {OPERATOR_LABELS[op]}
              </MenuItem>
            ))}
          </Select>
        </FormControl>
      </Grid>
      
      <Grid item xs={12} md={operatorValue === FilterOperator.Between ? 2.5 : 5}>
        <TextField
          fullWidth
          label="Valor"
          value={value}
          onChange={(e) => setValue(e.target.value)}
          type={isNumericField(fieldValue) ? "number" : "text"}
          required
        />
      </Grid>
      
      {operatorValue === FilterOperator.Between && (
        <Grid item xs={12} md={2.5}>
          <TextField
            fullWidth
            label="Valor Final"
            value={value2}
            onChange={(e) => setValue2(e.target.value)}
            type={isNumericField(fieldValue) ? "number" : "text"}
            required
          />
        </Grid>
      )}
    </>
  );
}
