namespace Enterprise_Resource_Management.FormPages
{
    partial class MessagesCardUSerController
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
            this.lbl2 = new System.Windows.Forms.Label();
            this.lblMessageSenderName = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.textBoxMessageDescription = new System.Windows.Forms.TextBox();
            this.buttonRead = new System.Windows.Forms.Button();
            this.numericUpDownMessageId = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownMessageId)).BeginInit();
            this.SuspendLayout();
            // 
            // lbl2
            // 
            this.lbl2.AutoSize = true;
            this.lbl2.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl2.Location = new System.Drawing.Point(34, 27);
            this.lbl2.Name = "lbl2";
            this.lbl2.Size = new System.Drawing.Size(125, 28);
            this.lbl2.TabIndex = 0;
            this.lbl2.Text = "Gönderen: ";
            // 
            // lblMessageSenderName
            // 
            this.lblMessageSenderName.AutoSize = true;
            this.lblMessageSenderName.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblMessageSenderName.Location = new System.Drawing.Point(165, 27);
            this.lblMessageSenderName.Name = "lblMessageSenderName";
            this.lblMessageSenderName.Size = new System.Drawing.Size(61, 28);
            this.lblMessageSenderName.TabIndex = 1;
            this.lblMessageSenderName.Text = ".......";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(34, 79);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(85, 28);
            this.label1.TabIndex = 2;
            this.label1.Text = "Mesaj: ";
            // 
            // textBoxMessageDescription
            // 
            this.textBoxMessageDescription.Enabled = false;
            this.textBoxMessageDescription.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.textBoxMessageDescription.Location = new System.Drawing.Point(125, 79);
            this.textBoxMessageDescription.Multiline = true;
            this.textBoxMessageDescription.Name = "textBoxMessageDescription";
            this.textBoxMessageDescription.ReadOnly = true;
            this.textBoxMessageDescription.Size = new System.Drawing.Size(608, 169);
            this.textBoxMessageDescription.TabIndex = 3;
            // 
            // buttonRead
            // 
            this.buttonRead.BackColor = System.Drawing.Color.Silver;
            this.buttonRead.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.buttonRead.Location = new System.Drawing.Point(290, 284);
            this.buttonRead.Name = "buttonRead";
            this.buttonRead.Size = new System.Drawing.Size(230, 48);
            this.buttonRead.TabIndex = 4;
            this.buttonRead.Text = "Okundu Olarak İşaretle";
            this.buttonRead.UseVisualStyleBackColor = false;
            this.buttonRead.Click += new System.EventHandler(this.buttonRead_Click);
            // 
            // numericUpDownMessageId
            // 
            this.numericUpDownMessageId.Enabled = false;
            this.numericUpDownMessageId.Location = new System.Drawing.Point(4, 328);
            this.numericUpDownMessageId.Name = "numericUpDownMessageId";
            this.numericUpDownMessageId.Size = new System.Drawing.Size(59, 23);
            this.numericUpDownMessageId.TabIndex = 5;
            this.numericUpDownMessageId.Visible = false;
            // 
            // MessagesCardUSerController
            // 
            this.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.Appearance.Options.UseBackColor = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.numericUpDownMessageId);
            this.Controls.Add(this.buttonRead);
            this.Controls.Add(this.textBoxMessageDescription);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblMessageSenderName);
            this.Controls.Add(this.lbl2);
            this.Name = "MessagesCardUSerController";
            this.Size = new System.Drawing.Size(773, 362);
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownMessageId)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public System.Windows.Forms.Label lbl2;
        public System.Windows.Forms.Label lblMessageSenderName;
        public System.Windows.Forms.Label label1;
        public System.Windows.Forms.TextBox textBoxMessageDescription;
        public System.Windows.Forms.Button buttonRead;
        public System.Windows.Forms.NumericUpDown numericUpDownMessageId;
    }
}
