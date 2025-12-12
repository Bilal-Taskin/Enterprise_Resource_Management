namespace Enterprise_Resource_Management.FormPages
{
    partial class DeleteBill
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
            this.PanelDeleteBillLeft = new System.Windows.Forms.Panel();
            this.comboBoxDeleteBillName = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnDeleteBillShow = new System.Windows.Forms.Button();
            this.comboBoxDeleteBillCategory = new System.Windows.Forms.ComboBox();
            this.pdfViewerDeleteBill = new DevExpress.XtraPdfViewer.PdfViewer();
            this.panelDeleteBillRight = new System.Windows.Forms.Panel();
            this.btnDelteBill = new System.Windows.Forms.Button();
            this.PanelDeleteBillLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panelDeleteBillRight.SuspendLayout();
            this.SuspendLayout();
            // 
            // PanelDeleteBillLeft
            // 
            this.PanelDeleteBillLeft.BackColor = System.Drawing.Color.MistyRose;
            this.PanelDeleteBillLeft.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.PanelDeleteBillLeft.Controls.Add(this.comboBoxDeleteBillName);
            this.PanelDeleteBillLeft.Controls.Add(this.label5);
            this.PanelDeleteBillLeft.Controls.Add(this.label3);
            this.PanelDeleteBillLeft.Controls.Add(this.label2);
            this.PanelDeleteBillLeft.Controls.Add(this.pictureBox1);
            this.PanelDeleteBillLeft.Controls.Add(this.btnDeleteBillShow);
            this.PanelDeleteBillLeft.Controls.Add(this.comboBoxDeleteBillCategory);
            this.PanelDeleteBillLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.PanelDeleteBillLeft.Location = new System.Drawing.Point(0, 0);
            this.PanelDeleteBillLeft.Name = "PanelDeleteBillLeft";
            this.PanelDeleteBillLeft.Size = new System.Drawing.Size(413, 819);
            this.PanelDeleteBillLeft.TabIndex = 4;
            // 
            // comboBoxDeleteBillName
            // 
            this.comboBoxDeleteBillName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxDeleteBillName.Enabled = false;
            this.comboBoxDeleteBillName.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.comboBoxDeleteBillName.FormattingEnabled = true;
            this.comboBoxDeleteBillName.Location = new System.Drawing.Point(60, 466);
            this.comboBoxDeleteBillName.Name = "comboBoxDeleteBillName";
            this.comboBoxDeleteBillName.Size = new System.Drawing.Size(297, 41);
            this.comboBoxDeleteBillName.TabIndex = 12;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.Location = new System.Drawing.Point(54, 420);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(225, 34);
            this.label5.TabIndex = 11;
            this.label5.Text = "Select Bill Name:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(54, 318);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(307, 34);
            this.label3.TabIndex = 7;
            this.label3.Text = "Select Categorie Name:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(113, 198);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(180, 45);
            this.label2.TabIndex = 6;
            this.label2.Text = "Delete Bill";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Enterprise_Resource_Management.Properties.Resources.deleteBill;
            this.pictureBox1.Location = new System.Drawing.Point(121, 64);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(145, 104);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 5;
            this.pictureBox1.TabStop = false;
            // 
            // btnDeleteBillShow
            // 
            this.btnDeleteBillShow.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnDeleteBillShow.Location = new System.Drawing.Point(108, 547);
            this.btnDeleteBillShow.Name = "btnDeleteBillShow";
            this.btnDeleteBillShow.Size = new System.Drawing.Size(171, 55);
            this.btnDeleteBillShow.TabIndex = 3;
            this.btnDeleteBillShow.Text = "Show";
            this.btnDeleteBillShow.UseVisualStyleBackColor = true;
            this.btnDeleteBillShow.Click += new System.EventHandler(this.btnDeleteBillShow_Click);
            // 
            // comboBoxDeleteBillCategory
            // 
            this.comboBoxDeleteBillCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxDeleteBillCategory.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.comboBoxDeleteBillCategory.FormattingEnabled = true;
            this.comboBoxDeleteBillCategory.Location = new System.Drawing.Point(60, 355);
            this.comboBoxDeleteBillCategory.Name = "comboBoxDeleteBillCategory";
            this.comboBoxDeleteBillCategory.Size = new System.Drawing.Size(297, 41);
            this.comboBoxDeleteBillCategory.TabIndex = 0;
            this.comboBoxDeleteBillCategory.SelectedIndexChanged += new System.EventHandler(this.comboBoxDeleteBillCategory_SelectedIndexChanged);
            // 
            // pdfViewerDeleteBill
            // 
            this.pdfViewerDeleteBill.Location = new System.Drawing.Point(24, 22);
            this.pdfViewerDeleteBill.Name = "pdfViewerDeleteBill";
            this.pdfViewerDeleteBill.Size = new System.Drawing.Size(1372, 728);
            this.pdfViewerDeleteBill.TabIndex = 0;
            // 
            // panelDeleteBillRight
            // 
            this.panelDeleteBillRight.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.panelDeleteBillRight.Controls.Add(this.btnDelteBill);
            this.panelDeleteBillRight.Controls.Add(this.pdfViewerDeleteBill);
            this.panelDeleteBillRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDeleteBillRight.Location = new System.Drawing.Point(413, 0);
            this.panelDeleteBillRight.Name = "panelDeleteBillRight";
            this.panelDeleteBillRight.Size = new System.Drawing.Size(1408, 819);
            this.panelDeleteBillRight.TabIndex = 5;
            // 
            // btnDelteBill
            // 
            this.btnDelteBill.BackColor = System.Drawing.Color.Silver;
            this.btnDelteBill.Enabled = false;
            this.btnDelteBill.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnDelteBill.Location = new System.Drawing.Point(589, 756);
            this.btnDelteBill.Name = "btnDelteBill";
            this.btnDelteBill.Size = new System.Drawing.Size(186, 55);
            this.btnDelteBill.TabIndex = 1;
            this.btnDelteBill.Text = "Delete The Bill";
            this.btnDelteBill.UseVisualStyleBackColor = false;
            this.btnDelteBill.Click += new System.EventHandler(this.btnDelteBill_Click);
            // 
            // DeleteBill
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1821, 819);
            this.Controls.Add(this.panelDeleteBillRight);
            this.Controls.Add(this.PanelDeleteBillLeft);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "DeleteBill";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "DeleteBill";
            this.Load += new System.EventHandler(this.DeleteBill_Load);
            this.PanelDeleteBillLeft.ResumeLayout(false);
            this.PanelDeleteBillLeft.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panelDeleteBillRight.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel PanelDeleteBillLeft;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnDeleteBillShow;
        private System.Windows.Forms.ComboBox comboBoxDeleteBillCategory;
        private System.Windows.Forms.ComboBox comboBoxDeleteBillName;
        private DevExpress.XtraPdfViewer.PdfViewer pdfViewerDeleteBill;
        private System.Windows.Forms.Panel panelDeleteBillRight;
        private System.Windows.Forms.Button btnDelteBill;
    }
}