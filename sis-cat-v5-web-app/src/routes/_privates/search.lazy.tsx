"use client"

import type React from "react"
import { createLazyFileRoute } from "@tanstack/react-router"
import { Box, Paper, Typography, Button, Dialog, DialogTitle, DialogContent, Tooltip, IconButton } from "@mui/material"
import { useState } from "react"
import PropertiesTable from "../../components/property/properties-table"
import { useQueryStates } from "nuqs"
import { propertySearchParams, hasActiveSearchParams } from "../../lib/utils/property-search-params"
import ExactSearchForm from "@/components/property/forms/exact-search-form"
import NeighborhoodSearchForm from "@/components/property/forms/neighborhood-search-form"
import PersonSearchForm from "@/components/property/forms/person-search-form"
import { Search, Users, MapPin, X } from "lucide-react"

export const Route = createLazyFileRoute("/_privates/search")({
  component: RouteComponent,
})

function RouteComponent() {
  const [propertyParams] = useQueryStates(propertySearchParams)
  const hasFilters = hasActiveSearchParams(propertyParams)
  const [formDialogOpen, setFormDialogOpen] = useState(false)
  const [activeForm, setActiveForm] = useState<'exact' | 'person' | 'neighborhood'>('exact')

  const handleOpenForm = (formType: 'exact' | 'person' | 'neighborhood') => {
    setActiveForm(formType)
    setFormDialogOpen(true)
  }

  const handleCloseForm = () => {
    setFormDialogOpen(false)
  }

  const renderFormContent = () => {
    switch (activeForm) {
      case 'exact':
        return <ExactSearchForm onComplete={handleCloseForm} />
      case 'person':
        return <PersonSearchForm onComplete={handleCloseForm} />
      case 'neighborhood':
        return <NeighborhoodSearchForm onComplete={handleCloseForm} />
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
      default:
        return "Búsqueda"
    }
  }

  return (
    <Box component="main" sx={{ p: 3, height: '100%' }}>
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
        <Typography variant="h4" fontWeight="bold" sx={{ mb: 2 }}>
          Búsqueda de Propiedades
        </Typography>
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
        </Box>
      </Paper>
      
      <Paper elevation={3} sx={{ p: 0, borderRadius: 2, width: '100%', minHeight: '400px' }}>
        {hasFilters ? (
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
            <Box sx={{ display: 'flex', gap: 2, mt: 4 }}>
              <Button 
                variant="contained" 
                color="primary"
                startIcon={<Search size={18} />}
                onClick={() => handleOpenForm('exact')}
              >
                Búsqueda Exacta
              </Button>
              <Button 
                variant="outlined" 
                color="primary"
                startIcon={<Users size={18} />}
                onClick={() => handleOpenForm('person')}
              >
                Por Persona
              </Button>
              <Button 
                variant="outlined" 
                color="primary"
                startIcon={<MapPin size={18} />}
                onClick={() => handleOpenForm('neighborhood')}
              >
                Por Barrio
              </Button>
            </Box>
          </Box>
        )}
      </Paper>

      <Dialog 
        open={formDialogOpen} 
        onClose={handleCloseForm} 
        fullWidth 
        maxWidth="md"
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

