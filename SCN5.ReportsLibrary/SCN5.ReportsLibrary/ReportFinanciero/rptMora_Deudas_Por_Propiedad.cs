using System;
using System.ComponentModel;


namespace SCN5.Reports
{
    /// <summary>
    /// Summary description for rptMora_Deudas_Por_Propiedad.
    /// </summary>
    /// 
    [Description("Reporte financiero sobre las deudas de una propiedad entre dos años fiscales")]
    [Category("Financiero")]
    [Rol("Admin;Asesor")]
    public partial class rptMora_Deudas_Por_Propiedad : Telerik.Reporting.Report
    {
        public rptMora_Deudas_Por_Propiedad()
        {
            //
            // Required for telerik Reporting designer support
            //
            InitializeComponent();

            this.Picture1.Value = SCN5.Reports.Properties.Resources.Picture1_Value;
            this.pictureBox1.Value = SCN5.Reports.Properties.Resources.Logo_ALMA_Managua_2025;
            ReportParam.SetVisibilityReportParameters(this);
            //this.ReportParameters["SiscatCode"].Value = Siscatcode;
            //this.ReportParameters["AñoInicial"].Value = AnnoFiscal;
            //this.ReportParameters["annoFinal"].Value = AnnoFiscalFinal;

            //
            // TODO: Add any constructor code after InitializeComponent call
            //
        }

        public static string Siscatcode { get;  set; }
        public static int AnnoFiscal { get;  set; }
        public static int AnnoFiscalFinal { get;  set; }

        public static string NivelCoincidencia(bool grupo1, bool grupo2, bool grupo3, bool grupo4, bool grupo5)
        {
            if (grupo1)
                return "INETER + CONTRIBUYENTE";
            if (grupo2)
                return "SISCAT + CONTRIBUYENTE";
            if (grupo3)
                return "INETER + SISCAT + CONTRIBUYENTE";
            if (grupo4)
                return "INETER + SISCAT";
            if (grupo5)
                return "SOLO UN CÓDIGO";
            return "SIN COINCIDENCIA";
        }
    }
}