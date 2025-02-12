namespace SCN5.Reports
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Linq.Expressions;
    using System.ComponentModel;
    using SCN5.Reports.Properties;



    /// <summary>
    /// Summary description for rptNotificacion2Year.
    /// </summary>
   
    [Description("Notificación sobre el pago del impuesto sobre bienes inmuebles del año fiscal vigente y su antecesor")]
    [Category("Notificación")]
    [Rol("Admin;Asesor")]
    public partial class rptNotificacion_Dos_Años : Telerik.Reporting.Report
    {
        public rptNotificacion_Dos_Años()
        {
            //
            // Required for telerik Reporting designer support
            //
            InitializeComponent();
            ReportParam.SetVisibilityReportParameters(this);
            //this.ReportParameters["codigoSiscat"].Value = Siscatcode;
            //this.ReportParameters["annofiscal"].Value = AnnoFiscal;

            //
            // TODO: Add any constructor code after InitializeComponent call
            //
            this.Picture1.Value = SCN5.Reports.Properties.Resources.Picture1_Value;
            this.pictureBox3.Value = SCN5.Reports.Properties.Resources.Logo_ALMA_Managua_2025;
            (this.PageSettings.Watermarks[0]as Telerik.Reporting.Drawing.PictureWatermark).Image = SCN5.Reports.Properties.Resources.Arbolito96dpi_140pc;
        }

        public static string Siscatcode { get;  set; }
        public static int AnnoFiscal { get;  set; }

        public static string Exencion(double? aMontoCasa, double? aMontoJubilado, double? aMontoBeneficioPropiedad)
        {
            if (aMontoBeneficioPropiedad.HasValue && aMontoBeneficioPropiedad.Value != 0)
                return string.Format("{0:N2}", aMontoBeneficioPropiedad.Value);
            if (aMontoCasa.HasValue && aMontoCasa.Value != 0)
                return string.Format("{0:N2}", aMontoCasa.Value);
            if (aMontoJubilado.HasValue && aMontoJubilado.Value != 0)
                return "SI";
            return "0.00";
        }

        public static double ExencionValue(double? aMontoCasa, double? aMontoJubilado, double? aMontoBeneficioPropiedad)
        {
            if (aMontoBeneficioPropiedad.HasValue && aMontoBeneficioPropiedad.Value != 0)
                return aMontoBeneficioPropiedad.Value;
            if (aMontoCasa.HasValue && aMontoCasa.Value != 0)
                return aMontoCasa.Value;
            if (aMontoJubilado.HasValue && aMontoJubilado.Value != 0)
                return 0;
            return 0;
        }


    }
}