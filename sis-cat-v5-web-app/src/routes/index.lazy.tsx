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
        background: `
          linear-gradient(135deg, rgb(6, 32, 96) 0%, rgb(4, 22, 66) 25%, rgb(86, 179, 172) 75%, rgb(107, 224, 215) 100%),
          radial-gradient(circle at 20% 80%, rgba(107, 224, 215, 0.3) 0%, transparent 50%),
          radial-gradient(circle at 80% 20%, rgba(6, 32, 96, 0.3) 0%, transparent 50%)
        `,
        alignItems: 'center',
        justifyContent: 'center',
        padding: { xs: 2, sm: 4 },
        position: 'relative',
        '&::before': {
          content: '""',
          position: 'absolute',
          top: 0,
          left: 0,
          right: 0,
          bottom: 0,
          background: `
            url("data:image/svg+xml,%3Csvg width='100' height='100' xmlns='http://www.w3.org/2000/svg'%3E%3Cdefs%3E%3Cpattern id='grid' width='100' height='100' patternUnits='userSpaceOnUse'%3E%3Cpath d='M 100 0 L 0 0 0 100' fill='none' stroke='rgba(107, 224, 215, 0.1)' stroke-width='1'/%3E%3C/pattern%3E%3C/defs%3E%3Crect width='100%25' height='100%25' fill='url(%23grid)' /%3E%3C/svg%3E")
          `,
          opacity: 0.1,
          pointerEvents: 'none'
        }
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
          background: `
            linear-gradient(135deg, rgba(255, 255, 255, 0.95) 0%, rgba(255, 255, 255, 0.9) 100%)
          `,
          backdropFilter: 'blur(20px)',
          border: '1px solid rgba(107, 224, 215, 0.3)',
          boxShadow: `
            0 8px 32px rgba(6, 32, 96, 0.3),
            inset 0 1px 0 rgba(255, 255, 255, 0.6)
          `,
          position: 'relative',
          zIndex: 1,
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
                background: 'linear-gradient(135deg, rgb(6, 32, 96) 0%, rgb(4, 22, 66) 100%)',
                color: 'white',
                fontWeight: 'bold',
                textShadow: '1px 1px 2px rgba(0, 0, 0, 0.3)',
                boxShadow: '0 4px 15px rgba(6, 32, 96, 0.3)',
                transition: 'all 0.3s ease-in-out',
                '&:hover': {
                  transform: 'translateY(-2px)',
                  background: 'linear-gradient(135deg, rgb(46, 60, 71) 0%, rgba(255, 255, 255, 0.2) 100%)',
                  color: 'white',
                  boxShadow: '0 6px 20px rgba(6, 32, 96, 0.4)',
                },
                '&:disabled': {
                  opacity: 0.6,
                  transform: 'none',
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
