import React from 'react';
import {
  Paper,
  Typography,
  Grid,
  Divider,
  Box,
  Chip,
  Skeleton,
  useTheme,
  useMediaQuery
} from '@mui/material';
import {
  Home as HomeIcon,
  Notifications as NotificationsIcon,
  BarChart as BarChartIcon,
  AttachMoney as AttachMoneyIcon,
  LocationOn as LocationOnIcon,
  Person as PersonIcon
} from '@mui/icons-material';
import { Link } from '@tanstack/react-router';
import { usePropertyPreview } from '../../lib/api/services/property-service/queries';

interface LabelValueProps {
  label: string;
  value?: string | number;
  icon?: React.ReactNode;
}

const LabelValue: React.FC<LabelValueProps> = ({ label, value, icon }) => (
  <Box sx={{ display: 'flex', alignItems: 'center', mb: 2 }}>
    {icon && <Box sx={{ mr: 1, color: 'primary.main' }}>{icon}</Box>}
    <Box>
      <Typography variant="caption" color="text.secondary" display="block">
        {label}
      </Typography>
      <Typography variant="body2" fontWeight="medium">
        {value}
      </Typography>
    </Box>
  </Box>
);

const DetailSkeleton: React.FC = () => (
  <Grid container spacing={2}>
    {[...Array(8)].map((_, index) => (
      <Grid item xs={12} sm={6} key={index}>
        <Skeleton variant="text" width="100%" height={48} />
      </Grid>
    ))}
  </Grid>
);

export default function DetailedView({ id }: { id: number }) {
  const theme = useTheme();
  const isMobile = useMediaQuery(theme.breakpoints.down('sm'));

  const { data: detailedPreview, isLoading } = usePropertyPreview(id);

  return (
    <Paper elevation={3} sx={{ mt: 2, p: 3, borderRadius: 2 }}>
      <Typography variant="h6" component="h2" gutterBottom color="primary" sx={{ display: 'flex', alignItems: 'center' }}>
        <HomeIcon sx={{ mr: 1 }} />
        Detalles de la Propiedad
      </Typography>
      {isLoading ? (
        <DetailSkeleton />
      ) : detailedPreview && (
        <Box sx={{ mt: 3 }}>
          <Grid container spacing={3}>
            <Grid item xs={12} md={6}>
              <LabelValue label="SisCat" value={detailedPreview.codigoSisCat} icon={<Chip label="ID" size="small" color="primary" />} />
              <LabelValue label="Año Final" value={detailedPreview.annoFiscal} />
              <LabelValue label="Estado" value={detailedPreview.estado} />
              <LabelValue label="SisCat4" value={detailedPreview.codigoSisCat_SCN4} />
              <LabelValue label="NC" value={detailedPreview.ncIneter} />
              <LabelValue label="NAP" value={detailedPreview.nap} />
              <LabelValue label="MP" value={detailedPreview.mpIneter} />
              <LabelValue label="Barrio" value={detailedPreview.nombreBarrioSector} icon={<LocationOnIcon />} />
            </Grid>
            <Grid item xs={12} md={6}>
              <LabelValue label="Manzana" value={detailedPreview.manzana} />
              <LabelValue label="Dirección" value={detailedPreview.direccion_Comun} icon={<LocationOnIcon />} />
              <LabelValue label="Contribuyente" value={detailedPreview.nombreContribuyente} icon={<PersonIcon />} />
              <LabelValue label="Sup Cartográfica" value={`${detailedPreview.superficieTerreno} m²`} />
              <LabelValue label="Superficie Edificada" value={`${detailedPreview.superficieEdificada} m²`} />
              <LabelValue label="IBI" value={`$${detailedPreview?.ibi?.toLocaleString()}`} icon={<AttachMoneyIcon />} />
              <LabelValue label="IBI Potencial" value={`$${detailedPreview?.ibiPotencial?.toLocaleString()}`} icon={<AttachMoneyIcon />} />
              <LabelValue label="Valor Catastral" value={`$${detailedPreview?.valorCatastral?.toLocaleString()}`} icon={<AttachMoneyIcon />} />
            </Grid>
          </Grid>
          <Divider sx={{ my: 3 }} />
          <Grid container spacing={2}>
            <Grid item xs={12} sm={6}>
              <LabelValue
                label="Deuda"
                value={`$${detailedPreview?.deudaTotal?.toLocaleString()}`}
                icon={<Chip label="Deuda" size="small" color="error" />}
              />
            </Grid>
            <Grid item xs={12} sm={6}>
              <LabelValue
                label="Exención"
                value={detailedPreview.exencionAplicada}
                icon={<Chip label="Exención" size="small" color="success" />}
              />
            </Grid>
          </Grid>
        </Box>
      )}
      <Box sx={{ mt: 3, display: 'flex', flexDirection: isMobile ? 'column' : 'row', gap: 2 }}>
        <Link
          to={`/report?siscatcode=${detailedPreview?.codigoSisCat}&annoFiscal=${detailedPreview?.annoFiscal}&rptName=rptNotificacion_IBI`}
          style={{ textDecoration: 'none', width: isMobile ? '100%' : 'auto' }}
        >
          <Chip
            label="Notificar"
            color="primary"
            icon={<NotificationsIcon />}
            clickable
            sx={{
              width: '100%',
              height: 36,
              '& .MuiChip-label': { flex: 1 },
              '& .MuiChip-icon': { marginLeft: 1 },
            }}
          />
        </Link>
        <Link
          to={`/statics-property?SisCat=${detailedPreview?.codigoSisCat}&FiscalYearProperty=${detailedPreview?.annoFiscal}`}
          style={{ textDecoration: 'none', width: isMobile ? '100%' : 'auto' }}
        >
          <Chip
            label="Estadísticas"
            color="secondary"
            icon={<BarChartIcon />}
            variant="outlined"
            clickable
            sx={{
              width: '100%',
              height: 36,
              '& .MuiChip-label': { flex: 1 },
              '& .MuiChip-icon': { marginLeft: 1 },
            }}
          />
        </Link>
      </Box>
    </Paper>
  );
}