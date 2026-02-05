namespace SCN5.ReportWindowsForm
{
    using SCN5.Reports;
    using System.Collections.Generic;
    using System.Windows.Forms;

    public partial class MainForm : Form
	{
        public MainForm()
		{
			InitializeComponent();
		}

        private void MainForm_Load(object sender, System.EventArgs e)
        {
            rptPropiedades.PrediosToFind = this.GetPredios();
            this.reportViewer1.RefreshReport();
        }
        public  IEnumerable<VR_Predios> GetPredios()
        {
            return new List<VR_Predios>() { new VR_Predios() { IdPredio= 1841 , DisplayName= "1003_U511001048034(2016)" },
                new VR_Predios(){ IdPredio= 1842 , DisplayName= "1003_U511001048034(2017)"} };

        }
    }
}