import { Box, Paper, Typography, Button, Dialog, DialogTitle, DialogContent, Tooltip, IconButton, useTheme, useMediaQuery, } from "@mui/material"
import { useState } from "react"
import ResponsivePropertiesTable from "../../components/property/responsive-properties-table"
import { useQueryStates } from "nuqs"
import { propertySearchParams } from "./property-search-params"
import ExactSearchForm from "@/components/property/forms/exact-search-form"
import NeighborhoodSearchForm from "@/components/property/forms/neighborhood-search-form"
import PersonSearchForm from "@/components/property/forms/person-search-form"
import AdvancedSearchForm from "@/components/property/forms/advanced-search-form"
import { Search, Users, MapPin, X, FilterIcon, Info } from "lucide-react"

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

  const getFormInfo = () => {
    switch (activeForm) {
      case 'exact':
        return {
          title: "Búsqueda Exacta",
          description: 'Busque propiedades usando códigos específicos, direcciones o identificadores únicos'
        }
      case 'person':
        return {
          title: "Búsqueda por Persona",
          description: 'Busque propiedades por nombre o identificación del contribuyente o propietario'
        }
      case 'neighborhood':
        return {
          title: "Búsqueda por Barrio",
          description: 'Busque todas las propiedades ubicadas en un barrio o sector específico'
        }
      case 'advanced':
        return {
          title: "Búsqueda Avanzada",
          description: 'Realice búsquedas personalizadas combinando múltiples criterios con operadores lógicos'
        }
      default:
        return {
          title: "Búsqueda",
          description: 'Información de búsqueda'
        }
    }
  }

  const formInfo = getFormInfo()

  return (
    <Box component="main" sx={{ 
      p: { xs: 2, sm: 3 }, 
      height: '100%', 
      width: '100%',
      maxWidth: { xs: '100%', lg: 1400 }, // Más espacio en pantallas grandes
      margin: '0 auto' // Centrar el contenido
    }}>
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
          {Boolean(propertyParams.SearchType) && (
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
        
        <Box sx={{ 
          display: 'flex', 
          justifyContent: 'flex-end', 
          gap: { xs: 1, sm: 2 },
          flexWrap: 'wrap'
        }}>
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
      
      <Paper elevation={3} sx={{ 
        p: 0, 
        borderRadius: 2, 
        width: '100%', 
        minHeight: { xs: '300px', md: '500px' },
        overflow: 'hidden' // Para mejor manejo del contenido
      }}>
        {!!propertyParams.SearchType ? (
          <ResponsivePropertiesTable />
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
          color: 'primary.contrastText',
          mb: 3,
        }}>
          <Box sx={{ display: 'flex', alignItems: 'center', gap: 1 }}>
            <Typography variant="h6">
              {formInfo.title}
            </Typography>
            <Tooltip title={formInfo.description} arrow>
              <IconButton size="small" sx={{ color: 'primary.contrastText' }}>
                <Info size={18} />
              </IconButton>
            </Tooltip>
          </Box>
          <IconButton onClick={handleCloseForm} size="small" sx={{ color: 'primary.contrastText' }}>
            <X />
          </IconButton>
        </DialogTitle>
        <DialogContent sx={{ pb: 3 }}>
          {renderFormContent()}
        </DialogContent>
      </Dialog>
    </Box>
  )
}

