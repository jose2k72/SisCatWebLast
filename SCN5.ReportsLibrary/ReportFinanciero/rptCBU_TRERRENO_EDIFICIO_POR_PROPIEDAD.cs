namespace SCN5.Reports
{
    using SCN5.Reports.Properties;
    using System;
    using System.ComponentModel;
  

    /// <summary>
    /// Summary description for rptCBU_TRERRENO_EDIFICIO_POR_PROPIEDAD.
    /// </summary>
    /// 
    [Description("Reporte financiero sobre el CBU del terreno y edificio de una propiedad ")]
    [Category("Financiero")]
    [Rol("Admin;Asesor")]
    public partial class rptCBU_TRERRENO_EDIFICIO_POR_PROPIEDAD : Telerik.Reporting.Report
    {
        public rptCBU_TRERRENO_EDIFICIO_POR_PROPIEDAD()
        {
            //
            // Required for telerik Reporting designer support
            //
            InitializeComponent();
            this.Picture1.Value = SCN5.Reports.Properties.Resources.Picture1_Value;
            this.pictureBox1.Value = SCN5.Reports.Properties.Resources.Logo_ALMA_Managua_2025;
            ReportParam.SetVisibilityReportParameters(this);
            //this.ReportParameters["codSisCat"].Value = Siscatcode;
            //this.ReportParameters["tasa"].Value = Tasa;

            //
            // TODO: Add any constructor code after InitializeComponent call
            //
        }

        public static string Siscatcode { get;  set; }
        public static double Tasa { get;  set; }
    }
}