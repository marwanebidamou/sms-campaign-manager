namespace SMS
{
    partial class UCEmail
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UCEmail));
            this.header = new System.Windows.Forms.Panel();
            this.footer = new System.Windows.Forms.Panel();
            this.deleteAll = new ns1.BunifuImageButton();
            this.button1 = new System.Windows.Forms.Button();
            this.bunifuCustomLabel3 = new ns1.BunifuCustomLabel();
            this.bunifuCustomLabel1 = new ns1.BunifuCustomLabel();
            this.AddAll = new ns1.BunifuImageButton();
            this.DelectSel = new ns1.BunifuImageButton();
            this.AddSel = new ns1.BunifuImageButton();
            this.dgvContactSend = new ns1.BunifuCustomDataGrid();
            this.dgvContactSrc = new ns1.BunifuCustomDataGrid();
            this.cmbSegmentR = new System.Windows.Forms.ComboBox();
            this.switchSegment = new ns1.BunifuiOSSwitch();
            this.bunifuCustomLabel2 = new ns1.BunifuCustomLabel();
            this.bunifuCustomLabel9 = new ns1.BunifuCustomLabel();
            this.txtNomR = new ns1.BunifuMaterialTextbox();
            this.mid = new System.Windows.Forms.Panel();
            this.cmbCompagne = new System.Windows.Forms.ComboBox();
            this.switchCompagne = new ns1.BunifuiOSSwitch();
            this.bunifuCustomLabel4 = new ns1.BunifuCustomLabel();
            this.label1 = new System.Windows.Forms.Label();
            this.tcolor = new System.Windows.Forms.Label();
            this.txtText = new System.Windows.Forms.TextBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.txtObject = new System.Windows.Forms.TextBox();
            this.btnSend = new ns1.BunifuTileButton();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.footer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.deleteAll)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.AddAll)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DelectSel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.AddSel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvContactSend)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvContactSrc)).BeginInit();
            this.mid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // header
            // 
            this.header.Dock = System.Windows.Forms.DockStyle.Top;
            this.header.Location = new System.Drawing.Point(0, 0);
            this.header.Name = "header";
            this.header.Size = new System.Drawing.Size(883, 31);
            this.header.TabIndex = 0;
            // 
            // footer
            // 
            this.footer.Controls.Add(this.deleteAll);
            this.footer.Controls.Add(this.button1);
            this.footer.Controls.Add(this.bunifuCustomLabel3);
            this.footer.Controls.Add(this.bunifuCustomLabel1);
            this.footer.Controls.Add(this.AddAll);
            this.footer.Controls.Add(this.DelectSel);
            this.footer.Controls.Add(this.AddSel);
            this.footer.Controls.Add(this.dgvContactSend);
            this.footer.Controls.Add(this.dgvContactSrc);
            this.footer.Controls.Add(this.cmbSegmentR);
            this.footer.Controls.Add(this.switchSegment);
            this.footer.Controls.Add(this.bunifuCustomLabel2);
            this.footer.Controls.Add(this.bunifuCustomLabel9);
            this.footer.Controls.Add(this.txtNomR);
            this.footer.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.footer.Location = new System.Drawing.Point(0, 208);
            this.footer.Name = "footer";
            this.footer.Size = new System.Drawing.Size(883, 220);
            this.footer.TabIndex = 1;
            this.footer.Paint += new System.Windows.Forms.PaintEventHandler(this.footer_Paint);
            // 
            // deleteAll
            // 
            this.deleteAll.BackColor = System.Drawing.Color.Transparent;
            this.deleteAll.Image = global::SMS.Properties.Resources.Circled_Chevron_first_50px;
            this.deleteAll.ImageActive = null;
            this.deleteAll.Location = new System.Drawing.Point(419, 183);
            this.deleteAll.Name = "deleteAll";
            this.deleteAll.Size = new System.Drawing.Size(42, 34);
            this.deleteAll.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.deleteAll.TabIndex = 59;
            this.deleteAll.TabStop = false;
            this.deleteAll.Zoom = 10;
            this.deleteAll.Click += new System.EventHandler(this.deleteAll_Click);
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.Black;
            this.button1.Location = new System.Drawing.Point(796, 47);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 58;
            this.button1.Text = "Vider Liste finale";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // bunifuCustomLabel3
            // 
            this.bunifuCustomLabel3.AutoSize = true;
            this.bunifuCustomLabel3.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel3.ForeColor = System.Drawing.Color.LightGray;
            this.bunifuCustomLabel3.Location = new System.Drawing.Point(632, 46);
            this.bunifuCustomLabel3.Name = "bunifuCustomLabel3";
            this.bunifuCustomLabel3.Size = new System.Drawing.Size(89, 21);
            this.bunifuCustomLabel3.TabIndex = 57;
            this.bunifuCustomLabel3.Text = "Liste finale";
            // 
            // bunifuCustomLabel1
            // 
            this.bunifuCustomLabel1.AutoSize = true;
            this.bunifuCustomLabel1.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel1.ForeColor = System.Drawing.Color.LightGray;
            this.bunifuCustomLabel1.Location = new System.Drawing.Point(83, 49);
            this.bunifuCustomLabel1.Name = "bunifuCustomLabel1";
            this.bunifuCustomLabel1.Size = new System.Drawing.Size(183, 21);
            this.bunifuCustomLabel1.TabIndex = 56;
            this.bunifuCustomLabel1.Text = "Résultat de recherche";
            // 
            // AddAll
            // 
            this.AddAll.BackColor = System.Drawing.Color.Transparent;
            this.AddAll.Image = global::SMS.Properties.Resources.Circled_Chevron_last_50px;
            this.AddAll.ImageActive = null;
            this.AddAll.Location = new System.Drawing.Point(419, 108);
            this.AddAll.Name = "AddAll";
            this.AddAll.Size = new System.Drawing.Size(42, 34);
            this.AddAll.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.AddAll.TabIndex = 55;
            this.AddAll.TabStop = false;
            this.AddAll.Zoom = 10;
            this.AddAll.Click += new System.EventHandler(this.AddAll_Click);
            // 
            // DelectSel
            // 
            this.DelectSel.BackColor = System.Drawing.Color.Transparent;
            this.DelectSel.Image = global::SMS.Properties.Resources.Circled_Chevron_Left_50px;
            this.DelectSel.ImageActive = null;
            this.DelectSel.Location = new System.Drawing.Point(419, 146);
            this.DelectSel.Name = "DelectSel";
            this.DelectSel.Size = new System.Drawing.Size(42, 34);
            this.DelectSel.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.DelectSel.TabIndex = 54;
            this.DelectSel.TabStop = false;
            this.DelectSel.Zoom = 10;
            this.DelectSel.Click += new System.EventHandler(this.DelectSel_Click);
            // 
            // AddSel
            // 
            this.AddSel.BackColor = System.Drawing.Color.Transparent;
            this.AddSel.Image = global::SMS.Properties.Resources.Circled_Chevron_Right_50px;
            this.AddSel.ImageActive = null;
            this.AddSel.Location = new System.Drawing.Point(419, 70);
            this.AddSel.Name = "AddSel";
            this.AddSel.Size = new System.Drawing.Size(42, 34);
            this.AddSel.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.AddSel.TabIndex = 53;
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
            this.dgvContactSend.Location = new System.Drawing.Point(469, 70);
            this.dgvContactSend.MultiSelect = false;
            this.dgvContactSend.Name = "dgvContactSend";
            this.dgvContactSend.ReadOnly = true;
            this.dgvContactSend.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvContactSend.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvContactSend.Size = new System.Drawing.Size(402, 147);
            this.dgvContactSend.TabIndex = 52;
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
            this.dgvContactSrc.Location = new System.Drawing.Point(11, 70);
            this.dgvContactSrc.MultiSelect = false;
            this.dgvContactSrc.Name = "dgvContactSrc";
            this.dgvContactSrc.ReadOnly = true;
            this.dgvContactSrc.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvContactSrc.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvContactSrc.Size = new System.Drawing.Size(402, 147);
            this.dgvContactSrc.TabIndex = 51;
            // 
            // cmbSegmentR
            // 
            this.cmbSegmentR.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.cmbSegmentR.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSegmentR.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbSegmentR.Font = new System.Drawing.Font("Century Gothic", 12F);
            this.cmbSegmentR.ForeColor = System.Drawing.Color.DimGray;
            this.cmbSegmentR.FormattingEnabled = true;
            this.cmbSegmentR.Location = new System.Drawing.Point(120, 7);
            this.cmbSegmentR.Margin = new System.Windows.Forms.Padding(4);
            this.cmbSegmentR.Name = "cmbSegmentR";
            this.cmbSegmentR.Size = new System.Drawing.Size(184, 29);
            this.cmbSegmentR.TabIndex = 50;
            this.cmbSegmentR.SelectedIndexChanged += new System.EventHandler(this.cmbSegmentR_SelectedIndexChanged);
            // 
            // switchSegment
            // 
            this.switchSegment.BackColor = System.Drawing.Color.Transparent;
            this.switchSegment.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("switchSegment.BackgroundImage")));
            this.switchSegment.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.switchSegment.Cursor = System.Windows.Forms.Cursors.Hand;
            this.switchSegment.Location = new System.Drawing.Point(305, 7);
            this.switchSegment.Name = "switchSegment";
            this.switchSegment.OffColor = System.Drawing.Color.Gray;
            this.switchSegment.OnColor = System.Drawing.SystemColors.Highlight;
            this.switchSegment.Size = new System.Drawing.Size(43, 25);
            this.switchSegment.TabIndex = 49;
            this.switchSegment.Value = true;
            this.switchSegment.OnValueChange += new System.EventHandler(this.switchSegment_OnValueChange);
            // 
            // bunifuCustomLabel2
            // 
            this.bunifuCustomLabel2.AutoSize = true;
            this.bunifuCustomLabel2.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel2.ForeColor = System.Drawing.Color.LightGray;
            this.bunifuCustomLabel2.Location = new System.Drawing.Point(377, 11);
            this.bunifuCustomLabel2.Name = "bunifuCustomLabel2";
            this.bunifuCustomLabel2.Size = new System.Drawing.Size(218, 21);
            this.bunifuCustomLabel2.TabIndex = 47;
            this.bunifuCustomLabel2.Text = "Nom / Prenom / Tél / E-mail";
            // 
            // bunifuCustomLabel9
            // 
            this.bunifuCustomLabel9.AutoSize = true;
            this.bunifuCustomLabel9.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel9.ForeColor = System.Drawing.Color.LightGray;
            this.bunifuCustomLabel9.Location = new System.Drawing.Point(32, 11);
            this.bunifuCustomLabel9.Name = "bunifuCustomLabel9";
            this.bunifuCustomLabel9.Size = new System.Drawing.Size(81, 21);
            this.bunifuCustomLabel9.TabIndex = 46;
            this.bunifuCustomLabel9.Text = "Ségment";
            // 
            // txtNomR
            // 
            this.txtNomR.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtNomR.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.txtNomR.ForeColor = System.Drawing.Color.LightGray;
            this.txtNomR.HintForeColor = System.Drawing.Color.Empty;
            this.txtNomR.HintText = "";
            this.txtNomR.isPassword = false;
            this.txtNomR.LineFocusedColor = System.Drawing.Color.DodgerBlue;
            this.txtNomR.LineIdleColor = System.Drawing.Color.Gray;
            this.txtNomR.LineMouseHoverColor = System.Drawing.SystemColors.HotTrack;
            this.txtNomR.LineThickness = 1;
            this.txtNomR.Location = new System.Drawing.Point(602, 7);
            this.txtNomR.Margin = new System.Windows.Forms.Padding(4);
            this.txtNomR.Name = "txtNomR";
            this.txtNomR.Size = new System.Drawing.Size(245, 35);
            this.txtNomR.TabIndex = 48;
            this.txtNomR.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtNomR.OnValueChanged += new System.EventHandler(this.txtNomR_OnValueChanged);
            // 
            // mid
            // 
            this.mid.Controls.Add(this.cmbCompagne);
            this.mid.Controls.Add(this.switchCompagne);
            this.mid.Controls.Add(this.bunifuCustomLabel4);
            this.mid.Controls.Add(this.label1);
            this.mid.Controls.Add(this.tcolor);
            this.mid.Controls.Add(this.txtText);
            this.mid.Controls.Add(this.pictureBox1);
            this.mid.Controls.Add(this.txtObject);
            this.mid.Controls.Add(this.btnSend);
            this.mid.Controls.Add(this.pictureBox2);
            this.mid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mid.Location = new System.Drawing.Point(0, 31);
            this.mid.Name = "mid";
            this.mid.Size = new System.Drawing.Size(883, 177);
            this.mid.TabIndex = 2;
            this.mid.Paint += new System.Windows.Forms.PaintEventHandler(this.mid_Paint);
            // 
            // cmbCompagne
            // 
            this.cmbCompagne.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.cmbCompagne.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCompagne.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbCompagne.Font = new System.Drawing.Font("Century Gothic", 12F);
            this.cmbCompagne.ForeColor = System.Drawing.Color.DimGray;
            this.cmbCompagne.FormattingEnabled = true;
            this.cmbCompagne.Location = new System.Drawing.Point(728, 147);
            this.cmbCompagne.Margin = new System.Windows.Forms.Padding(4);
            this.cmbCompagne.Name = "cmbCompagne";
            this.cmbCompagne.Size = new System.Drawing.Size(151, 29);
            this.cmbCompagne.TabIndex = 52;
            this.cmbCompagne.SelectedIndexChanged += new System.EventHandler(this.cmbCompagne_SelectedIndexChanged);
            // 
            // switchCompagne
            // 
            this.switchCompagne.BackColor = System.Drawing.Color.Transparent;
            this.switchCompagne.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("switchCompagne.BackgroundImage")));
            this.switchCompagne.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.switchCompagne.Cursor = System.Windows.Forms.Cursors.Hand;
            this.switchCompagne.Location = new System.Drawing.Point(834, 122);
            this.switchCompagne.Name = "switchCompagne";
            this.switchCompagne.OffColor = System.Drawing.Color.Gray;
            this.switchCompagne.OnColor = System.Drawing.SystemColors.Highlight;
            this.switchCompagne.Size = new System.Drawing.Size(43, 25);
            this.switchCompagne.TabIndex = 51;
            this.switchCompagne.Value = true;
            this.switchCompagne.OnValueChange += new System.EventHandler(this.switchCompagne_OnValueChange);
            // 
            // bunifuCustomLabel4
            // 
            this.bunifuCustomLabel4.AutoSize = true;
            this.bunifuCustomLabel4.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel4.ForeColor = System.Drawing.Color.LightGray;
            this.bunifuCustomLabel4.Location = new System.Drawing.Point(735, 123);
            this.bunifuCustomLabel4.Name = "bunifuCustomLabel4";
            this.bunifuCustomLabel4.Size = new System.Drawing.Size(101, 21);
            this.bunifuCustomLabel4.TabIndex = 50;
            this.bunifuCustomLabel4.Text = "Compagne";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.label1.Location = new System.Drawing.Point(507, 99);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(0, 13);
            this.label1.TabIndex = 49;
            // 
            // tcolor
            // 
            this.tcolor.AutoSize = true;
            this.tcolor.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.tcolor.Location = new System.Drawing.Point(441, 82);
            this.tcolor.Name = "tcolor";
            this.tcolor.Size = new System.Drawing.Size(0, 13);
            this.tcolor.TabIndex = 42;
            // 
            // txtText
            // 
            this.txtText.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(174)))), ((int)(((byte)(174)))), ((int)(((byte)(174)))));
            this.txtText.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtText.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtText.ForeColor = System.Drawing.Color.Gray;
            this.txtText.Location = new System.Drawing.Point(36, 50);
            this.txtText.Multiline = true;
            this.txtText.Name = "txtText";
            this.txtText.Size = new System.Drawing.Size(639, 113);
            this.txtText.TabIndex = 15;
            this.txtText.Text = "Texte";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::SMS.Properties.Resources.MsgBox;
            this.pictureBox1.Location = new System.Drawing.Point(18, 46);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(685, 145);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 9;
            this.pictureBox1.TabStop = false;
            // 
            // txtObject
            // 
            this.txtObject.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(174)))), ((int)(((byte)(174)))), ((int)(((byte)(174)))));
            this.txtObject.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtObject.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtObject.ForeColor = System.Drawing.Color.Gray;
            this.txtObject.Location = new System.Drawing.Point(38, 10);
            this.txtObject.Name = "txtObject";
            this.txtObject.Size = new System.Drawing.Size(639, 24);
            this.txtObject.TabIndex = 13;
            this.txtObject.Text = "Objet";
            this.txtObject.TextChanged += new System.EventHandler(this.txtObject_TextChanged);
            // 
            // btnSend
            // 
            this.btnSend.BackColor = System.Drawing.SystemColors.HotTrack;
            this.btnSend.color = System.Drawing.SystemColors.HotTrack;
            this.btnSend.colorActive = System.Drawing.SystemColors.Highlight;
            this.btnSend.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSend.Font = new System.Drawing.Font("Century Gothic", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSend.ForeColor = System.Drawing.Color.White;
            this.btnSend.Image = global::SMS.Properties.Resources.Sent_96px;
            this.btnSend.ImagePosition = -1;
            this.btnSend.ImageZoom = 45;
            this.btnSend.LabelPosition = 30;
            this.btnSend.LabelText = "Envoyer";
            this.btnSend.Location = new System.Drawing.Point(732, 17);
            this.btnSend.Margin = new System.Windows.Forms.Padding(4);
            this.btnSend.Name = "btnSend";
            this.btnSend.Size = new System.Drawing.Size(129, 102);
            this.btnSend.TabIndex = 12;
            this.btnSend.Click += new System.EventHandler(this.btnSend_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::SMS.Properties.Resources.objMsg;
            this.pictureBox2.Location = new System.Drawing.Point(18, 4);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(685, 37);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 10;
            this.pictureBox2.TabStop = false;
            // 
            // UCEmail
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.Controls.Add(this.mid);
            this.Controls.Add(this.header);
            this.Controls.Add(this.footer);
            this.Name = "UCEmail";
            this.Size = new System.Drawing.Size(883, 428);
            this.footer.ResumeLayout(false);
            this.footer.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.deleteAll)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.AddAll)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DelectSel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.AddSel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvContactSend)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvContactSrc)).EndInit();
            this.mid.ResumeLayout(false);
            this.mid.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel header;
        private System.Windows.Forms.Panel footer;
        private System.Windows.Forms.Panel mid;
        private System.Windows.Forms.TextBox txtObject;
        private ns1.BunifuTileButton btnSend;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.ComboBox cmbSegmentR;
        private ns1.BunifuiOSSwitch switchSegment;
        private ns1.BunifuMaterialTextbox txtNomR;
        private ns1.BunifuCustomLabel bunifuCustomLabel2;
        private ns1.BunifuCustomLabel bunifuCustomLabel9;
        private System.Windows.Forms.Button button1;
        private ns1.BunifuCustomLabel bunifuCustomLabel3;
        private ns1.BunifuCustomLabel bunifuCustomLabel1;
        private ns1.BunifuImageButton AddAll;
        private ns1.BunifuImageButton DelectSel;
        private ns1.BunifuImageButton AddSel;
        private ns1.BunifuCustomDataGrid dgvContactSend;
        private ns1.BunifuCustomDataGrid dgvContactSrc;
        private ns1.BunifuImageButton deleteAll;
        private System.Windows.Forms.TextBox txtText;
        private System.Windows.Forms.Label tcolor;
        private System.Windows.Forms.ComboBox cmbCompagne;
        private ns1.BunifuiOSSwitch switchCompagne;
        private ns1.BunifuCustomLabel bunifuCustomLabel4;
        private System.Windows.Forms.Label label1;
    }
}
