import { createLazyFileRoute, useNavigate } from '@tanstack/react-router'
import Button from '@mui/material/Button'
import TextField from '@mui/material/TextField'
import Paper from '@mui/material/Paper'
import Grid from '@mui/material/Grid'
import Box from '@mui/material/Box'
import Typography from '@mui/material/Typography'
import { motion } from 'framer-motion'
import { getImageUrl } from '@/lib/utils/get-image-url'

export const Route = createLazyFileRoute('/')({
  component: HomeComponent,
})

export function HomeComponent() {
  const navigate = useNavigate()
  const handleSubmit = async (event: React.FormEvent<HTMLFormElement>) => {
    event.preventDefault()
    const data = new FormData(event.currentTarget)

    console.log(data.get('username'), data.get('password'))
    if (
      data.get('username') === 'Admin' &&
      data.get('password') === 'password'
    ) {
      navigate({ to: '/home' })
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
          <Grid item xs={12}>
            <TextField
              required
              fullWidth
              id="email"
              label="Usuario"
              name="username"
              defaultValue="Admin"
              autoFocus
              variant="outlined"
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
              defaultValue="password"
              variant="outlined"
            />
          </Grid>
          <Grid item xs={12}>
            <Button
              type="submit"
              fullWidth
              variant="contained"
              size="large"
              sx={{
                mt: 2,
                py: 1.5,
                fontSize: '1rem',
                transition: 'all 0.2s ease-in-out',
                '&:hover': {
                  transform: 'translateY(-2px)',
                  boxShadow: '0 6px 12px rgba(107, 224, 215, 0.2)',
                },
              }}
            >
              Ingresar
            </Button>
          </Grid>
        </Grid>
      </Paper>
    </Grid>
  )
}
