namespace SWA
{
    partial class ExpireRahdari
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
            this.label1 = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.btnGenReport = new System.Windows.Forms.Button();
            this.SWADataSet1 = new SWA.SWADataSet1();
            this.usp_ExpiredRahdariBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.usp_ExpiredRahdariTableAdapter = new SWA.SWADataSet1TableAdapters.usp_ExpiredRahdariTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.SWADataSet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.usp_ExpiredRahdariBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // reportViewer1
            // 
            reportDataSource1.Name = "DataSet1";
            reportDataSource1.Value = this.usp_ExpiredRahdariBindingSource;
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource1);
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "SWA.RahdariExpiredReport.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(12, 84);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.Size = new System.Drawing.Size(960, 470);
            this.reportViewer1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(156, 40);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(56, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Date From";
            // 
            // dtpFrom
            // 
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFrom.Location = new System.Drawing.Point(221, 36);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(200, 20);
            this.dtpFrom.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(427, 40);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(20, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "To";
            // 
            // dtpTo
            // 
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTo.Location = new System.Drawing.Point(453, 36);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(200, 20);
            this.dtpTo.TabIndex = 4;
            // 
            // btnGenReport
            // 
            this.btnGenReport.Location = new System.Drawing.Point(676, 35);
            this.btnGenReport.Name = "btnGenReport";
            this.btnGenReport.Size = new System.Drawing.Size(123, 23);
            this.btnGenReport.TabIndex = 5;
            this.btnGenReport.Text = "Generate Report";
            this.btnGenReport.UseVisualStyleBackColor = true;
            this.btnGenReport.Click += new System.EventHandler(this.button1_Click);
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
            // ExpireRahdari
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 566);
            this.Controls.Add(this.btnGenReport);
            this.Controls.Add(this.dtpTo);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dtpFrom);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.reportViewer1);
            this.Name = "ExpireRahdari";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ExpireRahdari";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.ExpireRahdari_FormClosed);
            this.Load += new System.EventHandler(this.ExpireRahdari_Load);
            ((System.ComponentModel.ISupportInitialize)(this.SWADataSet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.usp_ExpiredRahdariBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Button btnGenReport;
        private System.Windows.Forms.BindingSource usp_ExpiredRahdariBindingSource;
        private SWADataSet1 SWADataSet1;
        private SWADataSet1TableAdapters.usp_ExpiredRahdariTableAdapter usp_ExpiredRahdariTableAdapter;

    }
}