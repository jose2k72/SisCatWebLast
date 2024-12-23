import * as React from 'react';
import {
  Table, TableBody, TableCell, TableContainer, TableHead, TableRow, Paper,
  Typography, IconButton, Collapse, Box, Skeleton, Grid, Chip, Tooltip,
  useTheme, useMediaQuery,
  TablePagination,
} from '@mui/material';
import KeyboardArrowDownIcon from '@mui/icons-material/KeyboardArrowDown';
import KeyboardArrowUpIcon from '@mui/icons-material/KeyboardArrowUp';
import { useProperties } from '../../lib/api/services/property-service/queries';
import { Property } from '../../lib/api/services/property-service/types';
import { DrawerFilters } from './drawer-filters';
import DetailedView from './detailed-view';

interface RowProps {
  row: Property;
}

export function Row({ row }: RowProps) {
  const [open, setOpen] = React.useState(false);
  const theme = useTheme();
  const isMobile = useMediaQuery(theme.breakpoints.down('sm'));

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
            <Chip label={row.codigoSisCat} color="primary" variant="outlined" size={isMobile ? "small" : "medium"} />
          </Tooltip>
        </TableCell>
        <TableCell align="right">{row.codigoSisCat_SCN4}</TableCell>
        <TableCell align="right">{row.mpIneter}</TableCell>
        <TableCell align="right">{row.ncIneter}</TableCell>
        <TableCell align="right">{row.annoFiscal}</TableCell>
        <TableCell align="right">{row.nombreContribuyente}</TableCell>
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

export function PropertiesTableSkeleton() {
  return (
    <TableContainer component={Paper} elevation={2}>
      <Table>
        <TableHead>
          <TableRow>
            {Array.from({ length: 7 }).map((_, index) => (
              <TableCell key={index}><Skeleton variant="text" width={100} /></TableCell>
            ))}
          </TableRow>
        </TableHead>
        <TableBody>
          {[...Array(5)].map((_, rowIndex) => (
            <TableRow key={rowIndex}>
              {Array.from({ length: 7 }).map((_, cellIndex) => (
                <TableCell key={cellIndex}><Skeleton variant="text" width={cellIndex === 0 ? 40 : 100} /></TableCell>
              ))}
            </TableRow>
          ))}
        </TableBody>
      </Table>
    </TableContainer>
  );
}

export default function PropertiesTable() {
  const theme = useTheme();
  const isMobile = useMediaQuery(theme.breakpoints.down('sm'));
  const [page, setPage] = React.useState(0);
  const [rowsPerPage, setRowsPerPage] = React.useState(10);

  const { data: rows, isLoading, error } = useProperties();

  const handleChangePage = (event: unknown, newPage: number) => {
    setPage(newPage);
  };

  const handleChangeRowsPerPage = (event: React.ChangeEvent<HTMLInputElement>) => {
    setRowsPerPage(parseInt(event.target.value, 10));
    setPage(0);
  };

  const paginatedRows = rows ? rows.slice(page * rowsPerPage, page * rowsPerPage + rowsPerPage) : [];

  // const idProps = React.useMemo(() => {
  //   if (!rows || !Array.isArray(rows)) return [];
  //   return [...new Set(rows.map(row => row.id))];
  // }, [rows]);

  if (error) {
    return (
      <Paper elevation={2} sx={{ p: 2, backgroundColor: 'error.light', color: 'error.contrastText' }}>
        <Typography>Error al cargar los datos. Por favor, intente nuevamente.</Typography>
      </Paper>
    );
  }

  return (
    <Grid container spacing={3}>
      <Grid item xs={12}>
        <Paper elevation={2} sx={{ p: 2, mb: 2 }}>
          <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', flexWrap: 'wrap', gap: 2 }}>
            <Typography variant="h6" component="div">
              Resultado de Consulta
            </Typography>
            <Box sx={{ display: 'flex', gap: 1 }}>
              <DrawerFilters />
              {/* <SummaryInfoDialog
                idProps={idProps}
                annoFiscal={filters?.FinalFiscalYear}
                disabled={!filters?.FinalFiscalYear && idProps?.length === 0}
              /> */}
            </Box>
          </Box>
        </Paper>
        {isLoading ? (
          <PropertiesTableSkeleton />
        ) : (
          <TableContainer component={Paper} sx={{ maxHeight: 540, overflow: 'auto' }}>
            <Table stickyHeader aria-label="properties table" size={isMobile ? "small" : "medium"}>
              <TableHead>
                <TableRow>
                  <TableCell sx={{ backgroundColor: 'primary.main', color: 'primary.contrastText', width: '48px' }} />
                  <TableCell sx={{ backgroundColor: 'primary.main', color: 'primary.contrastText' }}>SisCat</TableCell>
                  <TableCell sx={{ backgroundColor: 'primary.main', color: 'primary.contrastText' }} align="right">SCN4</TableCell>
                  <TableCell sx={{ backgroundColor: 'primary.main', color: 'primary.contrastText' }} align="right">MP</TableCell>
                  <TableCell sx={{ backgroundColor: 'primary.main', color: 'primary.contrastText' }} align="right">NC</TableCell>
                  <TableCell sx={{ backgroundColor: 'primary.main', color: 'primary.contrastText', width: 120 }} align="right">Año Fiscal</TableCell>
                  <TableCell sx={{ backgroundColor: 'primary.main', color: 'primary.contrastText' }} align="right">Contribuyente</TableCell>
                </TableRow>
              </TableHead>
              <TableBody>
                {paginatedRows?.map((row) => <Row key={row.id} row={row} />)}
              </TableBody>
            </Table>
          </TableContainer>
        )}
        {rows?.length === 0 && !isLoading && (
          <Paper elevation={2} sx={{ p: 2, mt: 2, textAlign: 'center' }}>
            <Typography>No se encontraron resultados.</Typography>
          </Paper>
        )}
        <TablePagination
          component="div"
          count={rows ? rows.length : 0}
          page={page}
          onPageChange={handleChangePage}
          rowsPerPage={rowsPerPage}
          onRowsPerPageChange={handleChangeRowsPerPage}
          rowsPerPageOptions={[10, 25, 50, 100]}
        />
      </Grid>
    </Grid>
  );
}