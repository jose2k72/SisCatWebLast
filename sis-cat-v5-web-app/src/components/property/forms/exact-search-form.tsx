import type React from "react"
import { 
  TextField, 
  Button, 
  Grid, 
  Select, 
  MenuItem, 
  FormControl, 
  InputLabel, 
  Box, 
  Alert,
  Paper,
  Typography,
  Stack,
  Chip
} from "@mui/material"
import { useQueryStates } from "nuqs"
import { propertySearchParams } from "@/components/property/property-search-params"
import { toast } from "react-toastify"
import { useNomenclatorStates, useNomenclatorNeighborhoods } from "@/lib/api/services/nomenclator-service/queries"
import { Search, Hash, Shield, MapPin } from "lucide-react"
import YearInput from "@/components/inputs/year-input"
import { useFiscalYearDefaults, useFiscalYearValidation } from "@/lib/hooks/use-fiscal-year-defaults"
import { usePropertyPermissions } from "@/lib/hooks/use-property-permissions"
import { usePropertyValidation } from "@/lib/hooks/use-property-validation"
import { useState } from "react"

interface ExactSearchFormProps {
  onComplete?: () => void;
}

export default function ExactSearchForm({ onComplete }: ExactSearchFormProps) {
  const [query, setQuery] = useQueryStates(propertySearchParams)
  const { data: states, isLoading: loadingStates } = useNomenclatorStates()
  const { data: neighborhoods, isLoading: loadingNeighborhoods } = useNomenclatorNeighborhoods()
  const { defaultInitialYear, defaultFinalYear } = useFiscalYearDefaults()
  const { isValidRange, getRangeErrorMessage } = useFiscalYearValidation()
  const { canSearchProperties, getActiveRestrictions } = usePropertyPermissions()
  const { validateSisCat, validateIneter, validateAddress, validateExactSearchForm } = usePropertyValidation()
  
  const [formData, setFormData] = useState({
    sisCat: query.SisCat || '',
    siscat4: query.Siscat4 || '',
    ineter: query.Ineter || '',
    address: query.Address || '',
    initialYear: query.InitialFiscalYear || defaultInitialYear,
    finalYear: query.FinalFiscalYear || defaultFinalYear,
    stateId: query.StateId || '',
    neighborhoodId: query.NeighborhoodId || '',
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
    const validation = validateExactSearchForm({
      sisCat: formData.sisCat,
      siscat4: formData.siscat4,
      ineter: formData.ineter,
      address: formData.address,
      initialYear: formData.initialYear,
      finalYear: formData.finalYear,
    })
    
    if (!validation.isValid) {
      validation.errors.forEach(error => toast.error(error))
      return
    }

    setQuery({
      SearchType: "exact",
      SisCat: formData.sisCat || null,
      Siscat4: formData.siscat4 || null,
      Ineter: formData.ineter || null,
      Address: formData.address || null,
      InitialFiscalYear: formData.initialYear,
      FinalFiscalYear: formData.finalYear,
      StateId: formData.stateId ? Number.parseInt(String(formData.stateId)) : null,
      NeighborhoodId: formData.neighborhoodId ? Number.parseInt(String(formData.neighborhoodId)) : null,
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

      <Paper
        elevation={3}
        sx={{
          background: `
            linear-gradient(135deg, rgba(255, 255, 255, 0.98) 0%, rgba(107, 224, 215, 0.05) 100%)
          `,
          backdropFilter: 'blur(15px)',
          borderRadius: 3,
          border: '1px solid rgba(107, 224, 215, 0.3)',
          overflow: 'hidden',
          boxShadow: '0 8px 32px rgba(6, 32, 96, 0.1)'
        }}
      >
        <form onSubmit={onSubmit}>
        <Grid container spacing={3} sx={{ p: 3 }}>
          {/* Códigos de identificación */}
          <Grid item xs={12}>
            <Typography variant="subtitle2" gutterBottom color="primary">
              Códigos de Identificación
            </Typography>
            <Typography variant="caption" color="text.secondary" sx={{ mb: 2, display: 'block' }}>
              Ingrese al menos uno de los siguientes códigos para realizar la búsqueda
            </Typography>
          </Grid>
          
          <Grid item xs={12} sm={6}>
            <TextField
              label="Código SisCat"
              value={formData.sisCat}
              onChange={(e) => setFormData(prev => ({ ...prev, sisCat: e.target.value }))}
              fullWidth
              variant="outlined"
              placeholder="Ej: U1100103006002028X"
              helperText="Código único del sistema catastral"
              InputProps={{
                startAdornment: <Chip label="SisCat" size="small" sx={{ mr: 1 }} />
              }}
            />
          </Grid>
          
          <Grid item xs={12} sm={6}>
            <TextField 
              label="Código SCN4"
              value={formData.siscat4}
              onChange={(e) => setFormData(prev => ({ ...prev, siscat4: e.target.value }))}
              fullWidth 
              variant="outlined"
              placeholder="Ej: 1003_R103006002028_2024"
              helperText="Código del Sistema Catastral Nacional 4"
              InputProps={{
                startAdornment: <Chip label="SCN4" size="small" sx={{ mr: 1 }} />
              }}
            />
          </Grid>
          
          <Grid item xs={12} sm={6}>
            <TextField
              label="Código INETER"
              value={formData.ineter}
              onChange={(e) => setFormData(prev => ({ ...prev, ineter: e.target.value }))}
              fullWidth
              variant="outlined"
              placeholder="MP: 295231200037590 | NC: 53830106891616"
              helperText="Código del Instituto de Estudios Territoriales (MP o NC)"
              InputProps={{
                startAdornment: <Chip label="INETER" size="small" sx={{ mr: 1 }} />
              }}
            />
          </Grid>
          
          <Grid item xs={12} sm={6}>
            <TextField 
              label="Dirección"
              value={formData.address}
              onChange={(e) => setFormData(prev => ({ ...prev, address: e.target.value }))}
              fullWidth 
              variant="outlined"
              placeholder="Ej: INTERMEZZO DEL BOSQUE - DISTRITO 1"
              helperText="Dirección física de la propiedad"
              InputProps={{
                startAdornment: <MapPin size={16} style={{ marginRight: 8, color: 'gray' }} />
              }}
            />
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
              Filtros Adicionales (Opcional)
            </Typography>
          </Grid>
          
          <Grid item xs={12} sm={6}>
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
          
          <Grid item xs={12} sm={6}>
            <FormControl fullWidth>
              <InputLabel>Barrio</InputLabel>
              <Select 
                value={formData.neighborhoodId} 
                label="Barrio"
                onChange={(e) => setFormData(prev => ({ ...prev, neighborhoodId: e.target.value }))}
              >
                <MenuItem value="">
                  <em>Todos los barrios</em>
                </MenuItem>
                {!loadingNeighborhoods &&
                  neighborhoods?.map((neighborhood) => (
                    <MenuItem key={neighborhood.id} value={neighborhood.id}>
                      {neighborhood.nombre}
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
                sx={{ 
                  px: 4,
                  background: 'linear-gradient(135deg, rgb(6, 32, 96) 0%, rgb(4, 22, 66) 100%)',
                  color: 'white',
                  fontWeight: 'bold',
                  textShadow: '1px 1px 2px rgba(0, 0, 0, 0.3)',
                  boxShadow: '0 4px 15px rgba(6, 32, 96, 0.3)',
                  transition: 'all 0.3s ease',
                  '&:hover': {
                    background: 'linear-gradient(135deg, rgb(46, 60, 71) 0%, rgba(255, 255, 255, 0.2) 100%)',
                    color: 'white',
                    boxShadow: '0 6px 20px rgba(6, 32, 96, 0.4)',
                    transform: 'translateY(-2px)',
                  }
                }}
              >
                Buscar Propiedades
              </Button>
            </Box>
          </Grid>
        </Grid>
      </form>
      </Paper>
    </Box>
  )
}

