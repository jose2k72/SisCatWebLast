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
          borderRadius: 3, 
          background: 'linear-gradient(135deg, rgb(6, 32, 96) 0%, rgb(86, 179, 172) 100%)',
          color: 'white',
          boxShadow: '0 8px 32px rgba(6, 32, 96, 0.3)',
          position: 'relative',
          overflow: 'hidden',
          '&::before': {
            content: '""',
            position: 'absolute',
            top: 0,
            left: 0,
            right: 0,
            bottom: 0,
            background: `
              url("data:image/svg+xml,%3Csvg width='40' height='40' xmlns='http://www.w3.org/2000/svg'%3E%3Cdefs%3E%3Cpattern id='dots' width='40' height='40' patternUnits='userSpaceOnUse'%3E%3Ccircle cx='20' cy='20' r='2' fill='rgba(107, 224, 215, 0.1)'/%3E%3C/pattern%3E%3C/defs%3E%3Crect width='100%25' height='100%25' fill='url(%23dots)' /%3E%3C/svg%3E")
            `,
            opacity: 0.3,
            pointerEvents: 'none'
          }
        }}
      >
        <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', mb: 2, position: 'relative', zIndex: 1 }}>
          <Typography variant="h5" fontWeight="bold" sx={{ textShadow: '2px 2px 4px rgba(0, 0, 0, 0.3)' }}>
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
          flexWrap: 'wrap',
          position: 'relative',
          zIndex: 1
        }}>
          <Tooltip title="Búsqueda exacta por código SisCat, SCN4, etc.">
            <Button 
              variant="contained"
              startIcon={<Search size={18} />}
              onClick={() => handleOpenForm('exact')}
              sx={{
                background: 'rgba(255, 255, 255, 0.2)',
                color: 'white',
                backdropFilter: 'blur(10px)',
                fontWeight: 'bold',
                textShadow: '1px 1px 2px rgba(0, 0, 0, 0.3)',
                '&:hover': {
                  background: 'rgba(255, 255, 255, 0.3)',
                  transform: 'translateY(-1px)',
                  boxShadow: '0 4px 12px rgba(255, 255, 255, 0.2)'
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
                background: 'rgba(255, 255, 255, 0.2)',
                color: 'white',
                backdropFilter: 'blur(10px)',
                fontWeight: 'bold',
                textShadow: '1px 1px 2px rgba(0, 0, 0, 0.3)',
                '&:hover': {
                  background: 'rgba(255, 255, 255, 0.3)',
                  transform: 'translateY(-1px)',
                  boxShadow: '0 4px 12px rgba(255, 255, 255, 0.2)'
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
                background: 'rgba(255, 255, 255, 0.2)',
                color: 'white',
                backdropFilter: 'blur(10px)',
                fontWeight: 'bold',
                textShadow: '1px 1px 2px rgba(0, 0, 0, 0.3)',
                '&:hover': {
                  background: 'rgba(255, 255, 255, 0.3)',
                  transform: 'translateY(-1px)',
                  boxShadow: '0 4px 12px rgba(255, 255, 255, 0.2)'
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
                background: 'rgba(255, 255, 255, 0.2)',
                color: 'white',
                backdropFilter: 'blur(10px)',
                fontWeight: 'bold',
                textShadow: '1px 1px 2px rgba(0, 0, 0, 0.3)',
                '&:hover': {
                  background: 'rgba(255, 255, 255, 0.3)',
                  transform: 'translateY(-1px)',
                  boxShadow: '0 4px 12px rgba(255, 255, 255, 0.2)'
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
          background: 'linear-gradient(135deg, rgb(6, 32, 96) 0%, rgb(86, 179, 172) 100%)',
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

