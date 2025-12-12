namespace Enterprise_Resource_Management.FormPages
{
    partial class ShowBill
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
            this.panelShowBillTop = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.comboBoxShowBillName = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.comboBoxShowBillCategory = new System.Windows.Forms.ComboBox();
            this.panelShowBillLeft = new System.Windows.Forms.Panel();
            this.pdfViewerShowBill = new DevExpress.XtraPdfViewer.PdfViewer();
            this.lblProductOfBill = new System.Windows.Forms.Label();
            this.lblProductOfBills = new System.Windows.Forms.Label();
            this.panelShowBillRight = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.textBoxBillDescription = new System.Windows.Forms.TextBox();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblBillName = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.panelShowBillTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panelShowBillLeft.SuspendLayout();
            this.panelShowBillRight.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // panelShowBillTop
            // 
            this.panelShowBillTop.BackColor = System.Drawing.Color.MistyRose;
            this.panelShowBillTop.Controls.Add(this.pictureBox1);
            this.panelShowBillTop.Controls.Add(this.comboBoxShowBillName);
            this.panelShowBillTop.Controls.Add(this.label5);
            this.panelShowBillTop.Controls.Add(this.label3);
            this.panelShowBillTop.Controls.Add(this.comboBoxShowBillCategory);
            this.panelShowBillTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelShowBillTop.Location = new System.Drawing.Point(0, 0);
            this.panelShowBillTop.Name = "panelShowBillTop";
            this.panelShowBillTop.Size = new System.Drawing.Size(1802, 93);
            this.panelShowBillTop.TabIndex = 0;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Enterprise_Resource_Management.Properties.Resources.searching1;
            this.pictureBox1.Location = new System.Drawing.Point(33, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(114, 75);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 15;
            this.pictureBox1.TabStop = false;
            // 
            // comboBoxShowBillName
            // 
            this.comboBoxShowBillName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxShowBillName.Enabled = false;
            this.comboBoxShowBillName.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.comboBoxShowBillName.FormattingEnabled = true;
            this.comboBoxShowBillName.Location = new System.Drawing.Point(865, 46);
            this.comboBoxShowBillName.Name = "comboBoxShowBillName";
            this.comboBoxShowBillName.Size = new System.Drawing.Size(297, 32);
            this.comboBoxShowBillName.TabIndex = 14;
            this.comboBoxShowBillName.SelectedIndexChanged += new System.EventHandler(this.comboBoxShowBillName_SelectedIndexChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.Location = new System.Drawing.Point(932, 19);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(162, 24);
            this.label5.TabIndex = 13;
            this.label5.Text = "Select Bill Name:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(566, 19);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(221, 24);
            this.label3.TabIndex = 9;
            this.label3.Text = "Select Categorie Name:";
            // 
            // comboBoxShowBillCategory
            // 
            this.comboBoxShowBillCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxShowBillCategory.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.comboBoxShowBillCategory.FormattingEnabled = true;
            this.comboBoxShowBillCategory.Location = new System.Drawing.Point(523, 46);
            this.comboBoxShowBillCategory.Name = "comboBoxShowBillCategory";
            this.comboBoxShowBillCategory.Size = new System.Drawing.Size(297, 32);
            this.comboBoxShowBillCategory.TabIndex = 8;
            this.comboBoxShowBillCategory.SelectedIndexChanged += new System.EventHandler(this.comboBoxShowBillCategory_SelectedIndexChanged);
            // 
            // panelShowBillLeft
            // 
            this.panelShowBillLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.panelShowBillLeft.Controls.Add(this.pdfViewerShowBill);
            this.panelShowBillLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelShowBillLeft.Location = new System.Drawing.Point(0, 93);
            this.panelShowBillLeft.Name = "panelShowBillLeft";
            this.panelShowBillLeft.Size = new System.Drawing.Size(832, 724);
            this.panelShowBillLeft.TabIndex = 1;
            // 
            // pdfViewerShowBill
            // 
            this.pdfViewerShowBill.Location = new System.Drawing.Point(6, 3);
            this.pdfViewerShowBill.Name = "pdfViewerShowBill";
            this.pdfViewerShowBill.Size = new System.Drawing.Size(823, 770);
            this.pdfViewerShowBill.TabIndex = 0;
            // 
            // lblProductOfBill
            // 
            this.lblProductOfBill.AutoSize = true;
            this.lblProductOfBill.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblProductOfBill.Location = new System.Drawing.Point(268, 461);
            this.lblProductOfBill.Name = "lblProductOfBill";
            this.lblProductOfBill.Size = new System.Drawing.Size(79, 34);
            this.lblProductOfBill.TabIndex = 7;
            this.lblProductOfBill.Text = "........";
            this.lblProductOfBill.Visible = false;
            // 
            // lblProductOfBills
            // 
            this.lblProductOfBills.AutoSize = true;
            this.lblProductOfBills.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblProductOfBills.Location = new System.Drawing.Point(31, 461);
            this.lblProductOfBills.Name = "lblProductOfBills";
            this.lblProductOfBills.Size = new System.Drawing.Size(238, 34);
            this.lblProductOfBills.TabIndex = 4;
            this.lblProductOfBills.Text = "Name Of Product:";
            this.lblProductOfBills.Visible = false;
            // 
            // panelShowBillRight
            // 
            this.panelShowBillRight.BackColor = System.Drawing.Color.SeaShell;
            this.panelShowBillRight.Controls.Add(this.panel1);
            this.panelShowBillRight.Controls.Add(this.pictureBox2);
            this.panelShowBillRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelShowBillRight.Location = new System.Drawing.Point(832, 93);
            this.panelShowBillRight.Name = "panelShowBillRight";
            this.panelShowBillRight.Size = new System.Drawing.Size(970, 724);
            this.panelShowBillRight.TabIndex = 2;
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.textBoxBillDescription);
            this.panel1.Controls.Add(this.lblProductOfBill);
            this.panel1.Controls.Add(this.dateTimePicker1);
            this.panel1.Controls.Add(this.lblProductOfBills);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.lblBillName);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Location = new System.Drawing.Point(140, 167);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(759, 525);
            this.panel1.TabIndex = 9;
            // 
            // textBoxBillDescription
            // 
            this.textBoxBillDescription.BackColor = System.Drawing.Color.White;
            this.textBoxBillDescription.Enabled = false;
            this.textBoxBillDescription.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.textBoxBillDescription.Location = new System.Drawing.Point(185, 184);
            this.textBoxBillDescription.Multiline = true;
            this.textBoxBillDescription.Name = "textBoxBillDescription";
            this.textBoxBillDescription.ReadOnly = true;
            this.textBoxBillDescription.Size = new System.Drawing.Size(379, 115);
            this.textBoxBillDescription.TabIndex = 7;
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Enabled = false;
            this.dateTimePicker1.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.dateTimePicker1.Location = new System.Drawing.Point(274, 369);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(423, 40);
            this.dateTimePicker1.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(31, 375);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(225, 34);
            this.label1.TabIndex = 0;
            this.label1.Text = "Bill Cut Off Date:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(268, 136);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(196, 34);
            this.label2.TabIndex = 2;
            this.label2.Text = "Bill Description";
            // 
            // lblBillName
            // 
            this.lblBillName.AutoSize = true;
            this.lblBillName.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBillName.Location = new System.Drawing.Point(384, 35);
            this.lblBillName.Name = "lblBillName";
            this.lblBillName.Size = new System.Drawing.Size(71, 34);
            this.lblBillName.TabIndex = 5;
            this.lblBillName.Text = ".......";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.Location = new System.Drawing.Point(249, 35);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(142, 34);
            this.label4.TabIndex = 3;
            this.label4.Text = "Bill Name:";
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::Enterprise_Resource_Management.Properties.Resources.searching2;
            this.pictureBox2.Location = new System.Drawing.Point(441, 26);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(204, 135);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 8;
            this.pictureBox2.TabStop = false;
            // 
            // ShowBill
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1802, 817);
            this.Controls.Add(this.panelShowBillRight);
            this.Controls.Add(this.panelShowBillLeft);
            this.Controls.Add(this.panelShowBillTop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ShowBill";
            this.Text = "ShowBill";
            this.Load += new System.EventHandler(this.ShowBill_Load);
            this.panelShowBillTop.ResumeLayout(false);
            this.panelShowBillTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panelShowBillLeft.ResumeLayout(false);
            this.panelShowBillRight.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelShowBillTop;
        private System.Windows.Forms.Panel panelShowBillLeft;
        private System.Windows.Forms.Panel panelShowBillRight;
        private DevExpress.XtraPdfViewer.PdfViewer pdfViewerShowBill;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox comboBoxShowBillCategory;
        private System.Windows.Forms.ComboBox comboBoxShowBillName;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblProductOfBill;
        private System.Windows.Forms.Label lblBillName;
        private System.Windows.Forms.Label lblProductOfBills;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox textBoxBillDescription;
    }
}