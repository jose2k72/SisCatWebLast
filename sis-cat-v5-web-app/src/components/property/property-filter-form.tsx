'use client';

import * as React from 'react';
import Grid from '@mui/material/Grid';
import TextField from '@mui/material/TextField';
import Button from '@mui/material/Button';
import Checkbox from '@mui/material/Checkbox';
import FormGroup from '@mui/material/FormGroup';
import FormControlLabel from '@mui/material/FormControlLabel';
import FormControl from '@mui/material/FormControl';
import Typography from '@mui/material/Typography';
import { Box, Divider } from '@mui/material';
import { useQueryStates } from 'nuqs';
import { propertySearchParams, PropertySearchParams } from '../../lib/utils/property-search-params';
import { NomenclatorsFields } from './nomenclators-fields';
import { isNotEmpty } from '../../lib/utils/is-not-empty';

interface PropertiesFiltersFormProps {
  onClose: () => void;
}

export function PropertiesFiltersForm({ onClose }: PropertiesFiltersFormProps) {
  const [query, setQuery] = useQueryStates(propertySearchParams);

  const onSubmit = (event: React.FormEvent<HTMLFormElement>) => {
    event.preventDefault();

    const form = event.target as HTMLFormElement;
    const formData = new FormData(form);

    const newQuery: Partial<PropertySearchParams> = {};
    formData.forEach((value, key) => {
      if (isNotEmpty(value)) {
        // eslint-disable-next-line @typescript-eslint/no-explicit-any
        (newQuery as any)[key] = value;
      } else {
        // eslint-disable-next-line @typescript-eslint/no-explicit-any
        (newQuery as any)[key] = null;
      }
    });

    setQuery(newQuery);
    onClose();
  };

  return (
    <Box component="form" onSubmit={onSubmit}>
      <Grid container spacing={2}>
        <Grid item xs={12}>
          <Typography variant="subtitle1" color="primary.main" gutterBottom>Filtros Generales</Typography>
        </Grid>
        <Grid item xs={6}>
          <TextField
            fullWidth
            size="small"
            name="InitialFiscalYear"
            label="Año Inicial"
            type="number"
            defaultValue={query.InitialFiscalYear}
            InputLabelProps={{ shrink: true }}
          />
        </Grid>
        <Grid item xs={6}>
          <TextField
            fullWidth
            size="small"
            label="Año Final"
            name="FinalFiscalYear"
            type="number"
            defaultValue={query.FinalFiscalYear}
            InputLabelProps={{ shrink: true }}
          />
        </Grid>
        <NomenclatorsFields />
        <Grid item xs={12}>
          <Divider sx={{ my: 2 }} />
          <Typography variant="subtitle1" color="primary.main" gutterBottom>Búsqueda por Códigos</Typography>
        </Grid>
        <Grid item xs={12}>
          <TextField
            fullWidth
            name="SisCat"
            size="small"
            defaultValue={query.SisCat}
            label="SisCat"
            InputLabelProps={{ shrink: true }}
          />
        </Grid>
        <Grid item xs={6}>
          <TextField
            fullWidth
            name="Siscat4"
            size="small"
            defaultValue={query.Siscat4}
            label="SCN4"
            InputLabelProps={{ shrink: true }}
          />
        </Grid>
        <Grid item xs={6}>
          <TextField
            fullWidth
            name="NC"
            size="small"
            defaultValue={query.NC}
            label="NC"
            InputLabelProps={{ shrink: true }}
          />
        </Grid>
        <Grid item xs={6}>
          <TextField
            fullWidth
            name="MP"
            size="small"
            defaultValue={query.MP}
            label="MP"
            InputLabelProps={{ shrink: true }}
          />
        </Grid>
        <Grid item xs={6}>
          <TextField
            fullWidth
            name="NAP"
            size="small"
            defaultValue={query.NAP}
            label="NAP"
            InputLabelProps={{ shrink: true }}
          />
        </Grid>

        <Grid item xs={12}>
          <Divider sx={{ my: 2 }} />
          <Typography variant="subtitle1" color="primary.main" gutterBottom>Búsqueda por Contribuyente</Typography>
        </Grid>
        <Grid item xs={12}>
          <TextField
            fullWidth
            name="Name"
            size="small"
            defaultValue={query.Name}
            label="Nombre"
            InputLabelProps={{ shrink: true }}
          />
        </Grid>
        <Grid item xs={12}>
          <TextField
            fullWidth
            name="ID"
            size="small"
            defaultValue={query.ID}
            label="ID"
            InputLabelProps={{ shrink: true }}
          />
        </Grid>
        <Grid item xs={12}>
          <FormControl component="fieldset">
            <FormGroup row>
              <FormControlLabel
                control={<Checkbox defaultChecked={query.Contrib === true} name="Contrib" />}
                label="Contribuyente"
              />
              <FormControlLabel
                control={<Checkbox defaultChecked={query.Propiet === true} name="Propiet" />}
                label="Propietario"
              />
            </FormGroup>
          </FormControl>
        </Grid>
        <Grid item xs={12}>
          <Button
            type="submit"
            variant="contained"
            fullWidth
            sx={{
              mt: 2,
              backgroundColor: 'secondary.main',
              color: 'secondary.contrastText',
              '&:hover': {
                backgroundColor: 'secondary.dark',
              }
            }}
          >
            Aplicar Filtros
          </Button>
        </Grid>
      </Grid>
    </Box>
  );
}