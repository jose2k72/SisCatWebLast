using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing.Constraints;

namespace SisCatV5Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ReportController : ControllerBase
    {
        private readonly IWebHostEnvironment _env;

        public ReportController(IWebHostEnvironment env)
        {
            _env = env;
        }


        [HttpPost("generate")]
        public IActionResult GenerateReports([FromBody] SCN5.Reports.ReportParam reportParams)
        {
            SCN5.Reports.IReportProvider reportExporter = new SCN5.Reports.ReportProvider();

            byte[] report = reportExporter.GenerateReportPdf(reportParams);
            string reportsDirectory = Path.Combine(_env.ContentRootPath, "Reports");

            var fileNameBase = $"{reportParams.rptName}";
            var uniqueFileName = $"{fileNameBase}_{DateTime.Now.ToString("yyyyMMddHHmmss")}.pdf";
            string filePath = Path.Combine(reportsDirectory, uniqueFileName);

            Directory.CreateDirectory(reportsDirectory);

            using (System.IO.FileStream fs = new System.IO.FileStream(filePath, System.IO.FileMode.Create))
            {
                fs.Write(report, 0, report.Length);
                fs.Flush();
            }

            return Ok(new { message = $"Report generated successfully at {uniqueFileName}", fileName = uniqueFileName });
        }

        [HttpGet("download/{fileName}")]
        public IActionResult DownloadReport(string fileName)
        {
            string reportsDirectory = Path.Combine(_env.ContentRootPath, "Reports");
            string filePath = Path.Combine(reportsDirectory, fileName);

         /*   if (!File.Exists(filePath))
            {
                return NotFound($"The file {fileName} was not found.");
            }*/

            return PhysicalFile(filePath, "application/pdf");
        }

        [HttpGet]
        public IActionResult Index()
        {
            SCN5.Reports.ReportParam param = new SCN5.Reports.ReportParam()
            {

                annoFiscal = 2023,
                rptName = "rptNotificacion_IBI",
                siscatcode = "1003_U511001048034"

            };

            SCN5.Reports.IReportProvider reportExporter = new SCN5.Reports.ReportProvider();
            var report = reportExporter.GenerateReportPdf(param);
            string filePath = "C:\\Users\\Juan Jose\\Develop\\" + param.rptName + ".pdf";
            System.IO.FileStream fs = new System.IO.FileStream(filePath, System.IO.FileMode.Create);
            fs.Write(report, 0, report.Length);
            fs.Flush();
            fs.Close();

            param.annoFiscal = 2023;
            param.rptName = "rptNotificacion_Dos_Años";
            param.siscatcode = "1003_U511001048034";
            report = reportExporter.GenerateReportPdf(param);
            filePath = "C:\\Users\\Juan Jose\\Develop\\" + param.rptName + ".pdf";
            fs = new System.IO.FileStream(filePath, System.IO.FileMode.Create);
            fs.Write(report, 0, report.Length);
            fs.Flush();
            fs.Close();

            param.annoFiscal = 2023;
            param.rptName = "rptNotificacion_IBI_Multiples_Años";
            param.siscatcode = "1003_U511001048034";
            report = reportExporter.GenerateReportPdf(param);
            filePath = "C:\\Users\\Juan Jose\\Develop\\" + param.rptName + ".pdf";
            fs = new System.IO.FileStream(filePath, System.IO.FileMode.Create);
            fs.Write(report, 0, report.Length);
            fs.Flush();
            fs.Close();

            return Ok(param.rptName);
        }
    }
}
