namespace SCN5.Reports.ReportGeneral
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
   
    using Telerik.Reporting;
    using Telerik.Reporting.Drawing;


    /// <summary>
    /// Summary description for rptMaquinarias.
    /// </summary>
    [Description("Reporte de maquinarias ")]
    [Category("General")]
    [Rol("Admin;Asesor")]
    public partial class rptMaquinarias : Telerik.Reporting.Report
    {
        public rptMaquinarias()
        {
            //
            // Required for telerik Reporting designer support
            //
            InitializeComponent();
            //ReportParam.SetVisibilityReportParameters(this);
            //this.Field47.Value = DateTime.Now.Day.ToString()+"/"+ DateTime.Now.Month + "/"+ DateTime.Now.Year;

        }
       
    }
}