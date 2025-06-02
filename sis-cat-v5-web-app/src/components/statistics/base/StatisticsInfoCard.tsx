import React from 'react';
import { Card, CardHeader, CardContent, Grid, Typography, Divider } from '@mui/material';

export interface StatisticsInfoCardItem {
  label: string;
  value: string | number | undefined;
  divider?: boolean;
  subtitle?: string;
}

interface StatisticsInfoCardProps {
  title: string;
  items: StatisticsInfoCardItem[];
}

export default function StatisticsInfoCard({ title, items }: StatisticsInfoCardProps) {
  return (
    <Card elevation={2}>
      <CardHeader title={title} />
      <CardContent>
        <Grid container spacing={1}>
          {items.map((item, index) => (
            <React.Fragment key={index}>
              {item.subtitle && (
                <Grid item xs={12}>
                  <Divider sx={{ my: 1 }} />
                  <Typography variant="subtitle2">{item.subtitle}</Typography>
                </Grid>
              )}
              {item.divider && (
                <Grid item xs={12}>
                  <Divider sx={{ my: 1 }} />
                </Grid>
              )}
              <Grid item xs={7}>
                <Typography variant="body2">{item.label}</Typography>
              </Grid>
              <Grid item xs={5}>
                <Typography variant="body2" fontWeight="bold" align="right">
                  {item.value}
                </Typography>
              </Grid>
            </React.Fragment>
          ))}
        </Grid>
      </CardContent>
    </Card>
  );
}
