namespace Enterprise_Resource_Management.FormPages
{
    partial class CriticProduct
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
            this.progressBarCurrentAmount = new System.Windows.Forms.ProgressBar();
            this.button1 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblpercentAmount = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.lblProductBrand = new System.Windows.Forms.Label();
            this.lblProductName = new System.Windows.Forms.Label();
            this.lblCurrentAmount = new System.Windows.Forms.Label();
            this.pictureBoxCriticProduct = new System.Windows.Forms.PictureBox();
            this.lblCategoriName = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxCriticProduct)).BeginInit();
            this.SuspendLayout();
            // 
            // progressBarCurrentAmount
            // 
            this.progressBarCurrentAmount.BackColor = System.Drawing.Color.White;
            this.progressBarCurrentAmount.Location = new System.Drawing.Point(43, 166);
            this.progressBarCurrentAmount.Minimum = 1;
            this.progressBarCurrentAmount.Name = "progressBarCurrentAmount";
            this.progressBarCurrentAmount.Size = new System.Drawing.Size(430, 48);
            this.progressBarCurrentAmount.TabIndex = 0;
            this.progressBarCurrentAmount.Value = 1;
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button1.Location = new System.Drawing.Point(151, 229);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(204, 53);
            this.button1.TabIndex = 1;
            this.button1.Text = "Go to Addition Page";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(195, 50);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(134, 22);
            this.label1.TabIndex = 3;
            this.label1.Text = "Product Name :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(194, 85);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(135, 22);
            this.label2.TabIndex = 4;
            this.label2.Text = "Product Brand :";
            // 
            // lblpercentAmount
            // 
            this.lblpercentAmount.AutoSize = true;
            this.lblpercentAmount.BackColor = System.Drawing.Color.Red;
            this.lblpercentAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblpercentAmount.Location = new System.Drawing.Point(402, 179);
            this.lblpercentAmount.Margin = new System.Windows.Forms.Padding(0);
            this.lblpercentAmount.Name = "lblpercentAmount";
            this.lblpercentAmount.Size = new System.Drawing.Size(35, 22);
            this.lblpercentAmount.TabIndex = 5;
            this.lblpercentAmount.Text = "CA";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Red;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.Location = new System.Drawing.Point(428, 179);
            this.label5.Margin = new System.Windows.Forms.Padding(0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(45, 22);
            this.label5.TabIndex = 7;
            this.label5.Text = "/100";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label6.Location = new System.Drawing.Point(194, 121);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(146, 22);
            this.label6.TabIndex = 8;
            this.label6.Text = "Current Amount :";
            // 
            // lblProductBrand
            // 
            this.lblProductBrand.AutoSize = true;
            this.lblProductBrand.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblProductBrand.Location = new System.Drawing.Point(335, 85);
            this.lblProductBrand.Name = "lblProductBrand";
            this.lblProductBrand.Size = new System.Drawing.Size(35, 22);
            this.lblProductBrand.TabIndex = 9;
            this.lblProductBrand.Text = ".....";
            // 
            // lblProductName
            // 
            this.lblProductName.AutoSize = true;
            this.lblProductName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblProductName.Location = new System.Drawing.Point(346, 50);
            this.lblProductName.Name = "lblProductName";
            this.lblProductName.Size = new System.Drawing.Size(35, 22);
            this.lblProductName.TabIndex = 10;
            this.lblProductName.Text = ".....";
            // 
            // lblCurrentAmount
            // 
            this.lblCurrentAmount.AutoSize = true;
            this.lblCurrentAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblCurrentAmount.Location = new System.Drawing.Point(346, 121);
            this.lblCurrentAmount.Name = "lblCurrentAmount";
            this.lblCurrentAmount.Size = new System.Drawing.Size(35, 22);
            this.lblCurrentAmount.TabIndex = 11;
            this.lblCurrentAmount.Text = ".....";
            // 
            // pictureBoxCriticProduct
            // 
            this.pictureBoxCriticProduct.Location = new System.Drawing.Point(14, 15);
            this.pictureBoxCriticProduct.Name = "pictureBoxCriticProduct";
            this.pictureBoxCriticProduct.Size = new System.Drawing.Size(161, 131);
            this.pictureBoxCriticProduct.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxCriticProduct.TabIndex = 2;
            this.pictureBoxCriticProduct.TabStop = false;
            // 
            // lblCategoriName
            // 
            this.lblCategoriName.AutoSize = true;
            this.lblCategoriName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblCategoriName.Location = new System.Drawing.Point(347, 15);
            this.lblCategoriName.Name = "lblCategoriName";
            this.lblCategoriName.Size = new System.Drawing.Size(35, 22);
            this.lblCategoriName.TabIndex = 13;
            this.lblCategoriName.Text = ".....";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label8.Location = new System.Drawing.Point(195, 15);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(140, 22);
            this.label8.TabIndex = 12;
            this.label8.Text = "Categori Name :";
            // 
            // CriticProduct
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.Controls.Add(this.lblCategoriName);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.lblCurrentAmount);
            this.Controls.Add(this.lblProductName);
            this.Controls.Add(this.lblProductBrand);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.lblpercentAmount);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBoxCriticProduct);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.progressBarCurrentAmount);
            this.Margin = new System.Windows.Forms.Padding(7);
            this.Name = "CriticProduct";
            this.Size = new System.Drawing.Size(507, 295);
           
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxCriticProduct)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public System.Windows.Forms.Label lblCategoriName;
        public System.Windows.Forms.Label label8;
        public System.Windows.Forms.ProgressBar progressBarCurrentAmount;
        public System.Windows.Forms.Button button1;
        public System.Windows.Forms.PictureBox pictureBoxCriticProduct;
        public System.Windows.Forms.Label label1;
        public System.Windows.Forms.Label label2;
        public System.Windows.Forms.Label lblpercentAmount;
        public System.Windows.Forms.Label label5;
        public System.Windows.Forms.Label label6;
        public System.Windows.Forms.Label lblProductBrand;
        public System.Windows.Forms.Label lblProductName;
        public System.Windows.Forms.Label lblCurrentAmount;
    }
}
