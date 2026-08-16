namespace SWA
{
    partial class DateReport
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
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource2 = new Microsoft.Reporting.WinForms.ReportDataSource();
            this.EntryVehBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.panel1 = new System.Windows.Forms.Panel();
            this.dtpDateTo = new System.Windows.Forms.DateTimePicker();
            this.dtpDateFrom = new System.Windows.Forms.DateTimePicker();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnSeachPersonFrom = new System.Windows.Forms.Button();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.repVehicleByDate = new Microsoft.Reporting.WinForms.ReportViewer();
            this.SWADataSetVehicleDateReport = new SWA.SWADataSetVehicleDateReport();
            this.usp_VehicleReportBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.usp_VehicleReportTableAdapter = new SWA.SWADataSetVehicleDateReportTableAdapters.usp_VehicleReportTableAdapter();
            this.DateSetSWAEntryDpsReport = new SWA.DateSetSWAEntryDpsReport();
            this.usp_DPsEntryReportBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.usp_DPsEntryReportTableAdapter = new SWA.DateSetSWAEntryDpsReportTableAdapters.usp_DPsEntryReportTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.EntryVehBindingSource)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.SWADataSetVehicleDateReport)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.usp_VehicleReportBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DateSetSWAEntryDpsReport)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.usp_DPsEntryReportBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.dtpDateTo);
            this.panel1.Controls.Add(this.dtpDateFrom);
            this.panel1.Controls.Add(this.textBox2);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.textBox1);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Location = new System.Drawing.Point(165, 7);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(592, 158);
            this.panel1.TabIndex = 4;
            // 
            // dtpDateTo
            // 
            this.dtpDateTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDateTo.Location = new System.Drawing.Point(332, 64);
            this.dtpDateTo.Name = "dtpDateTo";
            this.dtpDateTo.Size = new System.Drawing.Size(216, 20);
            this.dtpDateTo.TabIndex = 6;
            this.dtpDateTo.ValueChanged += new System.EventHandler(this.dateTimePicker2_ValueChanged);
            // 
            // dtpDateFrom
            // 
            this.dtpDateFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDateFrom.Location = new System.Drawing.Point(19, 64);
            this.dtpDateFrom.Name = "dtpDateFrom";
            this.dtpDateFrom.Size = new System.Drawing.Size(216, 20);
            this.dtpDateFrom.TabIndex = 5;
            this.dtpDateFrom.ValueChanged += new System.EventHandler(this.dateTimePicker1_ValueChanged);
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(332, 64);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(216, 20);
            this.textBox2.TabIndex = 4;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(420, 30);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(46, 13);
            this.label3.TabIndex = 3;
            this.label3.Text = "Date To";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(332, 110);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(216, 30);
            this.button1.TabIndex = 2;
            this.button1.Text = "Search Vehicles ";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(19, 64);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(216, 20);
            this.textBox1.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(86, 30);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(56, 13);
            this.label2.TabIndex = 0;
            this.label2.Text = "Date From";
            // 
            // btnSeachPersonFrom
            // 
            this.btnSeachPersonFrom.Location = new System.Drawing.Point(184, 117);
            this.btnSeachPersonFrom.Name = "btnSeachPersonFrom";
            this.btnSeachPersonFrom.Size = new System.Drawing.Size(216, 30);
            this.btnSeachPersonFrom.TabIndex = 9;
            this.btnSeachPersonFrom.Text = "Search Person";
            this.btnSeachPersonFrom.UseVisualStyleBackColor = true;
            this.btnSeachPersonFrom.Click += new System.EventHandler(this.btnSeachPersonFrom_Click);
            // 
            // reportViewer1
            // 
            reportDataSource1.Name = "DateSetEntryDpsReport";
            reportDataSource1.Value = this.usp_DPsEntryReportBindingSource;
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource1);
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "SWA.ReportEntryDpsByDate.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(3, 187);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.Size = new System.Drawing.Size(969, 367);
            this.reportViewer1.TabIndex = 5;
            // 
            // repVehicleByDate
            // 
            reportDataSource2.Name = "VehicleDateReport";
            reportDataSource2.Value = this.usp_VehicleReportBindingSource;
            this.repVehicleByDate.LocalReport.DataSources.Add(reportDataSource2);
            this.repVehicleByDate.LocalReport.ReportEmbeddedResource = "SWA.VehicleReportByDate.rdlc";
            this.repVehicleByDate.Location = new System.Drawing.Point(3, 187);
            this.repVehicleByDate.Name = "repVehicleByDate";
            this.repVehicleByDate.Size = new System.Drawing.Size(953, 367);
            this.repVehicleByDate.TabIndex = 10;
            // 
            // SWADataSetVehicleDateReport
            // 
            this.SWADataSetVehicleDateReport.DataSetName = "SWADataSetVehicleDateReport";
            this.SWADataSetVehicleDateReport.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // usp_VehicleReportBindingSource
            // 
            this.usp_VehicleReportBindingSource.DataMember = "usp_VehicleReport";
            this.usp_VehicleReportBindingSource.DataSource = this.SWADataSetVehicleDateReport;
            // 
            // usp_VehicleReportTableAdapter
            // 
            this.usp_VehicleReportTableAdapter.ClearBeforeFill = true;
            // 
            // DateSetSWAEntryDpsReport
            // 
            this.DateSetSWAEntryDpsReport.DataSetName = "DateSetSWAEntryDpsReport";
            this.DateSetSWAEntryDpsReport.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // usp_DPsEntryReportBindingSource
            // 
            this.usp_DPsEntryReportBindingSource.DataMember = "usp_DPsEntryReport";
            this.usp_DPsEntryReportBindingSource.DataSource = this.DateSetSWAEntryDpsReport;
            // 
            // usp_DPsEntryReportTableAdapter
            // 
            this.usp_DPsEntryReportTableAdapter.ClearBeforeFill = true;
            // 
            // DateReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 566);
            this.Controls.Add(this.repVehicleByDate);
            this.Controls.Add(this.btnSeachPersonFrom);
            this.Controls.Add(this.reportViewer1);
            this.Controls.Add(this.panel1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "DateReport";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "DateReport";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.DateReport_FormClosed);
            this.Load += new System.EventHandler(this.DateReport_Load);
            ((System.ComponentModel.ISupportInitialize)(this.EntryVehBindingSource)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.SWADataSetVehicleDateReport)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.usp_VehicleReportBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DateSetSWAEntryDpsReport)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.usp_DPsEntryReportBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dtpDateTo;
        private System.Windows.Forms.DateTimePicker dtpDateFrom;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnSeachPersonFrom;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private Microsoft.Reporting.WinForms.ReportViewer repVehicleByDate;
        private System.Windows.Forms.BindingSource EntryVehBindingSource;
        private System.Windows.Forms.BindingSource usp_VehicleReportBindingSource;
        private SWADataSetVehicleDateReport SWADataSetVehicleDateReport;
        private SWADataSetVehicleDateReportTableAdapters.usp_VehicleReportTableAdapter usp_VehicleReportTableAdapter;
        private System.Windows.Forms.BindingSource usp_DPsEntryReportBindingSource;
        private DateSetSWAEntryDpsReport DateSetSWAEntryDpsReport;
        private DateSetSWAEntryDpsReportTableAdapters.usp_DPsEntryReportTableAdapter usp_DPsEntryReportTableAdapter;
    }
}