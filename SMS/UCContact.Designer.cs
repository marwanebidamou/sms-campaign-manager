namespace SMS
{
    partial class UCContact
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.header = new System.Windows.Forms.Panel();
            this.txtNum = new ns1.BunifuMaterialTextbox();
            this.lblnum = new ns1.BunifuCustomLabel();
            this.position = new ns1.BunifuCustomLabel();
            this.btnLast = new ns1.BunifuImageButton();
            this.btnFirst = new ns1.BunifuImageButton();
            this.btnVideForm = new ns1.BunifuImageButton();
            this.btnPrevious = new ns1.BunifuImageButton();
            this.btnNext = new ns1.BunifuImageButton();
            this.dtpDateNaiss = new ns1.BunifuDatepicker();
            this.bunifuCustomLabel7 = new ns1.BunifuCustomLabel();
            this.txtPays = new ns1.BunifuMaterialTextbox();
            this.bunifuCustomLabel8 = new ns1.BunifuCustomLabel();
            this.txtVille = new ns1.BunifuMaterialTextbox();
            this.bunifuCustomLabel5 = new ns1.BunifuCustomLabel();
            this.txtAdresse = new ns1.BunifuMaterialTextbox();
            this.bunifuCustomLabel6 = new ns1.BunifuCustomLabel();
            this.txtEmail = new ns1.BunifuMaterialTextbox();
            this.bunifuCustomLabel3 = new ns1.BunifuCustomLabel();
            this.txtTel = new ns1.BunifuMaterialTextbox();
            this.bunifuCustomLabel4 = new ns1.BunifuCustomLabel();
            this.txtPrenom = new ns1.BunifuMaterialTextbox();
            this.bunifuCustomLabel2 = new ns1.BunifuCustomLabel();
            this.txtNom = new ns1.BunifuMaterialTextbox();
            this.bunifuCustomLabel1 = new ns1.BunifuCustomLabel();
            this.mid = new System.Windows.Forms.Panel();
            this.btnExportExcel = new ns1.BunifuTileButton();
            this.btnSearch = new ns1.BunifuTileButton();
            this.btnDelete = new ns1.BunifuTileButton();
            this.btnUpdate = new ns1.BunifuTileButton();
            this.btnAdd = new ns1.BunifuTileButton();
            this.dgvContact = new ns1.BunifuCustomDataGrid();
            this.header.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnLast)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnFirst)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnVideForm)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnPrevious)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnNext)).BeginInit();
            this.mid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvContact)).BeginInit();
            this.SuspendLayout();
            // 
            // header
            // 
            this.header.Controls.Add(this.txtNum);
            this.header.Controls.Add(this.lblnum);
            this.header.Controls.Add(this.position);
            this.header.Controls.Add(this.btnLast);
            this.header.Controls.Add(this.btnFirst);
            this.header.Controls.Add(this.btnVideForm);
            this.header.Controls.Add(this.btnPrevious);
            this.header.Controls.Add(this.btnNext);
            this.header.Controls.Add(this.dtpDateNaiss);
            this.header.Controls.Add(this.bunifuCustomLabel7);
            this.header.Controls.Add(this.txtPays);
            this.header.Controls.Add(this.bunifuCustomLabel8);
            this.header.Controls.Add(this.txtVille);
            this.header.Controls.Add(this.bunifuCustomLabel5);
            this.header.Controls.Add(this.txtAdresse);
            this.header.Controls.Add(this.bunifuCustomLabel6);
            this.header.Controls.Add(this.txtEmail);
            this.header.Controls.Add(this.bunifuCustomLabel3);
            this.header.Controls.Add(this.txtTel);
            this.header.Controls.Add(this.bunifuCustomLabel4);
            this.header.Controls.Add(this.txtPrenom);
            this.header.Controls.Add(this.bunifuCustomLabel2);
            this.header.Controls.Add(this.txtNom);
            this.header.Controls.Add(this.bunifuCustomLabel1);
            this.header.Location = new System.Drawing.Point(0, 3);
            this.header.Name = "header";
            this.header.Size = new System.Drawing.Size(911, 163);
            this.header.TabIndex = 0;
            this.header.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // txtNum
            // 
            this.txtNum.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtNum.Enabled = false;
            this.txtNum.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNum.ForeColor = System.Drawing.Color.LightGray;
            this.txtNum.HintForeColor = System.Drawing.Color.Empty;
            this.txtNum.HintText = "";
            this.txtNum.isPassword = false;
            this.txtNum.LineFocusedColor = System.Drawing.Color.Blue;
            this.txtNum.LineIdleColor = System.Drawing.Color.Transparent;
            this.txtNum.LineMouseHoverColor = System.Drawing.Color.Blue;
            this.txtNum.LineThickness = 3;
            this.txtNum.Location = new System.Drawing.Point(440, -1);
            this.txtNum.Margin = new System.Windows.Forms.Padding(4);
            this.txtNum.Name = "txtNum";
            this.txtNum.Size = new System.Drawing.Size(38, 25);
            this.txtNum.TabIndex = 26;
            this.txtNum.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtNum.OnValueChanged += new System.EventHandler(this.txtNum_OnValueChanged);
            // 
            // lblnum
            // 
            this.lblnum.AutoSize = true;
            this.lblnum.Enabled = false;
            this.lblnum.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblnum.ForeColor = System.Drawing.Color.LightGray;
            this.lblnum.Location = new System.Drawing.Point(394, 7);
            this.lblnum.Name = "lblnum";
            this.lblnum.Size = new System.Drawing.Size(39, 17);
            this.lblnum.TabIndex = 25;
            this.lblnum.Text = "Num";
            // 
            // position
            // 
            this.position.AutoSize = true;
            this.position.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.position.ForeColor = System.Drawing.Color.LightGray;
            this.position.Location = new System.Drawing.Point(418, 82);
            this.position.Name = "position";
            this.position.Size = new System.Drawing.Size(35, 21);
            this.position.TabIndex = 24;
            this.position.Text = "0/0";
            this.position.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // btnLast
            // 
            this.btnLast.BackColor = System.Drawing.Color.Transparent;
            this.btnLast.Image = global::SMS.Properties.Resources.Circled_Chevron_last_50px;
            this.btnLast.ImageActive = null;
            this.btnLast.Location = new System.Drawing.Point(513, 73);
            this.btnLast.Name = "btnLast";
            this.btnLast.Size = new System.Drawing.Size(42, 34);
            this.btnLast.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnLast.TabIndex = 21;
            this.btnLast.TabStop = false;
            this.btnLast.Zoom = 10;
            this.btnLast.Click += new System.EventHandler(this.btnLast_Click);
            // 
            // btnFirst
            // 
            this.btnFirst.BackColor = System.Drawing.Color.Transparent;
            this.btnFirst.Image = global::SMS.Properties.Resources.Circled_Chevron_first_50px;
            this.btnFirst.ImageActive = null;
            this.btnFirst.Location = new System.Drawing.Point(323, 73);
            this.btnFirst.Name = "btnFirst";
            this.btnFirst.Size = new System.Drawing.Size(42, 34);
            this.btnFirst.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnFirst.TabIndex = 20;
            this.btnFirst.TabStop = false;
            this.btnFirst.Zoom = 10;
            this.btnFirst.Click += new System.EventHandler(this.btnFirst_Click);
            // 
            // btnVideForm
            // 
            this.btnVideForm.BackColor = System.Drawing.Color.Transparent;
            this.btnVideForm.Image = global::SMS.Properties.Resources.Add_File_48px;
            this.btnVideForm.ImageActive = null;
            this.btnVideForm.Location = new System.Drawing.Point(407, 24);
            this.btnVideForm.Name = "btnVideForm";
            this.btnVideForm.Size = new System.Drawing.Size(55, 59);
            this.btnVideForm.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnVideForm.TabIndex = 19;
            this.btnVideForm.TabStop = false;
            this.btnVideForm.Zoom = 10;
            this.btnVideForm.Click += new System.EventHandler(this.btnVideForm_Click);
            // 
            // btnPrevious
            // 
            this.btnPrevious.BackColor = System.Drawing.Color.Transparent;
            this.btnPrevious.Image = global::SMS.Properties.Resources.Circled_Chevron_Left_50px;
            this.btnPrevious.ImageActive = null;
            this.btnPrevious.Location = new System.Drawing.Point(323, 33);
            this.btnPrevious.Name = "btnPrevious";
            this.btnPrevious.Size = new System.Drawing.Size(42, 34);
            this.btnPrevious.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnPrevious.TabIndex = 18;
            this.btnPrevious.TabStop = false;
            this.btnPrevious.Zoom = 10;
            this.btnPrevious.Click += new System.EventHandler(this.btnPrevious_Click);
            // 
            // btnNext
            // 
            this.btnNext.BackColor = System.Drawing.Color.Transparent;
            this.btnNext.Image = global::SMS.Properties.Resources.Circled_Chevron_Right_50px;
            this.btnNext.ImageActive = null;
            this.btnNext.Location = new System.Drawing.Point(513, 33);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(42, 34);
            this.btnNext.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnNext.TabIndex = 17;
            this.btnNext.TabStop = false;
            this.btnNext.Zoom = 10;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // dtpDateNaiss
            // 
            this.dtpDateNaiss.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.dtpDateNaiss.BorderRadius = 10;
            this.dtpDateNaiss.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDateNaiss.ForeColor = System.Drawing.Color.White;
            this.dtpDateNaiss.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDateNaiss.FormatCustom = null;
            this.dtpDateNaiss.Location = new System.Drawing.Point(672, 116);
            this.dtpDateNaiss.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.dtpDateNaiss.Name = "dtpDateNaiss";
            this.dtpDateNaiss.Size = new System.Drawing.Size(202, 30);
            this.dtpDateNaiss.TabIndex = 15;
            this.dtpDateNaiss.Value = new System.DateTime(2016, 11, 23, 3, 28, 2, 799);
            // 
            // bunifuCustomLabel7
            // 
            this.bunifuCustomLabel7.AutoSize = true;
            this.bunifuCustomLabel7.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel7.ForeColor = System.Drawing.Color.LightGray;
            this.bunifuCustomLabel7.Location = new System.Drawing.Point(571, 125);
            this.bunifuCustomLabel7.Name = "bunifuCustomLabel7";
            this.bunifuCustomLabel7.Size = new System.Drawing.Size(94, 21);
            this.bunifuCustomLabel7.TabIndex = 14;
            this.bunifuCustomLabel7.Text = "Date naiss.";
            // 
            // txtPays
            // 
            this.txtPays.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPays.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPays.ForeColor = System.Drawing.Color.LightGray;
            this.txtPays.HintForeColor = System.Drawing.Color.Empty;
            this.txtPays.HintText = "";
            this.txtPays.isPassword = false;
            this.txtPays.LineFocusedColor = System.Drawing.Color.Blue;
            this.txtPays.LineIdleColor = System.Drawing.Color.Gray;
            this.txtPays.LineMouseHoverColor = System.Drawing.Color.Blue;
            this.txtPays.LineThickness = 4;
            this.txtPays.Location = new System.Drawing.Point(672, 78);
            this.txtPays.Margin = new System.Windows.Forms.Padding(4);
            this.txtPays.Name = "txtPays";
            this.txtPays.Size = new System.Drawing.Size(202, 30);
            this.txtPays.TabIndex = 13;
            this.txtPays.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // bunifuCustomLabel8
            // 
            this.bunifuCustomLabel8.AutoSize = true;
            this.bunifuCustomLabel8.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel8.ForeColor = System.Drawing.Color.LightGray;
            this.bunifuCustomLabel8.Location = new System.Drawing.Point(621, 90);
            this.bunifuCustomLabel8.Name = "bunifuCustomLabel8";
            this.bunifuCustomLabel8.Size = new System.Drawing.Size(44, 21);
            this.bunifuCustomLabel8.TabIndex = 12;
            this.bunifuCustomLabel8.Text = "Pays";
            // 
            // txtVille
            // 
            this.txtVille.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtVille.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtVille.ForeColor = System.Drawing.Color.LightGray;
            this.txtVille.HintForeColor = System.Drawing.Color.Empty;
            this.txtVille.HintText = "";
            this.txtVille.isPassword = false;
            this.txtVille.LineFocusedColor = System.Drawing.Color.Blue;
            this.txtVille.LineIdleColor = System.Drawing.Color.Gray;
            this.txtVille.LineMouseHoverColor = System.Drawing.Color.Blue;
            this.txtVille.LineThickness = 4;
            this.txtVille.Location = new System.Drawing.Point(672, 40);
            this.txtVille.Margin = new System.Windows.Forms.Padding(4);
            this.txtVille.Name = "txtVille";
            this.txtVille.Size = new System.Drawing.Size(202, 30);
            this.txtVille.TabIndex = 11;
            this.txtVille.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // bunifuCustomLabel5
            // 
            this.bunifuCustomLabel5.AutoSize = true;
            this.bunifuCustomLabel5.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel5.ForeColor = System.Drawing.Color.LightGray;
            this.bunifuCustomLabel5.Location = new System.Drawing.Point(626, 50);
            this.bunifuCustomLabel5.Name = "bunifuCustomLabel5";
            this.bunifuCustomLabel5.Size = new System.Drawing.Size(40, 21);
            this.bunifuCustomLabel5.TabIndex = 10;
            this.bunifuCustomLabel5.Text = "Ville";
            // 
            // txtAdresse
            // 
            this.txtAdresse.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtAdresse.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAdresse.ForeColor = System.Drawing.Color.LightGray;
            this.txtAdresse.HintForeColor = System.Drawing.Color.Empty;
            this.txtAdresse.HintText = "";
            this.txtAdresse.isPassword = false;
            this.txtAdresse.LineFocusedColor = System.Drawing.Color.Blue;
            this.txtAdresse.LineIdleColor = System.Drawing.Color.Gray;
            this.txtAdresse.LineMouseHoverColor = System.Drawing.Color.Blue;
            this.txtAdresse.LineThickness = 4;
            this.txtAdresse.Location = new System.Drawing.Point(672, 2);
            this.txtAdresse.Margin = new System.Windows.Forms.Padding(4);
            this.txtAdresse.Name = "txtAdresse";
            this.txtAdresse.Size = new System.Drawing.Size(202, 30);
            this.txtAdresse.TabIndex = 9;
            this.txtAdresse.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // bunifuCustomLabel6
            // 
            this.bunifuCustomLabel6.AutoSize = true;
            this.bunifuCustomLabel6.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel6.ForeColor = System.Drawing.Color.LightGray;
            this.bunifuCustomLabel6.Location = new System.Drawing.Point(595, 12);
            this.bunifuCustomLabel6.Name = "bunifuCustomLabel6";
            this.bunifuCustomLabel6.Size = new System.Drawing.Size(71, 21);
            this.bunifuCustomLabel6.TabIndex = 8;
            this.bunifuCustomLabel6.Text = "Adresse";
            // 
            // txtEmail
            // 
            this.txtEmail.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtEmail.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEmail.ForeColor = System.Drawing.Color.LightGray;
            this.txtEmail.HintForeColor = System.Drawing.Color.Empty;
            this.txtEmail.HintText = "";
            this.txtEmail.isPassword = false;
            this.txtEmail.LineFocusedColor = System.Drawing.Color.Blue;
            this.txtEmail.LineIdleColor = System.Drawing.Color.Gray;
            this.txtEmail.LineMouseHoverColor = System.Drawing.Color.Blue;
            this.txtEmail.LineThickness = 4;
            this.txtEmail.Location = new System.Drawing.Point(82, 116);
            this.txtEmail.Margin = new System.Windows.Forms.Padding(4);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(202, 30);
            this.txtEmail.TabIndex = 7;
            this.txtEmail.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // bunifuCustomLabel3
            // 
            this.bunifuCustomLabel3.AutoSize = true;
            this.bunifuCustomLabel3.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel3.ForeColor = System.Drawing.Color.LightGray;
            this.bunifuCustomLabel3.Location = new System.Drawing.Point(19, 128);
            this.bunifuCustomLabel3.Name = "bunifuCustomLabel3";
            this.bunifuCustomLabel3.Size = new System.Drawing.Size(56, 21);
            this.bunifuCustomLabel3.TabIndex = 6;
            this.bunifuCustomLabel3.Text = "E-mail";
            // 
            // txtTel
            // 
            this.txtTel.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtTel.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTel.ForeColor = System.Drawing.Color.LightGray;
            this.txtTel.HintForeColor = System.Drawing.Color.Empty;
            this.txtTel.HintText = "";
            this.txtTel.isPassword = false;
            this.txtTel.LineFocusedColor = System.Drawing.Color.Blue;
            this.txtTel.LineIdleColor = System.Drawing.Color.Gray;
            this.txtTel.LineMouseHoverColor = System.Drawing.Color.Blue;
            this.txtTel.LineThickness = 4;
            this.txtTel.Location = new System.Drawing.Point(82, 78);
            this.txtTel.Margin = new System.Windows.Forms.Padding(4);
            this.txtTel.Name = "txtTel";
            this.txtTel.Size = new System.Drawing.Size(202, 30);
            this.txtTel.TabIndex = 5;
            this.txtTel.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // bunifuCustomLabel4
            // 
            this.bunifuCustomLabel4.AutoSize = true;
            this.bunifuCustomLabel4.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel4.ForeColor = System.Drawing.Color.LightGray;
            this.bunifuCustomLabel4.Location = new System.Drawing.Point(44, 90);
            this.bunifuCustomLabel4.Name = "bunifuCustomLabel4";
            this.bunifuCustomLabel4.Size = new System.Drawing.Size(31, 21);
            this.bunifuCustomLabel4.TabIndex = 4;
            this.bunifuCustomLabel4.Text = "Tél";
            // 
            // txtPrenom
            // 
            this.txtPrenom.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPrenom.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPrenom.ForeColor = System.Drawing.Color.LightGray;
            this.txtPrenom.HintForeColor = System.Drawing.Color.Empty;
            this.txtPrenom.HintText = "";
            this.txtPrenom.isPassword = false;
            this.txtPrenom.LineFocusedColor = System.Drawing.Color.Blue;
            this.txtPrenom.LineIdleColor = System.Drawing.Color.Gray;
            this.txtPrenom.LineMouseHoverColor = System.Drawing.Color.Blue;
            this.txtPrenom.LineThickness = 4;
            this.txtPrenom.Location = new System.Drawing.Point(82, 40);
            this.txtPrenom.Margin = new System.Windows.Forms.Padding(4);
            this.txtPrenom.Name = "txtPrenom";
            this.txtPrenom.Size = new System.Drawing.Size(202, 30);
            this.txtPrenom.TabIndex = 3;
            this.txtPrenom.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // bunifuCustomLabel2
            // 
            this.bunifuCustomLabel2.AutoSize = true;
            this.bunifuCustomLabel2.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel2.ForeColor = System.Drawing.Color.LightGray;
            this.bunifuCustomLabel2.Location = new System.Drawing.Point(6, 52);
            this.bunifuCustomLabel2.Name = "bunifuCustomLabel2";
            this.bunifuCustomLabel2.Size = new System.Drawing.Size(69, 21);
            this.bunifuCustomLabel2.TabIndex = 2;
            this.bunifuCustomLabel2.Text = "Prénom";
            // 
            // txtNom
            // 
            this.txtNom.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtNom.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNom.ForeColor = System.Drawing.Color.LightGray;
            this.txtNom.HintForeColor = System.Drawing.Color.Empty;
            this.txtNom.HintText = "";
            this.txtNom.isPassword = false;
            this.txtNom.LineFocusedColor = System.Drawing.Color.Blue;
            this.txtNom.LineIdleColor = System.Drawing.Color.Gray;
            this.txtNom.LineMouseHoverColor = System.Drawing.Color.Blue;
            this.txtNom.LineThickness = 4;
            this.txtNom.Location = new System.Drawing.Point(82, 2);
            this.txtNom.Margin = new System.Windows.Forms.Padding(4);
            this.txtNom.Name = "txtNom";
            this.txtNom.Size = new System.Drawing.Size(202, 30);
            this.txtNom.TabIndex = 1;
            this.txtNom.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // bunifuCustomLabel1
            // 
            this.bunifuCustomLabel1.AutoSize = true;
            this.bunifuCustomLabel1.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel1.ForeColor = System.Drawing.Color.LightGray;
            this.bunifuCustomLabel1.Location = new System.Drawing.Point(28, 14);
            this.bunifuCustomLabel1.Name = "bunifuCustomLabel1";
            this.bunifuCustomLabel1.Size = new System.Drawing.Size(47, 21);
            this.bunifuCustomLabel1.TabIndex = 0;
            this.bunifuCustomLabel1.Text = "Nom";
            // 
            // mid
            // 
            this.mid.Controls.Add(this.btnExportExcel);
            this.mid.Controls.Add(this.btnSearch);
            this.mid.Controls.Add(this.btnDelete);
            this.mid.Controls.Add(this.btnUpdate);
            this.mid.Controls.Add(this.btnAdd);
            this.mid.Location = new System.Drawing.Point(0, 170);
            this.mid.Name = "mid";
            this.mid.Size = new System.Drawing.Size(883, 80);
            this.mid.TabIndex = 17;
            this.mid.Paint += new System.Windows.Forms.PaintEventHandler(this.mid_Paint);
            // 
            // btnExportExcel
            // 
            this.btnExportExcel.BackColor = System.Drawing.Color.DimGray;
            this.btnExportExcel.color = System.Drawing.Color.DimGray;
            this.btnExportExcel.colorActive = System.Drawing.Color.DarkGray;
            this.btnExportExcel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExportExcel.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExportExcel.ForeColor = System.Drawing.Color.White;
            this.btnExportExcel.Image = global::SMS.Properties.Resources.Microsoft_Excel_64px;
            this.btnExportExcel.ImagePosition = 4;
            this.btnExportExcel.ImageZoom = 50;
            this.btnExportExcel.LabelPosition = 34;
            this.btnExportExcel.LabelText = "Export tous à EXCEL";
            this.btnExportExcel.Location = new System.Drawing.Point(720, 0);
            this.btnExportExcel.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnExportExcel.Name = "btnExportExcel";
            this.btnExportExcel.Size = new System.Drawing.Size(79, 75);
            this.btnExportExcel.TabIndex = 4;
            this.btnExportExcel.Click += new System.EventHandler(this.btnExportExcel_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.DimGray;
            this.btnSearch.color = System.Drawing.Color.DimGray;
            this.btnSearch.colorActive = System.Drawing.Color.DarkGray;
            this.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearch.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Image = global::SMS.Properties.Resources.Find_User_Male_96px;
            this.btnSearch.ImagePosition = 14;
            this.btnSearch.ImageZoom = 50;
            this.btnSearch.LabelPosition = 25;
            this.btnSearch.LabelText = "Rechercher";
            this.btnSearch.Location = new System.Drawing.Point(566, 2);
            this.btnSearch.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(79, 75);
            this.btnSearch.TabIndex = 3;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.DimGray;
            this.btnDelete.color = System.Drawing.Color.DimGray;
            this.btnDelete.colorActive = System.Drawing.Color.DarkGray;
            this.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDelete.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Image = global::SMS.Properties.Resources.Remove_User_Male_96px;
            this.btnDelete.ImagePosition = 14;
            this.btnDelete.ImageZoom = 50;
            this.btnDelete.LabelPosition = 25;
            this.btnDelete.LabelText = "Supprimer";
            this.btnDelete.Location = new System.Drawing.Point(408, 2);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(79, 75);
            this.btnDelete.TabIndex = 2;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.Color.DimGray;
            this.btnUpdate.color = System.Drawing.Color.DimGray;
            this.btnUpdate.colorActive = System.Drawing.Color.DarkGray;
            this.btnUpdate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpdate.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.ForeColor = System.Drawing.Color.White;
            this.btnUpdate.Image = global::SMS.Properties.Resources.Edit_User_Male_96px;
            this.btnUpdate.ImagePosition = 14;
            this.btnUpdate.ImageZoom = 50;
            this.btnUpdate.LabelPosition = 25;
            this.btnUpdate.LabelText = "Modifier";
            this.btnUpdate.Location = new System.Drawing.Point(250, 2);
            this.btnUpdate.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(79, 75);
            this.btnUpdate.TabIndex = 1;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.DimGray;
            this.btnAdd.color = System.Drawing.Color.DimGray;
            this.btnAdd.colorActive = System.Drawing.Color.DarkGray;
            this.btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdd.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Image = global::SMS.Properties.Resources.Add_User_Male_96px;
            this.btnAdd.ImagePosition = 14;
            this.btnAdd.ImageZoom = 50;
            this.btnAdd.LabelPosition = 25;
            this.btnAdd.LabelText = "Ajouter";
            this.btnAdd.Location = new System.Drawing.Point(92, 2);
            this.btnAdd.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(79, 75);
            this.btnAdd.TabIndex = 0;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // dgvContact
            // 
            this.dgvContact.AllowUserToAddRows = false;
            this.dgvContact.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgvContact.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvContact.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvContact.BackgroundColor = System.Drawing.Color.Gainsboro;
            this.dgvContact.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvContact.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvContact.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvContact.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvContact.DoubleBuffered = true;
            this.dgvContact.EnableHeadersVisualStyles = false;
            this.dgvContact.HeaderBgColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.dgvContact.HeaderForeColor = System.Drawing.SystemColors.Highlight;
            this.dgvContact.Location = new System.Drawing.Point(10, 256);
            this.dgvContact.MultiSelect = false;
            this.dgvContact.Name = "dgvContact";
            this.dgvContact.ReadOnly = true;
            this.dgvContact.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvContact.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvContact.Size = new System.Drawing.Size(864, 157);
            this.dgvContact.TabIndex = 18;
            this.dgvContact.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvContact_CellContentClick);
            // 
            // UCContact
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.Controls.Add(this.dgvContact);
            this.Controls.Add(this.mid);
            this.Controls.Add(this.header);
            this.Name = "UCContact";
            this.Size = new System.Drawing.Size(883, 428);
            this.Load += new System.EventHandler(this.UCContact_Load);
            this.header.ResumeLayout(false);
            this.header.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnLast)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnFirst)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnVideForm)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnPrevious)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnNext)).EndInit();
            this.mid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvContact)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private ns1.BunifuCustomLabel bunifuCustomLabel1;
        private ns1.BunifuMaterialTextbox txtNom;
        private ns1.BunifuMaterialTextbox txtEmail;
        private ns1.BunifuCustomLabel bunifuCustomLabel3;
        private ns1.BunifuMaterialTextbox txtTel;
        private ns1.BunifuCustomLabel bunifuCustomLabel4;
        private ns1.BunifuMaterialTextbox txtPrenom;
        private ns1.BunifuCustomLabel bunifuCustomLabel2;
        private ns1.BunifuDatepicker dtpDateNaiss;
        private ns1.BunifuCustomLabel bunifuCustomLabel7;
        private ns1.BunifuMaterialTextbox txtPays;
        private ns1.BunifuCustomLabel bunifuCustomLabel8;
        private ns1.BunifuMaterialTextbox txtVille;
        private ns1.BunifuCustomLabel bunifuCustomLabel5;
        private ns1.BunifuMaterialTextbox txtAdresse;
        private ns1.BunifuCustomLabel bunifuCustomLabel6;
        private System.Windows.Forms.Panel mid;
        private ns1.BunifuTileButton btnAdd;
        private ns1.BunifuTileButton btnDelete;
        private ns1.BunifuTileButton btnUpdate;
        private ns1.BunifuTileButton btnSearch;
        private ns1.BunifuImageButton btnNext;
        private ns1.BunifuImageButton btnPrevious;
        private ns1.BunifuImageButton btnVideForm;
        private ns1.BunifuImageButton btnFirst;
        private ns1.BunifuImageButton btnLast;
        private ns1.BunifuCustomDataGrid dgvContact;
        private ns1.BunifuCustomLabel position;
        private ns1.BunifuMaterialTextbox txtNum;
        private ns1.BunifuCustomLabel lblnum;
        public System.Windows.Forms.Panel header;
        private ns1.BunifuTileButton btnExportExcel;
    }
}
