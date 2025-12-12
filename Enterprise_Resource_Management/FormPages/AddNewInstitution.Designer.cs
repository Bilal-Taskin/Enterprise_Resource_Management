namespace Enterprise_Resource_Management.FormPages
{
    partial class AddNewInstitution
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
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.dataGridViewInstitutionInfos = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.textBoxInstitutionName = new System.Windows.Forms.TextBox();
            this.textBoxInstitutionManager = new System.Windows.Forms.TextBox();
            this.numericUpDownInstitutionFloor = new System.Windows.Forms.NumericUpDown();
            this.dateTimePickerVisitEnd = new System.Windows.Forms.DateTimePicker();
            this.dateTimePickerVisitStar = new System.Windows.Forms.DateTimePicker();
            this.buttonAdd = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewInstitutionInfos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownInstitutionFloor)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1737, 100);
            this.panel1.TabIndex = 0;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.buttonAdd);
            this.panel2.Controls.Add(this.dateTimePickerVisitStar);
            this.panel2.Controls.Add(this.dateTimePickerVisitEnd);
            this.panel2.Controls.Add(this.numericUpDownInstitutionFloor);
            this.panel2.Controls.Add(this.textBoxInstitutionManager);
            this.panel2.Controls.Add(this.textBoxInstitutionName);
            this.panel2.Controls.Add(this.label6);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(758, 100);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(979, 632);
            this.panel2.TabIndex = 1;
            // 
            // panel3
            // 
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.dataGridViewInstitutionInfos);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel3.Location = new System.Drawing.Point(0, 100);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(758, 632);
            this.panel3.TabIndex = 1;
            // 
            // dataGridViewInstitutionInfos
            // 
            this.dataGridViewInstitutionInfos.AllowUserToAddRows = false;
            this.dataGridViewInstitutionInfos.AllowUserToDeleteRows = false;
            this.dataGridViewInstitutionInfos.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewInstitutionInfos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewInstitutionInfos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewInstitutionInfos.Location = new System.Drawing.Point(0, 0);
            this.dataGridViewInstitutionInfos.Name = "dataGridViewInstitutionInfos";
            this.dataGridViewInstitutionInfos.ReadOnly = true;
            this.dataGridViewInstitutionInfos.RowHeadersWidth = 51;
            this.dataGridViewInstitutionInfos.RowTemplate.Height = 24;
            this.dataGridViewInstitutionInfos.Size = new System.Drawing.Size(756, 630);
            this.dataGridViewInstitutionInfos.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(976, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(529, 41);
            this.label1.TabIndex = 0;
            this.label1.Text = "Ziyaret Edilebilir Yeni Kurum Ekle ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(252, 197);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(176, 36);
            this.label2.TabIndex = 1;
            this.label2.Text = " Kurum Kat:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(257, 123);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(183, 36);
            this.label3.TabIndex = 2;
            this.label3.Text = " Kurum Adı: ";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.Location = new System.Drawing.Point(254, 271);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(272, 36);
            this.label4.TabIndex = 3;
            this.label4.Text = " Kurum Sorumlusu:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.Location = new System.Drawing.Point(264, 352);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(320, 36);
            this.label5.TabIndex = 4;
            this.label5.Text = "Ziyaret Başlangıç Saat:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label6.Location = new System.Drawing.Point(261, 434);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(250, 36);
            this.label6.TabIndex = 5;
            this.label6.Text = "Ziyaret Bitiş Saat:";
            // 
            // textBoxInstitutionName
            // 
            this.textBoxInstitutionName.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.textBoxInstitutionName.Location = new System.Drawing.Point(434, 120);
            this.textBoxInstitutionName.MaxLength = 30;
            this.textBoxInstitutionName.Name = "textBoxInstitutionName";
            this.textBoxInstitutionName.Size = new System.Drawing.Size(326, 44);
            this.textBoxInstitutionName.TabIndex = 6;
            // 
            // textBoxInstitutionManager
            // 
            this.textBoxInstitutionManager.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.textBoxInstitutionManager.Location = new System.Drawing.Point(532, 268);
            this.textBoxInstitutionManager.MaxLength = 30;
            this.textBoxInstitutionManager.Name = "textBoxInstitutionManager";
            this.textBoxInstitutionManager.Size = new System.Drawing.Size(326, 44);
            this.textBoxInstitutionManager.TabIndex = 7;
            this.textBoxInstitutionManager.Text = "sadd";
            // 
            // numericUpDownInstitutionFloor
            // 
            this.numericUpDownInstitutionFloor.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.numericUpDownInstitutionFloor.Location = new System.Drawing.Point(434, 195);
            this.numericUpDownInstitutionFloor.Maximum = new decimal(new int[] {
            7,
            0,
            0,
            0});
            this.numericUpDownInstitutionFloor.Name = "numericUpDownInstitutionFloor";
            this.numericUpDownInstitutionFloor.Size = new System.Drawing.Size(109, 44);
            this.numericUpDownInstitutionFloor.TabIndex = 8;
            // 
            // dateTimePickerVisitEnd
            // 
            this.dateTimePickerVisitEnd.CustomFormat = "\"HH:mm\"";
            this.dateTimePickerVisitEnd.DropDownAlign = System.Windows.Forms.LeftRightAlignment.Right;
            this.dateTimePickerVisitEnd.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.dateTimePickerVisitEnd.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePickerVisitEnd.Location = new System.Drawing.Point(517, 434);
            this.dateTimePickerVisitEnd.Name = "dateTimePickerVisitEnd";
            this.dateTimePickerVisitEnd.ShowUpDown = true;
            this.dateTimePickerVisitEnd.Size = new System.Drawing.Size(134, 44);
            this.dateTimePickerVisitEnd.TabIndex = 9;
            this.dateTimePickerVisitEnd.Value = new System.DateTime(2025, 6, 21, 0, 0, 0, 0);
            // 
            // dateTimePickerVisitStar
            // 
            this.dateTimePickerVisitStar.CustomFormat = "\"HH:mm\"";
            this.dateTimePickerVisitStar.DropDownAlign = System.Windows.Forms.LeftRightAlignment.Right;
            this.dateTimePickerVisitStar.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.dateTimePickerVisitStar.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePickerVisitStar.Location = new System.Drawing.Point(590, 352);
            this.dateTimePickerVisitStar.Name = "dateTimePickerVisitStar";
            this.dateTimePickerVisitStar.ShowUpDown = true;
            this.dateTimePickerVisitStar.Size = new System.Drawing.Size(134, 44);
            this.dateTimePickerVisitStar.TabIndex = 10;
            this.dateTimePickerVisitStar.Value = new System.DateTime(2025, 6, 21, 0, 0, 0, 0);
            // 
            // buttonAdd
            // 
            this.buttonAdd.BackColor = System.Drawing.Color.Silver;
            this.buttonAdd.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.buttonAdd.Location = new System.Drawing.Point(472, 521);
            this.buttonAdd.Name = "buttonAdd";
            this.buttonAdd.Size = new System.Drawing.Size(136, 46);
            this.buttonAdd.TabIndex = 11;
            this.buttonAdd.Text = "ADD\r\n";
            this.buttonAdd.UseVisualStyleBackColor = false;
            this.buttonAdd.Click += new System.EventHandler(this.buttonAdd_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Tahoma", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label7.Location = new System.Drawing.Point(159, 27);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(366, 41);
            this.label7.TabIndex = 1;
            this.label7.Text = "Mevcut Kurum Bilgileri ";
            // 
            // AddNewInstitution
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1737, 732);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AddNewInstitution";
            this.Text = "AddNewInstitution";
            this.Load += new System.EventHandler(this.AddNewInstitution_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewInstitutionInfos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownInstitutionFloor)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.DataGridView dataGridViewInstitutionInfos;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBoxInstitutionManager;
        private System.Windows.Forms.TextBox textBoxInstitutionName;
        private System.Windows.Forms.NumericUpDown numericUpDownInstitutionFloor;
        private System.Windows.Forms.DateTimePicker dateTimePickerVisitEnd;
        private System.Windows.Forms.DateTimePicker dateTimePickerVisitStar;
        private System.Windows.Forms.Button buttonAdd;
        private System.Windows.Forms.Label label7;
    }
}