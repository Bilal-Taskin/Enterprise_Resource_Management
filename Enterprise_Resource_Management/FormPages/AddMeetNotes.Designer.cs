namespace Enterprise_Resource_Management.FormPages
{
    partial class AddMeetNotes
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
            this.textBoxMeetNote = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnNoteConfirm = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // textBoxMeetNote
            // 
            this.textBoxMeetNote.Font = new System.Drawing.Font("Tahoma", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.textBoxMeetNote.Location = new System.Drawing.Point(180, 120);
            this.textBoxMeetNote.MaxLength = 400;
            this.textBoxMeetNote.Multiline = true;
            this.textBoxMeetNote.Name = "textBoxMeetNote";
            this.textBoxMeetNote.Size = new System.Drawing.Size(743, 331);
            this.textBoxMeetNote.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(63, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(447, 34);
            this.label1.TabIndex = 1;
            this.label1.Text = "Add Meet Notes To Complate Meet";
            // 
            // btnNoteConfirm
            // 
            this.btnNoteConfirm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.btnNoteConfirm.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnNoteConfirm.Location = new System.Drawing.Point(471, 472);
            this.btnNoteConfirm.Name = "btnNoteConfirm";
            this.btnNoteConfirm.Size = new System.Drawing.Size(153, 50);
            this.btnNoteConfirm.TabIndex = 2;
            this.btnNoteConfirm.Text = "ADD";
            this.btnNoteConfirm.UseVisualStyleBackColor = false;
            this.btnNoteConfirm.Click += new System.EventHandler(this.btnNoteConfirm_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(253, 21);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(609, 83);
            this.panel1.TabIndex = 3;
            // 
            // AddMeetNotes
            // 
            this.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.Appearance.Options.UseBackColor = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1147, 534);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnNoteConfirm);
            this.Controls.Add(this.textBoxMeetNote);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AddMeetNotes";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AddMeetNotes";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBoxMeetNote;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnNoteConfirm;
        private System.Windows.Forms.Panel panel1;
    }
}