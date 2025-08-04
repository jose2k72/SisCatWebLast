import { createLazyFileRoute, useNavigate } from '@tanstack/react-router'
import Button from '@mui/material/Button'
import TextField from '@mui/material/TextField'
import Paper from '@mui/material/Paper'
import Grid from '@mui/material/Grid'
import Box from '@mui/material/Box'
import Typography from '@mui/material/Typography'
import CircularProgress from '@mui/material/CircularProgress'
import Alert from '@mui/material/Alert'
import { motion } from 'framer-motion'
import { getImageUrl } from '@/lib/utils/path-utils'
import { useAuth } from '@/lib/contexts/auth-context'
import { useState, useEffect } from 'react'

export const Route = createLazyFileRoute('/')({
  component: HomeComponent,
})

export function HomeComponent() {
  const navigate = useNavigate()
  const { login, isLoading, isAuthenticated } = useAuth()
  const [loginError, setLoginError] = useState<string>('')
  
  // Si ya está autenticado, redirigir a la página principal
  useEffect(() => {
    if (isAuthenticated) {
      // Usar window.location para evitar problemas de tipado estricto del router
      navigate({ to: '/home' });
    }
  }, [isAuthenticated])

  const handleSubmit = async (event: React.FormEvent<HTMLFormElement>) => {
    event.preventDefault()
    setLoginError('')
    
    const data = new FormData(event.currentTarget)
    const username = data.get('username') as string
    const password = data.get('password') as string

    if (!username || !password) {
      setLoginError('Por favor, complete todos los campos')
      return
    }

    try {
      const success = await login({ username, password })
      
      if (success) {
        navigate({ to: '/home' })
      } else {
        setLoginError('Credenciales inválidas. Use admin/admin')
      }
    } catch (error) {
      setLoginError('Error de conexión. Intente nuevamente.')
    }
  }

  return (
    <Grid
      container
      component={motion.main}
      initial={{ opacity: 0 }}
      animate={{ opacity: 1 }}
      transition={{ duration: 0.5 }}
      sx={{
        minHeight: '100vh',
        background:
          'linear-gradient(135deg, rgb(6, 32, 96) 0%, rgb(46, 60, 71) 100%)',
        alignItems: 'center',
        justifyContent: 'center',
        padding: { xs: 2, sm: 4 },
      }}
    >
      <Paper
        component={motion.div}
        elevation={6}
        initial={{ y: 50, opacity: 0 }}
        animate={{ y: 0, opacity: 1 }}
        transition={{ delay: 0.2, duration: 0.5 }}
        sx={{
          width: '100%',
          maxWidth: 450,
          overflow: 'hidden',
          padding: 4,
          borderRadius: 3,
          boxShadow: '0 8px 24px rgba(0, 0, 0, 0.1)',
        }}
      >
        <Grid
          container
          component="form"
          onSubmit={handleSubmit}
          noValidate
          spacing={3}
        >
          <Grid item xs={12} sx={{ display: 'flex', justifyContent: 'center' }}>
            <Box
              sx={{
                position: 'relative',
                width: '100%',
                maxWidth: 285,
                height: 142.5,
                overflow: 'hidden',
                borderRadius: 2,
                boxShadow: '0 4px 12px rgba(0, 0, 0, 0.1)',
              }}
            >
              <img
                src={getImageUrl("logo.jpg")}
                alt="Escudo de Managua"
                style={{
                  width: '100%',
                  height: '100%',
                  objectFit: 'contain',
                }}
              />
            </Box>
          </Grid>
          <Grid item xs={12}>
            <Typography
              component="h1"
              variant="h4"
              align="center"
              sx={{
                fontWeight: 700,
                color: 'primary.main',
                textShadow: '1px 1px 2px rgba(107, 224, 215, 0.3)',
              }}
            >
              SisCat
            </Typography>
          </Grid>
          
          {/* Mostrar error si existe */}
          {loginError && (
            <Grid item xs={12}>
              <Alert severity="error" sx={{ mb: 1 }}>
                {loginError}
              </Alert>
            </Grid>
          )}
          
          <Grid item xs={12}>
            <TextField
              required
              fullWidth
              id="username"
              label="Usuario"
              name="username"
              defaultValue="admin"
              autoFocus
              variant="outlined"
              disabled={isLoading}
            />
          </Grid>
          <Grid item xs={12}>
            <TextField
              required
              fullWidth
              name="password"
              label="Contraseña"
              type="password"
              id="password"
              defaultValue="admin"
              variant="outlined"
              disabled={isLoading}
            />
          </Grid>
          <Grid item xs={12}>
            <Button
              type="submit"
              fullWidth
              variant="contained"
              size="large"
              disabled={isLoading}
              sx={{
                mt: 2,
                py: 1.5,
                fontSize: '1rem',
                transition: 'all 0.2s ease-in-out',
                '&:hover': {
                  transform: 'translateY(-2px)',
                  boxShadow: '0 6px 12px rgba(107, 224, 215, 0.2)',
                },
                '&:disabled': {
                  opacity: 0.6,
                },
              }}
            >
              {isLoading ? (
                <Box sx={{ display: 'flex', alignItems: 'center', gap: 1 }}>
                  <CircularProgress size={20} color="inherit" />
                  Ingresando...
                </Box>
              ) : (
                'Ingresar'
              )}
            </Button>
          </Grid>
        </Grid>
      </Paper>
    </Grid>
  )
}
