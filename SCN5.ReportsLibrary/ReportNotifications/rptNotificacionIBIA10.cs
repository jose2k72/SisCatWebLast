using System.Linq;

namespace SCN5.Reports
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    /// <summary>
    /// Summary description for rptNotificacionIBIA10.
    /// </summary>
    [Description("Notificación sobre el pago del impuesto sobre bienes inmuebles del año fiscal")]
    [Category("Notificación")]
    [Rol("Admin;Estadistico")]
    public partial class rptNotificacion_IBI : Telerik.Reporting.Report
    {
        public rptNotificacion_IBI()
        {
            //
            // Required for telerik Reporting designer support
            //
            InitializeComponent();
            this.Picture1.Value = SCN5.Reports.Properties.Resources.Picture1_Value;
            this.pictureBox3.Value = SCN5.Reports.Properties.Resources.Logo_ALMA_Managua_2025;
            ReportParam.SetVisibilityReportParameters(this);
            //this.ReportParameters["codigoSiscat"].Value = Siscatcode;
            //this.ReportParameters["annofiscal"].Value = AnnoFiscal;


        }
        public static string Siscatcode { get; set; }
        public static int AnnoFiscal { get; set; }
        public static double Exencion(double? aMontoCasa, double? aMontoJubilado, double? aMontoBeneficioPropiedad)
        {
            if (aMontoBeneficioPropiedad.HasValue && aMontoBeneficioPropiedad.Value != 0)
                return aMontoBeneficioPropiedad.Value;
            if (aMontoJubilado.HasValue && aMontoJubilado.Value != 0)
                return aMontoJubilado.Value;
            if (aMontoCasa.HasValue && aMontoCasa.Value != 0)
                return aMontoCasa.Value;
            return 0;
            /*=Format("{0:N2}",
            IIF(Fields.Valor_Catastral * 0.8 - IIf(Not(Fields.Monto_Beneficio_Propiedad Is Null) And Fields.Monto_Beneficio_Propiedad <> 0, Fields.Monto_Beneficio_Propiedad,
          IIf(Not(Fields.Monto_Beneficio_Jubilado Is Null) And Fields.Monto_Beneficio_Jubilado <> 0, Fields.Monto_Beneficio_Jubilado, IIf(Not(Fields.Monto_Beneficio_CasaHabitacion Is Null) And Fields.Monto_Beneficio_CasaHabitacion <> 0, Fields.Monto_Beneficio_CasaHabitacion, 0)
         )
         ) < 0, 0,
          Fields.Valor_Catastral * 0.8 - IIf(Not(Fields.Monto_Beneficio_Propiedad Is Null) And Fields.Monto_Beneficio_Propiedad <> 0, Fields.Monto_Beneficio_Propiedad,
          IIf(Not(Fields.Monto_Beneficio_Jubilado Is Null) And Fields.Monto_Beneficio_Jubilado <> 0, Fields.Monto_Beneficio_Jubilado, IIf(Not(Fields.Monto_Beneficio_CasaHabitacion Is Null) And Fields.Monto_Beneficio_CasaHabitacion <> 0, Fields.Monto_Beneficio_CasaHabitacion, 0)
         )
         )))*/


        }

        public static System.Drawing.Image BackgroundImage(string enTramite)
        {
            if (enTramite.ToUpper() == "TRAMITE") return (System.Drawing.Image)SCN5.Reports.Properties.Resources.ResourceManager.GetObject("EnTramite96dpi_140pc");
            else if (enTramite.ToUpper() == "DIRAC") return (System.Drawing.Image)Properties.Resources.ResourceManager.GetObject("EnTramiteDIRAC");
            else if (enTramite.ToUpper() == "DISUP") return (System.Drawing.Image)Properties.Resources.ResourceManager.GetObject("Bloqueado_DISUP");
            else return (System.Drawing.Image)Properties.Resources.ResourceManager.GetObject("Arbolito96dpi_140pc");
        }
    }
}