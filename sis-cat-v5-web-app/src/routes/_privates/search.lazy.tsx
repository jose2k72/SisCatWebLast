"use client"

import type React from "react"
import { createLazyFileRoute } from "@tanstack/react-router"
import { Box, Paper, Typography, Tabs, Tab, Button, Drawer, IconButton } from "@mui/material"
import { useState } from "react"
import PropertiesTable from "../../components/property/properties-table"
import { useQueryStates } from "nuqs"
import { propertySearchParams, hasActiveSearchParams } from "../../lib/utils/property-search-params"
import ExactSearchForm from "@/components/property/forms/exact-search-form"
import NeighborhoodSearchForm from "@/components/property/forms/neighborhood-search-form"
import PersonSearchForm from "@/components/property/forms/person-search-form"
import { FilterIcon, X, Search, Users, MapPin } from "lucide-react"

export const Route = createLazyFileRoute("/_privates/search")({
  component: RouteComponent,
})

function RouteComponent() {
  const [propertyParams] = useQueryStates(propertySearchParams)
  const hasFilters = hasActiveSearchParams(propertyParams)
  const [tabValue, setTabValue] = useState(0)
  const [drawerOpen, setDrawerOpen] = useState(false)

  const handleTabChange = (_: React.SyntheticEvent, newValue: number) => {
    setTabValue(newValue)
  }

  const toggleDrawer = (open: boolean) => () => {
    setDrawerOpen(open)
  }

  return (
    <Box component="main" sx={{ p: 3 }}>
      <Box sx={{ display: "flex", justifyContent: "space-between", alignItems: "center", mb: 3 }}>
        <Typography variant="h4">
          Búsqueda de Propiedades
        </Typography>
        <Button 
          variant="contained" 
          startIcon={<FilterIcon />}
          onClick={toggleDrawer(true)}
          sx={{
            backgroundColor: 'secondary.main',
            color: 'secondary.contrastText',
            '&:hover': {
              backgroundColor: 'secondary.dark',
            }
          }}
        >
          Filtros
        </Button>
      </Box>
      
      <Drawer
        anchor="left"
        open={drawerOpen}
        onClose={toggleDrawer(false)}
        PaperProps={{
          sx: {
            width: { xs: '100%', sm: 400 },
            p: 0
          }
        }}
      >
        <Box sx={{ p: 2, display: 'flex', justifyContent: 'space-between', alignItems: 'center', borderBottom: 1, borderColor: 'divider' }}>
          <Typography variant="h6" color="primary.main">
            Filtros de Búsqueda
          </Typography>
          <IconButton onClick={toggleDrawer(false)} size="small">
            <X />
          </IconButton>
        </Box>
        
        <Box sx={{ p: 2 }}>
          <Tabs 
            value={tabValue} 
            onChange={handleTabChange} 
            aria-label="search tabs"
            variant="scrollable"
            scrollButtons="auto"
            allowScrollButtonsMobile
          >
            <Tab 
              icon={<Search size={18} />} 
              iconPosition="start" 
              label="Exacta" 
              sx={{ minHeight: "48px" }}
            />
            <Tab 
              icon={<Users size={18} />} 
              iconPosition="start" 
              label="Por Persona" 
              sx={{ minHeight: "48px" }}
            />
            <Tab 
              icon={<MapPin size={18} />} 
              iconPosition="start" 
              label="Por Barrio" 
              sx={{ minHeight: "48px" }}
            />
          </Tabs>
          
          <Box sx={{ mt: 3 }}>
            {tabValue === 0 && <ExactSearchForm />}
            {tabValue === 1 && <PersonSearchForm />}
            {tabValue === 2 && <NeighborhoodSearchForm />}
          </Box>
        </Box>
      </Drawer>
      
      <Paper elevation={3} sx={{ p: 2, borderRadius: 2, width: '100%' }}>
        {hasFilters ? (
          <PropertiesTable />
        ) : (
          <Box sx={{ py: 8, textAlign: 'center' }}>
            <Typography variant="h6" color="text.secondary" gutterBottom>
              No hay resultados para mostrar
            </Typography>
            <Typography variant="body1" color="text.secondary">
              Utiliza los filtros para buscar propiedades
            </Typography>
            <Button 
              variant="contained" 
              sx={{ mt: 3 }}
              onClick={toggleDrawer(true)}
              startIcon={<FilterIcon />}
            >
              Abrir Filtros
            </Button>
          </Box>
        )}
      </Paper>
    </Box>
  )
}

