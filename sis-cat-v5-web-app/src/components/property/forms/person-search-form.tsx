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
  Box
} from "@mui/material"
import { useQueryStates } from "nuqs"
import { propertySearchParams, SearchType } from "@/components/property/property-search-params"
import { toast } from "react-toastify"
import { useNomenclatorStates } from "@/lib/api/services/nomenclator-service/queries"
import { Search } from "lucide-react"

interface PersonSearchFormProps {
  onComplete?: () => void;
}

export default function PersonSearchForm({ onComplete }: PersonSearchFormProps) {
  const [query, setQuery] = useQueryStates(propertySearchParams)
  const { data: states, isLoading: loadingStates } = useNomenclatorStates()

  const onSubmit = (e: React.FormEvent<HTMLFormElement>) => {
    e.preventDefault()
    const formData = new FormData(e.currentTarget)
    const data = Object.fromEntries(formData)

    if (!data.Name && !data.Identification) {
      toast.error("Debe proporcionar un Nombre o una Identificación")
      return
    }
    if (!data.InitialFiscalYear) {
      toast.error("El Año Fiscal Inicial es requerido")
      return
    }

    // Determinar el tipo de búsqueda basado en los checkboxes
    let searchType: SearchType = "propietario-contribuyente";
    if (data.IsContributor === "on" && data.IsOwner !== "on") {
      searchType = "contribuyente";
    } else if (data.IsContributor !== "on" && data.IsOwner === "on") {
      searchType = "propietario";
    }

    setQuery({
      ...data,
      SearchType: searchType,
      InitialFiscalYear: data.InitialFiscalYear ? Number.parseInt(data.InitialFiscalYear as string) : null,
      FinalFiscalYear: data.FinalFiscalYear ? Number.parseInt(data.FinalFiscalYear as string) : null,
      StateId: data.StateId ? Number.parseInt(data.StateId as string) : null,
      IsContributor: data.IsContributor === "on",
      IsOwner: data.IsOwner === "on",
    })
    
    if (onComplete) {
      onComplete();
    }
  }

  return (
    <form onSubmit={onSubmit}>
      <Grid container spacing={2}>
        <Grid item xs={12} sm={6}>
          <TextField name="Name" label="Nombre" fullWidth variant="outlined" defaultValue={query.Name || ""} />
        </Grid>
        <Grid item xs={12} sm={6}>
          <TextField
            name="Identification"
            label="Identificación"
            fullWidth
            variant="outlined"
            defaultValue={query.Identification || ""}
          />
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
        <Grid item xs={12} sm={6}>
          <FormControlLabel
            control={<Checkbox name="IsContributor" defaultChecked={query.IsContributor as boolean} />}
            label="Buscar como Contribuyente"
          />
        </Grid>
        <Grid item xs={12} sm={6}>
          <FormControlLabel
            control={<Checkbox name="IsOwner" defaultChecked={query.IsOwner as boolean} />}
            label="Buscar como Propietario"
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

