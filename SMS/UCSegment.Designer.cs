namespace SMS
{
    partial class UCSegment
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
            this.head = new System.Windows.Forms.Panel();
            this.bunifuCustomLabel2 = new ns1.BunifuCustomLabel();
            this.footer = new System.Windows.Forms.Panel();
            this.btnDeleteContactFromSegment = new ns1.BunifuTileButton();
            this.bunifuCustomLabel5 = new ns1.BunifuCustomLabel();
            this.dgvContact = new ns1.BunifuCustomDataGrid();
            this.dgvSegment = new ns1.BunifuCustomDataGrid();
            this.txtNom = new ns1.BunifuMaterialTextbox();
            this.bunifuCustomLabel1 = new ns1.BunifuCustomLabel();
            this.txtDateCreation = new ns1.BunifuMaterialTextbox();
            this.bunifuCustomLabel3 = new ns1.BunifuCustomLabel();
            this.bunifuCustomLabel4 = new ns1.BunifuCustomLabel();
            this.txtNum = new ns1.BunifuMaterialTextbox();
            this.lblnum = new ns1.BunifuCustomLabel();
            this.position = new ns1.BunifuCustomLabel();
            this.mid = new System.Windows.Forms.Panel();
            this.btnShowContacts = new ns1.BunifuTileButton();
            this.btnAdd = new ns1.BunifuTileButton();
            this.btnLast = new ns1.BunifuImageButton();
            this.btnUpdate = new ns1.BunifuTileButton();
            this.btnFirst = new ns1.BunifuImageButton();
            this.btnDelete = new ns1.BunifuTileButton();
            this.btnVideForm = new ns1.BunifuImageButton();
            this.btnSearch = new ns1.BunifuTileButton();
            this.btnPrevious = new ns1.BunifuImageButton();
            this.btnNext = new ns1.BunifuImageButton();
            this.head.SuspendLayout();
            this.footer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvContact)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSegment)).BeginInit();
            this.mid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnLast)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnFirst)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnVideForm)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnPrevious)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnNext)).BeginInit();
            this.SuspendLayout();
            // 
            // head
            // 
            this.head.Controls.Add(this.bunifuCustomLabel2);
            this.head.Dock = System.Windows.Forms.DockStyle.Top;
            this.head.Location = new System.Drawing.Point(0, 0);
            this.head.Name = "head";
            this.head.Size = new System.Drawing.Size(883, 50);
            this.head.TabIndex = 0;
            // 
            // bunifuCustomLabel2
            // 
            this.bunifuCustomLabel2.AutoSize = true;
            this.bunifuCustomLabel2.Font = new System.Drawing.Font("Century Gothic", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel2.ForeColor = System.Drawing.Color.LightGray;
            this.bunifuCustomLabel2.Location = new System.Drawing.Point(29, 9);
            this.bunifuCustomLabel2.Name = "bunifuCustomLabel2";
            this.bunifuCustomLabel2.Size = new System.Drawing.Size(321, 33);
            this.bunifuCustomLabel2.TabIndex = 2;
            this.bunifuCustomLabel2.Text = "GESTION DES SEGMENTS";
            // 
            // footer
            // 
            this.footer.Controls.Add(this.btnDeleteContactFromSegment);
            this.footer.Controls.Add(this.bunifuCustomLabel5);
            this.footer.Controls.Add(this.dgvContact);
            this.footer.Controls.Add(this.dgvSegment);
            this.footer.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.footer.Location = new System.Drawing.Point(0, 255);
            this.footer.Name = "footer";
            this.footer.Size = new System.Drawing.Size(883, 173);
            this.footer.TabIndex = 1;
            // 
            // btnDeleteContactFromSegment
            // 
            this.btnDeleteContactFromSegment.BackColor = System.Drawing.Color.DimGray;
            this.btnDeleteContactFromSegment.color = System.Drawing.Color.DimGray;
            this.btnDeleteContactFromSegment.colorActive = System.Drawing.Color.DarkGray;
            this.btnDeleteContactFromSegment.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeleteContactFromSegment.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteContactFromSegment.ForeColor = System.Drawing.Color.White;
            this.btnDeleteContactFromSegment.Image = global::SMS.Properties.Resources.Remove_User_Male_96px;
            this.btnDeleteContactFromSegment.ImagePosition = 14;
            this.btnDeleteContactFromSegment.ImageZoom = 50;
            this.btnDeleteContactFromSegment.LabelPosition = 80;
            this.btnDeleteContactFromSegment.LabelText = "Supprimer contact de ce segment";
            this.btnDeleteContactFromSegment.Location = new System.Drawing.Point(806, 24);
            this.btnDeleteContactFromSegment.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnDeleteContactFromSegment.Name = "btnDeleteContactFromSegment";
            this.btnDeleteContactFromSegment.Size = new System.Drawing.Size(75, 134);
            this.btnDeleteContactFromSegment.TabIndex = 40;
            this.btnDeleteContactFromSegment.Click += new System.EventHandler(this.btnDeleteContactFromSegment_Click);
            // 
            // bunifuCustomLabel5
            // 
            this.bunifuCustomLabel5.AutoSize = true;
            this.bunifuCustomLabel5.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel5.ForeColor = System.Drawing.Color.LightGray;
            this.bunifuCustomLabel5.Location = new System.Drawing.Point(494, 0);
            this.bunifuCustomLabel5.Name = "bunifuCustomLabel5";
            this.bunifuCustomLabel5.Size = new System.Drawing.Size(249, 21);
            this.bunifuCustomLabel5.TabIndex = 39;
            this.bunifuCustomLabel5.Text = "Liste des contacts de Ségment";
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
            this.dgvContact.Location = new System.Drawing.Point(341, 24);
            this.dgvContact.MultiSelect = false;
            this.dgvContact.Name = "dgvContact";
            this.dgvContact.ReadOnly = true;
            this.dgvContact.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvContact.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvContact.Size = new System.Drawing.Size(464, 134);
            this.dgvContact.TabIndex = 20;
            // 
            // dgvSegment
            // 
            this.dgvSegment.AllowUserToAddRows = false;
            this.dgvSegment.AllowUserToDeleteRows = false;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgvSegment.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvSegment.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSegment.BackgroundColor = System.Drawing.Color.Gainsboro;
            this.dgvSegment.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvSegment.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvSegment.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvSegment.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSegment.DoubleBuffered = true;
            this.dgvSegment.EnableHeadersVisualStyles = false;
            this.dgvSegment.HeaderBgColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.dgvSegment.HeaderForeColor = System.Drawing.SystemColors.Highlight;
            this.dgvSegment.Location = new System.Drawing.Point(6, 6);
            this.dgvSegment.Name = "dgvSegment";
            this.dgvSegment.ReadOnly = true;
            this.dgvSegment.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvSegment.Size = new System.Drawing.Size(329, 157);
            this.dgvSegment.TabIndex = 19;
            this.dgvSegment.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSegment_CellContentClick);
            // 
            // txtNom
            // 
            this.txtNom.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtNom.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNom.ForeColor = System.Drawing.Color.LightGray;
            this.txtNom.isPassword = false;
            this.txtNom.LineFocusedColor = System.Drawing.Color.Blue;
            this.txtNom.LineIdleColor = System.Drawing.Color.Gray;
            this.txtNom.LineMouseHoverColor = System.Drawing.Color.Blue;
            this.txtNom.LineThickness = 4;
            this.txtNom.Location = new System.Drawing.Point(241, 15);
            this.txtNom.Margin = new System.Windows.Forms.Padding(4);
            this.txtNom.Name = "txtNom";
            this.txtNom.Size = new System.Drawing.Size(242, 30);
            this.txtNom.TabIndex = 3;
            this.txtNom.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtNom.OnValueChanged += new System.EventHandler(this.txtNom_OnValueChanged);
            // 
            // bunifuCustomLabel1
            // 
            this.bunifuCustomLabel1.AutoSize = true;
            this.bunifuCustomLabel1.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel1.ForeColor = System.Drawing.Color.LightGray;
            this.bunifuCustomLabel1.Location = new System.Drawing.Point(112, 30);
            this.bunifuCustomLabel1.Name = "bunifuCustomLabel1";
            this.bunifuCustomLabel1.Size = new System.Drawing.Size(122, 21);
            this.bunifuCustomLabel1.TabIndex = 2;
            this.bunifuCustomLabel1.Text = "Nom Segment";
            // 
            // txtDateCreation
            // 
            this.txtDateCreation.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.txtDateCreation.Enabled = false;
            this.txtDateCreation.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDateCreation.ForeColor = System.Drawing.Color.LightGray;
            this.txtDateCreation.isPassword = false;
            this.txtDateCreation.LineFocusedColor = System.Drawing.Color.Blue;
            this.txtDateCreation.LineIdleColor = System.Drawing.Color.Gray;
            this.txtDateCreation.LineMouseHoverColor = System.Drawing.Color.Blue;
            this.txtDateCreation.LineThickness = 4;
            this.txtDateCreation.Location = new System.Drawing.Point(241, 71);
            this.txtDateCreation.Margin = new System.Windows.Forms.Padding(4);
            this.txtDateCreation.Name = "txtDateCreation";
            this.txtDateCreation.Size = new System.Drawing.Size(242, 30);
            this.txtDateCreation.TabIndex = 5;
            this.txtDateCreation.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // bunifuCustomLabel3
            // 
            this.bunifuCustomLabel3.AutoSize = true;
            this.bunifuCustomLabel3.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel3.ForeColor = System.Drawing.Color.LightGray;
            this.bunifuCustomLabel3.Location = new System.Drawing.Point(111, 84);
            this.bunifuCustomLabel3.Name = "bunifuCustomLabel3";
            this.bunifuCustomLabel3.Size = new System.Drawing.Size(123, 21);
            this.bunifuCustomLabel3.TabIndex = 4;
            this.bunifuCustomLabel3.Text = "Date Création";
            // 
            // bunifuCustomLabel4
            // 
            this.bunifuCustomLabel4.AutoSize = true;
            this.bunifuCustomLabel4.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel4.ForeColor = System.Drawing.Color.LightGray;
            this.bunifuCustomLabel4.Location = new System.Drawing.Point(30, 186);
            this.bunifuCustomLabel4.Name = "bunifuCustomLabel4";
            this.bunifuCustomLabel4.Size = new System.Drawing.Size(153, 21);
            this.bunifuCustomLabel4.TabIndex = 34;
            this.bunifuCustomLabel4.Text = "Liste des ségments";
            // 
            // txtNum
            // 
            this.txtNum.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtNum.Enabled = false;
            this.txtNum.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNum.ForeColor = System.Drawing.Color.LightGray;
            this.txtNum.isPassword = false;
            this.txtNum.LineFocusedColor = System.Drawing.Color.Blue;
            this.txtNum.LineIdleColor = System.Drawing.Color.Transparent;
            this.txtNum.LineMouseHoverColor = System.Drawing.Color.Blue;
            this.txtNum.LineThickness = 3;
            this.txtNum.Location = new System.Drawing.Point(649, -1);
            this.txtNum.Margin = new System.Windows.Forms.Padding(4);
            this.txtNum.Name = "txtNum";
            this.txtNum.Size = new System.Drawing.Size(38, 25);
            this.txtNum.TabIndex = 36;
            this.txtNum.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtNum.OnValueChanged += new System.EventHandler(this.txtNum_OnValueChanged);
            // 
            // lblnum
            // 
            this.lblnum.AutoSize = true;
            this.lblnum.Enabled = false;
            this.lblnum.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblnum.ForeColor = System.Drawing.Color.LightGray;
            this.lblnum.Location = new System.Drawing.Point(603, 7);
            this.lblnum.Name = "lblnum";
            this.lblnum.Size = new System.Drawing.Size(39, 17);
            this.lblnum.TabIndex = 35;
            this.lblnum.Text = "Num";
            // 
            // position
            // 
            this.position.AutoSize = true;
            this.position.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.position.ForeColor = System.Drawing.Color.LightGray;
            this.position.Location = new System.Drawing.Point(632, 92);
            this.position.Name = "position";
            this.position.Size = new System.Drawing.Size(35, 21);
            this.position.TabIndex = 37;
            this.position.Text = "0/0";
            this.position.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.position.Click += new System.EventHandler(this.position_Click);
            // 
            // mid
            // 
            this.mid.Controls.Add(this.btnShowContacts);
            this.mid.Controls.Add(this.btnAdd);
            this.mid.Controls.Add(this.bunifuCustomLabel4);
            this.mid.Controls.Add(this.position);
            this.mid.Controls.Add(this.bunifuCustomLabel1);
            this.mid.Controls.Add(this.txtNum);
            this.mid.Controls.Add(this.txtNom);
            this.mid.Controls.Add(this.lblnum);
            this.mid.Controls.Add(this.bunifuCustomLabel3);
            this.mid.Controls.Add(this.txtDateCreation);
            this.mid.Controls.Add(this.btnLast);
            this.mid.Controls.Add(this.btnUpdate);
            this.mid.Controls.Add(this.btnFirst);
            this.mid.Controls.Add(this.btnDelete);
            this.mid.Controls.Add(this.btnVideForm);
            this.mid.Controls.Add(this.btnSearch);
            this.mid.Controls.Add(this.btnPrevious);
            this.mid.Controls.Add(this.btnNext);
            this.mid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mid.Location = new System.Drawing.Point(0, 50);
            this.mid.Name = "mid";
            this.mid.Size = new System.Drawing.Size(883, 205);
            this.mid.TabIndex = 38;
            this.mid.Paint += new System.Windows.Forms.PaintEventHandler(this.mid_Paint);
            // 
            // btnShowContacts
            // 
            this.btnShowContacts.BackColor = System.Drawing.Color.DimGray;
            this.btnShowContacts.color = System.Drawing.Color.DimGray;
            this.btnShowContacts.colorActive = System.Drawing.Color.DarkGray;
            this.btnShowContacts.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnShowContacts.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnShowContacts.ForeColor = System.Drawing.Color.White;
            this.btnShowContacts.Image = global::SMS.Properties.Resources.User_Group_Man_Woman_96px_1;
            this.btnShowContacts.ImagePosition = 14;
            this.btnShowContacts.ImageZoom = 50;
            this.btnShowContacts.LabelPosition = 34;
            this.btnShowContacts.LabelText = "Ajout Contact";
            this.btnShowContacts.Location = new System.Drawing.Point(84, 109);
            this.btnShowContacts.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnShowContacts.Name = "btnShowContacts";
            this.btnShowContacts.Size = new System.Drawing.Size(82, 77);
            this.btnShowContacts.TabIndex = 38;
            this.btnShowContacts.Click += new System.EventHandler(this.btnShowContacts_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.DimGray;
            this.btnAdd.color = System.Drawing.Color.DimGray;
            this.btnAdd.colorActive = System.Drawing.Color.DarkGray;
            this.btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdd.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Image = global::SMS.Properties.Resources.Plus_48px;
            this.btnAdd.ImagePosition = 14;
            this.btnAdd.ImageZoom = 50;
            this.btnAdd.LabelPosition = 25;
            this.btnAdd.LabelText = "Ajouter";
            this.btnAdd.Location = new System.Drawing.Point(235, 109);
            this.btnAdd.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(82, 77);
            this.btnAdd.TabIndex = 6;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnLast
            // 
            this.btnLast.BackColor = System.Drawing.Color.Transparent;
            this.btnLast.Image = global::SMS.Properties.Resources.Circled_Chevron_last_50px;
            this.btnLast.ImageActive = null;
            this.btnLast.Location = new System.Drawing.Point(723, 61);
            this.btnLast.Name = "btnLast";
            this.btnLast.Size = new System.Drawing.Size(42, 34);
            this.btnLast.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnLast.TabIndex = 26;
            this.btnLast.TabStop = false;
            this.btnLast.Zoom = 10;
            this.btnLast.Click += new System.EventHandler(this.btnLast_Click_1);
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.Color.DimGray;
            this.btnUpdate.color = System.Drawing.Color.DimGray;
            this.btnUpdate.colorActive = System.Drawing.Color.DarkGray;
            this.btnUpdate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpdate.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.ForeColor = System.Drawing.Color.White;
            this.btnUpdate.Image = global::SMS.Properties.Resources.Edit_File_48px;
            this.btnUpdate.ImagePosition = 14;
            this.btnUpdate.ImageZoom = 50;
            this.btnUpdate.LabelPosition = 25;
            this.btnUpdate.LabelText = "Modifier";
            this.btnUpdate.Location = new System.Drawing.Point(393, 109);
            this.btnUpdate.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(82, 77);
            this.btnUpdate.TabIndex = 7;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnFirst
            // 
            this.btnFirst.BackColor = System.Drawing.Color.Transparent;
            this.btnFirst.Image = global::SMS.Properties.Resources.Circled_Chevron_first_50px;
            this.btnFirst.ImageActive = null;
            this.btnFirst.Location = new System.Drawing.Point(533, 61);
            this.btnFirst.Name = "btnFirst";
            this.btnFirst.Size = new System.Drawing.Size(42, 34);
            this.btnFirst.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnFirst.TabIndex = 25;
            this.btnFirst.TabStop = false;
            this.btnFirst.Zoom = 10;
            this.btnFirst.Click += new System.EventHandler(this.btnFirst_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.DimGray;
            this.btnDelete.color = System.Drawing.Color.DimGray;
            this.btnDelete.colorActive = System.Drawing.Color.DarkGray;
            this.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDelete.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Image = global::SMS.Properties.Resources.Delete_48px_1;
            this.btnDelete.ImagePosition = 14;
            this.btnDelete.ImageZoom = 50;
            this.btnDelete.LabelPosition = 25;
            this.btnDelete.LabelText = "Supprimer";
            this.btnDelete.Location = new System.Drawing.Point(551, 109);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(82, 77);
            this.btnDelete.TabIndex = 8;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnVideForm
            // 
            this.btnVideForm.BackColor = System.Drawing.Color.Transparent;
            this.btnVideForm.Image = global::SMS.Properties.Resources.Add_File_48px;
            this.btnVideForm.ImageActive = null;
            this.btnVideForm.Location = new System.Drawing.Point(622, 30);
            this.btnVideForm.Name = "btnVideForm";
            this.btnVideForm.Size = new System.Drawing.Size(55, 59);
            this.btnVideForm.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnVideForm.TabIndex = 24;
            this.btnVideForm.TabStop = false;
            this.btnVideForm.Zoom = 10;
            this.btnVideForm.Click += new System.EventHandler(this.btnVideForm_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.DimGray;
            this.btnSearch.color = System.Drawing.Color.DimGray;
            this.btnSearch.colorActive = System.Drawing.Color.DarkGray;
            this.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearch.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Image = global::SMS.Properties.Resources.Search_48px;
            this.btnSearch.ImagePosition = 14;
            this.btnSearch.ImageZoom = 50;
            this.btnSearch.LabelPosition = 25;
            this.btnSearch.LabelText = "Rechercher";
            this.btnSearch.Location = new System.Drawing.Point(709, 109);
            this.btnSearch.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(82, 77);
            this.btnSearch.TabIndex = 9;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnPrevious
            // 
            this.btnPrevious.BackColor = System.Drawing.Color.Transparent;
            this.btnPrevious.Image = global::SMS.Properties.Resources.Circled_Chevron_Left_50px;
            this.btnPrevious.ImageActive = null;
            this.btnPrevious.Location = new System.Drawing.Point(533, 21);
            this.btnPrevious.Name = "btnPrevious";
            this.btnPrevious.Size = new System.Drawing.Size(42, 34);
            this.btnPrevious.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnPrevious.TabIndex = 23;
            this.btnPrevious.TabStop = false;
            this.btnPrevious.Zoom = 10;
            this.btnPrevious.Click += new System.EventHandler(this.btnPrevious_Click);
            // 
            // btnNext
            // 
            this.btnNext.BackColor = System.Drawing.Color.Transparent;
            this.btnNext.Image = global::SMS.Properties.Resources.Circled_Chevron_Right_50px;
            this.btnNext.ImageActive = null;
            this.btnNext.Location = new System.Drawing.Point(723, 21);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(42, 34);
            this.btnNext.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnNext.TabIndex = 22;
            this.btnNext.TabStop = false;
            this.btnNext.Zoom = 10;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // UCSegment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.Controls.Add(this.mid);
            this.Controls.Add(this.footer);
            this.Controls.Add(this.head);
            this.Name = "UCSegment";
            this.Size = new System.Drawing.Size(883, 428);
            this.Load += new System.EventHandler(this.UCSegment_Load);
            this.head.ResumeLayout(false);
            this.head.PerformLayout();
            this.footer.ResumeLayout(false);
            this.footer.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvContact)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSegment)).EndInit();
            this.mid.ResumeLayout(false);
            this.mid.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnLast)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnFirst)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnVideForm)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnPrevious)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnNext)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel head;
        private System.Windows.Forms.Panel footer;
        private ns1.BunifuMaterialTextbox txtNom;
        private ns1.BunifuCustomLabel bunifuCustomLabel1;
        private ns1.BunifuCustomLabel bunifuCustomLabel2;
        private ns1.BunifuMaterialTextbox txtDateCreation;
        private ns1.BunifuCustomLabel bunifuCustomLabel3;
        private ns1.BunifuTileButton btnSearch;
        private ns1.BunifuTileButton btnDelete;
        private ns1.BunifuTileButton btnUpdate;
        private ns1.BunifuTileButton btnAdd;
        private ns1.BunifuImageButton btnLast;
        private ns1.BunifuImageButton btnFirst;
        private ns1.BunifuImageButton btnVideForm;
        private ns1.BunifuImageButton btnPrevious;
        private ns1.BunifuImageButton btnNext;
        private ns1.BunifuCustomLabel bunifuCustomLabel4;
        private ns1.BunifuMaterialTextbox txtNum;
        private ns1.BunifuCustomLabel lblnum;
        private ns1.BunifuCustomLabel position;
        private ns1.BunifuCustomDataGrid dgvSegment;
        private System.Windows.Forms.Panel mid;
        private ns1.BunifuTileButton btnShowContacts;
        private ns1.BunifuCustomLabel bunifuCustomLabel5;
        private ns1.BunifuCustomDataGrid dgvContact;
        private ns1.BunifuTileButton btnDeleteContactFromSegment;
    }
}
