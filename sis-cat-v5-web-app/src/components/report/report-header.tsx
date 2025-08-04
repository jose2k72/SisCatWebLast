import React from 'react'
import { motion } from "framer-motion"
import { Select, MenuItem, Typography, FormControl, InputLabel, Box, Paper } from "@mui/material"
import { useQueryStates } from "nuqs"
import { reportParams, ReportType } from '../../lib/utils/report-params'

const reportOptions: { value: ReportType; description: string }[] = [
  { value: "rptNotificacion_IBI", description: "Notificación IBI" },
  { value: "rptNotificacion_Dos_Años", description: "Notificación Dos Años" },
  { value: "rptNotificacion_IBI_Multiples_Años", description: "Notificación IBI Múltiples Años" },
  { value: "rptCBU_TRERRENO_EDIFICIO_POR_PROPIEDAD", description: "CBU Terreno Edificio por Propiedad" },
  { value: "rptInmueble_6_Años", description: "Inmueble 6 Años" },
  { value: "rptMora_Deudas_Por_Propiedad", description: "Mora Deudas por Propiedad" },
  { value: "rptPropiedad", description: "Reporte de Propiedad" },
  { value: "rptPropiedades", description: "Reporte de Propiedades" },
  { value: "rptConsolidado_Barrio", description: "Consolidado por Barrio" },
  { value: "rptPredioIndemnizacion", description: "Predio Indemnización" },
  { value: "rptConsolidadoManzana", description: "Consolidado por Manzana" },
  { value: "rptMaquinarias", description: "Reporte de Maquinarias" },
  { value: "rptEdificaciones", description: "Reporte de Edificaciones" },
]

export function ReportHeader() {
  const [params, setParams] = useQueryStates(reportParams)

  const selectedReport = reportOptions.find(option => option.value === params.rptName)

  return (
    <motion.div
      initial={{ opacity: 0, y: 20 }}
      animate={{ opacity: 1, y: 0 }}
      transition={{ duration: 0.5 }}
    >
      <Paper elevation={0} sx={{ p: 2, mb: 2, backgroundColor: 'background.default' }}>
        <Typography variant="h5" component="h1" gutterBottom>
          Reporte
        </Typography>
        {selectedReport && (
          <Typography variant="h6" component="h2" gutterBottom color="primary">
            {selectedReport.description}
          </Typography>
        )}
      </Paper>
      <FormControl fullWidth sx={{ mb: 2 }}>
        <InputLabel id="report-type-select-label">Tipo de Reporte</InputLabel>
        <Select
          labelId="report-type-select-label"
          id="report-type-select"
          value={params.rptName}
          onChange={(e) => setParams({ ...params, rptName: e.target.value as ReportType })}
          fullWidth
          label="Tipo de Reporte"
        >
          {reportOptions.map((option) => (
            <MenuItem key={option.value} value={option.value}>
              <Typography variant="body2">{option.description}</Typography>
            </MenuItem>
          ))}
        </Select>
      </FormControl>
    </motion.div>
  )
}