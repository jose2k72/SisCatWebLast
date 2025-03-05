import type React from "react"
import { TextField, Button, Grid, Select, MenuItem, FormControl, InputLabel } from "@mui/material"
import { useQueryStates } from "nuqs"
import { propertySearchParams } from "@/lib/utils/property-search-params"
import { toast } from "react-toastify"
import { useNomenclatorStates, useNomenclatorNeighborhoods } from "@/lib/api/services/nomenclator-service/queries"

export default function NeighborhoodSearchForm() {
  const [query, setQuery] = useQueryStates(propertySearchParams)
  const { data: states, isLoading: loadingStates } = useNomenclatorStates()
  const { data: neighborhoods, isLoading: loadingNeighborhoods } = useNomenclatorNeighborhoods()

  const onSubmit = (e: React.FormEvent<HTMLFormElement>) => {
    e.preventDefault()
    const formData = new FormData(e.currentTarget)
    const data = Object.fromEntries(formData)

    if (!data.NeighborhoodId) {
      toast.error("Debe seleccionar un Barrio")
      return
    }
    if (!data.InitialFiscalYear) {
      toast.error("El Año Fiscal Inicial es requerido")
      return
    }

    setQuery({
      ...data,
      SearchType: "neighborhood",
      InitialFiscalYear: data.InitialFiscalYear ? Number.parseInt(data.InitialFiscalYear as string) : null,
      FinalFiscalYear: data.FinalFiscalYear ? Number.parseInt(data.FinalFiscalYear as string) : null,
      StateId: data.StateId ? Number.parseInt(data.StateId as string) : null,
      NeighborhoodId: data.NeighborhoodId ? Number.parseInt(data.NeighborhoodId as string) : null,
    })
  }

  const handleStatistics = () => {
    // Implementar lógica para mostrar estadísticas
    console.log("Mostrar estadísticas del barrio")
  }

  return (
    <form onSubmit={onSubmit}>
      <Grid container spacing={2}>
        <Grid item xs={12}>
          <FormControl fullWidth>
            <InputLabel>Estado</InputLabel>
            <Select name="StateId" defaultValue={query.StateId || ""} label="Estado">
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
            <Select name="NeighborhoodId" defaultValue={query.NeighborhoodId || ""} label="Barrio">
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
          <TextField
            name="InitialFiscalYear"
            label="Año Fiscal Inicial"
            type="number"
            fullWidth
            variant="outlined"
            defaultValue={query.InitialFiscalYear || ""}
            required
          />
        </Grid>
        <Grid item xs={12} sm={6}>
          <TextField
            name="FinalFiscalYear"
            label="Año Fiscal Final"
            type="number"
            fullWidth
            variant="outlined"
            defaultValue={query.FinalFiscalYear || ""}
          />
        </Grid>
        <Grid item xs={12}>
          <Button type="submit" variant="contained" color="primary" sx={{ mr: 2 }}>
            Buscar Propiedades
          </Button>
          <Button variant="outlined" color="secondary" onClick={handleStatistics}>
            Ver Estadísticas
          </Button>
        </Grid>
      </Grid>
    </form>
  )
}

