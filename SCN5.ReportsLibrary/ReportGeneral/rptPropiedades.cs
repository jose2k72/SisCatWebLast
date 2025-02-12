namespace SCN5.Reports
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
  


    /// <summary>
    /// Summary description for rptPropiedades.
    /// </summary>
    /// 
    [Description("Reporte de propiedades dado un listado de propiedades")]
    [Category("General")]
    [Rol("Admin;Asesor")]
    public partial class rptPropiedades : Telerik.Reporting.Report
    {
        public rptPropiedades()
        {
            //
            // Required for telerik Reporting designer support
            //
            InitializeComponent();

            //this.objectDataSource1.DataSource = PrediosToFind;
            // rptPropiedades.PrediosToFind = this.GetPredios();
            ReportParam.SetVisibilityReportParameters(this);
            this.ReportParameters["propiedades"].AvailableValues.DataSource = PrediosToFind;
            // entityDataSource1
            // 

        }
        public IEnumerable<VR_Predios> GetPredios()
        {
            return new List<VR_Predios>() { new VR_Predios() { IdPredio= 1841 , DisplayName= "1003_U511001048034(2016)" },
                new VR_Predios(){ IdPredio= 1842 , DisplayName= "1003_U511001048034(2017)"} };

        }
        public static IEnumerable<VR_Predios> PrediosToFind { get; set; }
        public static string GetOperadorDelineador(String operadores)
        {

            if (!string.IsNullOrEmpty(operadores))
            {
                string[] _result = operadores.Trim().Split('/');
                return _result.Length > 0 ? _result[0] : "";
            }

            return "";
        }
        
        public static string GetOperadorAlfa(String operadores)
        {

            if (!string.IsNullOrEmpty(operadores))
            {
                string[] _result = operadores.Trim().Split('/');
                return _result.Length > 1 ? _result[1] : "";
            }

            return "";
        }

        public static string GetOperadorValuador(String operadores)
        {

            if (!string.IsNullOrEmpty(operadores))
            {
                string[] _result = operadores.Trim().Split('/');
                return _result.Length > 2 ? _result[2] : "";
            }

            return "";
        }

        public static string GetOperadorGrafico(String operadores)
        {

            if (!string.IsNullOrEmpty(operadores))
            {
                string[] _result = operadores.Trim().Split('/');
                return _result.Length > 3 ? _result[3] : "";
            }

            return "";
        }

        public static string GetFechaDelineador(String fechas)
        {

            if (!string.IsNullOrEmpty(fechas))
            {
                string[] _result = fechas.Trim().Split('/');
                return _result.Length > 0 ? _result[0] : "";
            }

            return "";
        }

        public static string GetFechaAlfa(String fechas)
        {

            if (!string.IsNullOrEmpty(fechas))
            {
                string[] _result = fechas.Trim().Split('/');
                return _result.Length > 1 ? _result[1] : "";
            }

            return "";
        }

        public static string GetFechaValuador(String fechas)
        {

            if (!string.IsNullOrEmpty(fechas))
            {
                string[] _result = fechas.Trim().Split('/');
                return _result.Length > 2 ? _result[2] : "";
            }

            return "";
        }

        public static string GetFechaGrafico(String fechas)
        {

            if (!string.IsNullOrEmpty(fechas))
            {
                string[] _result = fechas.Trim().Split('/');
                return _result.Length > 3 ? _result[3] : "";
            }

            return "";
        }
    }
}