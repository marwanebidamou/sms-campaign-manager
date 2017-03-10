namespace SMS
{
    partial class UCSMS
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UCSMS));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.cmbCompagne = new System.Windows.Forms.ComboBox();
            this.switchCompagne = new ns1.BunifuiOSSwitch();
            this.bunifuCustomLabel4 = new ns1.BunifuCustomLabel();
            this.tcolor = new System.Windows.Forms.Label();
            this.txtMsg = new System.Windows.Forms.TextBox();
            this.txtObject = new System.Windows.Forms.TextBox();
            this.btnSend = new ns1.BunifuTileButton();
            this.btnSearch = new ns1.BunifuTileButton();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.cmbSegmentR = new System.Windows.Forms.ComboBox();
            this.switchSegment = new ns1.BunifuiOSSwitch();
            this.bunifuCustomLabel2 = new ns1.BunifuCustomLabel();
            this.bunifuCustomLabel9 = new ns1.BunifuCustomLabel();
            this.txtNomR = new ns1.BunifuMaterialTextbox();
            this.button1 = new System.Windows.Forms.Button();
            this.bunifuCustomLabel3 = new ns1.BunifuCustomLabel();
            this.bunifuCustomLabel1 = new ns1.BunifuCustomLabel();
            this.AddAll = new ns1.BunifuImageButton();
            this.deleteAll = new ns1.BunifuImageButton();
            this.DelectSel = new ns1.BunifuImageButton();
            this.AddSel = new ns1.BunifuImageButton();
            this.dgvContactSend = new ns1.BunifuCustomDataGrid();
            this.dgvContactSrc = new ns1.BunifuCustomDataGrid();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.AddAll)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.deleteAll)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DelectSel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.AddSel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvContactSend)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvContactSrc)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(883, 27);
            this.panel1.TabIndex = 0;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.cmbCompagne);
            this.panel3.Controls.Add(this.switchCompagne);
            this.panel3.Controls.Add(this.bunifuCustomLabel4);
            this.panel3.Controls.Add(this.tcolor);
            this.panel3.Controls.Add(this.txtMsg);
            this.panel3.Controls.Add(this.txtObject);
            this.panel3.Controls.Add(this.btnSend);
            this.panel3.Controls.Add(this.btnSearch);
            this.panel3.Controls.Add(this.pictureBox1);
            this.panel3.Controls.Add(this.pictureBox2);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(0, 27);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(883, 172);
            this.panel3.TabIndex = 2;
            this.panel3.Paint += new System.Windows.Forms.PaintEventHandler(this.panel3_Paint);
            // 
            // cmbCompagne
            // 
            this.cmbCompagne.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.cmbCompagne.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCompagne.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbCompagne.Font = new System.Drawing.Font("Century Gothic", 12F);
            this.cmbCompagne.ForeColor = System.Drawing.Color.DimGray;
            this.cmbCompagne.FormattingEnabled = true;
            this.cmbCompagne.Location = new System.Drawing.Point(13, 65);
            this.cmbCompagne.Margin = new System.Windows.Forms.Padding(4);
            this.cmbCompagne.Name = "cmbCompagne";
            this.cmbCompagne.Size = new System.Drawing.Size(151, 29);
            this.cmbCompagne.TabIndex = 48;
            // 
            // switchCompagne
            // 
            this.switchCompagne.BackColor = System.Drawing.Color.Transparent;
            this.switchCompagne.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("switchCompagne.BackgroundImage")));
            this.switchCompagne.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.switchCompagne.Cursor = System.Windows.Forms.Cursors.Hand;
            this.switchCompagne.Location = new System.Drawing.Point(164, 67);
            this.switchCompagne.Name = "switchCompagne";
            this.switchCompagne.OffColor = System.Drawing.Color.Gray;
            this.switchCompagne.OnColor = System.Drawing.SystemColors.Highlight;
            this.switchCompagne.Size = new System.Drawing.Size(43, 25);
            this.switchCompagne.TabIndex = 47;
            this.switchCompagne.Value = true;
            this.switchCompagne.OnValueChange += new System.EventHandler(this.switchCompagne_OnValueChange);
            // 
            // bunifuCustomLabel4
            // 
            this.bunifuCustomLabel4.AutoSize = true;
            this.bunifuCustomLabel4.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel4.ForeColor = System.Drawing.Color.LightGray;
            this.bunifuCustomLabel4.Location = new System.Drawing.Point(40, 40);
            this.bunifuCustomLabel4.Name = "bunifuCustomLabel4";
            this.bunifuCustomLabel4.Size = new System.Drawing.Size(101, 21);
            this.bunifuCustomLabel4.TabIndex = 46;
            this.bunifuCustomLabel4.Text = "Compagne";
            // 
            // tcolor
            // 
            this.tcolor.AutoSize = true;
            this.tcolor.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.tcolor.Location = new System.Drawing.Point(176, 78);
            this.tcolor.Name = "tcolor";
            this.tcolor.Size = new System.Drawing.Size(0, 13);
            this.tcolor.TabIndex = 42;
            // 
            // txtMsg
            // 
            this.txtMsg.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(174)))), ((int)(((byte)(174)))), ((int)(((byte)(174)))));
            this.txtMsg.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtMsg.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMsg.ForeColor = System.Drawing.Color.Gray;
            this.txtMsg.Location = new System.Drawing.Point(264, 45);
            this.txtMsg.Multiline = true;
            this.txtMsg.Name = "txtMsg";
            this.txtMsg.Size = new System.Drawing.Size(353, 101);
            this.txtMsg.TabIndex = 8;
            this.txtMsg.Text = "Texte SMS";
            // 
            // txtObject
            // 
            this.txtObject.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(174)))), ((int)(((byte)(174)))), ((int)(((byte)(174)))));
            this.txtObject.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtObject.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtObject.ForeColor = System.Drawing.Color.Gray;
            this.txtObject.Location = new System.Drawing.Point(265, 10);
            this.txtObject.Name = "txtObject";
            this.txtObject.Size = new System.Drawing.Size(353, 24);
            this.txtObject.TabIndex = 7;
            this.txtObject.Text = "Objet SMS";
            this.txtObject.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // btnSend
            // 
            this.btnSend.BackColor = System.Drawing.Color.DimGray;
            this.btnSend.color = System.Drawing.Color.DimGray;
            this.btnSend.colorActive = System.Drawing.Color.DarkGray;
            this.btnSend.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSend.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSend.ForeColor = System.Drawing.Color.White;
            this.btnSend.Image = global::SMS.Properties.Resources.Sent_48px_2;
            this.btnSend.ImagePosition = 14;
            this.btnSend.ImageZoom = 50;
            this.btnSend.LabelPosition = 25;
            this.btnSend.LabelText = "Envoyer";
            this.btnSend.Location = new System.Drawing.Point(720, 90);
            this.btnSend.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnSend.Name = "btnSend";
            this.btnSend.Size = new System.Drawing.Size(83, 75);
            this.btnSend.TabIndex = 5;
            this.btnSend.Click += new System.EventHandler(this.btnSend_Click);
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
            this.btnSearch.ImagePosition = 1;
            this.btnSearch.ImageZoom = 50;
            this.btnSearch.LabelPosition = 35;
            this.btnSearch.LabelText = "Rechercher Contact";
            this.btnSearch.Location = new System.Drawing.Point(720, 4);
            this.btnSearch.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(83, 75);
            this.btnSearch.TabIndex = 4;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::SMS.Properties.Resources.MsgBox;
            this.pictureBox1.Location = new System.Drawing.Point(248, 42);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(387, 129);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::SMS.Properties.Resources.objMsg;
            this.pictureBox2.Location = new System.Drawing.Point(248, 4);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(387, 35);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 1;
            this.pictureBox2.TabStop = false;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.cmbSegmentR);
            this.panel2.Controls.Add(this.switchSegment);
            this.panel2.Controls.Add(this.bunifuCustomLabel2);
            this.panel2.Controls.Add(this.bunifuCustomLabel9);
            this.panel2.Controls.Add(this.txtNomR);
            this.panel2.Controls.Add(this.button1);
            this.panel2.Controls.Add(this.bunifuCustomLabel3);
            this.panel2.Controls.Add(this.bunifuCustomLabel1);
            this.panel2.Controls.Add(this.AddAll);
            this.panel2.Controls.Add(this.deleteAll);
            this.panel2.Controls.Add(this.DelectSel);
            this.panel2.Controls.Add(this.AddSel);
            this.panel2.Controls.Add(this.dgvContactSend);
            this.panel2.Controls.Add(this.dgvContactSrc);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel2.Location = new System.Drawing.Point(0, 199);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(883, 229);
            this.panel2.TabIndex = 1;
            this.panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.panel2_Paint);
            // 
            // cmbSegmentR
            // 
            this.cmbSegmentR.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.cmbSegmentR.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSegmentR.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbSegmentR.Font = new System.Drawing.Font("Century Gothic", 12F);
            this.cmbSegmentR.ForeColor = System.Drawing.Color.DimGray;
            this.cmbSegmentR.FormattingEnabled = true;
            this.cmbSegmentR.Location = new System.Drawing.Point(623, 13);
            this.cmbSegmentR.Margin = new System.Windows.Forms.Padding(4);
            this.cmbSegmentR.Name = "cmbSegmentR";
            this.cmbSegmentR.Size = new System.Drawing.Size(184, 29);
            this.cmbSegmentR.TabIndex = 55;
            this.cmbSegmentR.SelectedIndexChanged += new System.EventHandler(this.cmbSegmentR_SelectedIndexChanged);
            // 
            // switchSegment
            // 
            this.switchSegment.BackColor = System.Drawing.Color.Transparent;
            this.switchSegment.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("switchSegment.BackgroundImage")));
            this.switchSegment.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.switchSegment.Cursor = System.Windows.Forms.Cursors.Hand;
            this.switchSegment.Location = new System.Drawing.Point(814, 16);
            this.switchSegment.Name = "switchSegment";
            this.switchSegment.OffColor = System.Drawing.Color.Gray;
            this.switchSegment.OnColor = System.Drawing.SystemColors.Highlight;
            this.switchSegment.Size = new System.Drawing.Size(43, 25);
            this.switchSegment.TabIndex = 54;
            this.switchSegment.Value = true;
            this.switchSegment.OnValueChange += new System.EventHandler(this.switchSegment_OnValueChange);
            // 
            // bunifuCustomLabel2
            // 
            this.bunifuCustomLabel2.AutoSize = true;
            this.bunifuCustomLabel2.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel2.ForeColor = System.Drawing.Color.LightGray;
            this.bunifuCustomLabel2.Location = new System.Drawing.Point(23, 18);
            this.bunifuCustomLabel2.Name = "bunifuCustomLabel2";
            this.bunifuCustomLabel2.Size = new System.Drawing.Size(218, 21);
            this.bunifuCustomLabel2.TabIndex = 52;
            this.bunifuCustomLabel2.Text = "Nom / Prenom / Tél / E-mail";
            // 
            // bunifuCustomLabel9
            // 
            this.bunifuCustomLabel9.AutoSize = true;
            this.bunifuCustomLabel9.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel9.ForeColor = System.Drawing.Color.LightGray;
            this.bunifuCustomLabel9.Location = new System.Drawing.Point(535, 17);
            this.bunifuCustomLabel9.Name = "bunifuCustomLabel9";
            this.bunifuCustomLabel9.Size = new System.Drawing.Size(81, 21);
            this.bunifuCustomLabel9.TabIndex = 51;
            this.bunifuCustomLabel9.Text = "Ségment";
            // 
            // txtNomR
            // 
            this.txtNomR.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtNomR.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.txtNomR.ForeColor = System.Drawing.Color.LightGray;
            this.txtNomR.isPassword = false;
            this.txtNomR.LineFocusedColor = System.Drawing.Color.DodgerBlue;
            this.txtNomR.LineIdleColor = System.Drawing.Color.Gray;
            this.txtNomR.LineMouseHoverColor = System.Drawing.SystemColors.HotTrack;
            this.txtNomR.LineThickness = 1;
            this.txtNomR.Location = new System.Drawing.Point(248, 3);
            this.txtNomR.Margin = new System.Windows.Forms.Padding(4);
            this.txtNomR.Name = "txtNomR";
            this.txtNomR.Size = new System.Drawing.Size(245, 35);
            this.txtNomR.TabIndex = 53;
            this.txtNomR.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtNomR.OnValueChanged += new System.EventHandler(this.txtNomR_OnValueChanged);
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.Black;
            this.button1.Location = new System.Drawing.Point(797, 55);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 48;
            this.button1.Text = "Vider Liste finale";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // bunifuCustomLabel3
            // 
            this.bunifuCustomLabel3.AutoSize = true;
            this.bunifuCustomLabel3.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel3.ForeColor = System.Drawing.Color.LightGray;
            this.bunifuCustomLabel3.Location = new System.Drawing.Point(632, 55);
            this.bunifuCustomLabel3.Name = "bunifuCustomLabel3";
            this.bunifuCustomLabel3.Size = new System.Drawing.Size(89, 21);
            this.bunifuCustomLabel3.TabIndex = 47;
            this.bunifuCustomLabel3.Text = "Liste finale";
            // 
            // bunifuCustomLabel1
            // 
            this.bunifuCustomLabel1.AutoSize = true;
            this.bunifuCustomLabel1.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel1.ForeColor = System.Drawing.Color.LightGray;
            this.bunifuCustomLabel1.Location = new System.Drawing.Point(135, 55);
            this.bunifuCustomLabel1.Name = "bunifuCustomLabel1";
            this.bunifuCustomLabel1.Size = new System.Drawing.Size(183, 21);
            this.bunifuCustomLabel1.TabIndex = 46;
            this.bunifuCustomLabel1.Text = "Résultat de recherche";
            // 
            // AddAll
            // 
            this.AddAll.BackColor = System.Drawing.Color.Transparent;
            this.AddAll.Image = global::SMS.Properties.Resources.Circled_Chevron_last_50px;
            this.AddAll.ImageActive = null;
            this.AddAll.Location = new System.Drawing.Point(421, 117);
            this.AddAll.Name = "AddAll";
            this.AddAll.Size = new System.Drawing.Size(42, 34);
            this.AddAll.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.AddAll.TabIndex = 25;
            this.AddAll.TabStop = false;
            this.AddAll.Zoom = 10;
            this.AddAll.Click += new System.EventHandler(this.AddAll_Click);
            // 
            // deleteAll
            // 
            this.deleteAll.BackColor = System.Drawing.Color.Transparent;
            this.deleteAll.Image = global::SMS.Properties.Resources.Circled_Chevron_first_50px;
            this.deleteAll.ImageActive = null;
            this.deleteAll.Location = new System.Drawing.Point(421, 193);
            this.deleteAll.Name = "deleteAll";
            this.deleteAll.Size = new System.Drawing.Size(42, 34);
            this.deleteAll.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.deleteAll.TabIndex = 24;
            this.deleteAll.TabStop = false;
            this.deleteAll.Zoom = 10;
            this.deleteAll.Click += new System.EventHandler(this.deleteAll_Click);
            // 
            // DelectSel
            // 
            this.DelectSel.BackColor = System.Drawing.Color.Transparent;
            this.DelectSel.Image = global::SMS.Properties.Resources.Circled_Chevron_Left_50px;
            this.DelectSel.ImageActive = null;
            this.DelectSel.Location = new System.Drawing.Point(421, 155);
            this.DelectSel.Name = "DelectSel";
            this.DelectSel.Size = new System.Drawing.Size(42, 34);
            this.DelectSel.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.DelectSel.TabIndex = 23;
            this.DelectSel.TabStop = false;
            this.DelectSel.Zoom = 10;
            this.DelectSel.Click += new System.EventHandler(this.DelectSel_Click);
            // 
            // AddSel
            // 
            this.AddSel.BackColor = System.Drawing.Color.Transparent;
            this.AddSel.Image = global::SMS.Properties.Resources.Circled_Chevron_Right_50px;
            this.AddSel.ImageActive = null;
            this.AddSel.Location = new System.Drawing.Point(421, 79);
            this.AddSel.Name = "AddSel";
            this.AddSel.Size = new System.Drawing.Size(42, 34);
            this.AddSel.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.AddSel.TabIndex = 22;
            this.AddSel.TabStop = false;
            this.AddSel.Zoom = 10;
            this.AddSel.Click += new System.EventHandler(this.AddSel_Click);
            // 
            // dgvContactSend
            // 
            this.dgvContactSend.AllowUserToAddRows = false;
            this.dgvContactSend.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgvContactSend.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvContactSend.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvContactSend.BackgroundColor = System.Drawing.Color.Gainsboro;
            this.dgvContactSend.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvContactSend.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvContactSend.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvContactSend.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvContactSend.DoubleBuffered = true;
            this.dgvContactSend.EnableHeadersVisualStyles = false;
            this.dgvContactSend.HeaderBgColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.dgvContactSend.HeaderForeColor = System.Drawing.SystemColors.Highlight;
            this.dgvContactSend.Location = new System.Drawing.Point(470, 79);
            this.dgvContactSend.MultiSelect = false;
            this.dgvContactSend.Name = "dgvContactSend";
            this.dgvContactSend.ReadOnly = true;
            this.dgvContactSend.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvContactSend.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvContactSend.Size = new System.Drawing.Size(402, 147);
            this.dgvContactSend.TabIndex = 20;
            // 
            // dgvContactSrc
            // 
            this.dgvContactSrc.AllowUserToAddRows = false;
            this.dgvContactSrc.AllowUserToDeleteRows = false;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgvContactSrc.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvContactSrc.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvContactSrc.BackgroundColor = System.Drawing.Color.Gainsboro;
            this.dgvContactSrc.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvContactSrc.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvContactSrc.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvContactSrc.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvContactSrc.DoubleBuffered = true;
            this.dgvContactSrc.EnableHeadersVisualStyles = false;
            this.dgvContactSrc.HeaderBgColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.dgvContactSrc.HeaderForeColor = System.Drawing.SystemColors.Highlight;
            this.dgvContactSrc.Location = new System.Drawing.Point(12, 79);
            this.dgvContactSrc.MultiSelect = false;
            this.dgvContactSrc.Name = "dgvContactSrc";
            this.dgvContactSrc.ReadOnly = true;
            this.dgvContactSrc.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvContactSrc.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvContactSrc.Size = new System.Drawing.Size(402, 147);
            this.dgvContactSrc.TabIndex = 19;
            // 
            // UCSMS
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "UCSMS";
            this.Size = new System.Drawing.Size(883, 428);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.AddAll)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.deleteAll)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DelectSel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.AddSel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvContactSend)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvContactSrc)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private ns1.BunifuTileButton btnSearch;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private ns1.BunifuCustomDataGrid dgvContactSend;
        private ns1.BunifuCustomDataGrid dgvContactSrc;
        private ns1.BunifuImageButton AddAll;
        private ns1.BunifuImageButton deleteAll;
        private ns1.BunifuImageButton DelectSel;
        private ns1.BunifuImageButton AddSel;
        private ns1.BunifuTileButton btnSend;
        private System.Windows.Forms.TextBox txtObject;
        private System.Windows.Forms.TextBox txtMsg;
        private System.Windows.Forms.Label tcolor;
        private ns1.BunifuCustomLabel bunifuCustomLabel3;
        private ns1.BunifuCustomLabel bunifuCustomLabel1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ComboBox cmbCompagne;
        private ns1.BunifuiOSSwitch switchCompagne;
        private ns1.BunifuCustomLabel bunifuCustomLabel4;
        private System.Windows.Forms.ComboBox cmbSegmentR;
        private ns1.BunifuiOSSwitch switchSegment;
        private ns1.BunifuCustomLabel bunifuCustomLabel2;
        private ns1.BunifuCustomLabel bunifuCustomLabel9;
        private ns1.BunifuMaterialTextbox txtNomR;
    }
}
