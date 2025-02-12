namespace SCN5.Reports.ReportGeneral
{
    using System;
    using System.ComponentModel;
    using System.Drawing;

    using Telerik.Reporting;
    using Telerik.Reporting.Drawing;

    using System.Collections.Generic;

    /// <summary>
    /// Summary description for Report1.
    /// </summary>
    [Description("Reporte de consolidado de maquinarias dado un listado de predios")]
    [Category("General")]
    [Rol("Admin;Asesor")]
    public partial class rptConsolidadoMaquinarias : Telerik.Reporting.Report
    {
        public rptConsolidadoMaquinarias()
        {
            //
            // Required for telerik Reporting designer support
            //
            InitializeComponent();
            ReportParam.SetVisibilityReportParameters(this);
            this.ReportParameters["propiedades"].AvailableValues.DataSource = PrediosToFind;

            //
            // TODO: Add any constructor code after InitializeComponent call
            //
        }
        public static IEnumerable<VR_Predios> PrediosToFind { get; set; }

    }
}
