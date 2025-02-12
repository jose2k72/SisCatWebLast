namespace SCN5.Reports.ReportGeneral
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
  
    using Telerik.Reporting;
    using Telerik.Reporting.Drawing;


    /// <summary>
    /// Summary description for rptEdificaciones.
    /// </summary>
    [Description("Reporte de edificaciones")]
    [Category("General")]
    [Rol("Admin;Asesor")]
    public partial class rptEdificaciones : Telerik.Reporting.Report
    {
        public rptEdificaciones()
        {
            //
            // Required for telerik Reporting designer support
            //
            InitializeComponent();

            //ReportParam.SetVisibilityReportParameters(this);
            //Telerik.Reporting.InstanceReportSource reportSource1 = new Telerik.Reporting.InstanceReportSource();

            //reportSource1.ReportDocument = new rptMejorasEdificaciones();
            //subReport2.ReportSource = reportSource1;
            //
            // TODO: Add any constructor code after InitializeComponent call
            //
        }

        private void rptEdificaciones_ItemDataBound(object sender, EventArgs e)
        {

           
        }
    }
}