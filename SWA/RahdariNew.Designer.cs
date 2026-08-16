namespace SWA
{
    partial class RahdariNew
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
            this.gbInfo = new System.Windows.Forms.GroupBox();
            this.txtCNIC = new System.Windows.Forms.MaskedTextBox();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.cbRahdarInOut = new System.Windows.Forms.ComboBox();
            this.label18 = new System.Windows.Forms.Label();
            this.txtDays = new System.Windows.Forms.MaskedTextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.dtpExitDate = new System.Windows.Forms.DateTimePicker();
            this.pnlButtons = new System.Windows.Forms.Panel();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnRahdarIN = new System.Windows.Forms.Button();
            this.btnRahdariOUT = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.dtpValidUpto = new System.Windows.Forms.DateTimePicker();
            this.dtpDateIn = new System.Windows.Forms.DateTimePicker();
            this.label17 = new System.Windows.Forms.Label();
            this.txtRemarks = new System.Windows.Forms.TextBox();
            this.txtNoOfIndividual = new System.Windows.Forms.TextBox();
            this.txtVehicleNo = new System.Windows.Forms.TextBox();
            this.txtVisitorPassNo = new System.Windows.Forms.TextBox();
            this.txtProcedingTo = new System.Windows.Forms.TextBox();
            this.txtDepartment = new System.Windows.Forms.TextBox();
            this.txtFather = new System.Windows.Forms.TextBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnCapture = new System.Windows.Forms.Button();
            this.bntReset = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnUpload = new System.Windows.Forms.Button();
            this.gbImageCam = new System.Windows.Forms.GroupBox();
            this.gbImageUpload = new System.Windows.Forms.GroupBox();
            this.gbSearch = new System.Windows.Forms.GroupBox();
            this.label16 = new System.Windows.Forms.Label();
            this.txtFatherSearch = new System.Windows.Forms.TextBox();
            this.txtNameSearch = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtCNICSearch = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pbImageUpload = new System.Windows.Forms.PictureBox();
            this.pbImageCam = new System.Windows.Forms.PictureBox();
            this.gbInfo.SuspendLayout();
            this.pnlButtons.SuspendLayout();
            this.gbImageCam.SuspendLayout();
            this.gbImageUpload.SuspendLayout();
            this.gbSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbImageUpload)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbImageCam)).BeginInit();
            this.SuspendLayout();
            // 
            // gbInfo
            // 
            this.gbInfo.Controls.Add(this.txtCNIC);
            this.gbInfo.Controls.Add(this.txtAddress);
            this.gbInfo.Controls.Add(this.cbRahdarInOut);
            this.gbInfo.Controls.Add(this.label18);
            this.gbInfo.Controls.Add(this.txtDays);
            this.gbInfo.Controls.Add(this.label11);
            this.gbInfo.Controls.Add(this.dtpExitDate);
            this.gbInfo.Controls.Add(this.pnlButtons);
            this.gbInfo.Controls.Add(this.label9);
            this.gbInfo.Controls.Add(this.dtpValidUpto);
            this.gbInfo.Controls.Add(this.dtpDateIn);
            this.gbInfo.Controls.Add(this.label17);
            this.gbInfo.Controls.Add(this.txtRemarks);
            this.gbInfo.Controls.Add(this.txtNoOfIndividual);
            this.gbInfo.Controls.Add(this.txtVehicleNo);
            this.gbInfo.Controls.Add(this.txtVisitorPassNo);
            this.gbInfo.Controls.Add(this.txtProcedingTo);
            this.gbInfo.Controls.Add(this.txtDepartment);
            this.gbInfo.Controls.Add(this.txtFather);
            this.gbInfo.Controls.Add(this.txtName);
            this.gbInfo.Controls.Add(this.label14);
            this.gbInfo.Controls.Add(this.label13);
            this.gbInfo.Controls.Add(this.label12);
            this.gbInfo.Controls.Add(this.label10);
            this.gbInfo.Controls.Add(this.label8);
            this.gbInfo.Controls.Add(this.label7);
            this.gbInfo.Controls.Add(this.label6);
            this.gbInfo.Controls.Add(this.label5);
            this.gbInfo.Controls.Add(this.label4);
            this.gbInfo.Controls.Add(this.label3);
            this.gbInfo.Controls.Add(this.label2);
            this.gbInfo.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbInfo.Location = new System.Drawing.Point(202, 13);
            this.gbInfo.Name = "gbInfo";
            this.gbInfo.Size = new System.Drawing.Size(258, 570);
            this.gbInfo.TabIndex = 0;
            this.gbInfo.TabStop = false;
            this.gbInfo.Text = "Rahdari IN/ OUT";
            // 
            // txtCNIC
            // 
            this.txtCNIC.Location = new System.Drawing.Point(97, 51);
            this.txtCNIC.Mask = "00000-0000000-0";
            this.txtCNIC.Name = "txtCNIC";
            this.txtCNIC.Size = new System.Drawing.Size(156, 22);
            this.txtCNIC.TabIndex = 1;
            this.txtCNIC.Leave += new System.EventHandler(this.txtCNIC_Leave);
            // 
            // txtAddress
            // 
            this.txtAddress.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAddress.Location = new System.Drawing.Point(98, 448);
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(155, 22);
            this.txtAddress.TabIndex = 13;
            // 
            // cbRahdarInOut
            // 
            this.cbRahdarInOut.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbRahdarInOut.ForeColor = System.Drawing.Color.Red;
            this.cbRahdarInOut.FormattingEnabled = true;
            this.cbRahdarInOut.Items.AddRange(new object[] {
            "Rahdari IN",
            "Rahdari OUT"});
            this.cbRahdarInOut.Location = new System.Drawing.Point(98, 19);
            this.cbRahdarInOut.Name = "cbRahdarInOut";
            this.cbRahdarInOut.Size = new System.Drawing.Size(153, 23);
            this.cbRahdarInOut.TabIndex = 0;
            this.cbRahdarInOut.SelectedIndexChanged += new System.EventHandler(this.cbRahdarInOut_SelectedIndexChanged);
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.ForeColor = System.Drawing.Color.Red;
            this.label18.Location = new System.Drawing.Point(-2, 21);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(95, 15);
            this.label18.TabIndex = 82;
            this.label18.Text = "Rahdari IN/OUT";
            // 
            // txtDays
            // 
            this.txtDays.Location = new System.Drawing.Point(97, 181);
            this.txtDays.Mask = "000";
            this.txtDays.Name = "txtDays";
            this.txtDays.Size = new System.Drawing.Size(155, 22);
            this.txtDays.TabIndex = 6;
            this.txtDays.Leave += new System.EventHandler(this.txtDays_Leave);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(2, 485);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(52, 13);
            this.label11.TabIndex = 81;
            this.label11.Text = "Exit date";
            // 
            // dtpExitDate
            // 
            this.dtpExitDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpExitDate.Location = new System.Drawing.Point(98, 478);
            this.dtpExitDate.Name = "dtpExitDate";
            this.dtpExitDate.Size = new System.Drawing.Size(155, 22);
            this.dtpExitDate.TabIndex = 14;
            // 
            // pnlButtons
            // 
            this.pnlButtons.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlButtons.Controls.Add(this.btnCancel);
            this.pnlButtons.Controls.Add(this.btnRahdarIN);
            this.pnlButtons.Controls.Add(this.btnRahdariOUT);
            this.pnlButtons.Location = new System.Drawing.Point(5, 515);
            this.pnlButtons.Name = "pnlButtons";
            this.pnlButtons.Size = new System.Drawing.Size(248, 47);
            this.pnlButtons.TabIndex = 79;
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(168, 7);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 32);
            this.btnCancel.TabIndex = 17;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnRahdarIN
            // 
            this.btnRahdarIN.Location = new System.Drawing.Point(3, 7);
            this.btnRahdarIN.Name = "btnRahdarIN";
            this.btnRahdarIN.Size = new System.Drawing.Size(72, 32);
            this.btnRahdarIN.TabIndex = 15;
            this.btnRahdarIN.Text = "Rahdari IN";
            this.btnRahdarIN.UseVisualStyleBackColor = true;
            this.btnRahdarIN.Click += new System.EventHandler(this.btnRahdarIN_Click);
            // 
            // btnRahdariOUT
            // 
            this.btnRahdariOUT.Location = new System.Drawing.Point(82, 7);
            this.btnRahdariOUT.Name = "btnRahdariOUT";
            this.btnRahdariOUT.Size = new System.Drawing.Size(79, 32);
            this.btnRahdariOUT.TabIndex = 16;
            this.btnRahdariOUT.Text = "Rahdari OUT";
            this.btnRahdariOUT.UseVisualStyleBackColor = true;
            this.btnRahdariOUT.Click += new System.EventHandler(this.btnRahdariOUT_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(2, 450);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(48, 13);
            this.label9.TabIndex = 77;
            this.label9.Text = "Address";
            // 
            // dtpValidUpto
            // 
            this.dtpValidUpto.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpValidUpto.Location = new System.Drawing.Point(97, 231);
            this.dtpValidUpto.Name = "dtpValidUpto";
            this.dtpValidUpto.Size = new System.Drawing.Size(155, 22);
            this.dtpValidUpto.TabIndex = 8;
            // 
            // dtpDateIn
            // 
            this.dtpDateIn.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDateIn.Location = new System.Drawing.Point(97, 205);
            this.dtpDateIn.Name = "dtpDateIn";
            this.dtpDateIn.Size = new System.Drawing.Size(155, 22);
            this.dtpDateIn.TabIndex = 7;
            this.dtpDateIn.ValueChanged += new System.EventHandler(this.dtpDateIn_ValueChanged);
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(2, 345);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(51, 13);
            this.label17.TabIndex = 72;
            this.label17.Text = "Remarks";
            // 
            // txtRemarks
            // 
            this.txtRemarks.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRemarks.Location = new System.Drawing.Point(97, 343);
            this.txtRemarks.Multiline = true;
            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.Size = new System.Drawing.Size(156, 99);
            this.txtRemarks.TabIndex = 12;
            // 
            // txtNoOfIndividual
            // 
            this.txtNoOfIndividual.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNoOfIndividual.Location = new System.Drawing.Point(97, 315);
            this.txtNoOfIndividual.Name = "txtNoOfIndividual";
            this.txtNoOfIndividual.Size = new System.Drawing.Size(156, 22);
            this.txtNoOfIndividual.TabIndex = 11;
            // 
            // txtVehicleNo
            // 
            this.txtVehicleNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVehicleNo.Location = new System.Drawing.Point(97, 287);
            this.txtVehicleNo.Name = "txtVehicleNo";
            this.txtVehicleNo.Size = new System.Drawing.Size(156, 22);
            this.txtVehicleNo.TabIndex = 10;
            // 
            // txtVisitorPassNo
            // 
            this.txtVisitorPassNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVisitorPassNo.Location = new System.Drawing.Point(97, 259);
            this.txtVisitorPassNo.Name = "txtVisitorPassNo";
            this.txtVisitorPassNo.Size = new System.Drawing.Size(156, 22);
            this.txtVisitorPassNo.TabIndex = 9;
            // 
            // txtProcedingTo
            // 
            this.txtProcedingTo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtProcedingTo.Location = new System.Drawing.Point(97, 156);
            this.txtProcedingTo.Name = "txtProcedingTo";
            this.txtProcedingTo.Size = new System.Drawing.Size(155, 22);
            this.txtProcedingTo.TabIndex = 5;
            // 
            // txtDepartment
            // 
            this.txtDepartment.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDepartment.Location = new System.Drawing.Point(97, 130);
            this.txtDepartment.Name = "txtDepartment";
            this.txtDepartment.Size = new System.Drawing.Size(155, 22);
            this.txtDepartment.TabIndex = 4;
            // 
            // txtFather
            // 
            this.txtFather.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFather.Location = new System.Drawing.Point(97, 104);
            this.txtFather.Name = "txtFather";
            this.txtFather.Size = new System.Drawing.Size(155, 22);
            this.txtFather.TabIndex = 3;
            // 
            // txtName
            // 
            this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtName.Location = new System.Drawing.Point(97, 79);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(155, 22);
            this.txtName.TabIndex = 2;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(2, 317);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(89, 13);
            this.label14.TabIndex = 60;
            this.label14.Text = "No of individual";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(2, 289);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(61, 13);
            this.label13.TabIndex = 59;
            this.label13.Text = "Vehicle No";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(2, 261);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(83, 13);
            this.label12.TabIndex = 58;
            this.label12.Text = "Visitor Pass No";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(2, 236);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(62, 13);
            this.label10.TabIndex = 56;
            this.label10.Text = "Valid Upto";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(2, 212);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(43, 13);
            this.label8.TabIndex = 55;
            this.label8.Text = "Date In";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(2, 184);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(71, 13);
            this.label7.TabIndex = 54;
            this.label7.Text = "Days__(ddd)";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(2, 158);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(74, 13);
            this.label6.TabIndex = 53;
            this.label6.Text = "Proceding To";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(2, 132);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(68, 13);
            this.label5.TabIndex = 52;
            this.label5.Text = "Department";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(2, 106);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(39, 13);
            this.label4.TabIndex = 51;
            this.label4.Text = "Father";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(2, 81);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(37, 13);
            this.label3.TabIndex = 50;
            this.label3.Text = "Name";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(2, 54);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(32, 13);
            this.label2.TabIndex = 49;
            this.label2.Text = "CNIC";
            // 
            // btnCapture
            // 
            this.btnCapture.Location = new System.Drawing.Point(6, 168);
            this.btnCapture.Name = "btnCapture";
            this.btnCapture.Size = new System.Drawing.Size(170, 29);
            this.btnCapture.TabIndex = 46;
            this.btnCapture.Text = "Capture";
            this.btnCapture.UseVisualStyleBackColor = true;
            this.btnCapture.Click += new System.EventHandler(this.btnCapture_Click);
            // 
            // bntReset
            // 
            this.bntReset.Location = new System.Drawing.Point(94, 120);
            this.bntReset.Name = "bntReset";
            this.bntReset.Size = new System.Drawing.Size(77, 23);
            this.bntReset.TabIndex = 44;
            this.bntReset.Text = "Reset";
            this.bntReset.UseVisualStyleBackColor = true;
            this.bntReset.Click += new System.EventHandler(this.bntReset_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(9, 120);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(75, 24);
            this.btnSearch.TabIndex = 43;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnUpload
            // 
            this.btnUpload.Location = new System.Drawing.Point(8, 169);
            this.btnUpload.Name = "btnUpload";
            this.btnUpload.Size = new System.Drawing.Size(170, 31);
            this.btnUpload.TabIndex = 42;
            this.btnUpload.Text = "Upload Image";
            this.btnUpload.UseVisualStyleBackColor = true;
            this.btnUpload.Click += new System.EventHandler(this.btnUpload_Click);
            // 
            // gbImageCam
            // 
            this.gbImageCam.Controls.Add(this.pbImageCam);
            this.gbImageCam.Controls.Add(this.btnCapture);
            this.gbImageCam.Location = new System.Drawing.Point(12, 162);
            this.gbImageCam.Name = "gbImageCam";
            this.gbImageCam.Size = new System.Drawing.Size(184, 207);
            this.gbImageCam.TabIndex = 1;
            this.gbImageCam.TabStop = false;
            this.gbImageCam.Text = "Image through cam";
            // 
            // gbImageUpload
            // 
            this.gbImageUpload.Controls.Add(this.pbImageUpload);
            this.gbImageUpload.Controls.Add(this.btnUpload);
            this.gbImageUpload.Location = new System.Drawing.Point(12, 375);
            this.gbImageUpload.Name = "gbImageUpload";
            this.gbImageUpload.Size = new System.Drawing.Size(184, 208);
            this.gbImageUpload.TabIndex = 47;
            this.gbImageUpload.TabStop = false;
            this.gbImageUpload.Text = "Upload Image";
            // 
            // gbSearch
            // 
            this.gbSearch.Controls.Add(this.label16);
            this.gbSearch.Controls.Add(this.txtFatherSearch);
            this.gbSearch.Controls.Add(this.txtNameSearch);
            this.gbSearch.Controls.Add(this.label15);
            this.gbSearch.Controls.Add(this.label1);
            this.gbSearch.Controls.Add(this.btnSearch);
            this.gbSearch.Controls.Add(this.bntReset);
            this.gbSearch.Controls.Add(this.txtCNICSearch);
            this.gbSearch.Location = new System.Drawing.Point(12, 13);
            this.gbSearch.Name = "gbSearch";
            this.gbSearch.Size = new System.Drawing.Size(184, 151);
            this.gbSearch.TabIndex = 48;
            this.gbSearch.TabStop = false;
            this.gbSearch.Text = "Search by CNIC";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(6, 74);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(39, 13);
            this.label16.TabIndex = 65;
            this.label16.Text = "Father";
            // 
            // txtFatherSearch
            // 
            this.txtFatherSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFatherSearch.Location = new System.Drawing.Point(57, 72);
            this.txtFatherSearch.Name = "txtFatherSearch";
            this.txtFatherSearch.Size = new System.Drawing.Size(119, 22);
            this.txtFatherSearch.TabIndex = 64;
            // 
            // txtNameSearch
            // 
            this.txtNameSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNameSearch.Location = new System.Drawing.Point(57, 46);
            this.txtNameSearch.Name = "txtNameSearch";
            this.txtNameSearch.Size = new System.Drawing.Size(119, 22);
            this.txtNameSearch.TabIndex = 63;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(6, 48);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(37, 13);
            this.label15.TabIndex = 51;
            this.label15.Text = "Name";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(32, 13);
            this.label1.TabIndex = 50;
            this.label1.Text = "CNIC";
            // 
            // txtCNICSearch
            // 
            this.txtCNICSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCNICSearch.Location = new System.Drawing.Point(57, 19);
            this.txtCNICSearch.Name = "txtCNICSearch";
            this.txtCNICSearch.Size = new System.Drawing.Size(119, 22);
            this.txtCNICSearch.TabIndex = 0;
            this.txtCNICSearch.TextChanged += new System.EventHandler(this.txtCNICSearch_TextChanged);
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Location = new System.Drawing.Point(3, 9);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(466, 582);
            this.panel1.TabIndex = 49;
            // 
            // pbImageUpload
            // 
            this.pbImageUpload.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbImageUpload.Location = new System.Drawing.Point(8, 15);
            this.pbImageUpload.Name = "pbImageUpload";
            this.pbImageUpload.Size = new System.Drawing.Size(170, 148);
            this.pbImageUpload.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbImageUpload.TabIndex = 27;
            this.pbImageUpload.TabStop = false;
            // 
            // pbImageCam
            // 
            this.pbImageCam.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbImageCam.Location = new System.Drawing.Point(6, 15);
            this.pbImageCam.Name = "pbImageCam";
            this.pbImageCam.Size = new System.Drawing.Size(170, 149);
            this.pbImageCam.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbImageCam.TabIndex = 27;
            this.pbImageCam.TabStop = false;
            this.pbImageCam.Click += new System.EventHandler(this.pbImageCam_Click);
            // 
            // RahdariNew
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(847, 608);
            this.Controls.Add(this.gbSearch);
            this.Controls.Add(this.gbImageUpload);
            this.Controls.Add(this.gbImageCam);
            this.Controls.Add(this.gbInfo);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MaximizeBox = false;
            this.Name = "RahdariNew";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Rahdari IN/ OUT Window";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.RahdariNew_FormClosing);
            this.Load += new System.EventHandler(this.RahdariNew_Load);
            this.gbInfo.ResumeLayout(false);
            this.gbInfo.PerformLayout();
            this.pnlButtons.ResumeLayout(false);
            this.gbImageCam.ResumeLayout(false);
            this.gbImageUpload.ResumeLayout(false);
            this.gbSearch.ResumeLayout(false);
            this.gbSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbImageUpload)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbImageCam)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbInfo;
        private System.Windows.Forms.Button btnCapture;
        private System.Windows.Forms.Button bntReset;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnUpload;
        private System.Windows.Forms.PictureBox pbImageCam;
        private System.Windows.Forms.GroupBox gbImageCam;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button btnRahdariOUT;
        private System.Windows.Forms.Button btnRahdarIN;
        private System.Windows.Forms.DateTimePicker dtpValidUpto;
        private System.Windows.Forms.DateTimePicker dtpDateIn;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.TextBox txtRemarks;
        private System.Windows.Forms.TextBox txtNoOfIndividual;
        private System.Windows.Forms.TextBox txtVehicleNo;
        private System.Windows.Forms.TextBox txtVisitorPassNo;
        private System.Windows.Forms.TextBox txtProcedingTo;
        private System.Windows.Forms.TextBox txtDepartment;
        private System.Windows.Forms.TextBox txtFather;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Panel pnlButtons;
        private System.Windows.Forms.GroupBox gbImageUpload;
        private System.Windows.Forms.PictureBox pbImageUpload;
        private System.Windows.Forms.GroupBox gbSearch;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox txtFatherSearch;
        private System.Windows.Forms.TextBox txtNameSearch;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtCNICSearch;
        private System.Windows.Forms.MaskedTextBox txtDays;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.DateTimePicker dtpExitDate;
        private System.Windows.Forms.ComboBox cbRahdarInOut;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.MaskedTextBox txtCNIC;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Panel panel1;
    }
}