using System.Collections.Generic;
using System.ComponentModel;

namespace SCN5.Reports.ReportGeneral
{
    /// <summary>
    /// Summary description for rptConsolidado_Barrio.
    /// </summary>
    [Description("Reporte de consolidado de barrios dado un listado de barrios")]
    [Category("General")]
    [Rol("Admin;Asesor")]
    public partial class rptConsolidado_Barrio : Telerik.Reporting.Report
    {
        public rptConsolidado_Barrio()
        {
            //
            // Required for telerik Reporting designer support
            //
            InitializeComponent();
            //BarriosId = new List<MZ_Barrios>() { new MZ_Barrios() { Id= 996 , Nombre= "LOMA LINDA (3)" },
            //    new MZ_Barrios(){ Id= 917 , Nombre= "SECTOR NORTE ESTANCIA DE SANTO DOMINGO 1 (5)"} };
            ReportParam.SetVisibilityReportParameters(this);

            this.ReportParameters["barrioIds"].AvailableValues.DataSource = BarriosId;


            //
            // TODO: Add any constructor code after InitializeComponent call
            //
        }
        public static IEnumerable<MZ_Barrios> BarriosId { get; set; }
    }
}