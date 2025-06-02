import { Box, Paper, Typography, Button, Dialog, DialogTitle, DialogContent, Tooltip, IconButton, useTheme, useMediaQuery, } from "@mui/material"
import { useState } from "react"
import PropertiesTable from "../../components/property/properties-table"
import { useQueryStates } from "nuqs"
import { propertySearchParams } from "./property-search-params"
import ExactSearchForm from "@/components/property/forms/exact-search-form"
import NeighborhoodSearchForm from "@/components/property/forms/neighborhood-search-form"
import PersonSearchForm from "@/components/property/forms/person-search-form"
import AdvancedSearchForm from "@/components/property/forms/advanced-search-form"
import { Search, Users, MapPin, X, FilterIcon } from "lucide-react"

export function SearchPage() {
  const theme = useTheme();
  const isMobile = useMediaQuery(theme.breakpoints.down('sm'));
  const [propertyParams, setPropertyParams] = useQueryStates(propertySearchParams)
  const [formDialogOpen, setFormDialogOpen] = useState(false)
  const [activeForm, setActiveForm] = useState<'exact' | 'person' | 'neighborhood' | 'advanced'>('exact')

  const handleOpenForm = (formType: 'exact' | 'person' | 'neighborhood' | 'advanced') => {
    setActiveForm(formType)
    setFormDialogOpen(true)
  }

  const handleCloseForm = () => {
    setFormDialogOpen(false)
  }

  const handleResetFilters = () => {
    setPropertyParams(null);
  }

  const renderFormContent = () => {
    switch (activeForm) {
      case 'exact':
        return <ExactSearchForm onComplete={handleCloseForm} />
      case 'person':
        return <PersonSearchForm onComplete={handleCloseForm} />
      case 'neighborhood':
        return <NeighborhoodSearchForm onComplete={handleCloseForm} />
      case 'advanced':
        return <AdvancedSearchForm onComplete={handleCloseForm} />
      default:
        return null
    }
  }

  const renderFormTitle = () => {
    switch (activeForm) {
      case 'exact':
        return "Búsqueda Exacta"
      case 'person':
        return "Búsqueda por Persona"
      case 'neighborhood':
        return "Búsqueda por Barrio"
      case 'advanced':
        return "Búsqueda Avanzada"
      default:
        return "Búsqueda"
    }
  }

  return (
    <Box component="main" sx={{ p: 3, height: '100%', width: isMobile ? 300 : 1200 }}>
      <Paper 
        elevation={3} 
        sx={{ 
          p: 3, 
          mb: 3, 
          borderRadius: 2, 
          backgroundColor: 'primary.main',
          color: 'primary.contrastText'
        }}
      >
        <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', mb: 2 }}>
          <Typography variant="h5" fontWeight="bold">
            Búsqueda de Propiedades
          </Typography>
          
          {/* Botón para resetear filtros - solo visible cuando hay filtros activos */}
          {!!propertyParams.SearchType && (
            <Button 
              variant="contained"
              color="error"
              onClick={handleResetFilters}
              sx={{
                backgroundColor: 'error.main',
                color: 'white',
                '&:hover': {
                  backgroundColor: 'error.dark',
                }
              }}
            >
              Limpiar Filtros
            </Button>
          )}
        </Box>
        
        <Box sx={{ display: 'flex', justifyContent: 'flex-end', gap: 2 }}>
          <Tooltip title="Búsqueda exacta por código SisCat, SCN4, etc.">
            <Button 
              variant="contained"
              startIcon={<Search size={18} />}
              onClick={() => handleOpenForm('exact')}
              sx={{
                backgroundColor: 'common.white',
                color: 'primary.main',
                '&:hover': {
                  backgroundColor: 'common.white',
                  opacity: 0.9
                }
              }}
            >
              Exacta
            </Button>
          </Tooltip>
          <Tooltip title="Búsqueda por contribuyente o propietario">
            <Button 
              variant="contained"
              startIcon={<Users size={18} />}
              onClick={() => handleOpenForm('person')}
              sx={{
                backgroundColor: 'common.white',
                color: 'primary.main',
                '&:hover': {
                  backgroundColor: 'common.white',
                  opacity: 0.9
                }
              }}
            >
              Por Persona
            </Button>
          </Tooltip>
          <Tooltip title="Búsqueda por barrio">
            <Button 
              variant="contained"
              startIcon={<MapPin size={18} />}
              onClick={() => handleOpenForm('neighborhood')}
              sx={{
                backgroundColor: 'common.white',
                color: 'primary.main',
                '&:hover': {
                  backgroundColor: 'common.white',
                  opacity: 0.9
                }
              }}
            >
              Por Barrio
            </Button>
          </Tooltip>
          <Tooltip title="Búsqueda avanzada con criterios personalizados">
            <Button 
              variant="contained"
              startIcon={<FilterIcon size={18} />}
              onClick={() => handleOpenForm('advanced')}
              sx={{
                backgroundColor: 'common.white',
                color: 'primary.main',
                '&:hover': {
                  backgroundColor: 'common.white',
                  opacity: 0.9
                }
              }}
            >
              Avanzada
            </Button>
          </Tooltip>
        </Box>
      </Paper>
      
      <Paper elevation={3} sx={{ p: 0, borderRadius: 2, width: '100%', minHeight: '400px' }}>
        {!!propertyParams.SearchType ? (
          <PropertiesTable />
        ) : (
          <Box 
            sx={{ 
              py: 8, 
              textAlign: 'center', 
              display: 'flex', 
              flexDirection: 'column', 
              justifyContent: 'center', 
              alignItems: 'center',
              height: '400px'
            }}
          >
            <Search size={64} color="#ccc" />
            <Typography variant="h5" color="text.secondary" gutterBottom sx={{ mt: 3 }}>
              Selecciona un tipo de búsqueda
            </Typography>
            <Typography variant="body1" color="text.secondary">
              Utiliza los filtros para buscar propiedades
            </Typography>
          </Box>
        )}
      </Paper>

      <Dialog 
        open={formDialogOpen} 
        onClose={handleCloseForm} 
        fullWidth 
        maxWidth={activeForm === 'advanced' ? "lg" : "md"}
        PaperProps={{
          sx: {
            borderRadius: 2
          }
        }}
      >
        <DialogTitle sx={{ 
          display: 'flex', 
          justifyContent: 'space-between', 
          alignItems: 'center',
          borderBottom: '1px solid',
          borderColor: 'divider',
          backgroundColor: 'primary.main',
          color: 'primary.contrastText'
        }}>
          <Typography variant="h6">
            {renderFormTitle()}
          </Typography>
          <IconButton onClick={handleCloseForm} size="small" sx={{ color: 'primary.contrastText' }}>
            <X />
          </IconButton>
        </DialogTitle>
        <DialogContent sx={{ pt: 3, pb: 3, mt: 1 }}>
          {renderFormContent()}
        </DialogContent>
      </Dialog>
    </Box>
  )
}

