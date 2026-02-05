namespace SCN5.Reports
{
    using System;
    using System.ComponentModel;
  


    /// <summary>
    /// Summary description for rptPropiedades.
    /// </summary>
    /// 
    [Description("Reporte de una propiedad dado un codigo siscat y año fiscal")]
    [Category("General")]
    [Rol("Admin;Asesor")]
    public partial class rptPropiedad : Telerik.Reporting.Report
    {
        public rptPropiedad()
        {
            //
            // Required for telerik Reporting designer support
            //
            InitializeComponent();
            ReportParam.SetVisibilityReportParameters(this);
            //this.ReportParameters["aCodigoSisCat"].Value = CodigoSiscat;
            //this.ReportParameters["annoFical"].Value = FiscalYear;
            // entityDataSource1
            // 

        }
        public static int FiscalYear { get; set; }
        public static string CodigoSiscat { get; set; }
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