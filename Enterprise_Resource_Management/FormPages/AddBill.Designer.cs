namespace Enterprise_Resource_Management.FormPages
{
    partial class AddBill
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
            this.comboBoxBillCategory = new System.Windows.Forms.ComboBox();
            this.pdfViewerAddBill = new DevExpress.XtraPdfViewer.PdfViewer();
            this.btnBillFile = new System.Windows.Forms.Button();
            this.panelAddBillLeft = new System.Windows.Forms.Panel();
            this.textBoxBillDescripton = new System.Windows.Forms.TextBox();
            this.textBoxBillName = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.panelCreateNewBillCategorie = new System.Windows.Forms.Panel();
            this.btnOK = new System.Windows.Forms.Button();
            this.textBoxCreateNewBillCategorie = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.buttonConfirm = new System.Windows.Forms.Button();
            this.panelAddBillRight = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panelAddBillLeft.SuspendLayout();
            this.panelCreateNewBillCategorie.SuspendLayout();
            this.panelAddBillRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // comboBoxBillCategory
            // 
            this.comboBoxBillCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxBillCategory.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.comboBoxBillCategory.FormattingEnabled = true;
            this.comboBoxBillCategory.Location = new System.Drawing.Point(70, 126);
            this.comboBoxBillCategory.Name = "comboBoxBillCategory";
            this.comboBoxBillCategory.Size = new System.Drawing.Size(297, 41);
            this.comboBoxBillCategory.TabIndex = 0;
            // 
            // pdfViewerAddBill
            // 
            this.pdfViewerAddBill.Location = new System.Drawing.Point(97, 0);
            this.pdfViewerAddBill.Name = "pdfViewerAddBill";
            this.pdfViewerAddBill.Size = new System.Drawing.Size(1085, 748);
            this.pdfViewerAddBill.TabIndex = 1;
            // 
            // btnBillFile
            // 
            this.btnBillFile.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnBillFile.Location = new System.Drawing.Point(70, 395);
            this.btnBillFile.Name = "btnBillFile";
            this.btnBillFile.Size = new System.Drawing.Size(297, 49);
            this.btnBillFile.TabIndex = 2;
            this.btnBillFile.Text = "Select Bill File";
            this.btnBillFile.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBillFile.UseVisualStyleBackColor = true;
            this.btnBillFile.Click += new System.EventHandler(this.btnBillFile_Click);
            // 
            // panelAddBillLeft
            // 
            this.panelAddBillLeft.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelAddBillLeft.Controls.Add(this.textBoxBillDescripton);
            this.panelAddBillLeft.Controls.Add(this.textBoxBillName);
            this.panelAddBillLeft.Controls.Add(this.label5);
            this.panelAddBillLeft.Controls.Add(this.label4);
            this.panelAddBillLeft.Controls.Add(this.label3);
            this.panelAddBillLeft.Controls.Add(this.label2);
            this.panelAddBillLeft.Controls.Add(this.pictureBox1);
            this.panelAddBillLeft.Controls.Add(this.panelCreateNewBillCategorie);
            this.panelAddBillLeft.Controls.Add(this.buttonConfirm);
            this.panelAddBillLeft.Controls.Add(this.btnBillFile);
            this.panelAddBillLeft.Controls.Add(this.comboBoxBillCategory);
            this.panelAddBillLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelAddBillLeft.Location = new System.Drawing.Point(0, 0);
            this.panelAddBillLeft.Name = "panelAddBillLeft";
            this.panelAddBillLeft.Size = new System.Drawing.Size(450, 752);
            this.panelAddBillLeft.TabIndex = 3;
            // 
            // textBoxBillDescripton
            // 
            this.textBoxBillDescripton.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.textBoxBillDescripton.Location = new System.Drawing.Point(70, 317);
            this.textBoxBillDescripton.Multiline = true;
            this.textBoxBillDescripton.Name = "textBoxBillDescripton";
            this.textBoxBillDescripton.Size = new System.Drawing.Size(297, 45);
            this.textBoxBillDescripton.TabIndex = 13;
            // 
            // textBoxBillName
            // 
            this.textBoxBillName.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.textBoxBillName.Location = new System.Drawing.Point(70, 222);
            this.textBoxBillName.Name = "textBoxBillName";
            this.textBoxBillName.Size = new System.Drawing.Size(297, 40);
            this.textBoxBillName.TabIndex = 12;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.Location = new System.Drawing.Point(64, 185);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(216, 34);
            this.label5.TabIndex = 11;
            this.label5.Text = "Write Bill Name:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.Location = new System.Drawing.Point(64, 280);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(274, 34);
            this.label4.TabIndex = 9;
            this.label4.Text = "Write Bill Descripton:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(64, 89);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(307, 34);
            this.label3.TabIndex = 7;
            this.label3.Text = "Select Categorie Name:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(121, 28);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(170, 34);
            this.label2.TabIndex = 6;
            this.label2.Text = "Add New Bill";
            // 
            // panelCreateNewBillCategorie
            // 
            this.panelCreateNewBillCategorie.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.panelCreateNewBillCategorie.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelCreateNewBillCategorie.Controls.Add(this.btnOK);
            this.panelCreateNewBillCategorie.Controls.Add(this.textBoxCreateNewBillCategorie);
            this.panelCreateNewBillCategorie.Controls.Add(this.label1);
            this.panelCreateNewBillCategorie.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelCreateNewBillCategorie.Location = new System.Drawing.Point(0, 531);
            this.panelCreateNewBillCategorie.Name = "panelCreateNewBillCategorie";
            this.panelCreateNewBillCategorie.Size = new System.Drawing.Size(448, 219);
            this.panelCreateNewBillCategorie.TabIndex = 4;
            // 
            // btnOK
            // 
            this.btnOK.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnOK.Location = new System.Drawing.Point(313, 114);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(57, 35);
            this.btnOK.TabIndex = 2;
            this.btnOK.Text = "OK";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // textBoxCreateNewBillCategorie
            // 
            this.textBoxCreateNewBillCategorie.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.textBoxCreateNewBillCategorie.Location = new System.Drawing.Point(46, 114);
            this.textBoxCreateNewBillCategorie.Name = "textBoxCreateNewBillCategorie";
            this.textBoxCreateNewBillCategorie.Size = new System.Drawing.Size(260, 35);
            this.textBoxCreateNewBillCategorie.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(40, 51);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(330, 34);
            this.label1.TabIndex = 0;
            this.label1.Text = "Create New Bill Categorie";
            // 
            // buttonConfirm
            // 
            this.buttonConfirm.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.buttonConfirm.Location = new System.Drawing.Point(127, 459);
            this.buttonConfirm.Name = "buttonConfirm";
            this.buttonConfirm.Size = new System.Drawing.Size(171, 55);
            this.buttonConfirm.TabIndex = 3;
            this.buttonConfirm.Text = "Confirm";
            this.buttonConfirm.UseVisualStyleBackColor = true;
            this.buttonConfirm.Click += new System.EventHandler(this.buttonConfirm_Click);
            // 
            // panelAddBillRight
            // 
            this.panelAddBillRight.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.panelAddBillRight.Controls.Add(this.pdfViewerAddBill);
            this.panelAddBillRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelAddBillRight.Location = new System.Drawing.Point(450, 0);
            this.panelAddBillRight.Name = "panelAddBillRight";
            this.panelAddBillRight.Size = new System.Drawing.Size(1228, 752);
            this.panelAddBillRight.TabIndex = 4;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Enterprise_Resource_Management.Properties.Resources.addbill;
            this.pictureBox1.Location = new System.Drawing.Point(28, 11);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(56, 66);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 5;
            this.pictureBox1.TabStop = false;
            // 
            // AddBill
            // 
            this.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.Appearance.Options.UseBackColor = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1678, 752);
            this.Controls.Add(this.panelAddBillRight);
            this.Controls.Add(this.panelAddBillLeft);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AddBill";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AddBill";
            this.Load += new System.EventHandler(this.AddBill_Load);
            this.panelAddBillLeft.ResumeLayout(false);
            this.panelAddBillLeft.PerformLayout();
            this.panelCreateNewBillCategorie.ResumeLayout(false);
            this.panelCreateNewBillCategorie.PerformLayout();
            this.panelAddBillRight.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ComboBox comboBoxBillCategory;
        private DevExpress.XtraPdfViewer.PdfViewer pdfViewerAddBill;
        private System.Windows.Forms.Button btnBillFile;
        private System.Windows.Forms.Panel panelAddBillLeft;
        private System.Windows.Forms.Button buttonConfirm;
        private System.Windows.Forms.Panel panelAddBillRight;
        private System.Windows.Forms.Panel panelCreateNewBillCategorie;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.TextBox textBoxCreateNewBillCategorie;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textBoxBillDescripton;
        private System.Windows.Forms.TextBox textBoxBillName;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
    }
}