namespace SWA
{
    partial class RahdariReportForm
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
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource1 = new Microsoft.Reporting.WinForms.ReportDataSource();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.dtpDateFrom = new System.Windows.Forms.DateTimePicker();
            this.dtpDateTo = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.SWADataSetRahdariReport = new SWA.SWADataSetRahdariReport();
            this.usp_RahdariReportBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.usp_RahdariReportTableAdapter = new SWA.SWADataSetRahdariReportTableAdapters.usp_RahdariReportTableAdapter();
            this.SWADataSet1 = new SWA.SWADataSet1();
            this.usp_ExpiredRahdariBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.usp_ExpiredRahdariTableAdapter = new SWA.SWADataSet1TableAdapters.usp_ExpiredRahdariTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.SWADataSetRahdariReport)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.usp_RahdariReportBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.SWADataSet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.usp_ExpiredRahdariBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // reportViewer1
            // 
            reportDataSource1.Name = "RahdariReportDataSet";
            reportDataSource1.Value = this.usp_RahdariReportBindingSource;
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource1);
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "SWA.RahdariReportByDate.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(12, 87);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.Size = new System.Drawing.Size(860, 481);
            this.reportViewer1.TabIndex = 0;
            // 
            // dtpDateFrom
            // 
            this.dtpDateFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDateFrom.Location = new System.Drawing.Point(242, 37);
            this.dtpDateFrom.Name = "dtpDateFrom";
            this.dtpDateFrom.Size = new System.Drawing.Size(200, 20);
            this.dtpDateFrom.TabIndex = 1;
            // 
            // dtpDateTo
            // 
            this.dtpDateTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDateTo.Location = new System.Drawing.Point(469, 38);
            this.dtpDateTo.Name = "dtpDateTo";
            this.dtpDateTo.Size = new System.Drawing.Size(200, 20);
            this.dtpDateTo.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(172, 41);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(56, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "Date From";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(446, 41);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(20, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "To";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(708, 30);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(141, 34);
            this.button1.TabIndex = 5;
            this.button1.Text = "Generate Report";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // SWADataSetRahdariReport
            // 
            this.SWADataSetRahdariReport.DataSetName = "SWADataSetRahdariReport";
            this.SWADataSetRahdariReport.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // usp_RahdariReportBindingSource
            // 
            this.usp_RahdariReportBindingSource.DataMember = "usp_RahdariReport";
            this.usp_RahdariReportBindingSource.DataSource = this.SWADataSetRahdariReport;
            // 
            // usp_RahdariReportTableAdapter
            // 
            this.usp_RahdariReportTableAdapter.ClearBeforeFill = true;
            // 
            // SWADataSet1
            // 
            this.SWADataSet1.DataSetName = "SWADataSet1";
            this.SWADataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // usp_ExpiredRahdariBindingSource
            // 
            this.usp_ExpiredRahdariBindingSource.DataMember = "usp_ExpiredRahdari";
            this.usp_ExpiredRahdariBindingSource.DataSource = this.SWADataSet1;
            // 
            // usp_ExpiredRahdariTableAdapter
            // 
            this.usp_ExpiredRahdariTableAdapter.ClearBeforeFill = true;
            // 
            // RahdariReportForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(884, 580);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dtpDateTo);
            this.Controls.Add(this.dtpDateFrom);
            this.Controls.Add(this.reportViewer1);
            this.Name = "RahdariReportForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "RahdariReportForm";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.RahdariReportForm_FormClosed);
            this.Load += new System.EventHandler(this.RahdariReportForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.SWADataSetRahdariReport)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.usp_RahdariReportBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.SWADataSet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.usp_ExpiredRahdariBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private System.Windows.Forms.DateTimePicker dtpDateFrom;
        private System.Windows.Forms.DateTimePicker dtpDateTo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.BindingSource usp_RahdariReportBindingSource;
        private SWADataSetRahdariReport SWADataSetRahdariReport;
        private SWADataSetRahdariReportTableAdapters.usp_RahdariReportTableAdapter usp_RahdariReportTableAdapter;
        private System.Windows.Forms.BindingSource usp_ExpiredRahdariBindingSource;
        private SWADataSet1 SWADataSet1;
        private SWADataSet1TableAdapters.usp_ExpiredRahdariTableAdapter usp_ExpiredRahdariTableAdapter;
    }
}