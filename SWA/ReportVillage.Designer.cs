namespace SWA
{
    partial class ReportVillage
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.button2 = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.cmbVillage = new System.Windows.Forms.ComboBox();
            this.button1 = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.DataSetSWA = new SWA.DataSetSWA();
            this.EntryDpsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.EntryDpsTableAdapter = new SWA.DataSetSWATableAdapters.EntryDpsTableAdapter();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DataSetSWA)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.EntryDpsBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(422, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(123, 20);
            this.label1.TabIndex = 1;
            this.label1.Text = "Village Report";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.button2);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.cmbVillage);
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Location = new System.Drawing.Point(306, 43);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(381, 100);
            this.panel1.TabIndex = 3;
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(164, 62);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.TabIndex = 5;
            this.button2.Text = "Search";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(37, 67);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(52, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "All Village";
            // 
            // cmbVillage
            // 
            this.cmbVillage.FormattingEnabled = true;
            this.cmbVillage.Items.AddRange(new object[] {
            "Chagmalai",
            "Ghana kach",
            "Sheen Wam",
            "Madina Mor",
            "Splitoi",
            "Shahoor",
            "Haider Kach",
            "Jarya Khel",
            "Karor Raghzai",
            "Deeba",
            "MKS",
            "Toran Chena",
            "Sarmogh",
            "Mandana",
            "Noi Kach",
            "Sheikh Ziarat",
            "Murghband",
            "Faqir Abad",
            "Kirri Wam",
            "Umer khel",
            "Ormani",
            "Sorghar",
            "Spinkai",
            "Kasrai",
            "Mulana Abad",
            "Lunger Khel",
            "Haibat Khel",
            "Arni Tangi",
            "Sarwari",
            "Chapara",
            "Darlama",
            "Sarweak",
            "Damkachkai",
            "Game Kot",
            "Haider Baba",
            "Murgh Kach",
            "Sarbanday",
            "Shankai Meela",
            "Saiden Kachkai",
            "Sarkay",
            "Karkanay",
            "Mezi wam",
            "Zaghbeer wam",
            "Inzar khalay",
            "Karangi",
            "Kalu Raghzai",
            "Zeri Wam",
            "Gana Kas",
            "Gurlama",
            "Lal abad",
            "Kaza Kas",
            "Janata",
            "Bangi wala",
            "Ahmed wam",
            "Partigai",
            "Kaza kach",
            "Sararogha",
            "Shailmanzi",
            "Shahmirai"});
            this.cmbVillage.Location = new System.Drawing.Point(66, 16);
            this.cmbVillage.Name = "cmbVillage";
            this.cmbVillage.Size = new System.Drawing.Size(201, 21);
            this.cmbVillage.TabIndex = 3;
            this.cmbVillage.Text = "Select village";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(284, 15);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 2;
            this.button1.Text = "Search";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(10, 23);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(38, 13);
            this.label2.TabIndex = 0;
            this.label2.Text = "Village";
            // 
            // reportViewer1
            // 
            reportDataSource1.Name = "DataSet1";
            reportDataSource1.Value = this.EntryDpsBindingSource;
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource1);
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "SWA.VillageReport.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(12, 164);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.Size = new System.Drawing.Size(960, 390);
            this.reportViewer1.TabIndex = 4;
            // 
            // DataSetSWA
            // 
            this.DataSetSWA.DataSetName = "DataSetSWA";
            this.DataSetSWA.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // EntryDpsBindingSource
            // 
            this.EntryDpsBindingSource.DataMember = "EntryDps";
            this.EntryDpsBindingSource.DataSource = this.DataSetSWA;
            // 
            // EntryDpsTableAdapter
            // 
            this.EntryDpsTableAdapter.ClearBeforeFill = true;
            // 
            // ReportVillage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 566);
            this.Controls.Add(this.reportViewer1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ReportVillage";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ReportVillage";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.ReportVillage_FormClosed);
            this.Load += new System.EventHandler(this.ReportVillage_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DataSetSWA)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.EntryDpsBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbVillage;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Label label3;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private System.Windows.Forms.BindingSource EntryDpsBindingSource;
        private DataSetSWA DataSetSWA;
        private DataSetSWATableAdapters.EntryDpsTableAdapter EntryDpsTableAdapter;
    }
}