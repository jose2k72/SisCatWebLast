namespace SCN5.Reports
{
    partial class PropietariosPredios
    {
        #region Component Designer generated code
        /// <summary>
        /// Required method for telerik Reporting designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PropietariosPredios));
            Telerik.Reporting.ReportParameter reportParameter1 = new Telerik.Reporting.ReportParameter();
            Telerik.Reporting.Drawing.StyleRule styleRule1 = new Telerik.Reporting.Drawing.StyleRule();
            Telerik.Reporting.Drawing.StyleRule styleRule2 = new Telerik.Reporting.Drawing.StyleRule();
            Telerik.Reporting.Drawing.StyleRule styleRule3 = new Telerik.Reporting.Drawing.StyleRule();
            Telerik.Reporting.Drawing.StyleRule styleRule4 = new Telerik.Reporting.Drawing.StyleRule();
            this.detail = new Telerik.Reporting.DetailSection();
            this.pROPIETARIODataTextBox = new Telerik.Reporting.TextBox();
            this.cODPROPIETARIODataTextBox = new Telerik.Reporting.TextBox();
            this.domicilio_FiscalDataTextBox = new Telerik.Reporting.TextBox();
            this.sIGPERSONERIADataTextBox = new Telerik.Reporting.TextBox();
            this.sqlDataSource1 = new Telerik.Reporting.SqlDataSource();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            // 
            // detail
            // 
            this.detail.Height = Telerik.Reporting.Drawing.Unit.Inch(0.281D);
            this.detail.Items.AddRange(new Telerik.Reporting.ReportItemBase[] {
            this.pROPIETARIODataTextBox,
            this.cODPROPIETARIODataTextBox,
            this.domicilio_FiscalDataTextBox,
            this.sIGPERSONERIADataTextBox});
            this.detail.Name = "detail";
            // 
            // pROPIETARIODataTextBox
            // 
            this.pROPIETARIODataTextBox.CanGrow = true;
            this.pROPIETARIODataTextBox.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.021D), Telerik.Reporting.Drawing.Unit.Inch(0.021D));
            this.pROPIETARIODataTextBox.Name = "pROPIETARIODataTextBox";
            this.pROPIETARIODataTextBox.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.267D), Telerik.Reporting.Drawing.Unit.Inch(0.2D));
            this.pROPIETARIODataTextBox.Style.Font.Name = "Century";
            this.pROPIETARIODataTextBox.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(10D);
            this.pROPIETARIODataTextBox.StyleName = "Data";
            this.pROPIETARIODataTextBox.Value = "=Fields.PROPIETARIO";
            // 
            // cODPROPIETARIODataTextBox
            // 
            this.cODPROPIETARIODataTextBox.CanGrow = true;
            this.cODPROPIETARIODataTextBox.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(1.4D), Telerik.Reporting.Drawing.Unit.Inch(0.021D));
            this.cODPROPIETARIODataTextBox.Name = "cODPROPIETARIODataTextBox";
            this.cODPROPIETARIODataTextBox.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(3.1D), Telerik.Reporting.Drawing.Unit.Inch(0.2D));
            this.cODPROPIETARIODataTextBox.Style.Font.Name = "Century";
            this.cODPROPIETARIODataTextBox.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(10D);
            this.cODPROPIETARIODataTextBox.StyleName = "Data";
            this.cODPROPIETARIODataTextBox.Value = "= Fields.Domicilio_Fiscal";
            // 
            // domicilio_FiscalDataTextBox
            // 
            this.domicilio_FiscalDataTextBox.CanGrow = true;
            this.domicilio_FiscalDataTextBox.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(4.7D), Telerik.Reporting.Drawing.Unit.Inch(0.021D));
            this.domicilio_FiscalDataTextBox.Name = "domicilio_FiscalDataTextBox";
            this.domicilio_FiscalDataTextBox.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.7D), Telerik.Reporting.Drawing.Unit.Inch(0.2D));
            this.domicilio_FiscalDataTextBox.Style.Font.Name = "Century";
            this.domicilio_FiscalDataTextBox.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(10D);
            this.domicilio_FiscalDataTextBox.StyleName = "Data";
            this.domicilio_FiscalDataTextBox.Value = "= Fields.PERSONERIA";
            // 
            // sIGPERSONERIADataTextBox
            // 
            this.sIGPERSONERIADataTextBox.CanGrow = true;
            this.sIGPERSONERIADataTextBox.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(6.5D), Telerik.Reporting.Drawing.Unit.Inch(0.021D));
            this.sIGPERSONERIADataTextBox.Name = "sIGPERSONERIADataTextBox";
            this.sIGPERSONERIADataTextBox.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.6D), Telerik.Reporting.Drawing.Unit.Inch(0.2D));
            this.sIGPERSONERIADataTextBox.Style.Font.Name = "Century";
            this.sIGPERSONERIADataTextBox.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(10D);
            this.sIGPERSONERIADataTextBox.StyleName = "Data";
            this.sIGPERSONERIADataTextBox.Value = "=Fields.SIGPERSONERIA";
            // 
            // sqlDataSource1
            // 
            this.sqlDataSource1.ConnectionString = "CatalogReportConnectionString";
            this.sqlDataSource1.Name = "sqlDataSource1";
            this.sqlDataSource1.Parameters.Add(new Telerik.Reporting.SqlDataSourceParameter("@idPropiedad", System.Data.DbType.Int64, "= Parameters.IdPropiedad.Value"));
            this.sqlDataSource1.SelectCommand = resources.GetString("sqlDataSource1.SelectCommand");
            // 
            // PropietariosPredios
            // 
            this.DataSource = this.sqlDataSource1;
            this.Items.AddRange(new Telerik.Reporting.ReportItemBase[] {
            this.detail});
            this.Name = "PropietariosPredios";
            this.PageSettings.Landscape = false;
            this.PageSettings.Margins = new Telerik.Reporting.Drawing.MarginsU(Telerik.Reporting.Drawing.Unit.Inch(0.16D), Telerik.Reporting.Drawing.Unit.Inch(0.23D), Telerik.Reporting.Drawing.Unit.Inch(0.16D), Telerik.Reporting.Drawing.Unit.Inch(0.16D));
            this.PageSettings.PaperKind = System.Drawing.Printing.PaperKind.Letter;
            reportParameter1.Name = "IdPropiedad";
            reportParameter1.Text = "IdPropiedad";
            reportParameter1.Type = Telerik.Reporting.ReportParameterType.Integer;
            this.ReportParameters.Add(reportParameter1);
            this.Style.BackgroundColor = System.Drawing.Color.White;
            styleRule1.Selectors.AddRange(new Telerik.Reporting.Drawing.ISelector[] {
            new Telerik.Reporting.Drawing.StyleSelector("Title")});
            styleRule1.Style.Color = System.Drawing.Color.Black;
            styleRule1.Style.Font.Bold = true;
            styleRule1.Style.Font.Italic = false;
            styleRule1.Style.Font.Name = "Tahoma";
            styleRule1.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(20D);
            styleRule1.Style.Font.Strikeout = false;
            styleRule1.Style.Font.Underline = false;
            styleRule2.Selectors.AddRange(new Telerik.Reporting.Drawing.ISelector[] {
            new Telerik.Reporting.Drawing.StyleSelector("Caption")});
            styleRule2.Style.Color = System.Drawing.Color.Black;
            styleRule2.Style.Font.Name = "Tahoma";
            styleRule2.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(11D);
            styleRule2.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle;
            styleRule3.Selectors.AddRange(new Telerik.Reporting.Drawing.ISelector[] {
            new Telerik.Reporting.Drawing.StyleSelector("Data")});
            styleRule3.Style.Font.Name = "Tahoma";
            styleRule3.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(11D);
            styleRule3.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle;
            styleRule4.Selectors.AddRange(new Telerik.Reporting.Drawing.ISelector[] {
            new Telerik.Reporting.Drawing.StyleSelector("PageInfo")});
            styleRule4.Style.Font.Name = "Tahoma";
            styleRule4.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(11D);
            styleRule4.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle;
            this.StyleSheet.AddRange(new Telerik.Reporting.Drawing.StyleRule[] {
            styleRule1,
            styleRule2,
            styleRule3,
            styleRule4});
            this.Width = Telerik.Reporting.Drawing.Unit.Inch(7.2D);
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();

        }
        #endregion
        private Telerik.Reporting.DetailSection detail;
        private Telerik.Reporting.TextBox pROPIETARIODataTextBox;
        private Telerik.Reporting.TextBox cODPROPIETARIODataTextBox;
        private Telerik.Reporting.TextBox domicilio_FiscalDataTextBox;
        private Telerik.Reporting.TextBox sIGPERSONERIADataTextBox;
        private Telerik.Reporting.SqlDataSource sqlDataSource1;
    }
}