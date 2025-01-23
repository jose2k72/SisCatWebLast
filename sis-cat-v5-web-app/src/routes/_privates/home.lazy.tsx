import { motion } from 'framer-motion'
import Box from '@mui/material/Box'
import Card from '@mui/material/Card'
import Grid from '@mui/material/Grid'
import { CardContent, Button } from '@mui/material'
import Typography from '@mui/material/Typography'
import { MapIcon, Search } from 'lucide-react'
import { useNavigate, createLazyFileRoute } from '@tanstack/react-router'
import { getImageUrl } from '@/lib/utils/get-image-url'

export const Route = createLazyFileRoute('/_privates/home')({
  component: HomePage,
})

export default function HomePage() {
  const navigate = useNavigate()
  return (
    <Box
      sx={{
        display: 'flex',
        justifyContent: 'center',
        alignItems: 'center',
        minHeight: '100vh',
        padding: 2,
      }}
    >
      <Card
        component={motion.div}
        initial={{ y: 50, opacity: 0 }}
        animate={{ y: 0, opacity: 1 }}
        transition={{ delay: 0.2, duration: 0.5 }}
        sx={{
          maxWidth: 800,
          width: '100%',
          overflow: 'hidden',
          borderRadius: 3,
          boxShadow: '0 8px 24px rgba(0, 0, 0, 0.1)',
        }}
      >
        <Grid container>
          <Grid
            item
            xs={12}
            md={4}
            sx={{
              bgcolor: 'secondary.main',
              display: 'flex',
              flexDirection: 'column',
              alignItems: 'center',
              justifyContent: 'center',
              p: 4,
            }}
          >
            <Box
              sx={{
                position: 'relative',
                width: 109,
                height: 171,
                overflow: 'hidden',
                mb: 2,
              }}
            >
              <img
                src={getImageUrl("home.jpg")}
                alt="Escudo de Managua"
                style={{
                  width: '100%',
                  height: '100%',
                  objectFit: 'contain',
                }}
              />
            </Box>
            <Typography
              variant="h6"
              color="primary.main"
              align="center"
              sx={{ fontWeight: 600, mb: 2 }}
            >
              Alcaldía de Managua
            </Typography>
          </Grid>
          <Grid item xs={12} md={8}>
            <CardContent sx={{ textAlign: 'center', p: 4 }}>
              <Typography
                variant="h5"
                component="h1"
                color="primary.main"
                gutterBottom
                sx={{ fontWeight: 700 }}
              >
                Sistema de Gestión del Catastro Municipal
              </Typography>
              <Box
                component={motion.div}
                initial={{ width: 0 }}
                animate={{ width: '100%' }}
                transition={{ delay: 0.5, duration: 0.5 }}
                sx={{ height: 2, bgcolor: 'secondary.main', my: 2, mx: 'auto' }}
              />
              <Typography
                variant="h4"
                component={motion.div}
                initial={{ opacity: 0 }}
                animate={{ opacity: 1 }}
                transition={{ delay: 0.7, duration: 0.5 }}
                sx={{ fontWeight: 300, mb: 2, color: 'primary.main' }}
              >
                Bienvenidos
              </Typography>
              <Typography variant="body1" color="text.secondary" sx={{ mb: 3 }}>
                Acceda a información detallada sobre propiedades, realice
                trámites y consulte datos relacionados con el catastro municipal
                de Managua.
              </Typography>
              <Grid container spacing={2} justifyContent="center">
                <Grid item>
                  <Button
                    variant="contained"
                    color="secondary"
                    startIcon={<MapIcon />}
                    onClick={() => navigate({ to: '/map' })}
                    sx={{ fontWeight: 'bold' }}
                  >
                    Explorar Mapa
                  </Button>
                </Grid>
                <Grid item>
                  <Button
                    variant="outlined"
                    color="primary"
                    startIcon={<Search />}
                    onClick={() => navigate({ to: '/search' })}
                    sx={{ fontWeight: 'bold' }}
                  >
                    Búsqueda Avanzada
                  </Button>
                </Grid>
              </Grid>
            </CardContent>
          </Grid>
        </Grid>
      </Card>
    </Box>
  )
}
