namespace SWA
{
    partial class Report_WattanCard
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
            this.EntryDpsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.DataSetSWA = new SWA.DataSetSWA();
            this.panel1 = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.txtWattanCard = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.EntryDpsTableAdapter = new SWA.DataSetSWATableAdapters.EntryDpsTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.EntryDpsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DataSetSWA)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // EntryDpsBindingSource
            // 
            this.EntryDpsBindingSource.DataMember = "EntryDps";
            this.EntryDpsBindingSource.DataSource = this.DataSetSWA;
            // 
            // DataSetSWA
            // 
            this.DataSetSWA.DataSetName = "DataSetSWA";
            this.DataSetSWA.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.txtWattanCard);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Location = new System.Drawing.Point(124, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(429, 46);
            this.panel1.TabIndex = 3;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(330, 13);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 2;
            this.button1.Text = "Search";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // txtWattanCard
            // 
            this.txtWattanCard.Location = new System.Drawing.Point(77, 13);
            this.txtWattanCard.Name = "txtWattanCard";
            this.txtWattanCard.Size = new System.Drawing.Size(247, 20);
            this.txtWattanCard.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(4, 13);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(67, 13);
            this.label2.TabIndex = 0;
            this.label2.Text = "Wattan Card";
            // 
            // reportViewer1
            // 
            this.reportViewer1.Dock = System.Windows.Forms.DockStyle.Bottom;
            reportDataSource1.Name = "DataSet1";
            reportDataSource1.Value = this.EntryDpsBindingSource;
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource1);
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "SWA.WattanCardReport.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(0, 78);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.Size = new System.Drawing.Size(715, 488);
            this.reportViewer1.TabIndex = 4;
            // 
            // EntryDpsTableAdapter
            // 
            this.EntryDpsTableAdapter.ClearBeforeFill = true;
            // 
            // Report_WattanCard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(715, 566);
            this.Controls.Add(this.reportViewer1);
            this.Controls.Add(this.panel1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Report_WattanCard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Report_WattanCard";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Report_WattanCard_FormClosed);
            this.Load += new System.EventHandler(this.Report_WattanCard_Load);
            ((System.ComponentModel.ISupportInitialize)(this.EntryDpsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DataSetSWA)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox txtWattanCard;
        private System.Windows.Forms.Label label2;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private System.Windows.Forms.BindingSource EntryDpsBindingSource;
        private DataSetSWA DataSetSWA;
        private DataSetSWATableAdapters.EntryDpsTableAdapter EntryDpsTableAdapter;
    }
}