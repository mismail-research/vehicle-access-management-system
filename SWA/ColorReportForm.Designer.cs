namespace SWA
{
    partial class ColorReportForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource2 = new Microsoft.Reporting.WinForms.ReportDataSource();
            this.usp_ReportByColorBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.SWADataSetForReportByColor = new SWA.SWADataSetForReportByColor();
            this.label1 = new System.Windows.Forms.Label();
            this.cbSecurityColors = new System.Windows.Forms.ComboBox();
            this.btnGenReport = new System.Windows.Forms.Button();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.usp_ReportByColorTableAdapter = new SWA.SWADataSetForReportByColorTableAdapters.usp_ReportByColorTableAdapter();
            this.btnClose = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.usp_ReportByColorBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.SWADataSetForReportByColor)).BeginInit();
            this.SuspendLayout();
            // 
            // usp_ReportByColorBindingSource
            // 
            this.usp_ReportByColorBindingSource.DataMember = "usp_ReportByColor";
            this.usp_ReportByColorBindingSource.DataSource = this.SWADataSetForReportByColor;
            // 
            // SWADataSetForReportByColor
            // 
            this.SWADataSetForReportByColor.DataSetName = "SWADataSetForReportByColor";
            this.SWADataSetForReportByColor.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(120, 36);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(105, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Security Status Color";
            // 
            // cbSecurityColors
            // 
            this.cbSecurityColors.AutoCompleteCustomSource.AddRange(new string[] {
            "White",
            "Red",
            "Green",
            "Blue",
            "Yellow",
            "Gray",
            "Black"});
            this.cbSecurityColors.FormattingEnabled = true;
            this.cbSecurityColors.Items.AddRange(new object[] {
            "White",
            "Red",
            "Green",
            "Blue",
            "Yellow",
            "Gray",
            "Black"});
            this.cbSecurityColors.Location = new System.Drawing.Point(249, 33);
            this.cbSecurityColors.Name = "cbSecurityColors";
            this.cbSecurityColors.Size = new System.Drawing.Size(121, 21);
            this.cbSecurityColors.TabIndex = 1;
            // 
            // btnGenReport
            // 
            this.btnGenReport.Location = new System.Drawing.Point(389, 30);
            this.btnGenReport.Name = "btnGenReport";
            this.btnGenReport.Size = new System.Drawing.Size(136, 24);
            this.btnGenReport.TabIndex = 2;
            this.btnGenReport.Text = "Report";
            this.btnGenReport.UseVisualStyleBackColor = true;
            this.btnGenReport.Click += new System.EventHandler(this.btnGenReport_Click);
            // 
            // reportViewer1
            // 
            reportDataSource2.Name = "DataSet1";
            reportDataSource2.Value = this.usp_ReportByColorBindingSource;
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource2);
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "SWA.ReportByColor.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(13, 74);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.Size = new System.Drawing.Size(654, 290);
            this.reportViewer1.TabIndex = 3;
            // 
            // usp_ReportByColorTableAdapter
            // 
            this.usp_ReportByColorTableAdapter.ClearBeforeFill = true;
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(531, 30);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(136, 24);
            this.btnClose.TabIndex = 4;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // ColorReportForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(689, 382);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.reportViewer1);
            this.Controls.Add(this.btnGenReport);
            this.Controls.Add(this.cbSecurityColors);
            this.Controls.Add(this.label1);
            this.Name = "ColorReportForm";
            this.Text = "ColorReportForm";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.ColorReportForm_FormClosing);
            this.Load += new System.EventHandler(this.ColorReportForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.usp_ReportByColorBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.SWADataSetForReportByColor)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbSecurityColors;
        private System.Windows.Forms.Button btnGenReport;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private System.Windows.Forms.BindingSource usp_ReportByColorBindingSource;
        private SWADataSetForReportByColor SWADataSetForReportByColor;
        private SWADataSetForReportByColorTableAdapters.usp_ReportByColorTableAdapter usp_ReportByColorTableAdapter;
        private System.Windows.Forms.Button btnClose;
    }
}