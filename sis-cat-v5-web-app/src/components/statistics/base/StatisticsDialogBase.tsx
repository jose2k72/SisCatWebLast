import React, { useState } from 'react';
import { 
  Dialog, 
  DialogTitle, 
  DialogContent,
  Box,
  Tabs,
  Tab,
  Typography,
  IconButton,
  Paper,
  Stack,
  Chip,
  useTheme,
  useMediaQuery,
} from '@mui/material';
import { X, BarChart3, Users, DollarSign, TrendingUp } from 'lucide-react';

interface TabPanelProps {
  children?: React.ReactNode;
  index: number;
  value: number;
}

function TabPanel(props: TabPanelProps) {
  const { children, value, index, ...other } = props;

  return (
    <div
      role="tabpanel"
      hidden={value !== index}
      id={`tabpanel-${index}`}
      aria-labelledby={`tab-${index}`}
      {...other}
      style={{ marginTop: '16px' }}
    >
      {value === index && (
        <Box>
          {children}
        </Box>
      )}
    </div>
  );
}

export interface StatisticsDialogBaseProps {
  open: boolean;
  onClose: () => void;
  title: string;
  subtitle: string;
  generalTabContent: React.ReactNode;
  deudoresTabContent: React.ReactNode;
  solventesTabContent: React.ReactNode;
  altoValorTabContent: React.ReactNode;
}

export default function StatisticsDialogBase({ 
  open, 
  onClose, 
  title,
  subtitle,
  generalTabContent,
  deudoresTabContent,
  solventesTabContent,
  altoValorTabContent
}: StatisticsDialogBaseProps) {
  const [tabValue, setTabValue] = useState(0);
  const theme = useTheme();
  const isMobile = useMediaQuery(theme.breakpoints.down('md'));

  const handleTabChange = (event: React.SyntheticEvent, newValue: number) => {
    setTabValue(newValue);
  };

  const tabsConfig = [
    { label: "Generales", icon: <BarChart3 size={18} />, color: "primary" },
    { label: "Deudores", icon: <Users size={18} />, color: "error" },
    { label: "Solventes", icon: <DollarSign size={18} />, color: "success" },
    { label: "Alto Valor", icon: <TrendingUp size={18} />, color: "warning" }
  ] as const;

  return (
    <Dialog 
      open={open} 
      onClose={onClose}
      maxWidth="xl"
      fullWidth
      PaperProps={{
        sx: {
          borderRadius: 3,
          minHeight: '80vh',
        }
      }}
    >
      <DialogTitle sx={{ 
          background: 'linear-gradient(135deg, rgb(6, 32, 96) 0%, rgb(86, 179, 172) 100%)',
        color: 'white',
        position: 'relative',
        pb: 3
      }}>
        <Stack direction="row" justifyContent="space-between" alignItems="flex-start">
          <Box>
            <Stack direction="row" spacing={2} alignItems="center" sx={{ mb: 1 }}>
              <BarChart3 size={28} />
              <Typography variant="h5" component="div" fontWeight="bold">
                {title}
              </Typography>
              <Chip 
                label="Estadísticas" 
                size="small" 
                sx={{ 
                  bgcolor: 'rgba(255,255,255,0.2)', 
                  color: 'white',
                  fontWeight: 'bold'
                }} 
              />
            </Stack>
            <Typography variant="body1" sx={{ opacity: 0.9 }}>
              {subtitle}
            </Typography>
          </Box>
          <IconButton 
            onClick={onClose} 
            sx={{ 
              color: 'white',
              bgcolor: 'rgba(255,255,255,0.1)',
              '&:hover': { bgcolor: 'rgba(255,255,255,0.2)' }
            }}
          >
            <X size={24} />
          </IconButton>
        </Stack>
      </DialogTitle>
      
      <DialogContent sx={{ p: 0 }}>
        <Box sx={{ width: '100%' }}>
          <Paper elevation={0} sx={{ borderRadius: 0 }}>
            <Tabs 
              value={tabValue} 
              onChange={handleTabChange} 
              variant={isMobile ? "scrollable" : "fullWidth"}
              scrollButtons={isMobile ? "auto" : false}
              sx={{
                backgroundColor: 'grey.50',
                '& .MuiTab-root': {
                  minHeight: 70,
                  textTransform: 'none',
                  fontWeight: 600,
                  fontSize: '0.95rem',
                  '&.Mui-selected': {
                    color: 'primary.main',
                    backgroundColor: 'white',
                  }
                },
                '& .MuiTabs-indicator': {
                  height: 3,
                  borderRadius: '3px 3px 0 0'
                }
              }}
            >
              {tabsConfig.map((tab, index) => (
                <Tab 
                  key={index}
                  label={
                    <Stack spacing={1} alignItems="center">
                      {tab.icon}
                      <Typography variant="caption" sx={{ fontWeight: 'inherit' }}>
                        {tab.label}
                      </Typography>
                    </Stack>
                  }
                />
              ))}
            </Tabs>
          </Paper>
          <Box sx={{ p: 3 }}>
            <TabPanel value={tabValue} index={0}>
              <Paper 
                elevation={1} 
                sx={{ 
                  p: 3, 
                  borderRadius: 2,
                  background: 'linear-gradient(135deg, #f8f9fa 0%, #ffffff 100%)',
                  border: '1px solid',
                  borderColor: 'primary.light'
                }}
              >
                {generalTabContent}
              </Paper>
            </TabPanel>
            
            <TabPanel value={tabValue} index={1}>
              <Paper 
                elevation={1} 
                sx={{ 
                  p: 3, 
                  borderRadius: 2,
                  background: 'linear-gradient(135deg, #fef2f2 0%, #ffffff 100%)',
                  border: '1px solid',
                  borderColor: 'error.light'
                }}
              >
                {deudoresTabContent}
              </Paper>
            </TabPanel>
            
            <TabPanel value={tabValue} index={2}>
              <Paper 
                elevation={1} 
                sx={{ 
                  p: 3, 
                  borderRadius: 2,
                  background: 'linear-gradient(135deg, #f0fdf4 0%, #ffffff 100%)',
                  border: '1px solid',
                  borderColor: 'success.light'
                }}
              >
                {solventesTabContent}
              </Paper>
            </TabPanel>
            
            <TabPanel value={tabValue} index={3}>
              <Paper 
                elevation={1} 
                sx={{ 
                  p: 3, 
                  borderRadius: 2,
                  background: 'linear-gradient(135deg, #fffbeb 0%, #ffffff 100%)',
                  border: '1px solid',
                  borderColor: 'warning.light'
                }}
              >
                {altoValorTabContent}
              </Paper>
            </TabPanel>
          </Box>
        </Box>
      </DialogContent>
    </Dialog>
  );
}
