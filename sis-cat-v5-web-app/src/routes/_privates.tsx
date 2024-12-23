import { Outlet, createFileRoute } from '@tanstack/react-router'
import { Box } from '@mui/material'
import { ResponsiveAppBar } from '../components/app-app-bar'

export const Route = createFileRoute('/_privates')({
  component: LayoutComponent,
})

function LayoutComponent() {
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
        padding: { xs: 2, sm: 4 },
      }}
    >
      <Outlet />
    </Box>
  </Box>
  )
}
