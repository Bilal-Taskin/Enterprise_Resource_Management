namespace Enterprise_Resource_Management.FormPages
{
    partial class ComplateMeetUserControl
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
            this.textBoxMeetDescription = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.textBoxMeetParticipant = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.lblMeetRoom = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.dateTimePickerMeetCreateDate = new System.Windows.Forms.DateTimePicker();
            this.dateTimePickerMeetDate = new System.Windows.Forms.DateTimePicker();
            this.lblowner = new System.Windows.Forms.Label();
            this.lblMeetCaption = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnCopmlate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnDelay = new System.Windows.Forms.Button();
            this.numericUpDownMeetId = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownMeetId)).BeginInit();
            this.SuspendLayout();
            // 
            // textBoxMeetDescription
            // 
            this.textBoxMeetDescription.Enabled = false;
            this.textBoxMeetDescription.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.textBoxMeetDescription.Location = new System.Drawing.Point(496, 167);
            this.textBoxMeetDescription.Multiline = true;
            this.textBoxMeetDescription.Name = "textBoxMeetDescription";
            this.textBoxMeetDescription.Size = new System.Drawing.Size(335, 104);
            this.textBoxMeetDescription.TabIndex = 31;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.Location = new System.Drawing.Point(492, 129);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(202, 24);
            this.label5.TabIndex = 30;
            this.label5.Text = "Toplantı Description: ";
            // 
            // textBoxMeetParticipant
            // 
            this.textBoxMeetParticipant.Enabled = false;
            this.textBoxMeetParticipant.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.textBoxMeetParticipant.Location = new System.Drawing.Point(49, 167);
            this.textBoxMeetParticipant.Multiline = true;
            this.textBoxMeetParticipant.Name = "textBoxMeetParticipant";
            this.textBoxMeetParticipant.Size = new System.Drawing.Size(358, 104);
            this.textBoxMeetParticipant.TabIndex = 29;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label7.Location = new System.Drawing.Point(44, 129);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(178, 24);
            this.label7.TabIndex = 28;
            this.label7.Text = "Toplantı Katılımcı: ";
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.BackColor = System.Drawing.Color.OliveDrab;
            this.flowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(28, 362);
            this.flowLayoutPanel1.TabIndex = 27;
            // 
            // lblMeetRoom
            // 
            this.lblMeetRoom.AutoSize = true;
            this.lblMeetRoom.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblMeetRoom.Location = new System.Drawing.Point(187, 46);
            this.lblMeetRoom.Name = "lblMeetRoom";
            this.lblMeetRoom.Size = new System.Drawing.Size(46, 24);
            this.lblMeetRoom.TabIndex = 26;
            this.lblMeetRoom.Text = "......";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label6.Location = new System.Drawing.Point(45, 46);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(138, 24);
            this.label6.TabIndex = 25;
            this.label6.Text = "Toplantı Oda: ";
            // 
            // dateTimePickerMeetCreateDate
            // 
            this.dateTimePickerMeetCreateDate.CalendarFont = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.dateTimePickerMeetCreateDate.CustomFormat = "\"dd.MM.yyyy HH:mm\"";
            this.dateTimePickerMeetCreateDate.Enabled = false;
            this.dateTimePickerMeetCreateDate.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.dateTimePickerMeetCreateDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePickerMeetCreateDate.Location = new System.Drawing.Point(618, 66);
            this.dateTimePickerMeetCreateDate.Name = "dateTimePickerMeetCreateDate";
            this.dateTimePickerMeetCreateDate.Size = new System.Drawing.Size(213, 29);
            this.dateTimePickerMeetCreateDate.TabIndex = 24;
            // 
            // dateTimePickerMeetDate
            // 
            this.dateTimePickerMeetDate.CalendarFont = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.dateTimePickerMeetDate.CustomFormat = "\"dd.MM.yyyy HH:mm\"";
            this.dateTimePickerMeetDate.Enabled = false;
            this.dateTimePickerMeetDate.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.dateTimePickerMeetDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePickerMeetDate.Location = new System.Drawing.Point(590, 11);
            this.dateTimePickerMeetDate.Name = "dateTimePickerMeetDate";
            this.dateTimePickerMeetDate.Size = new System.Drawing.Size(239, 29);
            this.dateTimePickerMeetDate.TabIndex = 23;
            // 
            // lblowner
            // 
            this.lblowner.AutoSize = true;
            this.lblowner.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblowner.Location = new System.Drawing.Point(238, 85);
            this.lblowner.Name = "lblowner";
            this.lblowner.Size = new System.Drawing.Size(46, 24);
            this.lblowner.TabIndex = 22;
            this.lblowner.Text = "......";
            // 
            // lblMeetCaption
            // 
            this.lblMeetCaption.AutoSize = true;
            this.lblMeetCaption.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblMeetCaption.Location = new System.Drawing.Point(205, 9);
            this.lblMeetCaption.Name = "lblMeetCaption";
            this.lblMeetCaption.Size = new System.Drawing.Size(46, 24);
            this.lblMeetCaption.TabIndex = 21;
            this.lblMeetCaption.Text = "......";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.Location = new System.Drawing.Point(436, 66);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(188, 24);
            this.label4.TabIndex = 20;
            this.label4.Text = "Oluşturulma Tarihi: ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(437, 11);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(147, 24);
            this.label3.TabIndex = 19;
            this.label3.Text = "Toplantı Tarihi:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(44, 85);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(188, 24);
            this.label2.TabIndex = 18;
            this.label2.Text = "Toplantı Oluşturan: ";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(45, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(154, 24);
            this.label1.TabIndex = 17;
            this.label1.Text = "Toplantı Başlık: ";
            // 
            // btnCopmlate
            // 
            this.btnCopmlate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.btnCopmlate.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnCopmlate.Location = new System.Drawing.Point(223, 303);
            this.btnCopmlate.Name = "btnCopmlate";
            this.btnCopmlate.Size = new System.Drawing.Size(118, 45);
            this.btnCopmlate.TabIndex = 32;
            this.btnCopmlate.Text = "Tamamla";
            this.btnCopmlate.UseVisualStyleBackColor = false;
            this.btnCopmlate.Click += new System.EventHandler(this.btnCopmlate_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.Red;
            this.btnDelete.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnDelete.Location = new System.Drawing.Point(496, 303);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(118, 45);
            this.btnDelete.TabIndex = 33;
            this.btnDelete.Text = "Sil";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnDelay
            // 
            this.btnDelay.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnDelay.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnDelay.Location = new System.Drawing.Point(359, 303);
            this.btnDelay.Name = "btnDelay";
            this.btnDelay.Size = new System.Drawing.Size(118, 45);
            this.btnDelay.TabIndex = 34;
            this.btnDelay.Text = "Ertele";
            this.btnDelay.UseVisualStyleBackColor = false;
            this.btnDelay.Click += new System.EventHandler(this.btnDelay_Click);
            // 
            // numericUpDownMeetId
            // 
            this.numericUpDownMeetId.Enabled = false;
            this.numericUpDownMeetId.Location = new System.Drawing.Point(777, 336);
            this.numericUpDownMeetId.Name = "numericUpDownMeetId";
            this.numericUpDownMeetId.Size = new System.Drawing.Size(65, 23);
            this.numericUpDownMeetId.TabIndex = 35;
            this.numericUpDownMeetId.Visible = false;
            // 
            // ComplateMeetUserControl
            // 
            this.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.Appearance.Options.UseBackColor = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.numericUpDownMeetId);
            this.Controls.Add(this.btnDelay);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnCopmlate);
            this.Controls.Add(this.textBoxMeetDescription);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.textBoxMeetParticipant);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Controls.Add(this.lblMeetRoom);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.dateTimePickerMeetCreateDate);
            this.Controls.Add(this.dateTimePickerMeetDate);
            this.Controls.Add(this.lblowner);
            this.Controls.Add(this.lblMeetCaption);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "ComplateMeetUserControl";
            this.Size = new System.Drawing.Size(845, 362);
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownMeetId)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public System.Windows.Forms.TextBox textBoxMeetDescription;
        public System.Windows.Forms.Label label5;
        public System.Windows.Forms.TextBox textBoxMeetParticipant;
        public System.Windows.Forms.Label label7;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        public System.Windows.Forms.Label lblMeetRoom;
        public System.Windows.Forms.Label label6;
        public System.Windows.Forms.DateTimePicker dateTimePickerMeetCreateDate;
        public System.Windows.Forms.DateTimePicker dateTimePickerMeetDate;
        public System.Windows.Forms.Label lblowner;
        public System.Windows.Forms.Label lblMeetCaption;
        public System.Windows.Forms.Label label4;
        public System.Windows.Forms.Label label3;
        public System.Windows.Forms.Label label2;
        public System.Windows.Forms.Label label1;
        public System.Windows.Forms.Button btnCopmlate;
        public System.Windows.Forms.Button btnDelete;
        public System.Windows.Forms.Button btnDelay;
        public System.Windows.Forms.NumericUpDown numericUpDownMeetId;
    }
}
