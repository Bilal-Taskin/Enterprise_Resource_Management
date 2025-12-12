namespace Enterprise_Resource_Management.FormPages
{
    partial class ShowSpecialManagerPassword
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
            this.dataGridViewManagerPassword = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewManagerPassword)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.panel1.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel1.Location = new System.Drawing.Point(868, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(549, 657);
            this.panel1.TabIndex = 1;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.panel2.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(543, 657);
            this.panel2.TabIndex = 2;
            // 
            // dataGridViewManagerPassword
            // 
            this.dataGridViewManagerPassword.AllowUserToAddRows = false;
            this.dataGridViewManagerPassword.AllowUserToDeleteRows = false;
            this.dataGridViewManagerPassword.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
            this.dataGridViewManagerPassword.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewManagerPassword.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewManagerPassword.Location = new System.Drawing.Point(543, 0);
            this.dataGridViewManagerPassword.Name = "dataGridViewManagerPassword";
            this.dataGridViewManagerPassword.ReadOnly = true;
            this.dataGridViewManagerPassword.RowHeadersWidth = 51;
            this.dataGridViewManagerPassword.RowTemplate.Height = 24;
            this.dataGridViewManagerPassword.Size = new System.Drawing.Size(325, 657);
            this.dataGridViewManagerPassword.TabIndex = 3;
            // 
            // ShowSpecialManagerPassword
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1417, 657);
            this.Controls.Add(this.dataGridViewManagerPassword);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ShowSpecialManagerPassword";
            this.Text = "ShowManagerID";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.ShowManagerID_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewManagerPassword)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DataGridView dataGridViewManagerPassword;
    }
}