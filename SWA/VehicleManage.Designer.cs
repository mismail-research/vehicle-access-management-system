namespace SWA
{
    partial class VehicleManage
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
            this.gbAddVeh = new System.Windows.Forms.GroupBox();
            this.btnDelete = new System.Windows.Forms.Button();
            this.txtCNIC = new System.Windows.Forms.MaskedTextBox();
            this.dtpEntry = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.cbVehType = new System.Windows.Forms.ComboBox();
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
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.btnReset = new System.Windows.Forms.Button();
            this.txtVehNoSearch = new System.Windows.Forms.TextBox();
            this.label18 = new System.Windows.Forms.Label();
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtDriverSearch = new System.Windows.Forms.TextBox();
            this.txtCNICSearch = new System.Windows.Forms.TextBox();
            this.label20 = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btnUpload = new System.Windows.Forms.Button();
            this.pbUpload = new System.Windows.Forms.PictureBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnCapture = new System.Windows.Forms.Button();
            this.pbCam = new System.Windows.Forms.PictureBox();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnEntry = new System.Windows.Forms.Button();
            this.groupBox6 = new System.Windows.Forms.GroupBox();
            this.btnClose = new System.Windows.Forms.Button();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.gbAddVeh.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbUpload)).BeginInit();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbCam)).BeginInit();
            this.groupBox5.SuspendLayout();
            this.groupBox6.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbAddVeh
            // 
            this.gbAddVeh.Controls.Add(this.btnDelete);
            this.gbAddVeh.Controls.Add(this.txtCNIC);
            this.gbAddVeh.Controls.Add(this.dtpEntry);
            this.gbAddVeh.Controls.Add(this.label1);
            this.gbAddVeh.Controls.Add(this.btnUpdate);
            this.gbAddVeh.Controls.Add(this.cbVehType);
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
            this.gbAddVeh.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbAddVeh.Location = new System.Drawing.Point(217, 0);
            this.gbAddVeh.Name = "gbAddVeh";
            this.gbAddVeh.Size = new System.Drawing.Size(263, 416);
            this.gbAddVeh.TabIndex = 1;
            this.gbAddVeh.TabStop = false;
            this.gbAddVeh.Text = "MANAGE VEHICLE DATA";
            // 
            // btnDelete
            // 
            this.btnDelete.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnDelete.Location = new System.Drawing.Point(134, 385);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(103, 23);
            this.btnDelete.TabIndex = 14;
            this.btnDelete.Text = "Delete record";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // txtCNIC
            // 
            this.txtCNIC.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCNIC.Location = new System.Drawing.Point(107, 103);
            this.txtCNIC.Mask = "00000-0000000-0";
            this.txtCNIC.Name = "txtCNIC";
            this.txtCNIC.Size = new System.Drawing.Size(130, 22);
            this.txtCNIC.TabIndex = 3;
            // 
            // dtpEntry
            // 
            this.dtpEntry.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpEntry.Location = new System.Drawing.Point(107, 312);
            this.dtpEntry.Name = "dtpEntry";
            this.dtpEntry.Size = new System.Drawing.Size(130, 22);
            this.dtpEntry.TabIndex = 11;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 316);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(59, 13);
            this.label1.TabIndex = 77;
            this.label1.Text = "Entry date";
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(9, 385);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(107, 23);
            this.btnUpdate.TabIndex = 13;
            this.btnUpdate.Text = "Update record";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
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
            this.cbVehType.Size = new System.Drawing.Size(130, 21);
            this.cbVehType.TabIndex = 1;
            // 
            // txtRemarks
            // 
            this.txtRemarks.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRemarks.Location = new System.Drawing.Point(107, 338);
            this.txtRemarks.Multiline = true;
            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.Size = new System.Drawing.Size(130, 41);
            this.txtRemarks.TabIndex = 12;
            // 
            // txtChildren
            // 
            this.txtChildren.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtChildren.Location = new System.Drawing.Point(107, 286);
            this.txtChildren.Name = "txtChildren";
            this.txtChildren.Size = new System.Drawing.Size(130, 22);
            this.txtChildren.TabIndex = 10;
            this.txtChildren.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtChildren_KeyPress);
            // 
            // txtFemale
            // 
            this.txtFemale.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFemale.Location = new System.Drawing.Point(107, 260);
            this.txtFemale.Name = "txtFemale";
            this.txtFemale.Size = new System.Drawing.Size(130, 22);
            this.txtFemale.TabIndex = 9;
            this.txtFemale.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtFemale_KeyPress);
            // 
            // txtMale
            // 
            this.txtMale.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMale.Location = new System.Drawing.Point(107, 234);
            this.txtMale.Name = "txtMale";
            this.txtMale.Size = new System.Drawing.Size(130, 22);
            this.txtMale.TabIndex = 8;
            this.txtMale.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtMale_KeyPress);
            // 
            // txtTo
            // 
            this.txtTo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTo.Location = new System.Drawing.Point(107, 208);
            this.txtTo.Name = "txtTo";
            this.txtTo.Size = new System.Drawing.Size(130, 22);
            this.txtTo.TabIndex = 7;
            // 
            // txtFrom
            // 
            this.txtFrom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFrom.Location = new System.Drawing.Point(107, 182);
            this.txtFrom.Name = "txtFrom";
            this.txtFrom.Size = new System.Drawing.Size(130, 22);
            this.txtFrom.TabIndex = 6;
            // 
            // txtFather
            // 
            this.txtFather.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFather.Location = new System.Drawing.Point(107, 156);
            this.txtFather.Name = "txtFather";
            this.txtFather.Size = new System.Drawing.Size(130, 22);
            this.txtFather.TabIndex = 5;
            // 
            // txtDriverName
            // 
            this.txtDriverName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDriverName.Location = new System.Drawing.Point(107, 130);
            this.txtDriverName.Name = "txtDriverName";
            this.txtDriverName.Size = new System.Drawing.Size(130, 22);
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
            this.txtColor.Size = new System.Drawing.Size(130, 22);
            this.txtColor.TabIndex = 2;
            // 
            // txtVehNo
            // 
            this.txtVehNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVehNo.Location = new System.Drawing.Point(107, 26);
            this.txtVehNo.Name = "txtVehNo";
            this.txtVehNo.Size = new System.Drawing.Size(130, 22);
            this.txtVehNo.TabIndex = 0;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(6, 351);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(50, 13);
            this.label14.TabIndex = 57;
            this.label14.Text = "Remarks";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(6, 289);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(51, 13);
            this.label12.TabIndex = 56;
            this.label12.Text = "Children";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(6, 263);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(43, 13);
            this.label11.TabIndex = 55;
            this.label11.Text = "Female";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(6, 237);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(32, 13);
            this.label10.TabIndex = 54;
            this.label10.Text = "Male";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(6, 211);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(19, 13);
            this.label9.TabIndex = 53;
            this.label9.Text = "To";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(6, 185);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(33, 13);
            this.label8.TabIndex = 52;
            this.label8.Text = "From";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(6, 159);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(40, 13);
            this.label7.TabIndex = 50;
            this.label7.Text = "Father";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(6, 133);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(69, 13);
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
            this.label4.Size = new System.Drawing.Size(35, 13);
            this.label4.TabIndex = 47;
            this.label4.Text = "Color";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 55);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(67, 13);
            this.label3.TabIndex = 46;
            this.label3.Text = "VehicleType";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 29);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(62, 13);
            this.label2.TabIndex = 45;
            this.label2.Text = "Vehicle No";
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.btnReset);
            this.groupBox4.Controls.Add(this.txtVehNoSearch);
            this.groupBox4.Controls.Add(this.label18);
            this.groupBox4.Controls.Add(this.btnSearch);
            this.groupBox4.Controls.Add(this.txtDriverSearch);
            this.groupBox4.Controls.Add(this.txtCNICSearch);
            this.groupBox4.Controls.Add(this.label20);
            this.groupBox4.Controls.Add(this.label21);
            this.groupBox4.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox4.Location = new System.Drawing.Point(6, 0);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(199, 125);
            this.groupBox4.TabIndex = 156;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Search DPs";
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(124, 95);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(70, 26);
            this.btnReset.TabIndex = 17;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // txtVehNoSearch
            // 
            this.txtVehNoSearch.Location = new System.Drawing.Point(81, 21);
            this.txtVehNoSearch.Name = "txtVehNoSearch";
            this.txtVehNoSearch.Size = new System.Drawing.Size(113, 22);
            this.txtVehNoSearch.TabIndex = 15;
            this.txtVehNoSearch.TextChanged += new System.EventHandler(this.txtVehNoSearch_TextChanged);
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(6, 23);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(62, 13);
            this.label18.TabIndex = 14;
            this.label18.Text = "Vehicle No";
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(6, 95);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(69, 25);
            this.btnSearch.TabIndex = 13;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // txtDriverSearch
            // 
            this.txtDriverSearch.Location = new System.Drawing.Point(81, 72);
            this.txtDriverSearch.Name = "txtDriverSearch";
            this.txtDriverSearch.Size = new System.Drawing.Size(113, 22);
            this.txtDriverSearch.TabIndex = 12;
            this.txtDriverSearch.TextChanged += new System.EventHandler(this.txtDriverSearch_TextChanged);
            // 
            // txtCNICSearch
            // 
            this.txtCNICSearch.Location = new System.Drawing.Point(81, 47);
            this.txtCNICSearch.Name = "txtCNICSearch";
            this.txtCNICSearch.Size = new System.Drawing.Size(113, 22);
            this.txtCNICSearch.TabIndex = 11;
            this.txtCNICSearch.TextChanged += new System.EventHandler(this.txtCNICSearch_TextChanged);
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Location = new System.Drawing.Point(3, 78);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(68, 13);
            this.label20.TabIndex = 10;
            this.label20.Text = "Driver name";
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Location = new System.Drawing.Point(6, 49);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(32, 13);
            this.label21.TabIndex = 9;
            this.label21.Text = "CNIC";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.groupBox3);
            this.groupBox1.Controls.Add(this.groupBox2);
            this.groupBox1.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(6, 130);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(199, 385);
            this.groupBox1.TabIndex = 157;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Image";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btnUpload);
            this.groupBox3.Controls.Add(this.pbUpload);
            this.groupBox3.Location = new System.Drawing.Point(9, 202);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(184, 172);
            this.groupBox3.TabIndex = 1;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Upload image";
            // 
            // btnUpload
            // 
            this.btnUpload.Location = new System.Drawing.Point(17, 143);
            this.btnUpload.Name = "btnUpload";
            this.btnUpload.Size = new System.Drawing.Size(149, 23);
            this.btnUpload.TabIndex = 77;
            this.btnUpload.Text = "Upload";
            this.btnUpload.UseVisualStyleBackColor = true;
            this.btnUpload.Click += new System.EventHandler(this.btnUpload_Click);
            // 
            // pbUpload
            // 
            this.pbUpload.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pbUpload.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbUpload.Location = new System.Drawing.Point(6, 15);
            this.pbUpload.Name = "pbUpload";
            this.pbUpload.Size = new System.Drawing.Size(172, 123);
            this.pbUpload.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbUpload.TabIndex = 76;
            this.pbUpload.TabStop = false;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnCapture);
            this.groupBox2.Controls.Add(this.pbCam);
            this.groupBox2.Location = new System.Drawing.Point(9, 24);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(184, 172);
            this.groupBox2.TabIndex = 0;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Image via cam";
            // 
            // btnCapture
            // 
            this.btnCapture.Location = new System.Drawing.Point(17, 143);
            this.btnCapture.Name = "btnCapture";
            this.btnCapture.Size = new System.Drawing.Size(149, 23);
            this.btnCapture.TabIndex = 70;
            this.btnCapture.Text = "Capture";
            this.btnCapture.UseVisualStyleBackColor = true;
            this.btnCapture.Click += new System.EventHandler(this.btnCapture_Click);
            // 
            // pbCam
            // 
            this.pbCam.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbCam.Location = new System.Drawing.Point(6, 16);
            this.pbCam.Name = "pbCam";
            this.pbCam.Size = new System.Drawing.Size(172, 121);
            this.pbCam.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbCam.TabIndex = 71;
            this.pbCam.TabStop = false;
            this.pbCam.Click += new System.EventHandler(this.pbCam_Click);
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.btnExit);
            this.groupBox5.Controls.Add(this.btnEntry);
            this.groupBox5.Location = new System.Drawing.Point(217, 423);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(263, 47);
            this.groupBox5.TabIndex = 158;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Entry/ Exit";
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(134, 13);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(123, 23);
            this.btnExit.TabIndex = 15;
            this.btnExit.Text = "Exit today";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnEntry
            // 
            this.btnEntry.Location = new System.Drawing.Point(6, 14);
            this.btnEntry.Name = "btnEntry";
            this.btnEntry.Size = new System.Drawing.Size(122, 23);
            this.btnEntry.TabIndex = 14;
            this.btnEntry.Text = "Entry today";
            this.btnEntry.UseVisualStyleBackColor = true;
            this.btnEntry.Click += new System.EventHandler(this.btnEntry_Click);
            // 
            // groupBox6
            // 
            this.groupBox6.Controls.Add(this.btnClose);
            this.groupBox6.Location = new System.Drawing.Point(217, 467);
            this.groupBox6.Name = "groupBox6";
            this.groupBox6.Size = new System.Drawing.Size(263, 48);
            this.groupBox6.TabIndex = 159;
            this.groupBox6.TabStop = false;
            this.groupBox6.Text = "Close form";
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Location = new System.Drawing.Point(64, 8);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(193, 34);
            this.btnClose.TabIndex = 15;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(153, 26);
            this.contextMenuStrip1.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.contextMenuStrip1_ItemClicked);
            // 
            // VehicleManage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(500, 524);
            this.Controls.Add(this.groupBox6);
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.gbAddVeh);
            this.MaximizeBox = false;
            this.Name = "VehicleManage";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Update/ Delete/ Entry/ Exit Vehicle Information";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.VehicleManage_FormClosing);
            this.Load += new System.EventHandler(this.VehicleManage_Load);
            this.gbAddVeh.ResumeLayout(false);
            this.gbAddVeh.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbUpload)).EndInit();
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbCam)).EndInit();
            this.groupBox5.ResumeLayout(false);
            this.groupBox6.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbAddVeh;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.MaskedTextBox txtCNIC;
        private System.Windows.Forms.DateTimePicker dtpEntry;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.ComboBox cbVehType;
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
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.TextBox txtVehNoSearch;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.TextBox txtDriverSearch;
        private System.Windows.Forms.TextBox txtCNICSearch;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button btnUpload;
        private System.Windows.Forms.PictureBox pbUpload;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnCapture;
        private System.Windows.Forms.PictureBox pbCam;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnEntry;
        private System.Windows.Forms.GroupBox groupBox6;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
    }
}