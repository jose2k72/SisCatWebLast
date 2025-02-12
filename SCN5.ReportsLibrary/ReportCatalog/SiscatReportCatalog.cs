namespace SCN5.Reports
{
    using SCN5.Reports.Properties;
    using SCN5.Reports.ReportGeneral;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Linq;

    /// <summary>
    /// Summary description for ReportCatalog.
    /// </summary>
    [Browsable(false)]
    public partial class SiscatReportCatalog : Telerik.Reporting.Report
    {
        
        public SiscatReportCatalog()
        {
            //
            // Required for Telerik Reporting designer support
            //
            InitializeComponent();
            //
            // TODO: Add any constructor code after InitializeComponent call
            //
            this.Picture1.Value = SCN5.Reports.Properties.Resources.Picture1_Value;
            this.pictureBox3.Value = SCN5.Reports.Properties.Resources.Logo_ALMA_Managua_2025;
            this.pictureBox1.Value = SCN5.Reports.Properties.Resources.photo_2024_09_21_16_00_49;
            this.objectDataSource2.DataSource = Categorias;


        }
       
        public static IEnumerable<ReportMetaInfo> Reportes{ get; set; }
        public IEnumerable<string> Categorias { get {return Reportes.Select(x => x.Category).Distinct(); } }
        public static IEnumerable<ReportMetaInfo> GetReportsByCategory(string category)
        {
            var reportes = Reportes.Where(x => x.Category == category).ToList();
            reportes.Sort(delegate (ReportMetaInfo t1, ReportMetaInfo t2) { return t1.Name.CompareTo(t2.Name); });
            for (int i = 0; i < reportes.Count; i++) 
            {
                reportes[i].Index = i;
            }
            return reportes ;
        }

    }
}