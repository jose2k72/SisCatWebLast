import { Outlet, createFileRoute, redirect } from '@tanstack/react-router'
import { Box, CircularProgress, Typography } from '@mui/material'
import { ResponsiveAppBar } from '../components/app-app-bar'
import { useAuth } from '@/lib/contexts/auth-context'
import { AuthService } from '@/lib/api/services/auth-service'

export const Route = createFileRoute('/_privates')({
  beforeLoad: () => {
    // Verificar autenticación antes de cargar cualquier ruta privada
    if (!AuthService.isAuthenticated()) {
      throw redirect({
        to: '/',
        search: {
          // Opcional: guardar la ruta a la que se quería acceder para redirigir después del login
          redirect: window.location.pathname,
        },
      })
    }
  },
  component: LayoutComponent,
})

function LayoutComponent() {
  const { isLoading, isAuthenticated, user } = useAuth()

  // Mostrar loading mientras se verifica la autenticación
  if (isLoading) {
    return (
      <Box
        sx={{
          display: 'flex',
          flexDirection: 'column',
          justifyContent: 'center',
          alignItems: 'center',
          minHeight: '100vh',
          background: 'linear-gradient(135deg, rgb(6, 32, 96) 0%, rgb(46, 60, 71) 100%)',
        }}
      >
        <CircularProgress size={60} sx={{ color: 'white', mb: 2 }} />
        <Typography variant="h6" sx={{ color: 'white' }}>
          Verificando autenticación...
        </Typography>
      </Box>
    )
  }

  // Si no está autenticado después del loading, no renderizar el contenido
  // (aunque el beforeLoad debería haber redirigido antes)
  if (!isAuthenticated || !user) {
    return (
      <Box
        sx={{
          display: 'flex',
          justifyContent: 'center',
          alignItems: 'center',
          minHeight: '100vh',
          background: 'linear-gradient(135deg, rgb(6, 32, 96) 0%, rgb(46, 60, 71) 100%)',
        }}
      >
        <Typography variant="h6" sx={{ color: 'white' }}>
          No autorizado. Redirigiendo...
        </Typography>
      </Box>
    )
  }

  return (
    <Box
      sx={{
        display: 'flex',
        flexDirection: 'column',
        minHeight: '100vh',
        background: 'linear-gradient(135deg, rgb(6, 32, 96) 0%, rgb(46, 60, 71) 100%)',
      }}
    >
      <ResponsiveAppBar />
      <Box
        component="main"
        sx={{
          flexGrow: 1,
          display: 'flex',
          flexDirection: 'column',
          justifyContent: 'center',
          alignItems: 'center',
          padding: { xs: 2, sm: 2 },
        }}
      >
        <Outlet />
      </Box>
    </Box>
  )
}
