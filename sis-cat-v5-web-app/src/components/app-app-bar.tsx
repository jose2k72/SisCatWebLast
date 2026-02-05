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
    background: isActive ? 'rgba(6, 32, 96, 0.15)' : 'transparent',
    borderRadius: 2,
    px: 2,
    py: 1,
    transition: 'all 0.3s ease',
    textShadow: isActive ? '1px 1px 2px rgba(6, 32, 96, 0.3)' : 'none',
    '&:hover': {
      backgroundColor: 'rgba(6, 32, 96, 0.2)',
      transform: 'translateY(-1px)',
      boxShadow: '0 4px 12px rgba(6, 32, 96, 0.2)',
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
    <AppBar 
      position="static"
      sx={{
        background: 'linear-gradient(135deg, rgb(107, 224, 215) 0%, rgb(86, 179, 172) 100%)',
        boxShadow: '0 4px 20px rgba(6, 32, 96, 0.15)',
        borderBottom: '1px solid rgba(6, 32, 96, 0.1)'
      }}
    >
      <Toolbar>
        <Stack direction="row" spacing={2} alignItems="center">
          <Link to="/home">
            <Box sx={{ 
              position: 'relative', 
              width: 80, 
              height: 40,
              background: 'rgba(255, 255, 255, 0.2)',
              borderRadius: 2,
              p: 0.5,
              display: 'flex',
              alignItems: 'center',
              justifyContent: 'center',
              backdropFilter: 'blur(10px)',
              transition: 'all 0.3s ease',
              '&:hover': {
                background: 'rgba(255, 255, 255, 0.3)',
                transform: 'scale(1.05)'
              }
            }}>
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
            sx={{ 
              p: 0,
              transition: 'all 0.3s ease',
              '&:hover': {
                transform: 'scale(1.1)',
                filter: 'drop-shadow(0 4px 8px rgba(6, 32, 96, 0.3))'
              }
            }}
          >
            <Avatar sx={{ 
              background: 'linear-gradient(135deg, rgb(6, 32, 96) 0%, rgb(4, 22, 66) 100%)',
              width: 32, 
              height: 32,
              border: '2px solid rgba(255, 255, 255, 0.3)',
              boxShadow: '0 2px 8px rgba(6, 32, 96, 0.3)'
            }}>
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
                filter: 'drop-shadow(0px 4px 20px rgba(6, 32, 96, 0.3))',
                mt: 1.5,
                background: 'linear-gradient(135deg, rgba(107, 224, 215, 0.95) 0%, rgba(255, 255, 255, 0.95) 100%)',
                backdropFilter: 'blur(10px)',
                borderRadius: 2,
                border: '1px solid rgba(107, 224, 215, 0.3)',
                '& .MuiMenuItem-root': {
                  transition: 'all 0.3s ease',
                  '&:hover': {
                    background: 'rgba(6, 32, 96, 0.1)',
                    borderRadius: 1,
                  }
                },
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
                  background: 'linear-gradient(135deg, rgba(107, 224, 215, 0.95) 0%, rgba(255, 255, 255, 0.95) 100%)',
                  transform: 'translateY(-50%) rotate(45deg)',
                  zIndex: 0,
                  border: '1px solid rgba(107, 224, 215, 0.3)',
                  borderBottom: 'none',
                  borderRight: 'none',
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

