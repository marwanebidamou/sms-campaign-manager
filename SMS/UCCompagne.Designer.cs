namespace SMS
{
    partial class UCCompagne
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            this.header = new System.Windows.Forms.Panel();
            this.foot = new System.Windows.Forms.Panel();
            this.mid = new System.Windows.Forms.Panel();
            this.bunifuCustomLabel2 = new ns1.BunifuCustomLabel();
            this.position = new ns1.BunifuCustomLabel();
            this.bunifuCustomLabel1 = new ns1.BunifuCustomLabel();
            this.txtNum = new ns1.BunifuMaterialTextbox();
            this.txtNom = new ns1.BunifuMaterialTextbox();
            this.lblnum = new ns1.BunifuCustomLabel();
            this.bunifuCustomLabel3 = new ns1.BunifuCustomLabel();
            this.txtDateCreation = new ns1.BunifuMaterialTextbox();
            this.btnAdd = new ns1.BunifuTileButton();
            this.btnLast = new ns1.BunifuImageButton();
            this.btnUpdate = new ns1.BunifuTileButton();
            this.btnFirst = new ns1.BunifuImageButton();
            this.btnVideForm = new ns1.BunifuImageButton();
            this.btnPrevious = new ns1.BunifuImageButton();
            this.btnNext = new ns1.BunifuImageButton();
            this.dgvCampagne = new ns1.BunifuCustomDataGrid();
            this.header.SuspendLayout();
            this.foot.SuspendLayout();
            this.mid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnLast)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnFirst)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnVideForm)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnPrevious)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnNext)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCampagne)).BeginInit();
            this.SuspendLayout();
            // 
            // header
            // 
            this.header.Controls.Add(this.bunifuCustomLabel2);
            this.header.Dock = System.Windows.Forms.DockStyle.Top;
            this.header.Location = new System.Drawing.Point(0, 0);
            this.header.Name = "header";
            this.header.Size = new System.Drawing.Size(883, 50);
            this.header.TabIndex = 0;
            // 
            // foot
            // 
            this.foot.Controls.Add(this.dgvCampagne);
            this.foot.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.foot.Location = new System.Drawing.Point(0, 248);
            this.foot.Name = "foot";
            this.foot.Size = new System.Drawing.Size(883, 180);
            this.foot.TabIndex = 1;
            // 
            // mid
            // 
            this.mid.Controls.Add(this.btnAdd);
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
            this.mid.Controls.Add(this.btnVideForm);
            this.mid.Controls.Add(this.btnPrevious);
            this.mid.Controls.Add(this.btnNext);
            this.mid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mid.Location = new System.Drawing.Point(0, 50);
            this.mid.Name = "mid";
            this.mid.Size = new System.Drawing.Size(883, 198);
            this.mid.TabIndex = 2;
            this.mid.Paint += new System.Windows.Forms.PaintEventHandler(this.mid_Paint);
            // 
            // bunifuCustomLabel2
            // 
            this.bunifuCustomLabel2.AutoSize = true;
            this.bunifuCustomLabel2.Font = new System.Drawing.Font("Century Gothic", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel2.ForeColor = System.Drawing.Color.LightGray;
            this.bunifuCustomLabel2.Location = new System.Drawing.Point(29, 9);
            this.bunifuCustomLabel2.Name = "bunifuCustomLabel2";
            this.bunifuCustomLabel2.Size = new System.Drawing.Size(350, 33);
            this.bunifuCustomLabel2.TabIndex = 3;
            this.bunifuCustomLabel2.Text = "GESTION DES COMPAGNE";
            // 
            // position
            // 
            this.position.AutoSize = true;
            this.position.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.position.ForeColor = System.Drawing.Color.LightGray;
            this.position.Location = new System.Drawing.Point(624, 97);
            this.position.Name = "position";
            this.position.Size = new System.Drawing.Size(35, 21);
            this.position.TabIndex = 54;
            this.position.Text = "0/0";
            this.position.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // bunifuCustomLabel1
            // 
            this.bunifuCustomLabel1.AutoSize = true;
            this.bunifuCustomLabel1.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel1.ForeColor = System.Drawing.Color.LightGray;
            this.bunifuCustomLabel1.Location = new System.Drawing.Point(89, 35);
            this.bunifuCustomLabel1.Name = "bunifuCustomLabel1";
            this.bunifuCustomLabel1.Size = new System.Drawing.Size(142, 21);
            this.bunifuCustomLabel1.TabIndex = 39;
            this.bunifuCustomLabel1.Text = "Nom Compagne";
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
            this.txtNum.Location = new System.Drawing.Point(628, 4);
            this.txtNum.Margin = new System.Windows.Forms.Padding(4);
            this.txtNum.Name = "txtNum";
            this.txtNum.Size = new System.Drawing.Size(38, 25);
            this.txtNum.TabIndex = 53;
            this.txtNum.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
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
            this.txtNom.Location = new System.Drawing.Point(233, 20);
            this.txtNom.Margin = new System.Windows.Forms.Padding(4);
            this.txtNom.Name = "txtNom";
            this.txtNom.Size = new System.Drawing.Size(242, 30);
            this.txtNom.TabIndex = 40;
            this.txtNom.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // lblnum
            // 
            this.lblnum.AutoSize = true;
            this.lblnum.Enabled = false;
            this.lblnum.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblnum.ForeColor = System.Drawing.Color.LightGray;
            this.lblnum.Location = new System.Drawing.Point(604, 12);
            this.lblnum.Name = "lblnum";
            this.lblnum.Size = new System.Drawing.Size(21, 17);
            this.lblnum.TabIndex = 52;
            this.lblnum.Text = "ID";
            // 
            // bunifuCustomLabel3
            // 
            this.bunifuCustomLabel3.AutoSize = true;
            this.bunifuCustomLabel3.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel3.ForeColor = System.Drawing.Color.LightGray;
            this.bunifuCustomLabel3.Location = new System.Drawing.Point(106, 89);
            this.bunifuCustomLabel3.Name = "bunifuCustomLabel3";
            this.bunifuCustomLabel3.Size = new System.Drawing.Size(123, 21);
            this.bunifuCustomLabel3.TabIndex = 41;
            this.bunifuCustomLabel3.Text = "Date Création";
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
            this.txtDateCreation.Location = new System.Drawing.Point(233, 76);
            this.txtDateCreation.Margin = new System.Windows.Forms.Padding(4);
            this.txtDateCreation.Name = "txtDateCreation";
            this.txtDateCreation.Size = new System.Drawing.Size(242, 30);
            this.txtDateCreation.TabIndex = 42;
            this.txtDateCreation.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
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
            this.btnAdd.Location = new System.Drawing.Point(320, 114);
            this.btnAdd.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(82, 77);
            this.btnAdd.TabIndex = 43;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnLast
            // 
            this.btnLast.BackColor = System.Drawing.Color.Transparent;
            this.btnLast.Image = global::SMS.Properties.Resources.Circled_Chevron_last_50px;
            this.btnLast.ImageActive = null;
            this.btnLast.Location = new System.Drawing.Point(715, 66);
            this.btnLast.Name = "btnLast";
            this.btnLast.Size = new System.Drawing.Size(42, 34);
            this.btnLast.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnLast.TabIndex = 51;
            this.btnLast.TabStop = false;
            this.btnLast.Zoom = 10;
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
            this.btnUpdate.Location = new System.Drawing.Point(478, 114);
            this.btnUpdate.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(82, 77);
            this.btnUpdate.TabIndex = 44;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnFirst
            // 
            this.btnFirst.BackColor = System.Drawing.Color.Transparent;
            this.btnFirst.Image = global::SMS.Properties.Resources.Circled_Chevron_first_50px;
            this.btnFirst.ImageActive = null;
            this.btnFirst.Location = new System.Drawing.Point(525, 66);
            this.btnFirst.Name = "btnFirst";
            this.btnFirst.Size = new System.Drawing.Size(42, 34);
            this.btnFirst.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnFirst.TabIndex = 50;
            this.btnFirst.TabStop = false;
            this.btnFirst.Zoom = 10;
            // 
            // btnVideForm
            // 
            this.btnVideForm.BackColor = System.Drawing.Color.Transparent;
            this.btnVideForm.Image = global::SMS.Properties.Resources.Add_File_48px;
            this.btnVideForm.ImageActive = null;
            this.btnVideForm.Location = new System.Drawing.Point(614, 35);
            this.btnVideForm.Name = "btnVideForm";
            this.btnVideForm.Size = new System.Drawing.Size(55, 59);
            this.btnVideForm.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnVideForm.TabIndex = 49;
            this.btnVideForm.TabStop = false;
            this.btnVideForm.Zoom = 10;
            this.btnVideForm.Click += new System.EventHandler(this.btnVideForm_Click);
            // 
            // btnPrevious
            // 
            this.btnPrevious.BackColor = System.Drawing.Color.Transparent;
            this.btnPrevious.Image = global::SMS.Properties.Resources.Circled_Chevron_Left_50px;
            this.btnPrevious.ImageActive = null;
            this.btnPrevious.Location = new System.Drawing.Point(525, 26);
            this.btnPrevious.Name = "btnPrevious";
            this.btnPrevious.Size = new System.Drawing.Size(42, 34);
            this.btnPrevious.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnPrevious.TabIndex = 48;
            this.btnPrevious.TabStop = false;
            this.btnPrevious.Zoom = 10;
            // 
            // btnNext
            // 
            this.btnNext.BackColor = System.Drawing.Color.Transparent;
            this.btnNext.Image = global::SMS.Properties.Resources.Circled_Chevron_Right_50px;
            this.btnNext.ImageActive = null;
            this.btnNext.Location = new System.Drawing.Point(715, 26);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(42, 34);
            this.btnNext.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnNext.TabIndex = 47;
            this.btnNext.TabStop = false;
            this.btnNext.Zoom = 10;
            // 
            // dgvCampagne
            // 
            this.dgvCampagne.AllowUserToAddRows = false;
            this.dgvCampagne.AllowUserToDeleteRows = false;
            dataGridViewCellStyle11.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgvCampagne.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle11;
            this.dgvCampagne.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCampagne.BackgroundColor = System.Drawing.Color.Gainsboro;
            this.dgvCampagne.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvCampagne.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle12.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            dataGridViewCellStyle12.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle12.ForeColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle12.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle12.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvCampagne.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle12;
            this.dgvCampagne.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCampagne.DoubleBuffered = true;
            this.dgvCampagne.EnableHeadersVisualStyles = false;
            this.dgvCampagne.HeaderBgColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.dgvCampagne.HeaderForeColor = System.Drawing.SystemColors.Highlight;
            this.dgvCampagne.Location = new System.Drawing.Point(76, 8);
            this.dgvCampagne.MultiSelect = false;
            this.dgvCampagne.Name = "dgvCampagne";
            this.dgvCampagne.ReadOnly = true;
            this.dgvCampagne.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvCampagne.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCampagne.Size = new System.Drawing.Size(707, 162);
            this.dgvCampagne.TabIndex = 21;
            // 
            // UCCompagne
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.Controls.Add(this.mid);
            this.Controls.Add(this.foot);
            this.Controls.Add(this.header);
            this.Name = "UCCompagne";
            this.Size = new System.Drawing.Size(883, 428);
            this.header.ResumeLayout(false);
            this.header.PerformLayout();
            this.foot.ResumeLayout(false);
            this.mid.ResumeLayout(false);
            this.mid.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnLast)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnFirst)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnVideForm)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnPrevious)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnNext)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCampagne)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel header;
        private System.Windows.Forms.Panel foot;
        private System.Windows.Forms.Panel mid;
        private ns1.BunifuCustomLabel bunifuCustomLabel2;
        private ns1.BunifuTileButton btnAdd;
        private ns1.BunifuCustomLabel position;
        private ns1.BunifuCustomLabel bunifuCustomLabel1;
        private ns1.BunifuMaterialTextbox txtNum;
        private ns1.BunifuMaterialTextbox txtNom;
        private ns1.BunifuCustomLabel lblnum;
        private ns1.BunifuCustomLabel bunifuCustomLabel3;
        private ns1.BunifuMaterialTextbox txtDateCreation;
        private ns1.BunifuImageButton btnLast;
        private ns1.BunifuTileButton btnUpdate;
        private ns1.BunifuImageButton btnFirst;
        private ns1.BunifuImageButton btnVideForm;
        private ns1.BunifuImageButton btnPrevious;
        private ns1.BunifuImageButton btnNext;
        private ns1.BunifuCustomDataGrid dgvCampagne;
    }
}
