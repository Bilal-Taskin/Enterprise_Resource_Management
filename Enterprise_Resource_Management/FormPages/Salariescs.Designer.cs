namespace Enterprise_Resource_Management.FormPages
{
    partial class Salariescs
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.panelSalaryInfo = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.dataGridViewSalryInfo = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.comboBoxEmployeeName = new System.Windows.Forms.ComboBox();
            this.numericUpDownCurretnSalary = new System.Windows.Forms.NumericUpDown();
            this.numericUpDownUpdateSalary = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.btnConfirm = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel1.SuspendLayout();
            this.panelSalaryInfo.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSalryInfo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownCurretnSalary)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownUpdateSalary)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1558, 83);
            this.panel1.TabIndex = 0;
            // 
            // panelSalaryInfo
            // 
            this.panelSalaryInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelSalaryInfo.Controls.Add(this.dataGridViewSalryInfo);
            this.panelSalaryInfo.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelSalaryInfo.Location = new System.Drawing.Point(791, 83);
            this.panelSalaryInfo.Name = "panelSalaryInfo";
            this.panelSalaryInfo.Size = new System.Drawing.Size(767, 588);
            this.panelSalaryInfo.TabIndex = 1;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.pictureBox1);
            this.panel2.Controls.Add(this.btnConfirm);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.numericUpDownUpdateSalary);
            this.panel2.Controls.Add(this.numericUpDownCurretnSalary);
            this.panel2.Controls.Add(this.comboBoxEmployeeName);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(0, 83);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(791, 588);
            this.panel2.TabIndex = 2;
            // 
            // dataGridViewSalryInfo
            // 
            this.dataGridViewSalryInfo.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.dataGridViewSalryInfo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewSalryInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewSalryInfo.Location = new System.Drawing.Point(0, 0);
            this.dataGridViewSalryInfo.Name = "dataGridViewSalryInfo";
            this.dataGridViewSalryInfo.RowHeadersWidth = 51;
            this.dataGridViewSalryInfo.RowTemplate.Height = 24;
            this.dataGridViewSalryInfo.Size = new System.Drawing.Size(765, 586);
            this.dataGridViewSalryInfo.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(224, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(329, 41);
            this.label1.TabIndex = 0;
            this.label1.Text = "Salary determination";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(1140, 23);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(312, 41);
            this.label2.TabIndex = 1;
            this.label2.Text = "Salary Informations";
            // 
            // comboBoxEmployeeName
            // 
            this.comboBoxEmployeeName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxEmployeeName.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.comboBoxEmployeeName.FormattingEnabled = true;
            this.comboBoxEmployeeName.Location = new System.Drawing.Point(549, 267);
            this.comboBoxEmployeeName.Name = "comboBoxEmployeeName";
            this.comboBoxEmployeeName.Size = new System.Drawing.Size(225, 36);
            this.comboBoxEmployeeName.TabIndex = 0;
            this.comboBoxEmployeeName.SelectedIndexChanged += new System.EventHandler(this.comboBoxEmployeeName_SelectedIndexChanged);
            // 
            // numericUpDownCurretnSalary
            // 
            this.numericUpDownCurretnSalary.Enabled = false;
            this.numericUpDownCurretnSalary.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.numericUpDownCurretnSalary.Location = new System.Drawing.Point(366, 341);
            this.numericUpDownCurretnSalary.Maximum = new decimal(new int[] {
            999999,
            0,
            0,
            0});
            this.numericUpDownCurretnSalary.Name = "numericUpDownCurretnSalary";
            this.numericUpDownCurretnSalary.Size = new System.Drawing.Size(147, 32);
            this.numericUpDownCurretnSalary.TabIndex = 1;
            // 
            // numericUpDownUpdateSalary
            // 
            this.numericUpDownUpdateSalary.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.numericUpDownUpdateSalary.Location = new System.Drawing.Point(379, 404);
            this.numericUpDownUpdateSalary.Maximum = new decimal(new int[] {
            9999999,
            0,
            0,
            0});
            this.numericUpDownUpdateSalary.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDownUpdateSalary.Name = "numericUpDownUpdateSalary";
            this.numericUpDownUpdateSalary.Size = new System.Drawing.Size(134, 32);
            this.numericUpDownUpdateSalary.TabIndex = 2;
            this.numericUpDownUpdateSalary.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(169, 267);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(384, 34);
            this.label3.TabIndex = 2;
            this.label3.Text = "Select Employee User Name: ";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.Location = new System.Drawing.Point(166, 339);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(212, 34);
            this.label4.TabIndex = 3;
            this.label4.Text = "Current Salary: ";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.Location = new System.Drawing.Point(166, 404);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(206, 34);
            this.label5.TabIndex = 4;
            this.label5.Text = "Update Salary: ";
            // 
            // btnConfirm
            // 
            this.btnConfirm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnConfirm.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnConfirm.Location = new System.Drawing.Point(348, 521);
            this.btnConfirm.Name = "btnConfirm";
            this.btnConfirm.Size = new System.Drawing.Size(165, 55);
            this.btnConfirm.TabIndex = 5;
            this.btnConfirm.Text = "Confirm ";
            this.btnConfirm.UseVisualStyleBackColor = false;
            this.btnConfirm.Click += new System.EventHandler(this.btnConfirm_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Enterprise_Resource_Management.Properties.Resources.handshake1;
            this.pictureBox1.Location = new System.Drawing.Point(314, 69);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(184, 144);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 6;
            this.pictureBox1.TabStop = false;
            // 
            // Salariescs
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1558, 671);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panelSalaryInfo);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Salariescs";
            this.Text = "Salariescs";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Salariescs_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panelSalaryInfo.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSalryInfo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownCurretnSalary)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownUpdateSalary)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panelSalaryInfo;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dataGridViewSalryInfo;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.NumericUpDown numericUpDownUpdateSalary;
        private System.Windows.Forms.NumericUpDown numericUpDownCurretnSalary;
        private System.Windows.Forms.ComboBox comboBoxEmployeeName;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnConfirm;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}