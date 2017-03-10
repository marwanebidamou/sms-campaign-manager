namespace SMS
{
    partial class UCSearchSegment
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UCSearchSegment));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.header = new System.Windows.Forms.Panel();
            this.btnReturnToFrmContact = new ns1.BunifuImageButton();
            this.bunifuCustomLabel2 = new ns1.BunifuCustomLabel();
            this.mid = new System.Windows.Forms.Panel();
            this.bunifuCustomLabel5 = new ns1.BunifuCustomLabel();
            this.switchShearchBtw2dates = new ns1.BunifuiOSSwitch();
            this.panelDate = new System.Windows.Forms.Panel();
            this.bunifuCustomLabel3 = new ns1.BunifuCustomLabel();
            this.bunifuDatepicker1 = new ns1.BunifuDatepicker();
            this.dtpDateNaiss = new ns1.BunifuDatepicker();
            this.bunifuCustomLabel4 = new ns1.BunifuCustomLabel();
            this.txtNom = new ns1.BunifuMaterialTextbox();
            this.bunifuCustomLabel1 = new ns1.BunifuCustomLabel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.dgvSegment = new ns1.BunifuCustomDataGrid();
            this.header.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnReturnToFrmContact)).BeginInit();
            this.mid.SuspendLayout();
            this.panelDate.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSegment)).BeginInit();
            this.SuspendLayout();
            // 
            // header
            // 
            this.header.Controls.Add(this.btnReturnToFrmContact);
            this.header.Controls.Add(this.bunifuCustomLabel2);
            this.header.Dock = System.Windows.Forms.DockStyle.Top;
            this.header.Location = new System.Drawing.Point(0, 0);
            this.header.Name = "header";
            this.header.Size = new System.Drawing.Size(883, 52);
            this.header.TabIndex = 0;
            // 
            // btnReturnToFrmContact
            // 
            this.btnReturnToFrmContact.BackColor = System.Drawing.Color.Transparent;
            this.btnReturnToFrmContact.Image = global::SMS.Properties.Resources.Return_48px;
            this.btnReturnToFrmContact.ImageActive = null;
            this.btnReturnToFrmContact.Location = new System.Drawing.Point(753, 6);
            this.btnReturnToFrmContact.Name = "btnReturnToFrmContact";
            this.btnReturnToFrmContact.Size = new System.Drawing.Size(40, 40);
            this.btnReturnToFrmContact.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnReturnToFrmContact.TabIndex = 4;
            this.btnReturnToFrmContact.TabStop = false;
            this.btnReturnToFrmContact.Zoom = 10;
            this.btnReturnToFrmContact.Click += new System.EventHandler(this.btnReturnToFrmContact_Click);
            // 
            // bunifuCustomLabel2
            // 
            this.bunifuCustomLabel2.AutoSize = true;
            this.bunifuCustomLabel2.Font = new System.Drawing.Font("Century Gothic", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel2.ForeColor = System.Drawing.Color.LightGray;
            this.bunifuCustomLabel2.Location = new System.Drawing.Point(29, 9);
            this.bunifuCustomLabel2.Name = "bunifuCustomLabel2";
            this.bunifuCustomLabel2.Size = new System.Drawing.Size(364, 33);
            this.bunifuCustomLabel2.TabIndex = 3;
            this.bunifuCustomLabel2.Text = "RECHERCHE DES SEGMENTS";
            // 
            // mid
            // 
            this.mid.Controls.Add(this.bunifuCustomLabel5);
            this.mid.Controls.Add(this.switchShearchBtw2dates);
            this.mid.Controls.Add(this.panelDate);
            this.mid.Controls.Add(this.txtNom);
            this.mid.Controls.Add(this.bunifuCustomLabel1);
            this.mid.Controls.Add(this.panel1);
            this.mid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mid.Location = new System.Drawing.Point(0, 52);
            this.mid.Name = "mid";
            this.mid.Size = new System.Drawing.Size(883, 376);
            this.mid.TabIndex = 2;
            this.mid.TabStop = true;
            this.mid.Paint += new System.Windows.Forms.PaintEventHandler(this.mid_Paint);
            // 
            // bunifuCustomLabel5
            // 
            this.bunifuCustomLabel5.AutoSize = true;
            this.bunifuCustomLabel5.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel5.ForeColor = System.Drawing.Color.LightGray;
            this.bunifuCustomLabel5.Location = new System.Drawing.Point(179, 76);
            this.bunifuCustomLabel5.Name = "bunifuCustomLabel5";
            this.bunifuCustomLabel5.Size = new System.Drawing.Size(429, 21);
            this.bunifuCustomLabel5.TabIndex = 21;
            this.bunifuCustomLabel5.Text = "Rechercher segment créer dans une période spécifiée";
            // 
            // switchShearchBtw2dates
            // 
            this.switchShearchBtw2dates.BackColor = System.Drawing.Color.Transparent;
            this.switchShearchBtw2dates.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("switchShearchBtw2dates.BackgroundImage")));
            this.switchShearchBtw2dates.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.switchShearchBtw2dates.Cursor = System.Windows.Forms.Cursors.Hand;
            this.switchShearchBtw2dates.Location = new System.Drawing.Point(614, 74);
            this.switchShearchBtw2dates.Name = "switchShearchBtw2dates";
            this.switchShearchBtw2dates.OffColor = System.Drawing.Color.Gray;
            this.switchShearchBtw2dates.OnColor = System.Drawing.SystemColors.Highlight;
            this.switchShearchBtw2dates.Size = new System.Drawing.Size(43, 25);
            this.switchShearchBtw2dates.TabIndex = 20;
            this.switchShearchBtw2dates.Value = true;
            this.switchShearchBtw2dates.OnValueChange += new System.EventHandler(this.switchShearchBtw2dates_OnValueChange);
            // 
            // panelDate
            // 
            this.panelDate.Controls.Add(this.bunifuCustomLabel3);
            this.panelDate.Controls.Add(this.bunifuDatepicker1);
            this.panelDate.Controls.Add(this.dtpDateNaiss);
            this.panelDate.Controls.Add(this.bunifuCustomLabel4);
            this.panelDate.Location = new System.Drawing.Point(218, 116);
            this.panelDate.Name = "panelDate";
            this.panelDate.Size = new System.Drawing.Size(376, 81);
            this.panelDate.TabIndex = 19;
            this.panelDate.Visible = false;
            // 
            // bunifuCustomLabel3
            // 
            this.bunifuCustomLabel3.AutoSize = true;
            this.bunifuCustomLabel3.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel3.ForeColor = System.Drawing.Color.LightGray;
            this.bunifuCustomLabel3.Location = new System.Drawing.Point(3, 7);
            this.bunifuCustomLabel3.Name = "bunifuCustomLabel3";
            this.bunifuCustomLabel3.Size = new System.Drawing.Size(169, 21);
            this.bunifuCustomLabel3.TabIndex = 8;
            this.bunifuCustomLabel3.Text = "Date Création entre";
            // 
            // bunifuDatepicker1
            // 
            this.bunifuDatepicker1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.bunifuDatepicker1.BorderRadius = 10;
            this.bunifuDatepicker1.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuDatepicker1.ForeColor = System.Drawing.Color.White;
            this.bunifuDatepicker1.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.bunifuDatepicker1.FormatCustom = null;
            this.bunifuDatepicker1.Location = new System.Drawing.Point(176, 38);
            this.bunifuDatepicker1.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.bunifuDatepicker1.Name = "bunifuDatepicker1";
            this.bunifuDatepicker1.Size = new System.Drawing.Size(174, 30);
            this.bunifuDatepicker1.TabIndex = 18;
            this.bunifuDatepicker1.Value = new System.DateTime(2016, 11, 23, 3, 28, 2, 799);
            // 
            // dtpDateNaiss
            // 
            this.dtpDateNaiss.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.dtpDateNaiss.BorderRadius = 10;
            this.dtpDateNaiss.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDateNaiss.ForeColor = System.Drawing.Color.White;
            this.dtpDateNaiss.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDateNaiss.FormatCustom = null;
            this.dtpDateNaiss.Location = new System.Drawing.Point(176, 3);
            this.dtpDateNaiss.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.dtpDateNaiss.Name = "dtpDateNaiss";
            this.dtpDateNaiss.Size = new System.Drawing.Size(174, 30);
            this.dtpDateNaiss.TabIndex = 16;
            this.dtpDateNaiss.Value = new System.DateTime(2016, 11, 23, 3, 28, 2, 799);
            // 
            // bunifuCustomLabel4
            // 
            this.bunifuCustomLabel4.AutoSize = true;
            this.bunifuCustomLabel4.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel4.ForeColor = System.Drawing.Color.LightGray;
            this.bunifuCustomLabel4.Location = new System.Drawing.Point(145, 38);
            this.bunifuCustomLabel4.Name = "bunifuCustomLabel4";
            this.bunifuCustomLabel4.Size = new System.Drawing.Size(27, 21);
            this.bunifuCustomLabel4.TabIndex = 17;
            this.bunifuCustomLabel4.Text = "et";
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
            this.txtNom.Location = new System.Drawing.Point(343, 24);
            this.txtNom.Margin = new System.Windows.Forms.Padding(4);
            this.txtNom.Name = "txtNom";
            this.txtNom.Size = new System.Drawing.Size(242, 30);
            this.txtNom.TabIndex = 7;
            this.txtNom.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // bunifuCustomLabel1
            // 
            this.bunifuCustomLabel1.AutoSize = true;
            this.bunifuCustomLabel1.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel1.ForeColor = System.Drawing.Color.LightGray;
            this.bunifuCustomLabel1.Location = new System.Drawing.Point(214, 33);
            this.bunifuCustomLabel1.Name = "bunifuCustomLabel1";
            this.bunifuCustomLabel1.Size = new System.Drawing.Size(122, 21);
            this.bunifuCustomLabel1.TabIndex = 6;
            this.bunifuCustomLabel1.Text = "Nom Segment";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.dgvSegment);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 203);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(883, 173);
            this.panel1.TabIndex = 0;
            // 
            // dgvSegment
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgvSegment.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvSegment.BackgroundColor = System.Drawing.Color.Gainsboro;
            this.dgvSegment.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvSegment.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.SeaGreen;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.SeaGreen;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvSegment.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvSegment.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSegment.DoubleBuffered = true;
            this.dgvSegment.EnableHeadersVisualStyles = false;
            this.dgvSegment.HeaderBgColor = System.Drawing.Color.SeaGreen;
            this.dgvSegment.HeaderForeColor = System.Drawing.Color.SeaGreen;
            this.dgvSegment.Location = new System.Drawing.Point(35, 8);
            this.dgvSegment.Name = "dgvSegment";
            this.dgvSegment.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvSegment.Size = new System.Drawing.Size(812, 156);
            this.dgvSegment.TabIndex = 20;
            // 
            // UCSearchSegment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.Controls.Add(this.mid);
            this.Controls.Add(this.header);
            this.Name = "UCSearchSegment";
            this.Size = new System.Drawing.Size(883, 428);
            this.header.ResumeLayout(false);
            this.header.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnReturnToFrmContact)).EndInit();
            this.mid.ResumeLayout(false);
            this.mid.PerformLayout();
            this.panelDate.ResumeLayout(false);
            this.panelDate.PerformLayout();
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSegment)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel header;
        private System.Windows.Forms.Panel mid;
        private ns1.BunifuCustomLabel bunifuCustomLabel2;
        private System.Windows.Forms.Panel panel1;
        private ns1.BunifuCustomDataGrid dgvSegment;
        private ns1.BunifuCustomLabel bunifuCustomLabel3;
        private ns1.BunifuMaterialTextbox txtNom;
        private ns1.BunifuCustomLabel bunifuCustomLabel1;
        private ns1.BunifuImageButton btnReturnToFrmContact;
        private ns1.BunifuCustomLabel bunifuCustomLabel5;
        private ns1.BunifuiOSSwitch switchShearchBtw2dates;
        private System.Windows.Forms.Panel panelDate;
        private ns1.BunifuDatepicker bunifuDatepicker1;
        private ns1.BunifuDatepicker dtpDateNaiss;
        private ns1.BunifuCustomLabel bunifuCustomLabel4;
    }
}
