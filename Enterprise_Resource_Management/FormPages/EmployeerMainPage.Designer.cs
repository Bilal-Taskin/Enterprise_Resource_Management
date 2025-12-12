namespace Enterprise_Resource_Management.FormPages
{
    partial class EmployeerMainPage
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
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.flowLayoutPanelShowTasks = new System.Windows.Forms.FlowLayoutPanel();
            this.PanelSendMessage = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnSendMessage = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.textBoxSendMessage = new System.Windows.Forms.TextBox();
            this.panel1.SuspendLayout();
            this.PanelSendMessage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1781, 83);
            this.panel1.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(1273, 24);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(194, 34);
            this.label2.TabIndex = 1;
            this.label2.Text = "Send Message";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(367, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(86, 34);
            this.label1.TabIndex = 0;
            this.label1.Text = "Tasks";
            // 
            // flowLayoutPanelShowTasks
            // 
            this.flowLayoutPanelShowTasks.AutoScroll = true;
            this.flowLayoutPanelShowTasks.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.flowLayoutPanelShowTasks.Dock = System.Windows.Forms.DockStyle.Left;
            this.flowLayoutPanelShowTasks.Location = new System.Drawing.Point(0, 83);
            this.flowLayoutPanelShowTasks.Name = "flowLayoutPanelShowTasks";
            this.flowLayoutPanelShowTasks.Size = new System.Drawing.Size(914, 723);
            this.flowLayoutPanelShowTasks.TabIndex = 3;
            // 
            // PanelSendMessage
            // 
            this.PanelSendMessage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.PanelSendMessage.Controls.Add(this.pictureBox1);
            this.PanelSendMessage.Controls.Add(this.btnSendMessage);
            this.PanelSendMessage.Controls.Add(this.label3);
            this.PanelSendMessage.Controls.Add(this.textBoxSendMessage);
            this.PanelSendMessage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PanelSendMessage.Location = new System.Drawing.Point(914, 83);
            this.PanelSendMessage.Name = "PanelSendMessage";
            this.PanelSendMessage.Size = new System.Drawing.Size(867, 723);
            this.PanelSendMessage.TabIndex = 4;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox1.Image = global::Enterprise_Resource_Management.Properties.Resources.home21;
            this.pictureBox1.Location = new System.Drawing.Point(349, 91);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(222, 121);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 4;
            this.pictureBox1.TabStop = false;
            // 
            // btnSendMessage
            // 
            this.btnSendMessage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.btnSendMessage.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSendMessage.Location = new System.Drawing.Point(402, 642);
            this.btnSendMessage.Name = "btnSendMessage";
            this.btnSendMessage.Size = new System.Drawing.Size(133, 45);
            this.btnSendMessage.TabIndex = 3;
            this.btnSendMessage.Text = "Send";
            this.btnSendMessage.UseVisualStyleBackColor = false;
            this.btnSendMessage.Click += new System.EventHandler(this.btnSendMessage_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(202, 275);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(288, 34);
            this.label3.TabIndex = 2;
            this.label3.Text = "Message Description: ";
            // 
            // textBoxSendMessage
            // 
            this.textBoxSendMessage.Font = new System.Drawing.Font("Tahoma", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.textBoxSendMessage.Location = new System.Drawing.Point(208, 347);
            this.textBoxSendMessage.MaxLength = 300;
            this.textBoxSendMessage.Multiline = true;
            this.textBoxSendMessage.Name = "textBoxSendMessage";
            this.textBoxSendMessage.Size = new System.Drawing.Size(535, 245);
            this.textBoxSendMessage.TabIndex = 0;
            // 
            // EmployeerMainPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1781, 806);
            this.Controls.Add(this.PanelSendMessage);
            this.Controls.Add(this.flowLayoutPanelShowTasks);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "EmployeerMainPage";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "EmployeerMainPage";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.EmployeerMainPage_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.PanelSendMessage.ResumeLayout(false);
            this.PanelSendMessage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelShowTasks;
        private System.Windows.Forms.Panel PanelSendMessage;
        private System.Windows.Forms.TextBox textBoxSendMessage;
        private System.Windows.Forms.Button btnSendMessage;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}