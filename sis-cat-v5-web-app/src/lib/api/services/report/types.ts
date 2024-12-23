export type ReportParams = {
    rptName: string;
    siscatcode: string;
    annoFiscal: number;
    barrios?: { Id: number; Nombre: string }[];
    predios?: { IdPredio: number; DisplayName: string }[];
    annoFiscalFinal?: number;
    tasa?: number;
  };
  
  export type ReportResponse = {
    fileName: string;
  };