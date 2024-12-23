import * as React from 'react';
import Box from '@mui/material/Box';
import Drawer from '@mui/material/Drawer';
import Button from '@mui/material/Button';
import { IconButton, Typography, useTheme, useMediaQuery } from '@mui/material';
import { PropertiesFiltersForm } from './property-filter-form';
import { SidebarClose, FilterIcon } from 'lucide-react';

export function DrawerFilters() {
  const [open, setOpen] = React.useState(false);
  const theme = useTheme();
  const isMobile = useMediaQuery(theme.breakpoints.down('sm'));

  const toggleDrawer = (newOpen: boolean) => () => {
    setOpen(newOpen);
  };

  return (
    <>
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
      <Drawer
        anchor="right"
        open={open}
        onClose={toggleDrawer(false)}
        PaperProps={{
          sx: {
            width: isMobile ? '100%' : 400,
            backgroundColor: 'background.default',
          }
        }}
      >
        <Box sx={{
          height: '100%',
          display: 'flex',
          flexDirection: 'column',
        }}>
          <Box sx={{
            p: 2,
            display: 'flex',
            justifyContent: 'space-between',
            alignItems: 'center',
            borderBottom: 1,
            borderColor: 'divider',
          }}>
            <Typography variant="h6" color="primary.main">Filtros de Búsqueda</Typography>
            <IconButton onClick={toggleDrawer(false)} aria-label="cerrar filtros">
              <SidebarClose />
            </IconButton>
          </Box>
          <Box sx={{ flexGrow: 1, overflowY: 'auto', p: 2 }}>
            <PropertiesFiltersForm onClose={toggleDrawer(false)} />
          </Box>
        </Box>
      </Drawer>
    </>
  );
}