namespace CSharp.Net7.Html5IntegrationDemo.Controllers
{
    using System.Net;
    using System.Net.Mail;
    using Microsoft.AspNetCore.Mvc;
    using Telerik.Reporting.Services;
    using Telerik.Reporting.Services.AspNetCore;
    using SCN5.Reports;
    using System.Collections.Generic;

    [Route("api/reports")]
    public class ReportsController : ReportsControllerBase
    {
        public ReportsController(IReportServiceConfiguration reportServiceConfiguration)
            : base(reportServiceConfiguration)
        {
            rptPropiedades.PrediosToFind = this.GetPredios();

        }
        public IEnumerable<VR_Predios> GetPredios()
        {
            return new List<VR_Predios>() { new VR_Predios() { IdPredio= 1841 , DisplayName= "1003_U511001048034(2016)" },
                new VR_Predios(){ IdPredio= 1842 , DisplayName= "1003_U511001048034(2017)"} };

        }
        protected override HttpStatusCode SendMailMessage(MailMessage mailMessage)
        {
            throw new System.NotImplementedException("This method should be implemented in order to send mail messages");

            // using (var smtpClient = new SmtpClient("smtp01.mycompany.com", 25))
            // {
            //    smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network;
            //    smtpClient.EnableSsl = false;

            // smtpClient.Send(mailMessage);
            // }
            // return HttpStatusCode.OK;
        }
    }
}
