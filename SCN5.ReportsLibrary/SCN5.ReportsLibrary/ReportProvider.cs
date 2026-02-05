using SCN5.Reports.ReportGeneral;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Telerik.Reporting;

namespace SCN5.Reports
{
    /// <summary>
    /// clase encargada de saber que reportes debe generar a pdf 
    /// </summary>
    public class ReportProvider : IReportProvider
    {

        public byte[] GenerateReportPdf(ReportParam reportParam)
        {
            // arreglar esto cuando se vayan adicionando reportes
            Telerik.Reporting.Report reports;
            switch (reportParam.rptName)
            {

                case "rptNotificacion_IBI":

                    reports = new rptNotificacion_IBI();
                    reports.ReportParameters["codigoSiscat"].Value = reportParam.siscatcode;
                    reports.ReportParameters["annofiscal"].Value = reportParam.annoFiscal;
                    return ReportUtils.SaveReportBytes(reports);
                case "rptNotificacion_Dos_Años":

                    reports = new rptNotificacion_Dos_Años();
                    reports.ReportParameters["codigoSiscat"].Value = reportParam.siscatcode;
                    reports.ReportParameters["annofiscal"].Value = reportParam.annoFiscal;
                    return ReportUtils.SaveReportBytes(reports);
                case "rptNotificacion_IBI_Multiples_Años":
                    reports = new rptNotificacion_IBI_Multiples_Años();
                    reports.ReportParameters["codigoSiscat"].Value = reportParam.siscatcode;
                    reports.ReportParameters["annofiscal"].Value = reportParam.annoFiscal;
                    return ReportUtils.SaveReportBytes(reports);
                case "rptCBU_TRERRENO_EDIFICIO_POR_PROPIEDAD":
                    reports = new rptCBU_TRERRENO_EDIFICIO_POR_PROPIEDAD();
                    reports.ReportParameters["codSisCat"].Value = reportParam.siscatcode;
                    reports.ReportParameters["tasa"].Value = reportParam.tasa;
                    return ReportUtils.SaveReportBytes(reports);
                case "rptInmueble_6_Años":
                    reports = new rptInmueble_6_Años();
                    reports.ReportParameters["codigoSiscatNuevo"].Value = reportParam.siscatcode;
                    reports.ReportParameters["annofiscal"].Value = reportParam.annoFiscal;
                    return ReportUtils.SaveReportBytes(reports);
                case "rptMora_Deudas_Por_Propiedad":
                    reports = new rptMora_Deudas_Por_Propiedad();
                    reports.ReportParameters["SiscatCode"].Value = reportParam.siscatcode;
                    reports.ReportParameters["AñoInicial"].Value = reportParam.annoFiscal;
                    reports.ReportParameters["annoFinal"].Value = reportParam.annoFiscalFinal;
                    return ReportUtils.SaveReportBytes(reports);
                case "rptPropiedad":
                    reports = new rptPropiedad();
                    reports.ReportParameters["aCodigoSisCat"].Value = reportParam.siscatcode;
                    reports.ReportParameters["annoFical"].Value = reportParam.annoFiscal;
                    return ReportUtils.SaveReportBytes(reports);
                case "rptPropiedades":
                    rptPropiedades.PrediosToFind = reportParam.predios;
                    reports = new rptPropiedades();
                    return ReportUtils.SaveReportBytes(reports);
                case "rptConsolidado_Barrio":
                    rptConsolidado_Barrio.BarriosId = reportParam.barrios;
                    reports = new rptConsolidado_Barrio();
                    return ReportUtils.SaveReportBytes(reports);
                case "rptPredioIndemnizacion":
                    rptPredioIndemnizacion.PrediosToFind = reportParam.predios;
                    reports = new rptPredioIndemnizacion();
                    reports.ReportParameters["AnnoFiscal"].Value = reportParam.annoFiscal;
                    return ReportUtils.SaveReportBytes(reports);
                case "rptConsolidadoManzana":
                    reports = new rptConsolidadoManzana();
                    reports.ReportParameters["codigoSiscat"].Value = reportParam.siscatcode;
                    reports.ReportParameters["annofiscal"].Value = reportParam.annoFiscal;
                    return ReportUtils.SaveReportBytes(reports);
                case "rptMaquinarias":
                    reports = new rptMaquinarias();
                    reports.ReportParameters["codigoSiscat"].Value = reportParam.siscatcode;
                    return ReportUtils.SaveReportBytes(reports);
                case "rptEdificaciones":
                    reports = new rptEdificaciones();
                    reports.ReportParameters["aCodigoSisCat"].Value = reportParam.siscatcode;
                    reports.ReportParameters["AnnoFiscal"].Value = reportParam.annoFiscal;
                    
                    return ReportUtils.SaveReportBytes(reports);
                default:
                    return null;
            }
        }
        public Report GetReport(ReportParam reportParam)
        {
            // arreglar esto cuando se vayan adicionando reportes
            Telerik.Reporting.Report reports;
            switch (reportParam.rptName)
            {

                case "rptNotificacion_IBI":

                    reports = new rptNotificacion_IBI();
                    reports.ReportParameters["codigoSiscat"].Value = reportParam.siscatcode;
                    reports.ReportParameters["annofiscal"].Value = reportParam.annoFiscal;
                    return reports;
                case "rptNotificacion_Dos_Años":

                    reports = new rptNotificacion_Dos_Años();
                    reports.ReportParameters["codigoSiscat"].Value = reportParam.siscatcode;
                    reports.ReportParameters["annofiscal"].Value = reportParam.annoFiscal;
                    return reports;
                case "rptNotificacion_IBI_Multiples_Años":
                    reports = new rptNotificacion_IBI_Multiples_Años();
                    reports.ReportParameters["codigoSiscat"].Value = reportParam.siscatcode;
                    reports.ReportParameters["annofiscal"].Value = reportParam.annoFiscal;
                    return reports;
                case "rptCBU_TRERRENO_EDIFICIO_POR_PROPIEDAD":
                    reports = new rptCBU_TRERRENO_EDIFICIO_POR_PROPIEDAD();
                    reports.ReportParameters["codSisCat"].Value = reportParam.siscatcode;
                    reports.ReportParameters["tasa"].Value = reportParam.tasa;
                    return reports;
                case "rptInmueble_6_Años":
                    reports = new rptInmueble_6_Años();
                    reports.ReportParameters["codigoSiscatNuevo"].Value = reportParam.siscatcode;
                    reports.ReportParameters["annofiscal"].Value = reportParam.annoFiscal;
                    return reports;
                case "rptMora_Deudas_Por_Propiedad":
                    reports = new rptMora_Deudas_Por_Propiedad();
                    reports.ReportParameters["SiscatCode"].Value = reportParam.siscatcode;
                    reports.ReportParameters["AñoInicial"].Value = reportParam.annoFiscal;
                    reports.ReportParameters["annoFinal"].Value = reportParam.annoFiscalFinal;
                    return reports;
                case "rptPropiedad":
                    reports = new rptPropiedad();
                    reports.ReportParameters["aCodigoSisCat"].Value = reportParam.siscatcode;
                    reports.ReportParameters["annoFical"].Value = reportParam.annoFiscal;
                    return reports;
                case "rptPropiedades":
                    rptPropiedades.PrediosToFind = reportParam.predios;
                    reports = new rptPropiedades();
                    return reports;
                case "rptConsolidado_Barrio":
                    rptConsolidado_Barrio.BarriosId = reportParam.barrios;
                    reports = new rptConsolidado_Barrio();
                    return reports;
                case "rptPredioIndemnizacion":
                    rptPredioIndemnizacion.PrediosToFind = reportParam.predios;
                    reports = new rptPredioIndemnizacion();
                    reports.ReportParameters["AnnoFiscal"].Value = reportParam.annoFiscal;
                    return reports;
                case "rptConsolidadoManzana":
                    reports = new rptConsolidadoManzana();
                    reports.ReportParameters["codigoSiscat"].Value = reportParam.siscatcode;
                    reports.ReportParameters["annofiscal"].Value = reportParam.annoFiscal;
                    return reports;
                case "rptMaquinarias":
                    reports = new rptMaquinarias();
                    reports.ReportParameters["codigoSiscat"].Value = reportParam.siscatcode;
                    return reports;
                case "rptEdificaciones":
                    reports = new rptEdificaciones();
                    reports.ReportParameters["aCodigoSisCat"].Value = reportParam.siscatcode;
                    reports.ReportParameters["AnnoFiscal"].Value = reportParam.annoFiscal;
                    return reports;
                default:
                    return null;
            }
        }
    }
}
