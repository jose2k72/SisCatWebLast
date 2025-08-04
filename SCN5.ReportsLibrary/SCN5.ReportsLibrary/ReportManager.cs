namespace SCN5.Reports
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Configuration;
    using System.IO;
    using System.Linq;
    using System.Reflection;
    using System.Text;
    using Telerik.Reporting.Processing;
    public class ReportMetaInfo 
    {
        public string Name
        {
            get;
            set;
        }

        public string Category
        {
            get;
            set;
        }
        public string Description
        {
            get;
            set;
        }
        public string AssemblyQualifiedName
        {
            get;
            set;
        }
        public int Index
        {
            get;
            set;
        }

    }
   
    public class ReportInfo
    {
        string name;
        string description;
        Type reportType;
        int index;
        string category;
        string roles;// los roles estan separados por. Ex Adim;Asesor;Catastro ;
        public string Name
        {
            get { return this.name; }
            set { this.name = value; }
        }
       
        public string Category
        {
            get { return this.category; }
            set { this.category = value; }
        }
        public string Description
        {
            get { return this.description; }
            set { this.description = value; }
        }

        public string AssemblyQualifiedName
        {
            get
            {
                return this.reportType.AssemblyQualifiedName;
            }
        }

        public Type ReportType
        {
            get { return this.reportType; }
            set { this.reportType = value; }
        }

        public int Index
        {
            get { return this.index; }
            set { this.index = value; }
        }

        public ReportInfo(string name
            , string description
            , Type reportType
            , int index, string category, string roles)
        {
            this.name = name;
            this.description = description;
            this.reportType = reportType;
            this.index = index;
            this.category = category;
            this.roles = roles;
        }
    }

    public class ReportManager
    {
        Assembly reportAssembly;

        public ReportManager()
            : this(typeof(ReportManager).Assembly)
        {
        }

        public ReportManager(Assembly reportAssembly)
        {
            this.reportAssembly = reportAssembly;
        }

        public IEnumerable<ReportInfo> GetReports()
        {
            if (null != this.reportAssembly)
            {
                List<Type> types = new List<Type>();
                foreach (Type t in this.reportAssembly.GetTypes())
                {
                    if (IsValidReportType(t))
                    {
                        types.Add(t);
                    }
                }

                types.Sort(delegate (Type t1, Type t2) { return t1.Name.CompareTo(t2.Name); });

                for (int i = 0; i < types.Count; i++)
                {
                    yield return CreateReportInfo(types[i], i);
                }
            }
        }
        public IEnumerable<string> GetCategoryReports(string rol)
        {
            return GetReports(rol).Select(x => x.Category).Distinct();
        }
        public IEnumerable<ReportInfo> GetReports(string rol)
        {
            if (null != this.reportAssembly)
            {
                List<Type> types = new List<Type>();
                foreach (Type t in this.reportAssembly.GetTypes())
                {
                    if (IsValidReportType(t, rol))
                    {
                        types.Add(t);
                    }
                }

                types.Sort(delegate (Type t1, Type t2) { return t1.Name.CompareTo(t2.Name); });

                for (int i = 0; i < types.Count; i++)
                {
                    yield return CreateReportInfo(types[i], i);
                }
            }
        }
        public IEnumerable<ReportInfo> GetReports(string rol, string category)
        {
            if (null != this.reportAssembly)
            {
                List<Type> types = new List<Type>();
                foreach (Type t in this.reportAssembly.GetTypes())
                {
                    if (IsValidReportType(t, rol, category))
                    {
                        types.Add(t);
                    }
                }

                types.Sort(delegate (Type t1, Type t2) { return t1.Name.CompareTo(t2.Name); });

                for (int i = 0; i < types.Count; i++)
                {
                    yield return CreateReportInfo(types[i], i);
                }
            }
        }

        static bool IsValidReportType(Type t)
        {
            if (typeof(Telerik.Reporting.IReportDocument).IsAssignableFrom(t) && !t.IsAbstract)
            {
                object[] attributes = t.GetCustomAttributes(typeof(BrowsableAttribute), false);
                if (attributes.Length > 0)
                {
                    return ((BrowsableAttribute)attributes[0]).Browsable;
                }
                else
                {
                    return true;
                }
            }
            return false;
        }
        static bool IsValidReportType(Type t, string rol)
        {
            if (typeof(Telerik.Reporting.IReportDocument).IsAssignableFrom(t) && !t.IsAbstract)
            {
                object[] attributes = t.GetCustomAttributes(typeof(BrowsableAttribute), false);
                if (attributes.Length > 0)
                {
                    return ((BrowsableAttribute)attributes[0]).Browsable;
                }
                else
                {
                    attributes = t.GetCustomAttributes(typeof(RolAttribute), false);
                    if (attributes.Length > 0)
                    {
                       string[] roles = ((RolAttribute)attributes[0]).Roles.ToLower().Split(';');
                        return roles.Contains(rol.ToLower());
                    }

                    return false;
                }
            }
            return false;
        }
        static bool IsValidReportType(Type t, string rol, string category)
        {
            if (typeof(Telerik.Reporting.IReportDocument).IsAssignableFrom(t) && !t.IsAbstract)
            {
                object[] attributes = t.GetCustomAttributes(typeof(BrowsableAttribute), false);
                if (attributes.Length > 0)
                {
                    return ((BrowsableAttribute)attributes[0]).Browsable;
                }
                else
                {
                    attributes = t.GetCustomAttributes(typeof(RolAttribute), false);
                    object[] attributesC = t.GetCustomAttributes(typeof(CategoryAttribute), false);
                    if (attributes.Length > 0 && attributesC.Length > 0)
                    {
                        string categoryAttr = ((CategoryAttribute)attributesC[0]).Category;
                        string[] roles = ((RolAttribute)attributes[0]).Roles.ToLower().Split(';');
                        return roles.Contains(rol.ToLower()) && categoryAttr == category;
                    }
                   

                    return false;
                }
            }
            return false;
        }

        static ReportInfo CreateReportInfo(Type t, int index)
        {
            string description = string.Empty;
            string category = string.Empty;
            string roles = string.Empty;
            object[] attributes = null;

            attributes = t.GetCustomAttributes(typeof(DescriptionAttribute), false);
            if (attributes.Length > 0)
            {
                description = ((DescriptionAttribute)attributes[0]).Description;
            }
            attributes = t.GetCustomAttributes(typeof(CategoryAttribute), false);
            if (attributes.Length > 0)
            {
                category = ((CategoryAttribute)attributes[0]).Category;
            }
            attributes = t.GetCustomAttributes(typeof(RolAttribute), false);
            if (attributes.Length > 0)
            {
                roles = ((RolAttribute)attributes[0]).Roles;
            }
            ReportInfo reportInfo = new ReportInfo(FormatName(t.Name)
                 , FormatDescription(description)
                 , t
                 , index, category, roles);

            return reportInfo;
        }

        static string FormatDescription(string text)
        {
            if (!text.EndsWith("."))
            {
                text += ".";
            }
            return text;
        }

        static string FormatName(string name)
        {
            if (name.Contains("rpt"))
                name = name.Replace("rpt", "");
            if (name.Contains("Notificacion"))
                name = name.Replace("Notificacion", "Notificación");
            var array = name.Split('_');

            string result = "";
            for (int i = 0; i < array.Length; i++)
            {
                result += array[i] + " ";
            }
            return result;
        }
    }

    public class RolAttribute:Attribute
    {
        string roles;
        public RolAttribute(string roles) {
            this.roles = roles;
        }
        public string Roles { get { return roles; } }
    }

    public class ReportParam
    {
        public static bool ReportParameterVisible { get; set; }
        public static void SetVisibilityReportParameters(Telerik.Reporting.Report report) 
        { 
            foreach (var param in report.ReportParameters)
            {
                param.Visible = ReportParameterVisible;
            }
        }
        public string rptName { get; set; }
       
        public string siscatcode { get; set; }

        public int annoFiscal { get; set; }
        public double tasa { get; set; }
        public IEnumerable<VR_Predios> predios { get; set; }
        public int annoFiscalFinal { get;  set; }
        public IEnumerable<MZ_Barrios> barrios { get; set; }
    }
    public interface IReportProvider
    {
        /// <summary>
        /// GenerateReportPdf
        /// </summary>
        /// <param name="tramiteNro">Tramite Nro</param>
        /// <param name="type">Report Type or name</param>
        /// <param name="siscatcode">Siscat Code</param>
        /// <param name="reportParam">Report Params</param>
        /// <returns></returns>
        byte[] GenerateReportPdf(ReportParam reportParam);


    }
    
    /// <summary>
    /// Assembly Info
    /// </summary>
    public class AssemblyInfo
    {
        public string Name { get; set; }
        public string Path { get; set; }
        public Version Version { get; set; }

        public override string ToString()
        {
            return string.Format("{0} {1}", Name, Version);
        }
    }

    /// <summary>
    /// Assembly Utils
    /// </summary>
    public class AssemblyUtils
    {
        public static IEnumerable<AssemblyInfo> GetAssemblysInfoFromDirecory()
        {
            return GetAssemblysInfoFromDirecory(Directory.GetCurrentDirectory());
        }

        public static IEnumerable<AssemblyInfo> GetAssemblysInfoFromDirecory(string directorypath)
        {
            // Dll
            foreach (var file in Directory.GetFiles(directorypath, "*.dll"))
            {
                yield return GetAssemblyInfo(file);
            }
            // Exe
            foreach (var file in Directory.GetFiles(directorypath, "*.exe"))
            {
                yield return GetAssemblyInfo(file);
            }
        }
        public static AssemblyInfo GetAssemblyInfo(string path)
        {
            return new AssemblyInfo()
            {
                Name = Path.GetFileNameWithoutExtension(path),
                Path = path,
                Version = GetAssemblyVersion(path)
            };

        }
        public static Version GetAssemblyVersion(string path)
        {
            try
            {
                var currentAssemblyName = AssemblyName.GetAssemblyName(path);
                return currentAssemblyName.Version;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
    public class pSCN4_CONFIG
    {
        public int ANNO_FISCAL;
        public string WEB_VERSION;
        public string DESKTOP_VERSION1;
        public DateTime FECHA_CORTE_FISCAL;
        public int CANTIDAD_AÑOS;
        public string DB_VERSION;
        public string SUFIJO_INDEMNIZACIONES;
        public byte[] LOGO_DERECHA_ARRIBA;
        public byte[] LOGO_IZQUIERDA_ARRIBA;
        public byte[] LOGO_DERECHA_ABAJO;
        public byte[] LOGO_IZQUIERDA_ABAJO;
    }
   
    public class ReportUtils
    {
        public static IEnumerable<VR_Predios> GetPredios() 
        {
            return new List<VR_Predios>();
        
        }
      

        /// <summary>
        ///  The function is called in the following way: SaveReport(new MyReport(), @"C:\MyReport.pdf");
        /// </summary>
        /// <param name="report"></param>
        public static Stream SaveReport(Telerik.Reporting.Report report)
        {
            var result = SaveReportBytes(report);
            using (MemoryStream ms = new MemoryStream())
            {
                ms.Write(result, 0, result.Length);
                return ms;
            }
        }
        public static byte[] SaveReportBytes(Telerik.Reporting.Report report)
        {
            ReportProcessor reportProcessor = new ReportProcessor();
            Telerik.Reporting.InstanceReportSource instanceReportSource = new Telerik.Reporting.InstanceReportSource();
            instanceReportSource.ReportDocument = report;
            RenderingResult result = reportProcessor.RenderReport("PDF", instanceReportSource, null);

            return result.DocumentBytes;
        }
        public static Stream SaveReport(string reportName)
        {

            ReportProcessor reportProcessor = new ReportProcessor();

            // set any deviceInfo settings if necessary
            var deviceInfo = new System.Collections.Hashtable();

            var typeReportSource = new Telerik.Reporting.TypeReportSource();

            // reportName is the Assembly Qualified Name of the report
            typeReportSource.TypeName = reportName;

            RenderingResult result = reportProcessor.RenderReport("PDF", typeReportSource, deviceInfo);

            using (MemoryStream ms = new MemoryStream())
            {
                ms.Write(result.DocumentBytes, 0, result.DocumentBytes.Length);
                return ms;
            }
        }
    }
    public class VR_Predios
    {
        public int IdPredio { get; set; }
        public string DisplayName { get; set; }
    }
    public class MZ_Barrios {
        public int Id { get; set; }
        public string Nombre { get; set; }

    }
}