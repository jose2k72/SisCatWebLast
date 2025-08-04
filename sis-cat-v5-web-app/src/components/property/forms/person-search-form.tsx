import type React from "react"
import {
  TextField,
  Button,
  Grid,
  FormControlLabel,
  Checkbox,
  Select,
  MenuItem,
  FormControl,
  InputLabel,
  Box,
  Alert,
  Paper,
  Typography,
  Chip,
  Stack
} from "@mui/material"
import { useQueryStates } from "nuqs"
import { propertySearchParams, SearchType } from "@/components/property/property-search-params"
import { toast } from "react-toastify"
import { useNomenclatorStates } from "@/lib/api/services/nomenclator-service/queries"
import { Search, Users, Shield } from "lucide-react"
import YearInput from "@/components/inputs/year-input"
import { useFiscalYearDefaults, useFiscalYearValidation } from "@/lib/hooks/use-fiscal-year-defaults"
import { usePropertyPermissions } from "@/lib/hooks/use-property-permissions"
import { usePropertyValidation } from "@/lib/hooks/use-property-validation"
import { useState } from "react"

interface PersonSearchFormProps {
  onComplete?: () => void;
}

export default function PersonSearchForm({ onComplete }: PersonSearchFormProps) {
  const [query, setQuery] = useQueryStates(propertySearchParams)
  const { data: states, isLoading: loadingStates } = useNomenclatorStates()
  const { defaultInitialYear, defaultFinalYear } = useFiscalYearDefaults()
  const { isValidRange, getRangeErrorMessage } = useFiscalYearValidation()
  const { canSearchProperties, getActiveRestrictions } = usePropertyPermissions()
  const { validatePersonName, validateIdentification, validatePersonSearchForm } = usePropertyValidation()
  
  const [formData, setFormData] = useState({
    name: query.Name || '',
    identification: query.Identification || '',
    initialYear: query.InitialFiscalYear || defaultInitialYear,
    finalYear: query.FinalFiscalYear || defaultFinalYear,
    isContributor: query.IsContributor !== false, // Por defecto true
    isOwner: query.IsOwner === true, // Por defecto false
    stateId: query.StateId || '',
  })
  
  const restrictions = getActiveRestrictions()
  const hasRestrictions = restrictions.length > 0

  const onSubmit = (e: React.FormEvent<HTMLFormElement>) => {
    e.preventDefault()
    
    // Verificar permisos primero
    if (!canSearchProperties()) {
      toast.error("No tiene permisos para realizar búsquedas de propiedades")
      return
    }
    
    // Usar validador comprehensivo
    const validation = validatePersonSearchForm({
      name: formData.name,
      identification: formData.identification,
      initialYear: formData.initialYear,
      finalYear: formData.finalYear,
    })
    
    if (!validation.isValid) {
      validation.errors.forEach(error => toast.error(error))
      return
    }
    
    // Determinar el tipo de búsqueda basado en los checkboxes
    let searchType: SearchType = "propietario-contribuyente";
    if (formData.isContributor && !formData.isOwner) {
      searchType = "contribuyente";
    } else if (!formData.isContributor && formData.isOwner) {
      searchType = "propietario";
    }

    setQuery({
      SearchType: searchType,
      Name: formData.name || null,
      Identification: formData.identification || null,
      InitialFiscalYear: formData.initialYear,
      FinalFiscalYear: formData.finalYear,
      StateId: formData.stateId ? Number.parseInt(String(formData.stateId)) : null,
      IsContributor: formData.isContributor,
      IsOwner: formData.isOwner,
    })
    
    if (onComplete) {
      onComplete();
    }
  }

  return (
    <Box>
      {/* Alertas de permisos */}
      {hasRestrictions && (
        <Alert severity="warning" sx={{ mb: 3 }}>
          <Box sx={{ display: 'flex', alignItems: 'center', gap: 1 }}>
            <Shield size={16} />
            <Typography variant="body2">
              <strong>Acceso limitado:</strong> Sin permisos para: {restrictions.join(', ')}
            </Typography>
          </Box>
        </Alert>
      )}

      <form onSubmit={onSubmit}>
        <Grid container spacing={3}>
          {/* Datos de la persona */}
          <Grid item xs={12}>
            <Typography variant="subtitle2" gutterBottom color="primary">
              Información de la Persona
            </Typography>
          </Grid>
          
          <Grid item xs={12} sm={6}>
            <TextField 
              label="Nombre Completo"
              value={formData.name}
              onChange={(e) => setFormData(prev => ({ ...prev, name: e.target.value }))}
              fullWidth 
              variant="outlined"
              placeholder="Ej: ESPINOZA RAMÍREZ MARÍA PATRICIA"
              helperText="Nombre del contribuyente o propietario"
            />
          </Grid>
          
          <Grid item xs={12} sm={6}>
            <TextField
              label="Identificación (Cédula)"
              value={formData.identification}
              onChange={(e) => setFormData(prev => ({ ...prev, identification: e.target.value }))}
              fullWidth
              variant="outlined"
              placeholder="Ej: 001-150549-0017K"
              helperText="Cédula o identificación (sin guiones)"
            />
          </Grid>

          {/* Tipo de búsqueda */}
          <Grid item xs={12}>
            <Typography variant="subtitle2" gutterBottom color="primary">
              Tipo de Relación
            </Typography>
            <Stack direction={{ xs: 'column', sm: 'row' }} spacing={2}>
              <FormControlLabel
                control={
                  <Checkbox 
                    checked={formData.isContributor}
                    onChange={(e) => setFormData(prev => ({ ...prev, isContributor: e.target.checked }))}
                  />
                }
                label={
                  <Box sx={{ display: 'flex', alignItems: 'center', gap: 1 }}>
                    <Chip label="Contribuyente" size="small" color="primary" variant="outlined" />
                    <Typography variant="body2">Responsable del impuesto</Typography>
                  </Box>
                }
              />
              <FormControlLabel
                control={
                  <Checkbox 
                    checked={formData.isOwner}
                    onChange={(e) => setFormData(prev => ({ ...prev, isOwner: e.target.checked }))}
                  />
                }
                label={
                  <Box sx={{ display: 'flex', alignItems: 'center', gap: 1 }}>
                    <Chip label="Propietario" size="small" color="secondary" variant="outlined" />
                    <Typography variant="body2">Dueño legal del inmueble</Typography>
                  </Box>
                }
              />
            </Stack>
          </Grid>

          {/* Período fiscal */}
          <Grid item xs={12}>
            <Typography variant="subtitle2" gutterBottom color="primary">
              Período Fiscal
            </Typography>
          </Grid>
          
          <Grid item xs={12} sm={6}>
            <YearInput
              label="Año Fiscal Inicial"
              value={formData.initialYear}
              onChange={(year) => setFormData(prev => ({ ...prev, initialYear: year || defaultInitialYear }))}
              useSystemFiscalYear={true}
              required
              helperText="Año de inicio para la búsqueda"
            />
          </Grid>
          
          <Grid item xs={12} sm={6}>
            <YearInput
              label="Año Fiscal Final"
              value={formData.finalYear}
              onChange={(year) => setFormData(prev => ({ ...prev, finalYear: year || defaultFinalYear }))}
              useSystemFiscalYear={true}
              helperText="Año de fin (opcional)"
            />
          </Grid>

          {/* Filtros adicionales */}
          <Grid item xs={12}>
            <Typography variant="subtitle2" gutterBottom color="primary">
              Filtros Adicionales
            </Typography>
          </Grid>
          
          <Grid item xs={12}>
            <FormControl fullWidth>
              <InputLabel>Estado de la Propiedad</InputLabel>
              <Select 
                value={formData.stateId} 
                label="Estado de la Propiedad"
                onChange={(e) => setFormData(prev => ({ ...prev, stateId: e.target.value }))}
              >
                <MenuItem value="">
                  <em>Todos los estados</em>
                </MenuItem>
                {!loadingStates &&
                  states?.map((state) => (
                    <MenuItem key={state.id} value={state.id}>
                      {state.descripcion}
                    </MenuItem>
                  ))}
              </Select>
            </FormControl>
          </Grid>

          {/* Botón de búsqueda */}
          <Grid item xs={12}>
            <Box sx={{ 
              display: 'flex', 
              justifyContent: 'flex-end',
              pt: 2,
              borderTop: 1,
              borderColor: 'divider'
            }}>
              <Button 
                type="submit" 
                variant="contained" 
                color="primary" 
                startIcon={<Search />}
                size="large"
                sx={{ px: 4 }}
              >
                Buscar Propiedades
              </Button>
            </Box>
          </Grid>
        </Grid>
      </form>
    </Box>
  )
}

