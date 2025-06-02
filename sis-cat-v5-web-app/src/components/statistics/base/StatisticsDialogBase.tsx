import React, { useState } from 'react';
import { 
  Dialog, 
  DialogTitle, 
  DialogContent,
  Box,
  Tabs,
  Tab,
  Typography,
} from '@mui/material';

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

  const handleTabChange = (event: React.SyntheticEvent, newValue: number) => {
    setTabValue(newValue);
  };

  return (
    <Dialog 
      open={open} 
      onClose={onClose}
      maxWidth="lg"
      fullWidth
    >
      <DialogTitle>
        <Typography variant="h5" component="div" fontWeight="bold">
          {title}
        </Typography>
        <Typography variant="subtitle1" color="text.secondary">
          {subtitle}
        </Typography>
      </DialogTitle>
      <DialogContent dividers>
        <Box sx={{ width: '100%' }}>
          <Box sx={{ borderBottom: 1, borderColor: 'divider' }}>
            <Tabs 
              value={tabValue} 
              onChange={handleTabChange} 
              variant="fullWidth"
            >
              <Tab label="Generales" />
              <Tab label="Deudores" />
              <Tab label="Solventes" />
              <Tab label="Alto Valor" />
            </Tabs>
          </Box>
          <TabPanel value={tabValue} index={0}>
            {generalTabContent}
          </TabPanel>
          <TabPanel value={tabValue} index={1}>
            {deudoresTabContent}
          </TabPanel>
          <TabPanel value={tabValue} index={2}>
            {solventesTabContent}
          </TabPanel>
          <TabPanel value={tabValue} index={3}>
            {altoValorTabContent}
          </TabPanel>
        </Box>
      </DialogContent>
    </Dialog>
  );
}
