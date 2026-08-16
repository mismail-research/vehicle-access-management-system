namespace SWA
{
    partial class VehReport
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
            this.EntryVehBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.DataSetSWA = new SWA.DataSetSWA();
            this.panel1 = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.txtVehNo = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.EntryVehTableAdapter = new SWA.DataSetSWATableAdapters.EntryVehTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.EntryVehBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DataSetSWA)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // EntryVehBindingSource
            // 
            this.EntryVehBindingSource.DataMember = "EntryVeh";
            this.EntryVehBindingSource.DataSource = this.DataSetSWA;
            // 
            // DataSetSWA
            // 
            this.DataSetSWA.DataSetName = "DataSetSWA";
            this.DataSetSWA.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.txtVehNo);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Location = new System.Drawing.Point(261, 5);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(484, 53);
            this.panel1.TabIndex = 6;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(376, 16);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 2;
            this.button1.Text = "Search";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // txtVehNo
            // 
            this.txtVehNo.Location = new System.Drawing.Point(116, 18);
            this.txtVehNo.Name = "txtVehNo";
            this.txtVehNo.Size = new System.Drawing.Size(254, 20);
            this.txtVehNo.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(23, 21);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(59, 13);
            this.label2.TabIndex = 0;
            this.label2.Text = "Vehicle No";
            // 
            // reportViewer1
            // 
            this.reportViewer1.Dock = System.Windows.Forms.DockStyle.Bottom;
            reportDataSource1.Name = "DataSet1";
            reportDataSource1.Value = this.EntryVehBindingSource;
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource1);
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "SWA.VehicleReport.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(0, 76);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.Size = new System.Drawing.Size(984, 490);
            this.reportViewer1.TabIndex = 7;
            // 
            // EntryVehTableAdapter
            // 
            this.EntryVehTableAdapter.ClearBeforeFill = true;
            // 
            // VehReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 566);
            this.Controls.Add(this.reportViewer1);
            this.Controls.Add(this.panel1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "VehReport";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "VehReport";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.VehReport_FormClosed);
            this.Load += new System.EventHandler(this.VehReport_Load);
            ((System.ComponentModel.ISupportInitialize)(this.EntryVehBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DataSetSWA)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox txtVehNo;
        private System.Windows.Forms.Label label2;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private System.Windows.Forms.BindingSource EntryVehBindingSource;
        private DataSetSWA DataSetSWA;
        private DataSetSWATableAdapters.EntryVehTableAdapter EntryVehTableAdapter;
    }
}