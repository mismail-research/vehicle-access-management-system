namespace SWA
{
    partial class EntryExitForm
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
            this.btnEntryDPs = new System.Windows.Forms.Button();
            this.btnExitDPs = new System.Windows.Forms.Button();
            this.btnUpdateDelete = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnEntryDPs
            // 
            this.btnEntryDPs.Location = new System.Drawing.Point(44, 31);
            this.btnEntryDPs.Name = "btnEntryDPs";
            this.btnEntryDPs.Size = new System.Drawing.Size(215, 39);
            this.btnEntryDPs.TabIndex = 0;
            this.btnEntryDPs.Text = "Entry DPs";
            this.btnEntryDPs.UseVisualStyleBackColor = true;
            this.btnEntryDPs.Click += new System.EventHandler(this.btnEntryDPs_Click);
            // 
            // btnExitDPs
            // 
            this.btnExitDPs.Location = new System.Drawing.Point(44, 76);
            this.btnExitDPs.Name = "btnExitDPs";
            this.btnExitDPs.Size = new System.Drawing.Size(215, 35);
            this.btnExitDPs.TabIndex = 1;
            this.btnExitDPs.Text = "Exit DPs";
            this.btnExitDPs.UseVisualStyleBackColor = true;
            this.btnExitDPs.Click += new System.EventHandler(this.btnExitDPs_Click);
            // 
            // btnUpdateDelete
            // 
            this.btnUpdateDelete.Location = new System.Drawing.Point(42, 118);
            this.btnUpdateDelete.Name = "btnUpdateDelete";
            this.btnUpdateDelete.Size = new System.Drawing.Size(215, 35);
            this.btnUpdateDelete.TabIndex = 2;
            this.btnUpdateDelete.Text = "Update/ Delete";
            this.btnUpdateDelete.UseVisualStyleBackColor = true;
            this.btnUpdateDelete.Click += new System.EventHandler(this.btnUpdateDelete_Click);
            // 
            // EntryExitForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(309, 174);
            this.Controls.Add(this.btnUpdateDelete);
            this.Controls.Add(this.btnExitDPs);
            this.Controls.Add(this.btnEntryDPs);
            this.Name = "EntryExitForm";
            this.Text = "EntryExitForm";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.EntryExitForm_FormClosed);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnEntryDPs;
        private System.Windows.Forms.Button btnExitDPs;
        private System.Windows.Forms.Button btnUpdateDelete;
    }
}