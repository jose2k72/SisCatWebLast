namespace SCN5.Reports
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
 
    using Telerik.Reporting;
    using Telerik.Reporting.Drawing;
  
    using System.Collections.Generic;
    using System.Linq;

    /// <summary>
    /// Summary description for rptPredioIndemnizacion.
    /// </summary>
    public partial class rptPredioIndemnizacion : Telerik.Reporting.Report
    {
        public rptPredioIndemnizacion()
        {
            //
            // Required for telerik Reporting designer support
            //
            InitializeComponent();

            //ItemDataBound += rptNotificacion2Year_ItemDataBound;
            //PrediosToFind = new List<VR_Predios>() {
            //    new VR_Predios {  DisplayName="U11005800061338400:idem tercera", IdPredio= 1724752 },
            //    new VR_Predios {  DisplayName="U11005800061338400:idem secundaria", IdPredio= 1724753 },
            //    new VR_Predios {  DisplayName="U11005800061338400:Indemnizacion primaria", IdPredio= 1724754 }

            //};

            this.ReportParameters["propiedades"].AvailableValues.DataSource = PrediosToFind;
            this.Picture1.Value = SCN5.Reports.Properties.Resources.Picture1_Value;
            this.pictureBox3.Value = SCN5.Reports.Properties.Resources.Logo_ALMA_Managua_2025;
            ReportParam.SetVisibilityReportParameters(this);
        }
        public static IEnumerable<VR_Predios> PrediosToFind { get; set; }
        //private void rptNotificacion2Year_ItemDataBound(object sender, EventArgs e)
        //{
        //    // Poner los nombres de todos los propietarios.
        //    var context = new SisCatNET_4Entities();
        //    var id = ((List<PD_Propiedades>)entityDataSource1.Parameters["aPropiedades"].Value)[0].Id;
        //    var q = from d in context.PC_PropietariosContribuyentes
        //            join dc in context.LNK_Propiedades_Propietarios on d.Id equals dc.IdPropietario
        //            where dc.IdPropiedad == id
        //            select d;

        //    var text = Enumerable.Aggregate(q, "", (p_current, p_propietario) => p_current + (p_propietario.CodigoPropietario + "/" + p_propietario.FullName + " / "));
        //    txtNombrePropietario.Value = text;
        //}

       

        public static string ConstanciaAvaluo(string aObservacionesInt)
        {
            if (aObservacionesInt == null)
            {
                return "ERROR: Observaciones internas no puede estar vacío";
            }
            string constancia = "";
            string[] arr = aObservacionesInt.Split(Environment.NewLine.ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
            if (arr != null && arr.Length > 0)
                constancia = arr[0];

            return string.Format("CONSTANCIA DE AVALÚO {0}",constancia);
        }

        public static string Objetivo(string aObservacionesInt)
        {

            string objetivo = "";
            string[]arr=  aObservacionesInt.Split(Environment.NewLine.ToCharArray(),StringSplitOptions.RemoveEmptyEntries );
            if (arr != null && arr.Length > 1)
                objetivo = arr[1];
            return string.Format("OBJETIVO DEL AVALÚO: {0}", objetivo);
        }

        public static string Proyecto(string aObservacionesInt)
        {
            string proyecto = "";
            string[] arr = aObservacionesInt.Split(Environment.NewLine.ToCharArray(),StringSplitOptions.RemoveEmptyEntries);
            if (arr != null && arr.Length >2)
                proyecto = arr[2];
            return string.Format("Proyecto: {0}", proyecto);
        }

        public static string ConstanciaAvaluo2(string aObservacionesInt)
        {
            string proyecto = "";
            string[] arr = aObservacionesInt.Split(Environment.NewLine.ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
            if (arr != null && arr.Length > 3)
                proyecto = arr[3];
            return string.Format("CONSTANCIA DE AVALÚO {0}", proyecto);
        }

        public static string Objetivo2(string aObservacionesInt)
        {
            string proyecto = "";
            string[] arr = aObservacionesInt.Split(Environment.NewLine.ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
            if (arr != null && arr.Length > 4)
                proyecto = arr[4];
            return string.Format("OBJETIVO DEL AVALÚO: {0}", proyecto);
        }

        public static string Proyecto2(string aObservacionesInt)
        {
            string proyecto = "";
            string[] arr = aObservacionesInt.Split(Environment.NewLine.ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
            if (arr != null && arr.Length > 5)
                proyecto = arr[5];
            return string.Format("Proyecto: {0}", proyecto);
        }

        public static string SujetoPasivoFormat(String sujetoPasivo)
        {
            if (!string.IsNullOrEmpty(sujetoPasivo))
            {
                string[] _result = sujetoPasivo.Trim().Split('/');
                return sujetoPasivo;
                //return _result.Length > 2 ? _result[0] : sujetoPasivo; //Ver por que esto
            }

            return "";
        }
    }
}