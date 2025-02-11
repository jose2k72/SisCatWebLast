import AppBar from '@mui/material/AppBar';
import Box from '@mui/material/Box';
import Toolbar from '@mui/material/Toolbar';
import Typography from '@mui/material/Typography';
import Button from '@mui/material/Button';
import Stack from '@mui/material/Stack';
import { Link, useNavigate, useLocation } from '@tanstack/react-router';
import { MapIcon, SearchIcon, GroupIcon } from 'lucide-react';
import { getImageUrl } from '@/lib/utils/get-image-url';

export function ResponsiveAppBar() {
  const navigate = useNavigate();
  const location = useLocation();

  const buttonStyle = (isActive: boolean) => ({
    color: isActive ? 'primary.dark' : 'primary.main',
    fontWeight: isActive ? 'bold' : 'normal',
    '&:hover': {
      backgroundColor: 'rgba(6, 32, 96, 0.08)',
    },
  });

  return (
    <AppBar position="static">
      <Toolbar>
        <Stack direction="row" spacing={2} alignItems="center">
          <Link to="/home">
            <Box sx={{ position: 'relative', width: 80, height: 40 }}>
              <img
                src={getImageUrl("logo.jpg")}
                alt="Sis Cat Logo"
                style={{ width: '100%', height: '100%', objectFit: 'contain' }}
              />
            </Box>
          </Link>
          <Button
            component={Link}
            to="/search"
            startIcon={<SearchIcon />}
            sx={buttonStyle(location.pathname === '/search')}
          >
            Búsqueda
          </Button>
          <Button
            component={Link}
            to="/map"
            startIcon={<MapIcon />}
            sx={buttonStyle(location.pathname === '/map')}
          >
            Mapa
          </Button>
          <Button
            component={Link}
            to="/group-statics"
            startIcon={<GroupIcon />}
            sx={buttonStyle(location.pathname === '/group-statics')}
          >
            Estadísticas Grupales
          </Button>
        </Stack>
        <Box sx={{ flexGrow: 1 }} />
        <Stack direction="row" spacing={2} alignItems="center">
          <Typography variant="body2" sx={{ color: 'primary.main', fontWeight: 'bold' }}>
            Admin
          </Typography>
          <Button
            variant="contained"
            color="secondary"
            onClick={() => navigate({ to: '/' })}
          >
            Salir
          </Button>
        </Stack>
      </Toolbar>
    </AppBar>
  );
}

