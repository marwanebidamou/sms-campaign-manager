namespace SMS
{
    partial class UCSearchContact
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UCSearchContact));
            this.head = new System.Windows.Forms.Panel();
            this.bunifuCustomLabel1 = new ns1.BunifuCustomLabel();
            this.footer = new System.Windows.Forms.Panel();
            this.cmbAffSegment = new System.Windows.Forms.ComboBox();
            this.dgvContact = new ns1.BunifuCustomDataGrid();
            this.mid = new System.Windows.Forms.Panel();
            this.tcolor = new System.Windows.Forms.Label();
            this.cmbPaysR = new System.Windows.Forms.ComboBox();
            this.cmbVilleR = new System.Windows.Forms.ComboBox();
            this.cmbSegmentR = new System.Windows.Forms.ComboBox();
            this.bunifuCustomLabel3 = new ns1.BunifuCustomLabel();
            this.bunifuCustomLabel8 = new ns1.BunifuCustomLabel();
            this.bunifuCustomLabel5 = new ns1.BunifuCustomLabel();
            this.txtNomR = new ns1.BunifuMaterialTextbox();
            this.bunifuCustomLabel2 = new ns1.BunifuCustomLabel();
            this.bunifuCustomLabel9 = new ns1.BunifuCustomLabel();
            this.switchPays = new ns1.BunifuiOSSwitch();
            this.switchVille = new ns1.BunifuiOSSwitch();
            this.switchSegment = new ns1.BunifuiOSSwitch();
            this.btnViderR = new ns1.BunifuTileButton();
            this.btnSearch = new ns1.BunifuTileButton();
            this.bunifuTileButton2 = new ns1.BunifuTileButton();
            this.bunifuTileButton1 = new ns1.BunifuTileButton();
            this.btnAddListContactsToSegment = new ns1.BunifuTileButton();
            this.btnReturnToFrmContact = new ns1.BunifuImageButton();
            this.btnReturnToFrmSegment = new ns1.BunifuImageButton();
            this.bunifuImageButton2 = new ns1.BunifuImageButton();
            this.btnContact = new ns1.BunifuImageButton();
            this.head.SuspendLayout();
            this.footer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvContact)).BeginInit();
            this.mid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnReturnToFrmContact)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnReturnToFrmSegment)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bunifuImageButton2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnContact)).BeginInit();
            this.SuspendLayout();
            // 
            // head
            // 
            this.head.Controls.Add(this.btnReturnToFrmContact);
            this.head.Controls.Add(this.btnReturnToFrmSegment);
            this.head.Controls.Add(this.bunifuImageButton2);
            this.head.Controls.Add(this.btnContact);
            this.head.Controls.Add(this.bunifuCustomLabel1);
            this.head.Dock = System.Windows.Forms.DockStyle.Top;
            this.head.Location = new System.Drawing.Point(0, 0);
            this.head.Name = "head";
            this.head.Size = new System.Drawing.Size(883, 56);
            this.head.TabIndex = 0;
            // 
            // bunifuCustomLabel1
            // 
            this.bunifuCustomLabel1.AutoSize = true;
            this.bunifuCustomLabel1.Font = new System.Drawing.Font("Century Gothic", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel1.ForeColor = System.Drawing.Color.LightGray;
            this.bunifuCustomLabel1.Location = new System.Drawing.Point(53, 10);
            this.bunifuCustomLabel1.Name = "bunifuCustomLabel1";
            this.bunifuCustomLabel1.Size = new System.Drawing.Size(304, 33);
            this.bunifuCustomLabel1.TabIndex = 1;
            this.bunifuCustomLabel1.Text = "RECHERCHE CONTACT";
            // 
            // footer
            // 
            this.footer.Controls.Add(this.bunifuTileButton2);
            this.footer.Controls.Add(this.bunifuTileButton1);
            this.footer.Controls.Add(this.btnAddListContactsToSegment);
            this.footer.Controls.Add(this.cmbAffSegment);
            this.footer.Controls.Add(this.dgvContact);
            this.footer.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.footer.Location = new System.Drawing.Point(0, 215);
            this.footer.Name = "footer";
            this.footer.Size = new System.Drawing.Size(883, 213);
            this.footer.TabIndex = 1;
            this.footer.Paint += new System.Windows.Forms.PaintEventHandler(this.footer_Paint);
            // 
            // cmbAffSegment
            // 
            this.cmbAffSegment.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.cmbAffSegment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAffSegment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbAffSegment.Font = new System.Drawing.Font("Century Gothic", 12F);
            this.cmbAffSegment.ForeColor = System.Drawing.Color.DimGray;
            this.cmbAffSegment.FormattingEnabled = true;
            this.cmbAffSegment.Location = new System.Drawing.Point(648, 3);
            this.cmbAffSegment.Margin = new System.Windows.Forms.Padding(4);
            this.cmbAffSegment.Name = "cmbAffSegment";
            this.cmbAffSegment.Size = new System.Drawing.Size(229, 29);
            this.cmbAffSegment.TabIndex = 43;
            // 
            // dgvContact
            // 
            this.dgvContact.AllowUserToAddRows = false;
            this.dgvContact.AllowUserToDeleteRows = false;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgvContact.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle5;
            this.dgvContact.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvContact.BackgroundColor = System.Drawing.Color.Gainsboro;
            this.dgvContact.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvContact.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvContact.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.dgvContact.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvContact.DoubleBuffered = true;
            this.dgvContact.EnableHeadersVisualStyles = false;
            this.dgvContact.HeaderBgColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.dgvContact.HeaderForeColor = System.Drawing.SystemColors.Highlight;
            this.dgvContact.Location = new System.Drawing.Point(4, 3);
            this.dgvContact.MultiSelect = false;
            this.dgvContact.Name = "dgvContact";
            this.dgvContact.ReadOnly = true;
            this.dgvContact.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvContact.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvContact.Size = new System.Drawing.Size(640, 207);
            this.dgvContact.TabIndex = 19;
            // 
            // mid
            // 
            this.mid.Controls.Add(this.tcolor);
            this.mid.Controls.Add(this.cmbPaysR);
            this.mid.Controls.Add(this.cmbVilleR);
            this.mid.Controls.Add(this.cmbSegmentR);
            this.mid.Controls.Add(this.switchPays);
            this.mid.Controls.Add(this.switchVille);
            this.mid.Controls.Add(this.switchSegment);
            this.mid.Controls.Add(this.btnViderR);
            this.mid.Controls.Add(this.bunifuCustomLabel3);
            this.mid.Controls.Add(this.btnSearch);
            this.mid.Controls.Add(this.bunifuCustomLabel8);
            this.mid.Controls.Add(this.bunifuCustomLabel5);
            this.mid.Controls.Add(this.txtNomR);
            this.mid.Controls.Add(this.bunifuCustomLabel2);
            this.mid.Controls.Add(this.bunifuCustomLabel9);
            this.mid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mid.Location = new System.Drawing.Point(0, 56);
            this.mid.Name = "mid";
            this.mid.Size = new System.Drawing.Size(883, 159);
            this.mid.TabIndex = 2;
            this.mid.Paint += new System.Windows.Forms.PaintEventHandler(this.switchPays_Paint);
            // 
            // tcolor
            // 
            this.tcolor.AutoSize = true;
            this.tcolor.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.tcolor.Location = new System.Drawing.Point(164, 89);
            this.tcolor.Name = "tcolor";
            this.tcolor.Size = new System.Drawing.Size(0, 13);
            this.tcolor.TabIndex = 41;
            // 
            // cmbPaysR
            // 
            this.cmbPaysR.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.cmbPaysR.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPaysR.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbPaysR.Font = new System.Drawing.Font("Century Gothic", 12F);
            this.cmbPaysR.ForeColor = System.Drawing.Color.DimGray;
            this.cmbPaysR.FormattingEnabled = true;
            this.cmbPaysR.Location = new System.Drawing.Point(321, 123);
            this.cmbPaysR.Margin = new System.Windows.Forms.Padding(4);
            this.cmbPaysR.Name = "cmbPaysR";
            this.cmbPaysR.Size = new System.Drawing.Size(278, 29);
            this.cmbPaysR.TabIndex = 40;
            // 
            // cmbVilleR
            // 
            this.cmbVilleR.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.cmbVilleR.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVilleR.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbVilleR.Font = new System.Drawing.Font("Century Gothic", 12F);
            this.cmbVilleR.ForeColor = System.Drawing.Color.DimGray;
            this.cmbVilleR.FormattingEnabled = true;
            this.cmbVilleR.Location = new System.Drawing.Point(321, 84);
            this.cmbVilleR.Margin = new System.Windows.Forms.Padding(4);
            this.cmbVilleR.Name = "cmbVilleR";
            this.cmbVilleR.Size = new System.Drawing.Size(278, 29);
            this.cmbVilleR.TabIndex = 39;
            // 
            // cmbSegmentR
            // 
            this.cmbSegmentR.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.cmbSegmentR.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSegmentR.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbSegmentR.Font = new System.Drawing.Font("Century Gothic", 12F);
            this.cmbSegmentR.ForeColor = System.Drawing.Color.DimGray;
            this.cmbSegmentR.FormattingEnabled = true;
            this.cmbSegmentR.Location = new System.Drawing.Point(321, 44);
            this.cmbSegmentR.Margin = new System.Windows.Forms.Padding(4);
            this.cmbSegmentR.Name = "cmbSegmentR";
            this.cmbSegmentR.Size = new System.Drawing.Size(278, 29);
            this.cmbSegmentR.TabIndex = 38;
            // 
            // bunifuCustomLabel3
            // 
            this.bunifuCustomLabel3.AutoSize = true;
            this.bunifuCustomLabel3.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel3.ForeColor = System.Drawing.Color.LightGray;
            this.bunifuCustomLabel3.Location = new System.Drawing.Point(42, 140);
            this.bunifuCustomLabel3.Name = "bunifuCustomLabel3";
            this.bunifuCustomLabel3.Size = new System.Drawing.Size(188, 21);
            this.bunifuCustomLabel3.TabIndex = 33;
            this.bunifuCustomLabel3.Text = "Resultat de rechercher";
            // 
            // bunifuCustomLabel8
            // 
            this.bunifuCustomLabel8.AutoSize = true;
            this.bunifuCustomLabel8.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel8.ForeColor = System.Drawing.Color.LightGray;
            this.bunifuCustomLabel8.Location = new System.Drawing.Point(270, 126);
            this.bunifuCustomLabel8.Name = "bunifuCustomLabel8";
            this.bunifuCustomLabel8.Size = new System.Drawing.Size(44, 21);
            this.bunifuCustomLabel8.TabIndex = 29;
            this.bunifuCustomLabel8.Text = "Pays";
            // 
            // bunifuCustomLabel5
            // 
            this.bunifuCustomLabel5.AutoSize = true;
            this.bunifuCustomLabel5.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel5.ForeColor = System.Drawing.Color.LightGray;
            this.bunifuCustomLabel5.Location = new System.Drawing.Point(274, 87);
            this.bunifuCustomLabel5.Name = "bunifuCustomLabel5";
            this.bunifuCustomLabel5.Size = new System.Drawing.Size(40, 21);
            this.bunifuCustomLabel5.TabIndex = 28;
            this.bunifuCustomLabel5.Text = "Ville";
            // 
            // txtNomR
            // 
            this.txtNomR.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtNomR.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.txtNomR.ForeColor = System.Drawing.Color.LightGray;
            this.txtNomR.isPassword = false;
            this.txtNomR.LineFocusedColor = System.Drawing.Color.Blue;
            this.txtNomR.LineIdleColor = System.Drawing.Color.Gray;
            this.txtNomR.LineMouseHoverColor = System.Drawing.Color.Blue;
            this.txtNomR.LineThickness = 3;
            this.txtNomR.Location = new System.Drawing.Point(321, 2);
            this.txtNomR.Margin = new System.Windows.Forms.Padding(4);
            this.txtNomR.Name = "txtNomR";
            this.txtNomR.Size = new System.Drawing.Size(278, 35);
            this.txtNomR.TabIndex = 27;
            this.txtNomR.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // bunifuCustomLabel2
            // 
            this.bunifuCustomLabel2.AutoSize = true;
            this.bunifuCustomLabel2.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel2.ForeColor = System.Drawing.Color.LightGray;
            this.bunifuCustomLabel2.Location = new System.Drawing.Point(96, 16);
            this.bunifuCustomLabel2.Name = "bunifuCustomLabel2";
            this.bunifuCustomLabel2.Size = new System.Drawing.Size(218, 21);
            this.bunifuCustomLabel2.TabIndex = 26;
            this.bunifuCustomLabel2.Text = "Nom / Prenom / Tél / E-mail";
            // 
            // bunifuCustomLabel9
            // 
            this.bunifuCustomLabel9.AutoSize = true;
            this.bunifuCustomLabel9.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel9.ForeColor = System.Drawing.Color.LightGray;
            this.bunifuCustomLabel9.Location = new System.Drawing.Point(233, 47);
            this.bunifuCustomLabel9.Name = "bunifuCustomLabel9";
            this.bunifuCustomLabel9.Size = new System.Drawing.Size(81, 21);
            this.bunifuCustomLabel9.TabIndex = 25;
            this.bunifuCustomLabel9.Text = "Ségment";
            // 
            // switchPays
            // 
            this.switchPays.BackColor = System.Drawing.Color.Transparent;
            this.switchPays.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("switchPays.BackgroundImage")));
            this.switchPays.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.switchPays.Cursor = System.Windows.Forms.Cursors.Hand;
            this.switchPays.Location = new System.Drawing.Point(600, 124);
            this.switchPays.Name = "switchPays";
            this.switchPays.OffColor = System.Drawing.Color.Gray;
            this.switchPays.OnColor = System.Drawing.SystemColors.Highlight;
            this.switchPays.Size = new System.Drawing.Size(43, 25);
            this.switchPays.TabIndex = 37;
            this.switchPays.Value = true;
            this.switchPays.OnValueChange += new System.EventHandler(this.switchPays_OnValueChange);
            // 
            // switchVille
            // 
            this.switchVille.BackColor = System.Drawing.Color.Transparent;
            this.switchVille.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("switchVille.BackgroundImage")));
            this.switchVille.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.switchVille.Cursor = System.Windows.Forms.Cursors.Hand;
            this.switchVille.Location = new System.Drawing.Point(600, 85);
            this.switchVille.Name = "switchVille";
            this.switchVille.OffColor = System.Drawing.Color.Gray;
            this.switchVille.OnColor = System.Drawing.SystemColors.Highlight;
            this.switchVille.Size = new System.Drawing.Size(43, 25);
            this.switchVille.TabIndex = 36;
            this.switchVille.Value = true;
            this.switchVille.OnValueChange += new System.EventHandler(this.switchVille_OnValueChange);
            // 
            // switchSegment
            // 
            this.switchSegment.BackColor = System.Drawing.Color.Transparent;
            this.switchSegment.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("switchSegment.BackgroundImage")));
            this.switchSegment.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.switchSegment.Cursor = System.Windows.Forms.Cursors.Hand;
            this.switchSegment.Location = new System.Drawing.Point(600, 46);
            this.switchSegment.Name = "switchSegment";
            this.switchSegment.OffColor = System.Drawing.Color.Gray;
            this.switchSegment.OnColor = System.Drawing.SystemColors.Highlight;
            this.switchSegment.Size = new System.Drawing.Size(43, 25);
            this.switchSegment.TabIndex = 35;
            this.switchSegment.Value = true;
            this.switchSegment.OnValueChange += new System.EventHandler(this.switchSegment_OnValueChange);
            // 
            // btnViderR
            // 
            this.btnViderR.BackColor = System.Drawing.Color.DimGray;
            this.btnViderR.color = System.Drawing.Color.DimGray;
            this.btnViderR.colorActive = System.Drawing.Color.DarkGray;
            this.btnViderR.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnViderR.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnViderR.ForeColor = System.Drawing.Color.White;
            this.btnViderR.Image = global::SMS.Properties.Resources.Broom_96px;
            this.btnViderR.ImagePosition = 14;
            this.btnViderR.ImageZoom = 50;
            this.btnViderR.LabelPosition = 25;
            this.btnViderR.LabelText = "Vider";
            this.btnViderR.Location = new System.Drawing.Point(680, 68);
            this.btnViderR.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnViderR.Name = "btnViderR";
            this.btnViderR.Size = new System.Drawing.Size(82, 77);
            this.btnViderR.TabIndex = 34;
            this.btnViderR.Click += new System.EventHandler(this.btnViderR_Click);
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
            this.btnSearch.Location = new System.Drawing.Point(782, 68);
            this.btnSearch.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(82, 77);
            this.btnSearch.TabIndex = 32;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // bunifuTileButton2
            // 
            this.bunifuTileButton2.BackColor = System.Drawing.SystemColors.Highlight;
            this.bunifuTileButton2.color = System.Drawing.SystemColors.Highlight;
            this.bunifuTileButton2.colorActive = System.Drawing.SystemColors.HotTrack;
            this.bunifuTileButton2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bunifuTileButton2.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuTileButton2.ForeColor = System.Drawing.Color.White;
            this.bunifuTileButton2.Image = global::SMS.Properties.Resources.Email_96px;
            this.bunifuTileButton2.ImagePosition = 1;
            this.bunifuTileButton2.ImageZoom = 16;
            this.bunifuTileButton2.LabelPosition = 20;
            this.bunifuTileButton2.LabelText = "Envoyer Email à la selection";
            this.bunifuTileButton2.Location = new System.Drawing.Point(648, 154);
            this.bunifuTileButton2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.bunifuTileButton2.Name = "bunifuTileButton2";
            this.bunifuTileButton2.Size = new System.Drawing.Size(229, 56);
            this.bunifuTileButton2.TabIndex = 45;
            this.bunifuTileButton2.Click += new System.EventHandler(this.bunifuTileButton2_Click);
            // 
            // bunifuTileButton1
            // 
            this.bunifuTileButton1.BackColor = System.Drawing.SystemColors.Highlight;
            this.bunifuTileButton1.color = System.Drawing.SystemColors.Highlight;
            this.bunifuTileButton1.colorActive = System.Drawing.SystemColors.HotTrack;
            this.bunifuTileButton1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bunifuTileButton1.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuTileButton1.ForeColor = System.Drawing.Color.White;
            this.bunifuTileButton1.Image = global::SMS.Properties.Resources.SMS_96px;
            this.bunifuTileButton1.ImagePosition = 1;
            this.bunifuTileButton1.ImageZoom = 17;
            this.bunifuTileButton1.LabelPosition = 20;
            this.bunifuTileButton1.LabelText = "Envoyer SMS à la selection";
            this.bunifuTileButton1.Location = new System.Drawing.Point(648, 95);
            this.bunifuTileButton1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.bunifuTileButton1.Name = "bunifuTileButton1";
            this.bunifuTileButton1.Size = new System.Drawing.Size(229, 56);
            this.bunifuTileButton1.TabIndex = 44;
            this.bunifuTileButton1.Click += new System.EventHandler(this.bunifuTileButton1_Click);
            // 
            // btnAddListContactsToSegment
            // 
            this.btnAddListContactsToSegment.BackColor = System.Drawing.Color.DimGray;
            this.btnAddListContactsToSegment.color = System.Drawing.Color.DimGray;
            this.btnAddListContactsToSegment.colorActive = System.Drawing.Color.DarkGray;
            this.btnAddListContactsToSegment.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddListContactsToSegment.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddListContactsToSegment.ForeColor = System.Drawing.Color.White;
            this.btnAddListContactsToSegment.Image = global::SMS.Properties.Resources.User_Groups_96px;
            this.btnAddListContactsToSegment.ImagePosition = 1;
            this.btnAddListContactsToSegment.ImageZoom = 17;
            this.btnAddListContactsToSegment.LabelPosition = 20;
            this.btnAddListContactsToSegment.LabelText = "Affecter la recherche au Ségment";
            this.btnAddListContactsToSegment.Location = new System.Drawing.Point(648, 34);
            this.btnAddListContactsToSegment.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnAddListContactsToSegment.Name = "btnAddListContactsToSegment";
            this.btnAddListContactsToSegment.Size = new System.Drawing.Size(229, 56);
            this.btnAddListContactsToSegment.TabIndex = 42;
            this.btnAddListContactsToSegment.Click += new System.EventHandler(this.btnAddListContactsToSegment_Click);
            // 
            // btnReturnToFrmContact
            // 
            this.btnReturnToFrmContact.BackColor = System.Drawing.Color.Transparent;
            this.btnReturnToFrmContact.Image = global::SMS.Properties.Resources.Return_48px;
            this.btnReturnToFrmContact.ImageActive = null;
            this.btnReturnToFrmContact.Location = new System.Drawing.Point(786, 10);
            this.btnReturnToFrmContact.Name = "btnReturnToFrmContact";
            this.btnReturnToFrmContact.Size = new System.Drawing.Size(40, 40);
            this.btnReturnToFrmContact.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnReturnToFrmContact.TabIndex = 2;
            this.btnReturnToFrmContact.TabStop = false;
            this.btnReturnToFrmContact.Zoom = 10;
            this.btnReturnToFrmContact.Click += new System.EventHandler(this.btnReturn_Click);
            // 
            // btnReturnToFrmSegment
            // 
            this.btnReturnToFrmSegment.BackColor = System.Drawing.Color.Transparent;
            this.btnReturnToFrmSegment.Image = global::SMS.Properties.Resources.Return_48px;
            this.btnReturnToFrmSegment.ImageActive = null;
            this.btnReturnToFrmSegment.Location = new System.Drawing.Point(603, 10);
            this.btnReturnToFrmSegment.Name = "btnReturnToFrmSegment";
            this.btnReturnToFrmSegment.Size = new System.Drawing.Size(40, 40);
            this.btnReturnToFrmSegment.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnReturnToFrmSegment.TabIndex = 3;
            this.btnReturnToFrmSegment.TabStop = false;
            this.btnReturnToFrmSegment.Zoom = 10;
            this.btnReturnToFrmSegment.Click += new System.EventHandler(this.btnReturnToFrmSegment_Click);
            // 
            // bunifuImageButton2
            // 
            this.bunifuImageButton2.BackColor = System.Drawing.Color.Transparent;
            this.bunifuImageButton2.Image = global::SMS.Properties.Resources.User_Groups_96px;
            this.bunifuImageButton2.ImageActive = null;
            this.bunifuImageButton2.Location = new System.Drawing.Point(552, 4);
            this.bunifuImageButton2.Name = "bunifuImageButton2";
            this.bunifuImageButton2.Size = new System.Drawing.Size(62, 52);
            this.bunifuImageButton2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.bunifuImageButton2.TabIndex = 5;
            this.bunifuImageButton2.TabStop = false;
            this.bunifuImageButton2.Zoom = 10;
            // 
            // btnContact
            // 
            this.btnContact.BackColor = System.Drawing.Color.Transparent;
            this.btnContact.Image = global::SMS.Properties.Resources.User_Group_Man_Woman_96px_1;
            this.btnContact.ImageActive = null;
            this.btnContact.Location = new System.Drawing.Point(740, 4);
            this.btnContact.Name = "btnContact";
            this.btnContact.Size = new System.Drawing.Size(50, 52);
            this.btnContact.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnContact.TabIndex = 4;
            this.btnContact.TabStop = false;
            this.btnContact.Zoom = 10;
            // 
            // UCSearchContact
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.Controls.Add(this.mid);
            this.Controls.Add(this.footer);
            this.Controls.Add(this.head);
            this.Name = "UCSearchContact";
            this.Size = new System.Drawing.Size(883, 428);
            this.head.ResumeLayout(false);
            this.head.PerformLayout();
            this.footer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvContact)).EndInit();
            this.mid.ResumeLayout(false);
            this.mid.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnReturnToFrmContact)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnReturnToFrmSegment)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bunifuImageButton2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnContact)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel head;
        private System.Windows.Forms.Panel footer;
        private System.Windows.Forms.Panel mid;
        private ns1.BunifuCustomLabel bunifuCustomLabel1;
        private ns1.BunifuCustomLabel bunifuCustomLabel9;
        private ns1.BunifuMaterialTextbox txtNomR;
        private ns1.BunifuCustomLabel bunifuCustomLabel2;
        private ns1.BunifuImageButton btnReturnToFrmContact;
        private ns1.BunifuCustomLabel bunifuCustomLabel8;
        private ns1.BunifuCustomLabel bunifuCustomLabel5;
        private ns1.BunifuTileButton btnSearch;
        private ns1.BunifuCustomLabel bunifuCustomLabel3;
        private ns1.BunifuTileButton btnViderR;
        private ns1.BunifuiOSSwitch switchPays;
        private ns1.BunifuiOSSwitch switchVille;
        private ns1.BunifuiOSSwitch switchSegment;
        private System.Windows.Forms.ComboBox cmbPaysR;
        private System.Windows.Forms.ComboBox cmbVilleR;
        private System.Windows.Forms.ComboBox cmbSegmentR;
        private System.Windows.Forms.Label tcolor;
        private ns1.BunifuTileButton btnAddListContactsToSegment;
        private System.Windows.Forms.ComboBox cmbAffSegment;
        private ns1.BunifuCustomDataGrid dgvContact;
        private ns1.BunifuImageButton btnReturnToFrmSegment;
        public ns1.BunifuImageButton btnContact;
        public ns1.BunifuImageButton bunifuImageButton2;
        private ns1.BunifuTileButton bunifuTileButton1;
        private ns1.BunifuTileButton bunifuTileButton2;
    }
}
