import React, { useMemo } from 'react';
import { 
  Select, 
  MenuItem, 
  FormControl, 
  InputLabel, 
  SelectProps,
  FormHelperText,
  SelectChangeEvent
} from '@mui/material';
import { useAuthUtils } from '@/lib/hooks/use-auth-utils';

interface YearInputProps extends Omit<SelectProps, 'onChange'> {
  startYear?: number;
  endYear?: number;
  label?: string;
  helperText?: string;
  required?: boolean;
  onChange?: (year: number | null) => void;
  useSystemFiscalYear?: boolean; // Nueva prop para usar año fiscal del sistema como base
}

export default function YearInput({
  startYear = 2000,
  endYear,
  label = "Año",
  helperText,
  required = false,
  value,
  onChange,
  useSystemFiscalYear = false,
  ...selectProps
}: YearInputProps) {
  const { getAnnoFiscal } = useAuthUtils();
  
  // Usar año fiscal del sistema si se especifica, sino usar año actual
  const defaultEndYear = useMemo(() => {
    if (endYear !== undefined) return endYear;
    return useSystemFiscalYear ? getAnnoFiscal() : new Date().getFullYear();
  }, [endYear, useSystemFiscalYear, getAnnoFiscal]);
  
  // Generar el rango de años una sola vez
  const yearOptions = useMemo(() => {
    const years = [];
    for (let year = defaultEndYear; year >= startYear; year--) {
      years.push(year);
    }
    return years;
  }, [startYear, defaultEndYear]);
  
  const handleChange = (e: SelectChangeEvent<unknown>) => {
    const selectedValue = e.target.value;
    if (onChange) {
      if (selectedValue === '') {
        onChange(null);
      } else {
        onChange(Number(selectedValue));
      }
    }
  };

  return (
    <FormControl fullWidth required={required} error={selectProps.error}>
      <InputLabel id={`${selectProps.id || 'year-input'}-label`}>{label}</InputLabel>
      <Select
        labelId={`${selectProps.id || 'year-input'}-label`}
        value={value ?? ''}
        label={label}
        onChange={handleChange}
        {...selectProps}
      >
        {!required && (
          <MenuItem value="">
            <em>Ninguno</em>
          </MenuItem>
        )}
        {yearOptions.map(year => (
          <MenuItem key={year} value={year}>
            {year}
          </MenuItem>
        ))}
      </Select>
      {helperText && <FormHelperText>{helperText}</FormHelperText>}
    </FormControl>
  );
}
