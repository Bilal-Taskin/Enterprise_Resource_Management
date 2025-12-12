namespace Enterprise_Resource_Management.FormPages
{
    partial class CriticalProducts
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CriticalProducts));
            this.flowLayoutPanelCriticProduct = new System.Windows.Forms.FlowLayoutPanel();
            this.SuspendLayout();
            // 
            // flowLayoutPanelCriticProduct
            // 
            this.flowLayoutPanelCriticProduct.AutoScroll = true;
            this.flowLayoutPanelCriticProduct.BackColor = System.Drawing.Color.White;
            this.flowLayoutPanelCriticProduct.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowLayoutPanelCriticProduct.Location = new System.Drawing.Point(0, 0);
            this.flowLayoutPanelCriticProduct.Name = "flowLayoutPanelCriticProduct";
            this.flowLayoutPanelCriticProduct.Size = new System.Drawing.Size(936, 595);
            this.flowLayoutPanelCriticProduct.TabIndex = 0;
           
            // 
            // CriticalProducts
            // 
            this.Appearance.BackColor = System.Drawing.Color.White;
            this.Appearance.Options.UseBackColor = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(936, 595);
            this.Controls.Add(this.flowLayoutPanelCriticProduct);
            this.FormBorderEffect = DevExpress.XtraEditors.FormBorderEffect.None;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.IconOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("CriticalProducts.IconOptions.LargeImage")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CriticalProducts";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Products about to run out";
            this.Load += new System.EventHandler(this.CriticalProducts_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelCriticProduct;
    }
}