namespace Enterprise_Resource_Management.FormPages
{
    partial class ProductGraphs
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.panel1 = new System.Windows.Forms.Panel();
            this.comboBoxPriceOrAmount = new System.Windows.Forms.ComboBox();
            this.chartProducts = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartProducts)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.panel1.Controls.Add(this.comboBoxPriceOrAmount);
            this.panel1.Controls.Add(this.chartProducts);
            this.panel1.Location = new System.Drawing.Point(0, 40);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1076, 575);
            this.panel1.TabIndex = 0;
            // 
            // comboBoxPriceOrAmount
            // 
            this.comboBoxPriceOrAmount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxPriceOrAmount.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.comboBoxPriceOrAmount.FormattingEnabled = true;
            this.comboBoxPriceOrAmount.Location = new System.Drawing.Point(25, 27);
            this.comboBoxPriceOrAmount.Name = "comboBoxPriceOrAmount";
            this.comboBoxPriceOrAmount.Size = new System.Drawing.Size(215, 36);
            this.comboBoxPriceOrAmount.TabIndex = 1;
            this.comboBoxPriceOrAmount.SelectedIndexChanged += new System.EventHandler(this.comboBoxPriceOrAmount_SelectedIndexChanged);
            // 
            // chartProducts
            // 
            chartArea1.Name = "ChartArea1";
            this.chartProducts.ChartAreas.Add(chartArea1);
            this.chartProducts.Dock = System.Windows.Forms.DockStyle.Right;
            legend1.Name = "Legend1";
            this.chartProducts.Legends.Add(legend1);
            this.chartProducts.Location = new System.Drawing.Point(268, 0);
            this.chartProducts.Name = "chartProducts";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chartProducts.Series.Add(series1);
            this.chartProducts.Size = new System.Drawing.Size(808, 575);
            this.chartProducts.TabIndex = 0;
            this.chartProducts.Text = "chart1";
            // 
            // ProductGraphs
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1076, 615);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ProductGraphs";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ProductGraphs";
            this.Load += new System.EventHandler(this.ProductGraphs_Load);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartProducts)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartProducts;
        private System.Windows.Forms.ComboBox comboBoxPriceOrAmount;
    }
}