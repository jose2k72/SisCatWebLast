import type React from "react"
import { Button, Grid, Select, MenuItem, FormControl, InputLabel, Box, Tooltip } from "@mui/material"
import { useQueryStates } from "nuqs"
import { propertySearchParams } from "@/components/property/property-search-params"
import { toast } from "react-toastify"
import { useNomenclatorStates, useNomenclatorNeighborhoods } from "@/lib/api/services/nomenclator-service/queries"
import { Search, FileBarChart } from "lucide-react"
import { useState } from "react"
import NeighborhoodResumeDialog from "@/components/statistics/dialogs/NeighborhoodResumeDialog"
import YearInput from "@/components/inputs/year-input"

interface NeighborhoodSearchFormProps {
  onComplete?: () => void;
}

export default function NeighborhoodSearchForm({ onComplete }: NeighborhoodSearchFormProps) {
  const [query, setQuery] = useQueryStates(propertySearchParams)
  const { data: states, isLoading: loadingStates } = useNomenclatorStates()
  const { data: neighborhoods, isLoading: loadingNeighborhoods } = useNomenclatorNeighborhoods()
  const [openResumeDialog, setOpenResumeDialog] = useState(false)
  
  // Estados locales controlados
  const [selectedNeighborhoodId, setSelectedNeighborhoodId] = useState<string | number>(query.NeighborhoodId || "")
  const [selectedStateId, setSelectedStateId] = useState<string | number>(query.StateId || "")
  const [initialYear, setInitialYear] = useState<number | null>(query.InitialFiscalYear ? Number(query.InitialFiscalYear) : null)
  const [finalYear, setFinalYear] = useState<number | null>(query.FinalFiscalYear ? Number(query.FinalFiscalYear) : null)

  // Función para buscar propiedades
  const handleSearch = () => {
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
      <Grid container spacing={2}>
        <Grid item xs={12}>
          <FormControl fullWidth>
            <InputLabel>Estado</InputLabel>
            <Select 
              value={selectedStateId} 
              label="Estado"
              onChange={(e) => setSelectedStateId(e.target.value)}
            >
              <MenuItem value="">
                <em>Ninguno</em>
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
        <Grid item xs={12}>
          <FormControl fullWidth>
            <InputLabel>Barrio</InputLabel>
            <Select 
              value={selectedNeighborhoodId} 
              label="Barrio"
              onChange={(e) => setSelectedNeighborhoodId(e.target.value)}
            >
              <MenuItem value="">
                <em>Ninguno</em>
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
        <Grid item xs={12} sm={6}>
          <YearInput
            label="Año Fiscal Inicial"
            value={initialYear}
            onChange={setInitialYear}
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
            helperText="Opcional, debe ser igual o mayor que el año inicial"
            startYear={initialYear || 2000}
          />
        </Grid>
        <Grid item xs={12}>
          <Box sx={{ display: 'flex', justifyContent: 'space-between' }}>
            <Tooltip title="Se usará el Año Fiscal Inicial para generar el resumen">
              <Button 
                variant="outlined" 
                color="secondary" 
                onClick={handleShowResume}
                startIcon={<FileBarChart />}
              >
                Resumen
              </Button>
            </Tooltip>
            <Button 
              variant="contained" 
              color="primary"
              onClick={handleSearch}
              startIcon={<Search />}
              size="large"
            >
              Buscar Propiedades
            </Button>
          </Box>
        </Grid>
      </Grid>

      <NeighborhoodResumeDialog 
        open={openResumeDialog} 
        onClose={() => setOpenResumeDialog(false)} 
        params={{
          IdBarrio: Number(selectedNeighborhoodId),
          AnnoFiscal: initialYear || new Date().getFullYear()
        }}
        neighborhoodName={selectedNeighborhood?.nombre || ""}
      />
    </>
  )
}

