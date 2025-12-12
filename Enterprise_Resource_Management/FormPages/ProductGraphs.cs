using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using System.Data.SqlClient;
using System.Windows.Forms.DataVisualization.Charting;

namespace Enterprise_Resource_Management.FormPages
{
    public partial class ProductGraphs : DevExpress.XtraEditors.XtraForm
    {
        public ProductGraphs()
        {
            InitializeComponent();
        }

        private void ProductGraphs_Load(object sender, EventArgs e)
        {
            comboBoxPriceOrAmount.Items.Add("Electronic Amount");
            comboBoxPriceOrAmount.Items.Add("Cleaning Amount");
            comboBoxPriceOrAmount.Items.Add("Office Amount");
            comboBoxPriceOrAmount.Items.Add("Electronic Price");
            comboBoxPriceOrAmount.Items.Add("Cleaning Price");
            comboBoxPriceOrAmount.Items.Add("Office Price");
            comboBoxPriceOrAmount.Items.Add("Categorie");

            comboBoxPriceOrAmount.SelectedIndex = 0;
        }


        private void comboBoxPriceOrAmount_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedCriteria = comboBoxPriceOrAmount.SelectedItem.ToString();

            chartProducts.Series.Clear();
            chartProducts.Series.Add("Series1");
            chartProducts.Series["Series1"].ChartType = SeriesChartType.Pie;
            chartProducts.Series["Series1"].Points.Clear();

            chartProducts.Legends[0].Enabled = true;

            using (SqlConnection cnt = new SqlConnection("Server = MILAL\\SQLEXPRESS; Database = EnterpriseResourcePlanningDB; Trusted_Connection = True;"))
            {
                cnt.Open();

                SqlCommand cmd;

                if (selectedCriteria == "Electronic Amount")
                {
                    cmd = new SqlCommand("SELECT p.productName, p.productAmount FROM Tbl_Products p inner join Tbl_ProductCategory c on p.productCategorId = c.CategoryId where c.CategoryId = 1", cnt);
                }
                else if (selectedCriteria == "Cleaning Amount")
                {
                    cmd = new SqlCommand("SELECT p.productName, p.productAmount FROM Tbl_Products p inner join Tbl_ProductCategory c on p.productCategorId = c.CategoryId where c.CategoryId = 2", cnt);
                }
                else if (selectedCriteria == "Office Amount")
                {
                    cmd = new SqlCommand("SELECT p.productName, p.productAmount FROM Tbl_Products p inner join Tbl_ProductCategory c on p.productCategorId = c.CategoryId where c.CategoryId = 3", cnt);
                }
                else if (selectedCriteria == "Electronic Price")
                {
                    cmd = new SqlCommand("SELECT p.productName, p.productPrice FROM Tbl_Products p inner join Tbl_ProductCategory c on p.productCategorId = c.CategoryId where c.CategoryId = 1", cnt);
                }
                else if (selectedCriteria == "Cleaning Price")
                {
                    cmd = new SqlCommand("SELECT p.productName, p.productPrice FROM Tbl_Products p inner join Tbl_ProductCategory c on p.productCategorId = c.CategoryId where c.CategoryId = 2", cnt);
                }
                else if (selectedCriteria == "Office Price")
                {
                    cmd = new SqlCommand("SELECT p.productName, p.productPrice FROM Tbl_Products p inner join Tbl_ProductCategory c on p.productCategorId = c.CategoryId where c.CategoryId = 3", cnt);
                }
                else 
                {
                    cmd = new SqlCommand("SELECT CategoryName, COUNT(*) as ProductCount FROM Tbl_Products p JOIN Tbl_ProductCategory c ON p.productCategorId = c.CategoryId GROUP BY CategoryName", cnt);
                }

                SqlDataReader reader = cmd.ExecuteReader();
                chartProducts.Series["Series1"].Points.Clear();

                while (reader.Read())
                {
                    string name = reader[0].ToString(); 
                    double value = Convert.ToDouble(reader[1]); 
                    chartProducts.Series["Series1"].Points.AddXY(name, value);
                }

                reader.Close();
                cnt.Close();

            }


        }
    }
}