import { useQuery } from "@tanstack/react-query";
import { ReportService } from "./report-service";
import { ReportParams } from "./types";
import { useQueryStates } from "nuqs";
import { reportParams } from "../../../utils/report-params";

export const REPORT_QUERY_KEY = "REPORT_QUERY_KEY";

export function useGeneratePdf() {
  const [{ rptName, annoFiscal, siscatcode }, setParams] = useQueryStates(reportParams);

  const generateReport = async () => {
    const params: ReportParams = {
      rptName: rptName as string,
      siscatcode: siscatcode as string,
      annoFiscal: annoFiscal as number, 
      barrios: [],
      predios: [],
      // Parámetros específicos para reportes con rango de años
      ...(rptName === 'rptMora_Deudas_Por_Propiedad' ? {
        annoFiscal: annoFiscal as number,
        annoFiscalFinal: new Date().getFullYear()
      } : {}),
      // Parámetros específicos para reportes con tasa
      ...(rptName === 'rptCBU_TRERRENO_EDIFICIO_POR_PROPIEDAD' ? {
        tasa: 36.6,
      } : {}),
      // Parámetros específicos para reportes de múltiples propiedades
      ...(rptName === 'rptPropiedades' ? {
        predios: [
          { IdPredio: 1841 , DisplayName: "1003_U511001048034(2016)" },
          { IdPredio: 1842 , DisplayName: "1003_U511001048034(2017)" }
        ]
      } : {}),
      // Parámetros específicos para reportes de indemnización
      ...(rptName === 'rptPredioIndemnizacion' ? {
        predios: [
          { IdPredio: 1841 , DisplayName: "1003_U511001048034(2016)" },
          { IdPredio: 1842 , DisplayName: "1003_U511001048034(2017)" }
        ]
      } : {}),
      // Parámetros específicos para reportes por barrio
      ...(rptName === 'rptConsolidado_Barrio' ? {
        barrios: [
          { Id: 996 , Nombre: "LOMA LINDA (3)" },
          { Id: 917 , Nombre: "SECTOR NORTE ESTANCIA DE SANTO DOMINGO 1 (5)"}
        ],
      } : {})
    };

    return ReportService.generateReport(params);
  };

  return useQuery({
    queryKey: [REPORT_QUERY_KEY, rptName, annoFiscal, siscatcode],
    queryFn: generateReport,
    enabled: !!rptName && !!siscatcode && !!annoFiscal,
    select: (data) => data.fileName,
  });
}