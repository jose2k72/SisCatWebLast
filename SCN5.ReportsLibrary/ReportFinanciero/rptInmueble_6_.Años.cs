using System;
using System.ComponentModel;


namespace SCN5.Reports
{
    /// <summary>
    /// Summary description for rptInmueble_6_.
    /// </summary>
    /// 
    [Description("Reporte financiero sobre el IBI de un inmueble del año fiscal vigente y 6 años presedentes")]
    [Category("Financiero")]
    [Rol("Admin;Asesor")]
    public partial class rptInmueble_6_Años: Telerik.Reporting.Report
    {
        public rptInmueble_6_Años()
        {
            //
            // Required for telerik Reporting designer support
            //
            InitializeComponent();
            this.Picture1.Value = SCN5.Reports.Properties.Resources.Picture1_Value;
            this.pictureBox1.Value = SCN5.Reports.Properties.Resources.Logo_ALMA_Managua_2025;
            ReportParam.SetVisibilityReportParameters(this);
            //this.ReportParameters["codigoSiscatNuevo"].Value = Siscatcode;
            //this.ReportParameters["annofiscal"].Value = AnnoFiscal;

            //
            // TODO: Add any constructor code after InitializeComponent call
            //
        }

        public static string Siscatcode { get; set; }
        public static int AnnoFiscal { get; set; }

        public static double Total(double? ibi, double? ibi1, double? ibi2, double? ibi3, double? ibi4, double? ibi5, double? ibi6)
        {
          double total=(ibi.HasValue?ibi.Value:0)+(ibi1.HasValue?ibi1.Value:0) + (ibi2.HasValue ? ibi2.Value : 0) + (ibi3.HasValue ? ibi3.Value : 0) + (ibi4.HasValue ? ibi4.Value : 0) + (ibi5.HasValue ? ibi5.Value : 0) + (ibi6.HasValue ? ibi6.Value : 0);
            return total;
        }
    }
}
