namespace SCN5.Reports
{
    partial class rptViasColindantes
    {
        #region Component Designer generated code
        /// <summary>
        /// Required method for telerik Reporting designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(rptViasColindantes));
            Telerik.Reporting.ReportParameter reportParameter1 = new Telerik.Reporting.ReportParameter();
            Telerik.Reporting.Drawing.StyleRule styleRule1 = new Telerik.Reporting.Drawing.StyleRule();
            Telerik.Reporting.Drawing.StyleRule styleRule2 = new Telerik.Reporting.Drawing.StyleRule();
            Telerik.Reporting.Drawing.StyleRule styleRule3 = new Telerik.Reporting.Drawing.StyleRule();
            Telerik.Reporting.Drawing.StyleRule styleRule4 = new Telerik.Reporting.Drawing.StyleRule();
            this.checkBox1 = new Telerik.Reporting.CheckBox();
            this.detail = new Telerik.Reporting.DetailSection();
            this.NUMZONAVAL1 = new Telerik.Reporting.TextBox();
            this.Field13 = new Telerik.Reporting.TextBox();
            this.Field12 = new Telerik.Reporting.TextBox();
            this.Field9 = new Telerik.Reporting.TextBox();
            this.textBox2 = new Telerik.Reporting.TextBox();
            this.sqlDataSource1 = new Telerik.Reporting.SqlDataSource();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            // 
            // checkBox1
            // 
            this.checkBox1.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(3.8D), Telerik.Reporting.Drawing.Unit.Inch(0D));
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.2D), Telerik.Reporting.Drawing.Unit.Inch(0.2D));
            this.checkBox1.Style.Font.Name = "Century";
            this.checkBox1.Text = "";
            this.checkBox1.Value = "= CBool(Fields.Acceso_Principal)";
            // 
            // detail
            // 
            this.detail.Height = Telerik.Reporting.Drawing.Unit.Inch(0.2D);
            this.detail.Items.AddRange(new Telerik.Reporting.ReportItemBase[] {
            this.NUMZONAVAL1,
            this.Field13,
            this.Field12,
            this.Field9,
            this.checkBox1,
            this.textBox2});
            this.detail.Name = "detail";
            // 
            // NUMZONAVAL1
            // 
            this.NUMZONAVAL1.CanGrow = false;
            this.NUMZONAVAL1.CanShrink = false;
            this.NUMZONAVAL1.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(2.9D), Telerik.Reporting.Drawing.Unit.Inch(0.006D));
            this.NUMZONAVAL1.Name = "NUMZONAVAL1";
            this.NUMZONAVAL1.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.4D), Telerik.Reporting.Drawing.Unit.Inch(0.153D));
            this.NUMZONAVAL1.Style.BackgroundColor = System.Drawing.Color.White;
            this.NUMZONAVAL1.Style.BorderColor.Default = System.Drawing.Color.Black;
            this.NUMZONAVAL1.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.None;
            this.NUMZONAVAL1.Style.Color = System.Drawing.Color.Black;
            this.NUMZONAVAL1.Style.Font.Bold = false;
            this.NUMZONAVAL1.Style.Font.Italic = false;
            this.NUMZONAVAL1.Style.Font.Name = "Century";
            this.NUMZONAVAL1.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(10D);
            this.NUMZONAVAL1.Style.Font.Strikeout = false;
            this.NUMZONAVAL1.Style.Font.Underline = false;
            this.NUMZONAVAL1.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left;
            this.NUMZONAVAL1.Style.Visible = true;
            this.NUMZONAVAL1.Value = "= Fields.SIGRevestimiento";
            // 
            // Field13
            // 
            this.Field13.CanGrow = false;
            this.Field13.CanShrink = false;
            this.Field13.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(2.4D), Telerik.Reporting.Drawing.Unit.Inch(0D));
            this.Field13.Name = "Field13";
            this.Field13.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.3D), Telerik.Reporting.Drawing.Unit.Inch(0.16D));
            this.Field13.Style.BackgroundColor = System.Drawing.Color.White;
            this.Field13.Style.BorderColor.Default = System.Drawing.Color.Black;
            this.Field13.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.None;
            this.Field13.Style.Color = System.Drawing.Color.Black;
            this.Field13.Style.Font.Bold = false;
            this.Field13.Style.Font.Italic = false;
            this.Field13.Style.Font.Name = "Century";
            this.Field13.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(10D);
            this.Field13.Style.Font.Strikeout = false;
            this.Field13.Style.Font.Underline = false;
            this.Field13.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left;
            this.Field13.Style.Visible = true;
            this.Field13.Value = "= Fields.Porciento";
            // 
            // Field12
            // 
            this.Field12.CanGrow = false;
            this.Field12.CanShrink = false;
            this.Field12.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(1.5D), Telerik.Reporting.Drawing.Unit.Inch(0D));
            this.Field12.Name = "Field12";
            this.Field12.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.8D), Telerik.Reporting.Drawing.Unit.Inch(0.16D));
            this.Field12.Style.BackgroundColor = System.Drawing.Color.White;
            this.Field12.Style.BorderColor.Default = System.Drawing.Color.Black;
            this.Field12.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.None;
            this.Field12.Style.Color = System.Drawing.Color.Black;
            this.Field12.Style.Font.Bold = false;
            this.Field12.Style.Font.Italic = false;
            this.Field12.Style.Font.Name = "Century";
            this.Field12.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(10D);
            this.Field12.Style.Font.Strikeout = false;
            this.Field12.Style.Font.Underline = false;
            this.Field12.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left;
            this.Field12.Style.Visible = true;
            this.Field12.Value = "= Fields.Longitud_Frente";
            // 
            // Field9
            // 
            this.Field9.CanGrow = false;
            this.Field9.CanShrink = false;
            this.Field9.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.077D), Telerik.Reporting.Drawing.Unit.Inch(0D));
            this.Field9.Name = "Field9";
            this.Field9.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.323D), Telerik.Reporting.Drawing.Unit.Inch(0.16D));
            this.Field9.Style.BackgroundColor = System.Drawing.Color.White;
            this.Field9.Style.BorderColor.Default = System.Drawing.Color.Black;
            this.Field9.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.None;
            this.Field9.Style.Color = System.Drawing.Color.Black;
            this.Field9.Style.Font.Bold = false;
            this.Field9.Style.Font.Italic = false;
            this.Field9.Style.Font.Name = "Century";
            this.Field9.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(10D);
            this.Field9.Style.Font.Strikeout = false;
            this.Field9.Style.Font.Underline = false;
            this.Field9.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left;
            this.Field9.Style.Visible = true;
            this.Field9.Value = "= Fields.CodVia";
            // 
            // textBox2
            // 
            this.textBox2.CanGrow = false;
            this.textBox2.CanShrink = false;
            this.textBox2.Location = new Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(4.3D), Telerik.Reporting.Drawing.Unit.Inch(0.021D));
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(2.8D), Telerik.Reporting.Drawing.Unit.Inch(0.179D));
            this.textBox2.Style.BackgroundColor = System.Drawing.Color.White;
            this.textBox2.Style.BorderColor.Default = System.Drawing.Color.Black;
            this.textBox2.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.None;
            this.textBox2.Style.Color = System.Drawing.Color.Black;
            this.textBox2.Style.Font.Bold = false;
            this.textBox2.Style.Font.Italic = false;
            this.textBox2.Style.Font.Name = "Century";
            this.textBox2.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(10D);
            this.textBox2.Style.Font.Strikeout = false;
            this.textBox2.Style.Font.Underline = false;
            this.textBox2.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left;
            this.textBox2.Style.Visible = true;
            this.textBox2.Value = "= Fields.ZonaValor";
            // 
            // sqlDataSource1
            // 
            this.sqlDataSource1.ConnectionString = "CatalogReportConnectionString";
            this.sqlDataSource1.Name = "sqlDataSource1";
            this.sqlDataSource1.Parameters.Add(new Telerik.Reporting.SqlDataSourceParameter("@idPredio", System.Data.DbType.Int64, "= Parameters.IdPropiedad.Value"));
            this.sqlDataSource1.SelectCommand = resources.GetString("sqlDataSource1.SelectCommand");
            // 
            // rptViasColindantes
            // 
            this.DataSource = this.sqlDataSource1;
            this.Items.AddRange(new Telerik.Reporting.ReportItemBase[] {
            this.detail});
            this.Name = "rptViasColindantes";
            this.PageSettings.Landscape = false;
            this.PageSettings.Margins = new Telerik.Reporting.Drawing.MarginsU(Telerik.Reporting.Drawing.Unit.Inch(0.16D), Telerik.Reporting.Drawing.Unit.Inch(0.23D), Telerik.Reporting.Drawing.Unit.Inch(0.16D), Telerik.Reporting.Drawing.Unit.Inch(0.16D));
            this.PageSettings.PaperKind = System.Drawing.Printing.PaperKind.Letter;
            reportParameter1.Name = "IdPropiedad";
            reportParameter1.Text = "IdPropiedad";
            reportParameter1.Type = Telerik.Reporting.ReportParameterType.Integer;
            reportParameter1.Value = "1";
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
        private Telerik.Reporting.TextBox NUMZONAVAL1;
        private Telerik.Reporting.TextBox Field13;
        private Telerik.Reporting.TextBox Field12;
        private Telerik.Reporting.TextBox Field9;
        private Telerik.Reporting.CheckBox checkBox1;
        private Telerik.Reporting.TextBox textBox2;
        private Telerik.Reporting.SqlDataSource sqlDataSource1;
    }
}