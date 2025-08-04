namespace SCN5.Reports.ReportGeneral
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
  
    using Telerik.Reporting;
    using Telerik.Reporting.Drawing;
   
    using System.Collections.Generic;

    /// <summary>
    /// Summary description for rptProp2.
    /// </summary>
    [Description("Reporte de consolidado de manzanas dado un codigo")]
    [Category("General")]
    [Rol("Admin;Asesor")]
    public partial class rptConsolidadoManzana : Telerik.Reporting.Report
    {
        public rptConsolidadoManzana()
        {
            //
            // Required for telerik Reporting designer support
            //
            InitializeComponent();
            ReportParam.SetVisibilityReportParameters(this); ;
            //
            // TODO: Add any constructor code after InitializeComponent call
            //
        }


    }
}