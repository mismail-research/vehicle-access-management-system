namespace SWA
{
    partial class AddVehicleNew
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
            this.gbAddVeh = new System.Windows.Forms.GroupBox();
            this.btnClose = new System.Windows.Forms.Button();
            this.txtCNIC = new System.Windows.Forms.MaskedTextBox();
            this.dtpEntry = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.btnCapture = new System.Windows.Forms.Button();
            this.imgCapture = new System.Windows.Forms.PictureBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnUpload = new System.Windows.Forms.Button();
            this.cbVehType = new System.Windows.Forms.ComboBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.txtRemarks = new System.Windows.Forms.TextBox();
            this.txtChildren = new System.Windows.Forms.TextBox();
            this.txtFemale = new System.Windows.Forms.TextBox();
            this.txtMale = new System.Windows.Forms.TextBox();
            this.txtTo = new System.Windows.Forms.TextBox();
            this.txtFrom = new System.Windows.Forms.TextBox();
            this.txtFather = new System.Windows.Forms.TextBox();
            this.txtDriverName = new System.Windows.Forms.TextBox();
            this.txtColor = new System.Windows.Forms.TextBox();
            this.txtVehNo = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.gbAddVeh.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.imgCapture)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // gbAddVeh
            // 
            this.gbAddVeh.Controls.Add(this.btnClose);
            this.gbAddVeh.Controls.Add(this.txtCNIC);
            this.gbAddVeh.Controls.Add(this.dtpEntry);
            this.gbAddVeh.Controls.Add(this.label1);
            this.gbAddVeh.Controls.Add(this.btnCapture);
            this.gbAddVeh.Controls.Add(this.imgCapture);
            this.gbAddVeh.Controls.Add(this.btnSave);
            this.gbAddVeh.Controls.Add(this.btnUpload);
            this.gbAddVeh.Controls.Add(this.cbVehType);
            this.gbAddVeh.Controls.Add(this.pictureBox1);
            this.gbAddVeh.Controls.Add(this.txtRemarks);
            this.gbAddVeh.Controls.Add(this.txtChildren);
            this.gbAddVeh.Controls.Add(this.txtFemale);
            this.gbAddVeh.Controls.Add(this.txtMale);
            this.gbAddVeh.Controls.Add(this.txtTo);
            this.gbAddVeh.Controls.Add(this.txtFrom);
            this.gbAddVeh.Controls.Add(this.txtFather);
            this.gbAddVeh.Controls.Add(this.txtDriverName);
            this.gbAddVeh.Controls.Add(this.txtColor);
            this.gbAddVeh.Controls.Add(this.txtVehNo);
            this.gbAddVeh.Controls.Add(this.label14);
            this.gbAddVeh.Controls.Add(this.label12);
            this.gbAddVeh.Controls.Add(this.label11);
            this.gbAddVeh.Controls.Add(this.label10);
            this.gbAddVeh.Controls.Add(this.label9);
            this.gbAddVeh.Controls.Add(this.label8);
            this.gbAddVeh.Controls.Add(this.label7);
            this.gbAddVeh.Controls.Add(this.label6);
            this.gbAddVeh.Controls.Add(this.label5);
            this.gbAddVeh.Controls.Add(this.label4);
            this.gbAddVeh.Controls.Add(this.label3);
            this.gbAddVeh.Controls.Add(this.label2);
            this.gbAddVeh.Location = new System.Drawing.Point(13, 10);
            this.gbAddVeh.Name = "gbAddVeh";
            this.gbAddVeh.Size = new System.Drawing.Size(490, 438);
            this.gbAddVeh.TabIndex = 0;
            this.gbAddVeh.TabStop = false;
            this.gbAddVeh.Text = "ADD VEHICLE DATA";
            // 
            // btnClose
            // 
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.Location = new System.Drawing.Point(228, 385);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 23);
            this.btnClose.TabIndex = 14;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // txtCNIC
            // 
            this.txtCNIC.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCNIC.Location = new System.Drawing.Point(107, 103);
            this.txtCNIC.Mask = "00000-0000000-0";
            this.txtCNIC.Name = "txtCNIC";
            this.txtCNIC.Size = new System.Drawing.Size(196, 20);
            this.txtCNIC.TabIndex = 3;
            this.txtCNIC.Leave += new System.EventHandler(this.txtCNIC_Leave);
            // 
            // dtpEntry
            // 
            this.dtpEntry.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpEntry.Location = new System.Drawing.Point(107, 312);
            this.dtpEntry.Name = "dtpEntry";
            this.dtpEntry.Size = new System.Drawing.Size(196, 20);
            this.dtpEntry.TabIndex = 11;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 316);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(55, 13);
            this.label1.TabIndex = 77;
            this.label1.Text = "Entry date";
            // 
            // btnCapture
            // 
            this.btnCapture.Location = new System.Drawing.Point(309, 190);
            this.btnCapture.Name = "btnCapture";
            this.btnCapture.Size = new System.Drawing.Size(161, 23);
            this.btnCapture.TabIndex = 16;
            this.btnCapture.Text = "Capture";
            this.btnCapture.UseVisualStyleBackColor = true;
            this.btnCapture.Click += new System.EventHandler(this.btnCapture_Click);
            // 
            // imgCapture
            // 
            this.imgCapture.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.imgCapture.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.imgCapture.Location = new System.Drawing.Point(309, 219);
            this.imgCapture.Name = "imgCapture";
            this.imgCapture.Size = new System.Drawing.Size(163, 160);
            this.imgCapture.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.imgCapture.TabIndex = 75;
            this.imgCapture.TabStop = false;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(107, 385);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 23);
            this.btnSave.TabIndex = 13;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnUpload
            // 
            this.btnUpload.Location = new System.Drawing.Point(309, 385);
            this.btnUpload.Name = "btnUpload";
            this.btnUpload.Size = new System.Drawing.Size(161, 23);
            this.btnUpload.TabIndex = 15;
            this.btnUpload.Text = "Upload";
            this.btnUpload.UseVisualStyleBackColor = true;
            this.btnUpload.Click += new System.EventHandler(this.btnUpload_Click);
            // 
            // cbVehType
            // 
            this.cbVehType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbVehType.FormattingEnabled = true;
            this.cbVehType.Items.AddRange(new object[] {
            "Hiace",
            "Truck",
            "Car",
            "Motor Cycle",
            "Tractor",
            "Bus",
            "Datsun"});
            this.cbVehType.Location = new System.Drawing.Point(107, 51);
            this.cbVehType.Name = "cbVehType";
            this.cbVehType.Size = new System.Drawing.Size(196, 21);
            this.cbVehType.TabIndex = 1;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox1.Location = new System.Drawing.Point(309, 26);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(161, 158);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 69;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click_1);
            // 
            // txtRemarks
            // 
            this.txtRemarks.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRemarks.Location = new System.Drawing.Point(107, 338);
            this.txtRemarks.Multiline = true;
            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.Size = new System.Drawing.Size(196, 41);
            this.txtRemarks.TabIndex = 12;
            // 
            // txtChildren
            // 
            this.txtChildren.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtChildren.Location = new System.Drawing.Point(107, 286);
            this.txtChildren.Name = "txtChildren";
            this.txtChildren.Size = new System.Drawing.Size(196, 20);
            this.txtChildren.TabIndex = 10;
            this.txtChildren.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtChildren_KeyPress);
            // 
            // txtFemale
            // 
            this.txtFemale.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFemale.Location = new System.Drawing.Point(107, 260);
            this.txtFemale.Name = "txtFemale";
            this.txtFemale.Size = new System.Drawing.Size(196, 20);
            this.txtFemale.TabIndex = 9;
            this.txtFemale.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtFemale_KeyPress);
            // 
            // txtMale
            // 
            this.txtMale.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMale.Location = new System.Drawing.Point(107, 234);
            this.txtMale.Name = "txtMale";
            this.txtMale.Size = new System.Drawing.Size(196, 20);
            this.txtMale.TabIndex = 8;
            this.txtMale.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtMale_KeyPress);
            // 
            // txtTo
            // 
            this.txtTo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTo.Location = new System.Drawing.Point(107, 208);
            this.txtTo.Name = "txtTo";
            this.txtTo.Size = new System.Drawing.Size(196, 20);
            this.txtTo.TabIndex = 7;
            // 
            // txtFrom
            // 
            this.txtFrom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFrom.Location = new System.Drawing.Point(107, 182);
            this.txtFrom.Name = "txtFrom";
            this.txtFrom.Size = new System.Drawing.Size(196, 20);
            this.txtFrom.TabIndex = 6;
            // 
            // txtFather
            // 
            this.txtFather.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFather.Location = new System.Drawing.Point(107, 156);
            this.txtFather.Name = "txtFather";
            this.txtFather.Size = new System.Drawing.Size(196, 20);
            this.txtFather.TabIndex = 5;
            // 
            // txtDriverName
            // 
            this.txtDriverName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDriverName.Location = new System.Drawing.Point(107, 130);
            this.txtDriverName.Name = "txtDriverName";
            this.txtDriverName.Size = new System.Drawing.Size(196, 20);
            this.txtDriverName.TabIndex = 4;
            // 
            // txtColor
            // 
            this.txtColor.AutoCompleteCustomSource.AddRange(new string[] {
            "White",
            "Black",
            "Green",
            "Grey",
            "Golden",
            "Silver",
            "Red",
            "Blue"});
            this.txtColor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtColor.Location = new System.Drawing.Point(107, 78);
            this.txtColor.Name = "txtColor";
            this.txtColor.Size = new System.Drawing.Size(196, 20);
            this.txtColor.TabIndex = 2;
            // 
            // txtVehNo
            // 
            this.txtVehNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVehNo.Location = new System.Drawing.Point(107, 26);
            this.txtVehNo.Name = "txtVehNo";
            this.txtVehNo.Size = new System.Drawing.Size(196, 20);
            this.txtVehNo.TabIndex = 0;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(6, 351);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(49, 13);
            this.label14.TabIndex = 57;
            this.label14.Text = "Remarks";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(6, 289);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(45, 13);
            this.label12.TabIndex = 56;
            this.label12.Text = "Children";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(6, 263);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(41, 13);
            this.label11.TabIndex = 55;
            this.label11.Text = "Female";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(6, 237);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(30, 13);
            this.label10.TabIndex = 54;
            this.label10.Text = "Male";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(6, 211);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(20, 13);
            this.label9.TabIndex = 53;
            this.label9.Text = "To";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(6, 185);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(30, 13);
            this.label8.TabIndex = 52;
            this.label8.Text = "From";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(6, 159);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(37, 13);
            this.label7.TabIndex = 50;
            this.label7.Text = "Father";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(6, 133);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(66, 13);
            this.label6.TabIndex = 49;
            this.label6.Text = "Driver Name";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(6, 107);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(32, 13);
            this.label5.TabIndex = 48;
            this.label5.Text = "CNIC";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(6, 81);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(31, 13);
            this.label4.TabIndex = 47;
            this.label4.Text = "Color";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 55);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(66, 13);
            this.label3.TabIndex = 46;
            this.label3.Text = "VehicleType";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 29);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(59, 13);
            this.label2.TabIndex = 45;
            this.label2.Text = "Vehicle No";
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // AddVehicleNew
            // 
            this.AcceptButton = this.btnSave;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(522, 466);
            this.Controls.Add(this.gbAddVeh);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "AddVehicleNew";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Add Vehicle";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.AddVehicleNew_FormClosing);
            this.Load += new System.EventHandler(this.AddVehicleNew_Load);
            this.gbAddVeh.ResumeLayout(false);
            this.gbAddVeh.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.imgCapture)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbAddVeh;
        private System.Windows.Forms.Button btnCapture;
        private System.Windows.Forms.PictureBox imgCapture;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnUpload;
        private System.Windows.Forms.ComboBox cbVehType;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TextBox txtRemarks;
        private System.Windows.Forms.TextBox txtChildren;
        private System.Windows.Forms.TextBox txtFemale;
        private System.Windows.Forms.TextBox txtMale;
        private System.Windows.Forms.TextBox txtTo;
        private System.Windows.Forms.TextBox txtFrom;
        private System.Windows.Forms.TextBox txtFather;
        private System.Windows.Forms.TextBox txtDriverName;
        private System.Windows.Forms.TextBox txtColor;
        private System.Windows.Forms.TextBox txtVehNo;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.DateTimePicker dtpEntry;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.MaskedTextBox txtCNIC;
        private System.Windows.Forms.Button btnClose;
    }
}