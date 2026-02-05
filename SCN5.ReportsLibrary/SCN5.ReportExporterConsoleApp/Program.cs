using SCN5.Reports;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace SCN5.ReportExporterConsoleApp
{
    public class Program
    {
        static void Main(string[] args)
        {
            ReportManager reportManager = new ReportManager();

            var reports=reportManager.GetReports();
            using (StreamWriter outputFile = new StreamWriter(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TypeReports.txt"), true))
            {
                foreach (var report in reports)
                {
                    outputFile.WriteLine(string.Format("Nombre: {0}  Type: {1}",report.Name , report.AssemblyQualifiedName ));

                }

                outputFile.Flush();
                outputFile.Close();

            }

            //    Reports.ReportParam param1 = new Reports.ReportParam()
            //    {


            //        rptName = "rptPredioIndemnizacion",
            //        siscatcode = "",
            //        annoFiscal = 2024,
            //        predios= new List<VR_Predios>() {
            //        new VR_Predios {  DisplayName="U11005800061338400:idem tercera", IdPredio= 1724752 },
            //        new VR_Predios {  DisplayName="U11005800061338400:idem secundaria", IdPredio= 1724753 },
            //        new VR_Predios {  DisplayName="U11005800061338400:Indemnizacion primaria", IdPredio= 1724754 }

            //    }



            //};
            //    Reports.IReportProvider reportExporter1 = new Reports.ReportProvider();
            //    var report1 = reportExporter1.GenerateReportPdf(param1);
            //   var  filePath1 = "D:\\" + param1.rptName + ".pdf";
            //   var fs1 = new System.IO.FileStream(filePath1, System.IO.FileMode.Create);
            //    fs1.Write(report1, 0, report1.Length);
            //    fs1.Flush();
            //    fs1.Close();

            if (args.Length != 0)
            {
               

                Reports.ReportParam param = new Reports.ReportParam()
                {

                    
                    rptName = args[0],
                    siscatcode = args[1],
                    annoFiscal = int.Parse(args[2]),
                   


                };

                string filePath = args[3];
                List<VR_Predios> list = new List<VR_Predios>();
                if(args.Length>=4)
                {
                    string[] listaPredios = args[4].Split(',');
                   
                  
                    foreach (var x in listaPredios)
                    {
                        list.Add(new VR_Predios() { IdPredio = int.Parse(x), DisplayName = x });
                    }
                    param.predios = list;
                    //using (StreamWriter outputFile = new StreamWriter(Path.Combine(@"D:\Reports\", "args.txt"), true))
                    //{
                    //    outputFile.WriteLine(args[0]);
                    //    outputFile.WriteLine(args[1]);
                    //    outputFile.WriteLine(args[2]);
                    //    outputFile.WriteLine(args[3]);
                    //    outputFile.WriteLine(args[4]);
                    //    outputFile.WriteLine("-----------");
                    //    outputFile.WriteLine(list.Count);
                    //    outputFile.WriteLine(list[0].IdPredio);
                    //    outputFile.WriteLine(list[1].IdPredio);
                    //    outputFile.WriteLine(list[2].IdPredio);
                    //}
                }
               
                Reports.IReportProvider reportExporter = new Reports.ReportProvider();
                var report = reportExporter.GenerateReportPdf(param);
                System.IO.FileStream fs = new System.IO.FileStream(filePath, System.IO.FileMode.Create);
                fs.Write(report, 0, report.Length);
                fs.Flush();
                fs.Close();

            }
           
            
            //#region Notificaciones

            //param.annoFiscal=2023;
            //param.rptName = "rptNotificacion_Dos_Años";
            //param.siscatcode = "1003_U511001048034";
            // report = reportExporter.GenerateReportPdf(param);
            // filePath = "D:\\" + param.rptName + ".pdf";
            // fs = new System.IO.FileStream(filePath, System.IO.FileMode.Create);
            //fs.Write(report, 0, report.Length);
            //fs.Flush();
            //fs.Close();

            //param.annoFiscal = 2023;
            //param.rptName = "rptNotificacion_IBI_Multiples_Años";
            //param.siscatcode = "1003_U511001048034";
            //report = reportExporter.GenerateReportPdf(param);
            //filePath = "D:\\" + param.rptName + ".pdf";
            //fs = new System.IO.FileStream(filePath, System.IO.FileMode.Create);
            //fs.Write(report, 0, report.Length);
            //fs.Flush();
            //fs.Close();
            //#endregion
            //#region Financiero
            //param.tasa = 36.6;
            //param.rptName = "rptCBU_TRERRENO_EDIFICIO_POR_PROPIEDAD";
            //param.siscatcode = "1003_U310001002014";
            //report = reportExporter.GenerateReportPdf(param);
            //filePath = "D:\\" + param.rptName + ".pdf";
            //fs = new System.IO.FileStream(filePath, System.IO.FileMode.Create);
            //fs.Write(report, 0, report.Length);
            //fs.Flush();
            //fs.Close();

            //param.annoFiscal = 2024;
            //param.rptName = "rptInmueble_6_Años";
            //param.siscatcode = "1003_U310001002014";
            //report = reportExporter.GenerateReportPdf(param);
            //filePath = "D:\\" + param.rptName + ".pdf";
            //fs = new System.IO.FileStream(filePath, System.IO.FileMode.Create);
            //fs.Write(report, 0, report.Length);
            //fs.Flush();
            //fs.Close();

            //param.annoFiscal = 2015;
            //param.annoFiscalFinal = 2022;
            //param.rptName = "rptMora_Deudas_Por_Propiedad";
            //param.siscatcode = "1003_U510011007028";
            //report = reportExporter.GenerateReportPdf(param);
            //filePath = "D:\\" + param.rptName + ".pdf";
            //fs = new System.IO.FileStream(filePath, System.IO.FileMode.Create);
            //fs.Write(report, 0, report.Length);
            //fs.Flush();
            //fs.Close();
            //#endregion
            //#region General
            //param.annoFiscal = 2023;
            //param.rptName = "rptPropiedad";
            //param.siscatcode = "1003_U511001048034";
            //report = reportExporter.GenerateReportPdf(param);
            //filePath = "D:\\" + param.rptName + ".pdf";
            //fs = new System.IO.FileStream(filePath, System.IO.FileMode.Create);
            //fs.Write(report, 0, report.Length);
            //fs.Flush();
            //fs.Close();

            //param.annoFiscal = 2023;
            //param.rptName = "rptPropiedades";
            //param.predios = new List<VR_Predios>() { new VR_Predios() { IdPredio= 1841 , DisplayName= "1003_U511001048034(2016)" },
            //    new VR_Predios(){ IdPredio= 1842 , DisplayName= "1003_U511001048034(2017)"} };
            //report = reportExporter.GenerateReportPdf(param);
            //filePath = "D:\\" + param.rptName + ".pdf";
            //fs = new System.IO.FileStream(filePath, System.IO.FileMode.Create);
            //fs.Write(report, 0, report.Length);
            //fs.Flush();
            //fs.Close();

          
            //param.rptName = "rptConsolidado_Barrio";
            //param.barrios = new List<MZ_Barrios>() { new MZ_Barrios() { Id= 996 , Nombre= "LOMA LINDA (3)" },
            //    new MZ_Barrios(){ Id= 917 , Nombre= "SECTOR NORTE ESTANCIA DE SANTO DOMINGO 1 (5)"} };
            //report = reportExporter.GenerateReportPdf(param);
            //filePath = "D:\\" + param.rptName + ".pdf";
            //fs = new System.IO.FileStream(filePath, System.IO.FileMode.Create);
            //fs.Write(report, 0, report.Length);
            //fs.Flush();
            //fs.Close();
            //#endregion






        }
      
    }
}
        