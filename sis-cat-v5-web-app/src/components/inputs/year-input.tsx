import React, { useMemo } from 'react';
import { 
  Select, 
  MenuItem, 
  FormControl, 
  InputLabel, 
  SelectProps,
  FormHelperText
} from '@mui/material';

interface YearInputProps extends Omit<SelectProps, 'onChange'> {
  startYear?: number;
  endYear?: number;
  label?: string;
  helperText?: string;
  required?: boolean;
  onChange?: (year: number | null) => void;
}

export default function YearInput({
  startYear = 2000,
  endYear = new Date().getFullYear(),
  label = "Año",
  helperText,
  required = false,
  value,
  onChange,
  ...selectProps
}: YearInputProps) {
  
  // Generar el rango de años una sola vez
  const yearOptions = useMemo(() => {
    const years = [];
    for (let year = endYear; year >= startYear; year--) {
      years.push(year);
    }
    return years;
  }, [startYear, endYear]);
  
  // eslint-disable-next-line @typescript-eslint/no-explicit-any
  const handleChange = (e: any) => {
    const selectedValue = e.value;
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
