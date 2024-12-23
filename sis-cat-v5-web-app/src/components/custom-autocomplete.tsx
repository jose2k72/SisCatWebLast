import * as React from 'react';
import TextField from '@mui/material/TextField';
import Autocomplete from '@mui/material/Autocomplete';
import CircularProgress from '@mui/material/CircularProgress';
import { SyntheticEvent, useState } from 'react';
import Box from '@mui/material/Box';

interface IOption {
  id: number;
  label?: string;
}

interface ICustomAutocompleteProps {
  id: string;
  label: string;
  width?: string | number;
  options: IOption[];
  loading: boolean;
  value: number | null;
  onChange: React.Dispatch<React.SetStateAction<number | null>>;
}

export const CustomAutocomplete: React.FC<ICustomAutocompleteProps> = ({ 
    id, 
    label, 
    width = 300, 
    options, 
    loading, 
    value, 
    onChange 
}) => {
  const [open, setOpen] = useState(false);

  const handleOpen = () => setOpen(true);
  const handleClose = () => setOpen(false);
  const handleChange = (_: SyntheticEvent<Element, Event>, newValue: IOption | null) => {
    onChange(newValue ? newValue.id : null);
  };

  return (
    <>
      <Autocomplete
        id={id}
        sx={{ width }}
        open={open}
        onOpen={handleOpen}
        onClose={handleClose}
        onChange={handleChange}
        isOptionEqualToValue={(option, value) => option.id === value?.id}
        getOptionLabel={(option) => option?.label || ''}
        renderOption={(props, option) => {
          return (
            <Box
              component="li"
              {...props}
              key={option.id}
            >
              {option.label}
            </Box>
          );
        }}
        options={options}
        loading={loading}
        renderInput={(params) => (
          <TextField
            {...params}
            label={label}
            size="small"
            slotProps={{
              input: {
                ...params.InputProps,
                endAdornment: (
                  <>
                    {loading ? <CircularProgress color="inherit" size={20} /> : null}
                    {params.InputProps.endAdornment}
                  </>
                ),
              },
              inputLabel:{
                shrink: true,
              }
            }}
          />
        )}
      />
      <input type="hidden" name={id} value={value as number | undefined} />
    </>
  );
};
