namespace SWA
{
    partial class SummaryForm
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
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.dateTimePicker2 = new System.Windows.Forms.DateTimePicker();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.sWADataSet1BindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.uspEntrySummaryBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.usp_EntrySummaryBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.SWADataSetEntry = new SWA.SWADataSetEntry();
            this.usp_EntrySummaryTableAdapter = new SWA.SWADataSetEntryTableAdapters.usp_EntrySummaryTableAdapter();
            this.sWADataSetEntryBindingSource = new System.Windows.Forms.BindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.sWADataSet1BindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.uspEntrySummaryBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.usp_EntrySummaryBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.SWADataSetEntry)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sWADataSetEntryBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // reportViewer1
            // 
            reportDataSource1.Name = "DataSet1";
            reportDataSource1.Value = this.usp_EntrySummaryBindingSource;
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource1);
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "SWA.EntrySummary.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(3, 101);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.Size = new System.Drawing.Size(879, 398);
            this.reportViewer1.TabIndex = 0;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(350, 56);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(20, 13);
            this.label2.TabIndex = 10;
            this.label2.Text = "To";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(81, 56);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(56, 13);
            this.label1.TabIndex = 9;
            this.label1.Text = "Date From";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(594, 52);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(160, 23);
            this.button1.TabIndex = 8;
            this.button1.Text = "Generate Summary";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // dateTimePicker2
            // 
            this.dateTimePicker2.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimePicker2.Location = new System.Drawing.Point(374, 52);
            this.dateTimePicker2.Name = "dateTimePicker2";
            this.dateTimePicker2.Size = new System.Drawing.Size(200, 20);
            this.dateTimePicker2.TabIndex = 7;
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimePicker1.Location = new System.Drawing.Point(146, 52);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(200, 20);
            this.dateTimePicker1.TabIndex = 6;
            // 
            // usp_EntrySummaryBindingSource
            // 
            this.usp_EntrySummaryBindingSource.DataMember = "usp_EntrySummary";
            this.usp_EntrySummaryBindingSource.DataSource = this.SWADataSetEntry;
            // 
            // SWADataSetEntry
            // 
            this.SWADataSetEntry.DataSetName = "SWADataSetEntry";
            this.SWADataSetEntry.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // usp_EntrySummaryTableAdapter
            // 
            this.usp_EntrySummaryTableAdapter.ClearBeforeFill = true;
            // 
            // sWADataSetEntryBindingSource
            // 
            this.sWADataSetEntryBindingSource.DataSource = this.SWADataSetEntry;
            this.sWADataSetEntryBindingSource.Position = 0;
            // 
            // SummaryForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(894, 505);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.dateTimePicker2);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.reportViewer1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SummaryForm";
            this.Text = "SummaryForm";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.SummaryForm_FormClosed);
            this.Load += new System.EventHandler(this.SummaryForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.sWADataSet1BindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.uspEntrySummaryBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.usp_EntrySummaryBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.SWADataSetEntry)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sWADataSetEntryBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DateTimePicker dateTimePicker2;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.BindingSource uspEntrySummaryBindingSource;
        private System.Windows.Forms.BindingSource sWADataSet1BindingSource1;
        private SWADataSetEntry SWADataSetEntry;
        private SWADataSetEntryTableAdapters.usp_EntrySummaryTableAdapter usp_EntrySummaryTableAdapter;
        private System.Windows.Forms.BindingSource usp_EntrySummaryBindingSource;
        private System.Windows.Forms.BindingSource sWADataSetEntryBindingSource;
        //private SWADataSet1 SWADataSet1;
        //private SWADataSet1TableAdapters.usp_EntrySummaryTableAdapter usp_EntrySummaryTableAdapter;
    }
}