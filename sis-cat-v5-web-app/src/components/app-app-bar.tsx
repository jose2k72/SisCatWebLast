import AppBar from '@mui/material/AppBar';
import Box from '@mui/material/Box';
import Toolbar from '@mui/material/Toolbar';
import Typography from '@mui/material/Typography';
import Button from '@mui/material/Button';
import Stack from '@mui/material/Stack';
import IconButton from '@mui/material/IconButton';
import Menu from '@mui/material/Menu';
import MenuItem from '@mui/material/MenuItem';
import Avatar from '@mui/material/Avatar';
import Divider from '@mui/material/Divider';
import { Link, useNavigate, useLocation } from '@tanstack/react-router';
import { MapIcon, SearchIcon, GroupIcon, LogOut, User, Calendar } from 'lucide-react';
import { getImageUrl } from '@/lib/utils/path-utils';
import { useAuth } from '@/lib/contexts/auth-context';
import { useAuthUtils } from '@/lib/hooks/use-auth-utils';
import { useState } from 'react';

export function ResponsiveAppBar() {
  const navigate = useNavigate();
  const location = useLocation();
  const { logout, user } = useAuth();
  const { getDisplayName, getAnnoFiscal, getUserInfo } = useAuthUtils();
  const [anchorEl, setAnchorEl] = useState<null | HTMLElement>(null);

  const buttonStyle = (isActive: boolean) => ({
    color: isActive ? 'primary.dark' : 'primary.main',
    fontWeight: isActive ? 'bold' : 'normal',
    '&:hover': {
      backgroundColor: 'rgba(6, 32, 96, 0.08)',
    },
  });

  const handleMenuOpen = (event: React.MouseEvent<HTMLElement>) => {
    setAnchorEl(event.currentTarget);
  };

  const handleMenuClose = () => {
    setAnchorEl(null);
  };

  const handleLogout = async () => {
    handleMenuClose();
    await logout();
    navigate({ to: '/' });
  };

  const userInfo = getUserInfo();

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
          <Typography variant="body2" sx={{ color: 'primary.main', opacity: 0.8 }}>
            Año Fiscal: {getAnnoFiscal()}
          </Typography>
          <IconButton
            onClick={handleMenuOpen}
            sx={{ p: 0 }}
          >
            <Avatar sx={{ bgcolor: 'primary.dark', width: 32, height: 32 }}>
              {getDisplayName().charAt(0).toUpperCase()}
            </Avatar>
          </IconButton>
          <Menu
            anchorEl={anchorEl}
            open={Boolean(anchorEl)}
            onClose={handleMenuClose}
            onClick={handleMenuClose}
            PaperProps={{
              elevation: 0,
              sx: {
                overflow: 'visible',
                filter: 'drop-shadow(0px 2px 8px rgba(0,0,0,0.32))',
                mt: 1.5,
                '& .MuiAvatar-root': {
                  width: 32,
                  height: 32,
                  ml: -0.5,
                  mr: 1,
                },
                '&:before': {
                  content: '""',
                  display: 'block',
                  position: 'absolute',
                  top: 0,
                  right: 14,
                  width: 10,
                  height: 10,
                  bgcolor: 'background.paper',
                  transform: 'translateY(-50%) rotate(45deg)',
                  zIndex: 0,
                },
              },
            }}
            transformOrigin={{ horizontal: 'right', vertical: 'top' }}
            anchorOrigin={{ horizontal: 'right', vertical: 'bottom' }}
          >
            <MenuItem>
              <User size={16} style={{ marginRight: 8 }} />
              {getDisplayName()}
            </MenuItem>
            <MenuItem>
              <Calendar size={16} style={{ marginRight: 8 }} />
              {userInfo?.permissionName}
            </MenuItem>
            <Divider />
            <MenuItem onClick={handleLogout} sx={{ color: 'error.main' }}>
              <LogOut size={16} style={{ marginRight: 8 }} />
              Cerrar Sesión
            </MenuItem>
          </Menu>
        </Stack>
      </Toolbar>
    </AppBar>
  );
}

