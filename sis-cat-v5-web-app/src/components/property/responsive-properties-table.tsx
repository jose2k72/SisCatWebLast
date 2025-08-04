import * as React from 'react';
import {
  Table, TableBody, TableCell, TableContainer, TableHead, TableRow, Paper,
  Typography, IconButton, Collapse, Box, Skeleton, Grid, Chip, Tooltip,
  useTheme, useMediaQuery, TablePagination, Card, CardContent, Stack,
  Button, Divider, Avatar
} from '@mui/material';
import KeyboardArrowDownIcon from '@mui/icons-material/KeyboardArrowDown';
import KeyboardArrowUpIcon from '@mui/icons-material/KeyboardArrowUp';
import { useUnifiedPropertySearch } from '../../lib/api/services/property-service/queries';
import { Property } from '../../lib/api/services/property-service/types';
import DetailedView from './detailed-view';
import { FileBarChart, AlertCircle, MapPin, Calendar, User, Hash } from 'lucide-react';

// Componente para vista móvil de cada propiedad
function MobilePropertyCard({ property }: { property: Property }) {
  const [expanded, setExpanded] = React.useState(false);

  return (
    <Card 
      elevation={2} 
      sx={{ 
        mb: 2, 
        borderRadius: 2,
        transition: 'all 0.2s ease-in-out',
        '&:hover': {
          elevation: 4,
          transform: 'translateY(-2px)'
        }
      }}
    >
      <CardContent sx={{ pb: 1 }}>
        {/* Header con código principal */}
        <Stack direction="row" justifyContent="space-between" alignItems="center" sx={{ mb: 2 }}>
          <Box>
            <Chip 
              label={property.codigoSisCat} 
              color="primary" 
              variant="filled"
              size="medium"
              icon={<Hash size={16} />}
              sx={{ fontWeight: 'bold' }}
            />
          </Box>
          <Stack direction="row" spacing={1} alignItems="center">
            <Chip 
              label={property.annoFiscal} 
              color="secondary" 
              variant="outlined"
              size="small"
              icon={<Calendar size={14} />}
            />
            <IconButton
              size="small"
              onClick={() => setExpanded(!expanded)}
              sx={{ 
                bgcolor: expanded ? 'primary.main' : 'grey.100',
                color: expanded ? 'white' : 'primary.main',
                '&:hover': { bgcolor: expanded ? 'primary.dark' : 'primary.light' }
              }}
            >
              {expanded ? <KeyboardArrowUpIcon /> : <KeyboardArrowDownIcon />}
            </IconButton>
          </Stack>
        </Stack>

        {/* Información principal */}
        <Grid container spacing={2}>
          {property.nombreContribuyente && (
            <Grid item xs={12}>
              <Stack direction="row" spacing={1} alignItems="center">
                <User size={16} color="gray" />
                <Typography variant="body2" color="text.secondary" sx={{ fontWeight: 500 }}>
                  {property.nombreContribuyente}
                </Typography>
              </Stack>
            </Grid>
          )}
          
          {property.codigoSisCat_SCN4 && (
            <Grid item xs={6}>
              <Typography variant="caption" color="text.secondary">SCN4</Typography>
              <Typography variant="body2" sx={{ fontWeight: 500 }}>
                {property.codigoSisCat_SCN4}
              </Typography>
            </Grid>
          )}
          
          {(property.mpIneter || property.ncIneter) && (
            <Grid item xs={6}>
              <Typography variant="caption" color="text.secondary">INETER</Typography>
              <Typography variant="body2" sx={{ fontWeight: 500 }}>
                {property.mpIneter || property.ncIneter}
              </Typography>
            </Grid>
          )}
        </Grid>

        {/* Vista detallada expandible */}
        <Collapse in={expanded} timeout="auto" unmountOnExit>
          <Divider sx={{ my: 2 }} />
          <DetailedView id={property.id} />
        </Collapse>
      </CardContent>
    </Card>
  );
}

// Componente para vista desktop (tabla tradicional)
function DesktopPropertyRow({ row }: { row: Property }) {
  const [open, setOpen] = React.useState(false);

  return (
    <React.Fragment>
      <TableRow
        sx={{
          '& > *': { borderBottom: 'unset' },
          '&:hover': { backgroundColor: 'action.hover' },
        }}
      >
        <TableCell>
          <IconButton
            aria-label={open ? "collapse row" : "expand row"}
            size="small"
            onClick={() => setOpen(!open)}
          >
            {open ? <KeyboardArrowUpIcon /> : <KeyboardArrowDownIcon />}
          </IconButton>
        </TableCell>
        <TableCell component="th" scope="row">
          <Tooltip title="Código SisCat">
            <Chip 
              label={row.codigoSisCat} 
              color="primary" 
              variant="outlined" 
              size="medium"
              icon={<Hash size={16} />}
            />
          </Tooltip>
        </TableCell>
        <TableCell align="right">
          {row.codigoSisCat_SCN4 ? (
            <Chip label={row.codigoSisCat_SCN4} size="small" variant="outlined" />
          ) : (
            <Typography variant="body2" color="text.disabled">—</Typography>
          )}
        </TableCell>
        <TableCell align="right">
          {row.mpIneter ? (
            <Typography variant="body2" sx={{ fontFamily: 'monospace' }}>
              {row.mpIneter}
            </Typography>
          ) : (
            <Typography variant="body2" color="text.disabled">—</Typography>
          )}
        </TableCell>
        <TableCell align="right">
          {row.ncIneter ? (
            <Typography variant="body2" sx={{ fontFamily: 'monospace' }}>
              {row.ncIneter}
            </Typography>
          ) : (
            <Typography variant="body2" color="text.disabled">—</Typography>
          )}
        </TableCell>
        <TableCell align="right">
          <Chip 
            label={row.annoFiscal} 
            color="secondary" 
            variant="filled"
            size="small"
            icon={<Calendar size={14} />}
          />
        </TableCell>
        <TableCell align="right">
          {row.nombreContribuyente ? (
            <Stack direction="row" spacing={1} alignItems="center" justifyContent="flex-end">
              <Avatar sx={{ width: 24, height: 24, fontSize: '0.75rem' }}>
                {row.nombreContribuyente.charAt(0).toUpperCase()}
              </Avatar>
              <Typography variant="body2" noWrap sx={{ maxWidth: 300 }}>
                {row.nombreContribuyente}
              </Typography>
            </Stack>
          ) : (
            <Typography variant="body2" color="text.disabled">Sin asignar</Typography>
          )}
        </TableCell>
      </TableRow>
      <TableRow>
        <TableCell style={{ paddingBottom: 0, paddingTop: 0 }} colSpan={7}>
          <Collapse in={open} timeout="auto" unmountOnExit>
            <Box sx={{ margin: 1 }}>
              <DetailedView id={row.id} />
            </Box>
          </Collapse>
        </TableCell>
      </TableRow>
    </React.Fragment>
  );
}

// Skeleton para vista móvil
function MobilePropertiesSkeleton() {
  return (
    <Box>
      {[...Array(3)].map((_, index) => (
        <Card key={index} sx={{ mb: 2, borderRadius: 2 }}>
          <CardContent>
            <Stack direction="row" justifyContent="space-between" alignItems="center" sx={{ mb: 2 }}>
              <Skeleton variant="rectangular" width={120} height={32} sx={{ borderRadius: 2 }} />
              <Stack direction="row" spacing={1}>
                <Skeleton variant="rectangular" width={60} height={24} sx={{ borderRadius: 1 }} />
                <Skeleton variant="circular" width={32} height={32} />
              </Stack>
            </Stack>
            <Skeleton variant="text" width="80%" height={20} sx={{ mb: 1 }} />
            <Grid container spacing={2}>
              <Grid item xs={6}>
                <Skeleton variant="text" width={60} height={16} />
                <Skeleton variant="text" width="90%" height={20} />
              </Grid>
              <Grid item xs={6}>
                <Skeleton variant="text" width={60} height={16} />
                <Skeleton variant="text" width="90%" height={20} />
              </Grid>
            </Grid>
          </CardContent>
        </Card>
      ))}
    </Box>
  );
}

// Skeleton para vista desktop
function DesktopPropertiesSkeleton() {
  return (
    <TableContainer component={Paper} elevation={2} sx={{ minHeight: '300px', borderRadius: 2 }}>
      <Table>
        <TableHead>
          <TableRow>
            {['', 'SisCat', 'SCN4', 'MP INETER', 'NC INETER', 'Año Fiscal', 'Contribuyente'].map((header, index) => (
              <TableCell key={index} sx={{ backgroundColor: 'primary.main', color: 'primary.contrastText' }}>
                <Skeleton variant="text" width={header ? 80 : 40} sx={{ bgcolor: 'rgba(255,255,255,0.3)' }} />
              </TableCell>
            ))}
          </TableRow>
        </TableHead>
        <TableBody>
          {[...Array(5)].map((_, rowIndex) => (
            <TableRow key={rowIndex}>
              {Array.from({ length: 7 }).map((_, cellIndex) => (
                <TableCell key={cellIndex}>
                  <Skeleton variant="text" width={cellIndex === 0 ? 40 : 100} />
                </TableCell>
              ))}
            </TableRow>
          ))}
        </TableBody>
      </Table>
    </TableContainer>
  );
}

// Componente principal responsivo
export default function ResponsivePropertiesTable() {
  const theme = useTheme();
  const isMobile = useMediaQuery(theme.breakpoints.down('md'));
  const [page, setPage] = React.useState(0);
  const [rowsPerPage, setRowsPerPage] = React.useState(10);

  const { data: rows, isLoading, error } = useUnifiedPropertySearch();

  const handleChangePage = (event: unknown, newPage: number) => {
    setPage(newPage);
  };

  const handleChangeRowsPerPage = (event: React.ChangeEvent<HTMLInputElement>) => {
    setRowsPerPage(parseInt(event.target.value, 10));
    setPage(0);
  };

  const paginatedRows = rows ? rows.slice(page * rowsPerPage, page * rowsPerPage + rowsPerPage) : [];

  if (error) {
    return (
      <Paper 
        elevation={2} 
        sx={{ 
          p: 4, 
          backgroundColor: 'error.light', 
          color: 'error.contrastText', 
          borderRadius: 2, 
          textAlign: 'center' 
        }}
      >
        <AlertCircle size={48} style={{ marginBottom: 16 }} />
        <Typography variant="h6">Error al cargar los datos</Typography>
        <Typography variant="body1">Por favor, intente nuevamente más tarde.</Typography>
      </Paper>
    );
  }

  if (isLoading) {
    return isMobile ? <MobilePropertiesSkeleton /> : <DesktopPropertiesSkeleton />;
  }

  // Vista móvil
  if (isMobile) {
    return (
      <Box>
        {paginatedRows && paginatedRows.length > 0 ? (
          <>
            {/* Header móvil */}
            <Paper elevation={1} sx={{ p: 2, mb: 2, borderRadius: 2, bgcolor: 'primary.main', color: 'white' }}>
              <Stack direction="row" spacing={2} alignItems="center">
                <MapPin size={24} />
                <Typography variant="h6">
                  Propiedades Encontradas ({rows?.length || 0})
                </Typography>
              </Stack>
            </Paper>

            {/* Lista de propiedades */}
            {paginatedRows.map((property) => (
              <MobilePropertyCard key={property.id} property={property} />
            ))}

            {/* Paginación móvil */}
            {rows && rows.length > 0 && (
              <Paper elevation={1} sx={{ mt: 2, borderRadius: 2 }}>
                <TablePagination
                  component="div"
                  count={rows.length}
                  page={page}
                  onPageChange={handleChangePage}
                  rowsPerPage={rowsPerPage}
                  onRowsPerPageChange={handleChangeRowsPerPage}
                  rowsPerPageOptions={[5, 10, 25]}
                  labelRowsPerPage="Por página:"
                  labelDisplayedRows={({ from, to, count }) => `${from}-${to} de ${count}`}
                  sx={{ 
                    '.MuiTablePagination-toolbar': { 
                      px: 2, 
                      minHeight: 52 
                    },
                    '.MuiTablePagination-selectLabel, .MuiTablePagination-displayedRows': {
                      fontSize: '0.875rem'
                    }
                  }}
                />
              </Paper>
            )}
          </>
        ) : (
          <Paper elevation={2} sx={{ p: 4, textAlign: 'center', borderRadius: 2 }}>
            <FileBarChart size={48} color="gray" style={{ marginBottom: 16 }} />
            <Typography variant="h6" color="text.secondary">
              No se encontraron resultados
            </Typography>
            <Typography variant="body2" color="text.secondary" sx={{ mt: 1 }}>
              Intente con otros criterios de búsqueda
            </Typography>
          </Paper>
        )}
      </Box>
    );
  }

  // Vista desktop
  return (
    <Paper elevation={2} sx={{ borderRadius: 2, overflow: 'hidden' }}>
      <TableContainer sx={{ maxHeight: 600 }}>
        <Table stickyHeader aria-label="properties table">
          <TableHead>
            <TableRow>
              <TableCell sx={{ backgroundColor: 'primary.main', color: 'primary.contrastText', width: '48px' }} />
              <TableCell sx={{ backgroundColor: 'primary.main', color: 'primary.contrastText', fontWeight: 'bold' }}>
                Código SisCat
              </TableCell>
              <TableCell sx={{ backgroundColor: 'primary.main', color: 'primary.contrastText', fontWeight: 'bold' }} align="right">
                SCN4
              </TableCell>
              <TableCell sx={{ backgroundColor: 'primary.main', color: 'primary.contrastText', fontWeight: 'bold' }} align="right">
                MP INETER
              </TableCell>
              <TableCell sx={{ backgroundColor: 'primary.main', color: 'primary.contrastText', fontWeight: 'bold' }} align="right">
                NC INETER
              </TableCell>
              <TableCell sx={{ backgroundColor: 'primary.main', color: 'primary.contrastText', fontWeight: 'bold', width: 140 }} align="right">
                Año Fiscal
              </TableCell>
              <TableCell sx={{ backgroundColor: 'primary.main', color: 'primary.contrastText', fontWeight: 'bold' }} align="right">
                Contribuyente
              </TableCell>
            </TableRow>
          </TableHead>
          <TableBody>
            {paginatedRows && paginatedRows.length > 0 ? (
              paginatedRows.map((row) => <DesktopPropertyRow key={row.id} row={row} />)
            ) : (
              <TableRow>
                <TableCell colSpan={7} align="center" sx={{ py: 6 }}>
                  <FileBarChart size={48} color="gray" style={{ marginBottom: 16 }} />
                  <Typography variant="h6" color="text.secondary">
                    No se encontraron resultados
                  </Typography>
                  <Typography variant="body2" color="text.secondary" sx={{ mt: 1 }}>
                    Intente con otros criterios de búsqueda
                  </Typography>
                </TableCell>
              </TableRow>
            )}
          </TableBody>
        </Table>
      </TableContainer>
      
      {rows && rows.length > 0 && (
        <TablePagination
          component="div"
          count={rows.length}
          page={page}
          onPageChange={handleChangePage}
          rowsPerPage={rowsPerPage}
          onRowsPerPageChange={handleChangeRowsPerPage}
          rowsPerPageOptions={[10, 25, 50, 100]}
          labelRowsPerPage="Filas por página:"
          labelDisplayedRows={({ from, to, count }) => `${from}-${to} de ${count}`}
          sx={{ borderTop: 1, borderColor: 'divider' }}
        />
      )}
    </Paper>
  );
}