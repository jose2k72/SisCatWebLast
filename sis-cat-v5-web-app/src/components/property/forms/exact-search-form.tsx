import type React from "react"
import { TextField, Button, Grid, Select, MenuItem, FormControl, InputLabel, Box } from "@mui/material"
import { useQueryStates } from "nuqs"
import { propertySearchParams } from "@/components/property/property-search-params"
import { toast } from "react-toastify"
import { useNomenclatorStates, useNomenclatorNeighborhoods } from "@/lib/api/services/nomenclator-service/queries"
import { Search } from "lucide-react"

interface ExactSearchFormProps {
  onComplete?: () => void;
}

export default function ExactSearchForm({ onComplete }: ExactSearchFormProps) {
  const [query, setQuery] = useQueryStates(propertySearchParams)
  const { data: states, isLoading: loadingStates } = useNomenclatorStates()
  const { data: neighborhoods, isLoading: loadingNeighborhoods } = useNomenclatorNeighborhoods()

  const onSubmit = (e: React.FormEvent<HTMLFormElement>) => {
    e.preventDefault()
    const formData = new FormData(e.currentTarget)
    const data = Object.fromEntries(formData)

    if (!data.InitialFiscalYear) {
      toast.error("El Año Fiscal Inicial es requerido")
      return
    }

    setQuery({
      ...data,
      SearchType: "exact",
      InitialFiscalYear: data.InitialFiscalYear ? Number.parseInt(data.InitialFiscalYear as string) : null,
      FinalFiscalYear: data.FinalFiscalYear ? Number.parseInt(data.FinalFiscalYear as string) : null,
      StateId: data.StateId ? Number.parseInt(data.StateId as string) : null,
      NeighborhoodId: data.NeighborhoodId ? Number.parseInt(data.NeighborhoodId as string) : null,
    })
    
    if (onComplete) {
      onComplete();
    }
  }

  return (
    <form onSubmit={onSubmit}>
      <Grid container spacing={2}>
        <Grid item xs={12} sm={6}>
          <TextField
            name="SisCat"
            label="Código SisCat"
            fullWidth
            variant="outlined"
            defaultValue={query.SisCat || ""}
          />
        </Grid>
        <Grid item xs={12} sm={6}>
          <TextField name="Siscat4" label="SCN4" fullWidth variant="outlined" defaultValue={query.Siscat4 || ""} />
        </Grid>
        <Grid item xs={12} sm={6}>
          <TextField
            name="Ineter"
            label="Código Ineter"
            fullWidth
            variant="outlined"
            defaultValue={query.Ineter || ""}
          />
        </Grid>
        <Grid item xs={12} sm={6}>
          <TextField name="Address" label="Dirección" fullWidth variant="outlined" defaultValue={query.Address || ""} />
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
        <Grid item xs={12}>
          <Box sx={{ display: 'flex', justifyContent: 'flex-end' }}>
            <Button 
              type="submit" 
              variant="contained" 
              color="primary" 
              startIcon={<Search />}
              size="large"
            >
              Buscar
            </Button>
          </Box>
        </Grid>
      </Grid>
    </form>
  )
}

