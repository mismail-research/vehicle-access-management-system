namespace SWA
{
    partial class UnverifiedReport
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
            this.label1 = new System.Windows.Forms.Label();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.DataSetSWA = new SWA.DataSetSWA();
            this.AddDpsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.AddDpsTableAdapter = new SWA.DataSetSWATableAdapters.AddDpsTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.DataSetSWA)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.AddDpsBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(361, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(241, 20);
            this.label1.TabIndex = 4;
            this.label1.Text = "Report of Unverified Persons";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // reportViewer1
            // 
            this.reportViewer1.Dock = System.Windows.Forms.DockStyle.Fill;
            reportDataSource1.Name = "DataSet1";
            reportDataSource1.Value = this.AddDpsBindingSource;
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource1);
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "SWA.VerificationReport.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(0, 0);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.Size = new System.Drawing.Size(984, 566);
            this.reportViewer1.TabIndex = 5;
            // 
            // DataSetSWA
            // 
            this.DataSetSWA.DataSetName = "DataSetSWA";
            this.DataSetSWA.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // AddDpsBindingSource
            // 
            this.AddDpsBindingSource.DataMember = "AddDps";
            this.AddDpsBindingSource.DataSource = this.DataSetSWA;
            // 
            // AddDpsTableAdapter
            // 
            this.AddDpsTableAdapter.ClearBeforeFill = true;
            // 
            // UnverifiedReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 566);
            this.Controls.Add(this.reportViewer1);
            this.Controls.Add(this.label1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "UnverifiedReport";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "UnverifiedReport";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.UnverifiedReport_FormClosed);
            this.Load += new System.EventHandler(this.UnverifiedReport_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DataSetSWA)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.AddDpsBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private System.Windows.Forms.BindingSource AddDpsBindingSource;
        private DataSetSWA DataSetSWA;
        private DataSetSWATableAdapters.AddDpsTableAdapter AddDpsTableAdapter;
    }
}