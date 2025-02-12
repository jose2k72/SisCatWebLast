using System.Linq;

namespace SCN5.Reports
{
    using System;
    using System.ComponentModel;
   

    /// <summary>
    /// Summary description for rptNotificacionIBIA10.
    /// </summary>
    [Description("Notificación sobre el pago del impuesto sobre bienes inmuebles de múltiples años fiscales")]
    [Category("Notificación")]
    [Rol("Admin;Estadistico")]

    public partial class rptNotificacion_IBI_Multiples_Años : Telerik.Reporting.Report
    {
        public rptNotificacion_IBI_Multiples_Años()
        {
            //
            // Required for telerik Reporting designer support
            //
            InitializeComponent();

            //
            // TODO: Add any constructor code after InitializeComponent call
            //
            this.Picture1.Value = SCN5.Reports.Properties.Resources.Picture1_Value;
            this.pictureBox3.Value = SCN5.Reports.Properties.Resources.Logo_ALMA_Managua_2025;
            ReportParam.SetVisibilityReportParameters(this);
            //this.ReportParameters["codigoSiscat"].Value = Siscatcode;
            //this.ReportParameters["annofiscal"].Value = AnnoFiscal;

        }
        public static string Siscatcode { get; set; }
        public static int AnnoFiscal { get; set; }
        public static System.Drawing.Image BackgroundImage(string enTramite)
        {
            
            if (enTramite.ToUpper() == "TRAMITE") return (System.Drawing.Image)SCN5.Reports.Properties.Resources.ResourceManager.GetObject("EnTramite96dpi_140pc");
            else if (enTramite.ToUpper() == "DIRAC") return (System.Drawing.Image)Properties.Resources.ResourceManager.GetObject("EnTramiteDIRAC");
            else return (System.Drawing.Image)Properties.Resources.ResourceManager.GetObject("Arbolito96dpi_140pc");
        }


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
            //if (aMontoJubilado.HasValue && aMontoJubilado.Value != 0)
            //    return 0;
            return 0;
        }
        public static string FormatCodigoSiscat(string codigo)
        {
            if (codigo.Contains("\n"))
                return codigo.Replace("\n", String.Empty).Trim();
            else if (codigo.Contains("\r"))
                return codigo.Replace("\r", String.Empty).Trim();
            else if (codigo.Contains("\r\n"))
                return codigo.Replace("\r\n", String.Empty).Trim();
            else
                return codigo;
        }

    }
}