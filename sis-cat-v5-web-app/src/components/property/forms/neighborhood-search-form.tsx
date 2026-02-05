import type React from "react"
import { 
  Button, 
  Grid, 
  Select, 
  MenuItem, 
  FormControl, 
  InputLabel, 
  Box, 
  Tooltip,
  Paper,
  Typography,
  Stack,
  Alert,
  Chip
} from "@mui/material"
import { useQueryStates } from "nuqs"
import { propertySearchParams } from "@/components/property/property-search-params"
import { toast } from "react-toastify"
import { useNomenclatorStates, useNomenclatorNeighborhoods } from "@/lib/api/services/nomenclator-service/queries"
import { Search, FileBarChart, MapPin, Shield } from "lucide-react"
import { useState } from "react"
import NeighborhoodResumeDialog from "@/components/statistics/dialogs/NeighborhoodResumeDialog"
import YearInput from "@/components/inputs/year-input"
import { useFiscalYearDefaults } from "@/lib/hooks/use-fiscal-year-defaults"
import { usePropertyPermissions } from "@/lib/hooks/use-property-permissions"

interface NeighborhoodSearchFormProps {
  onComplete?: () => void;
}

export default function NeighborhoodSearchForm({ onComplete }: NeighborhoodSearchFormProps) {
  const [query, setQuery] = useQueryStates(propertySearchParams)
  const { data: states, isLoading: loadingStates } = useNomenclatorStates()
  const { data: neighborhoods, isLoading: loadingNeighborhoods } = useNomenclatorNeighborhoods()
  const { defaultInitialYear, defaultFinalYear } = useFiscalYearDefaults()
  const { canSearchProperties, getActiveRestrictions } = usePropertyPermissions()
  const [openResumeDialog, setOpenResumeDialog] = useState(false)
  
  // Estados locales controlados con valores por defecto del sistema
  const [selectedNeighborhoodId, setSelectedNeighborhoodId] = useState<string | number>(query.NeighborhoodId || "")
  const [selectedStateId, setSelectedStateId] = useState<string | number>(query.StateId || "")
  const [initialYear, setInitialYear] = useState<number | null>(query.InitialFiscalYear || defaultInitialYear)
  const [finalYear, setFinalYear] = useState<number | null>(query.FinalFiscalYear || defaultFinalYear)
  
  const restrictions = getActiveRestrictions()
  const hasRestrictions = restrictions.length > 0

  // Función para buscar propiedades
  const handleSearch = () => {
    // Verificar permisos primero
    if (!canSearchProperties()) {
      toast.error("No tiene permisos para realizar búsquedas de propiedades")
      return
    }

    if (!selectedNeighborhoodId) {
      toast.error("Debe seleccionar un Barrio")
      return
    }
    if (initialYear === null) {
      toast.error("El Año Fiscal Inicial es requerido para la búsqueda")
      return
    }

    setQuery({
      SearchType: "neighborhood",
      InitialFiscalYear: initialYear,
      FinalFiscalYear: finalYear,
      StateId: selectedStateId ? Number.parseInt(String(selectedStateId)) : null,
      NeighborhoodId: selectedNeighborhoodId ? Number.parseInt(String(selectedNeighborhoodId)) : null,
    })
    
    if (onComplete) {
      onComplete();
    }
  }

  // Función para mostrar resumen
  const handleShowResume = () => {
    if (!selectedNeighborhoodId) {
      toast.error("Debe seleccionar un Barrio")
      return
    }
    if (initialYear === null) {
      toast.error("El Año Fiscal Inicial es requerido")
      return
    }

    setQuery({
      ...query,
      SearchType: null,
      InitialFiscalYear: initialYear,
      NeighborhoodId: Number.parseInt(String(selectedNeighborhoodId)),
    })

    setOpenResumeDialog(true)
  }

  // Validar que el año final sea posterior al inicial
  const validateFinalYear = (value: number | null) => {
    if (value !== null && initialYear !== null && value < initialYear) {
      toast.warning("El Año Fiscal Final debe ser igual o mayor que el Año Fiscal Inicial")
      return false
    }
    return true
  }

  // Get selected neighborhood name for the dialog
  const selectedNeighborhood = neighborhoods?.find(n => n.id === Number(selectedNeighborhoodId))

  return (
    <>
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

        <Grid container spacing={3}>
          {/* Filtros adicionales */}
          <Grid item xs={12}>
            <Typography variant="subtitle2" gutterBottom color="primary">
              Filtros Principales
            </Typography>
          </Grid>
          
          <Grid item xs={12} sm={6}>
            <FormControl fullWidth>
              <InputLabel>Estado de la Propiedad (Opcional)</InputLabel>
              <Select 
                value={selectedStateId} 
                label="Estado de la Propiedad (Opcional)"
                onChange={(e) => setSelectedStateId(e.target.value)}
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
            <FormControl fullWidth required>
              <InputLabel>Barrio</InputLabel>
              <Select 
                value={selectedNeighborhoodId} 
                label="Barrio"
                onChange={(e) => setSelectedNeighborhoodId(e.target.value)}
                error={!selectedNeighborhoodId}
              >
                <MenuItem value="">
                  <em>Seleccione un barrio</em>
                </MenuItem>
                {!loadingNeighborhoods &&
                  neighborhoods?.map((neighborhood) => (
                    <MenuItem key={neighborhood.id} value={neighborhood.id}>
                      <Stack direction="row" spacing={1} alignItems="center">
                        <Typography>{neighborhood.nombre}</Typography>
                        {selectedStateId && (
                          <Chip 
                            size="small" 
                            label={states?.find(s => s.id === Number(selectedStateId))?.descripcion} 
                            variant="outlined"
                          />
                        )}
                      </Stack>
                    </MenuItem>
                  ))}
              </Select>
            </FormControl>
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
              value={initialYear}
              onChange={setInitialYear}
              useSystemFiscalYear={true}
              required
              helperText="Año fiscal para la búsqueda"
              startYear={2000}
            />
          </Grid>
          
          <Grid item xs={12} sm={6}>
            <YearInput
              label="Año Fiscal Final"
              value={finalYear}
              onChange={(value) => {
                if (validateFinalYear(value)) {
                  setFinalYear(value);
                }
              }}
              useSystemFiscalYear={true}
              helperText="Opcional, debe ser igual o mayor que el año inicial"
              startYear={initialYear || 2000}
            />
          </Grid>

          {/* Acciones */}
          <Grid item xs={12}>
            <Box sx={{ 
              display: 'flex', 
              justifyContent: 'space-between',
              pt: 2,
              borderTop: 1,
              borderColor: 'divider',
              flexDirection: { xs: 'column', sm: 'row' },
              gap: 2
            }}>
              <Tooltip title="Generar resumen estadístico del barrio para el año fiscal inicial">
                <Button 
                  variant="outlined" 
                  color="secondary" 
                  onClick={handleShowResume}
                  startIcon={<FileBarChart />}
                  disabled={!selectedNeighborhoodId || !initialYear}
                  fullWidth={false}
                >
                  Resumen Estadístico
                </Button>
              </Tooltip>
              
              <Button 
                variant="contained" 
                color="primary"
                onClick={handleSearch}
                startIcon={<Search />}
                size="large"
                disabled={!selectedNeighborhoodId || !initialYear}
                sx={{ px: 4 }}
              >
                Buscar Propiedades
              </Button>
            </Box>
          </Grid>
        </Grid>
      </Box>

      <NeighborhoodResumeDialog 
        open={openResumeDialog} 
        onClose={() => setOpenResumeDialog(false)} 
        params={{
          IdBarrio: Number(selectedNeighborhoodId),
          AnnoFiscal: initialYear || defaultInitialYear
        }}
        neighborhoodName={selectedNeighborhood?.nombre || ""}
      />
    </>
  )
}

