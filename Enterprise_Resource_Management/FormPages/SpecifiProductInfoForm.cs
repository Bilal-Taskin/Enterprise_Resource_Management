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

namespace Enterprise_Resource_Management.FormPages
{
    public partial class SpecifiProductInfoForm : DevExpress.XtraEditors.XtraForm
    {
        public SpecifiProductInfoForm()
        {
            InitializeComponent();
        }


        SqlConnection cnt = new SqlConnection("Server = MILAL\\SQLEXPRESS; Database = EnterpriseResourcePlanningDB; Trusted_Connection = True;");
        public int calculatePerCent(int maxAmount, int currentAmount)
        {
            int perCent = (currentAmount * 100) / maxAmount;

            return perCent;
        }

        private void buttonFind_Click(object sender, EventArgs e)
        {
            flowLayoutPanelSpecificProduct.Controls.Clear();
            try
            {
                string query = $"Select p.productName, p.productAmount, p.productBrand, p.productModel ,p.productImage, p.productUpperBound, p.productLowerBound, c.CategoryName from Tbl_Products p  INNER JOIN Tbl_ProductCategory c on p.productCategorId = c.CategoryId where  c.CategoryName = @categoryName and p.productName=@productName and p.productModel = @productModel";//product id'yi buraya manuel girmek hi sağlıklı değil bunu düzelt

                using (SqlCommand specificProducts = new SqlCommand(query, cnt))
                {

                    specificProducts.Parameters.AddWithValue("@categoryName", comboBoxProductCategorie.SelectedItem?.ToString());
                    specificProducts.Parameters.AddWithValue("@productName", comboBoxProductName.SelectedItem?.ToString());
                    specificProducts.Parameters.AddWithValue("@productModel", comboBoxProductModel.SelectedItem?.ToString());

                    cnt.Open();

                    using (SqlDataReader read = specificProducts.ExecuteReader())
                    {

                        while (read.Read())
                        {

                            SpecificProductInfosUserControl specific = new SpecificProductInfosUserControl();


                            int max = Convert.ToInt32(read["productUpperBound"]);
                            int min = Convert.ToInt32(read["productLowerBound"]);




                            specific.lblSpecificProductName.Text = read["productName"].ToString();
                            specific.lblSpecificProductBrand.Text = read["productBrand"].ToString();
                            specific.progressBarCurrentAmount.Value = calculatePerCent(max, min);
                            specific.lblSpecificProductQuantity.Text = read["productAmount"].ToString();
                            specific.lblpercentAmount.Text = calculatePerCent(max, min).ToString();

                            if (System.IO.File.Exists(read["productImage"].ToString()))
                            {
                                specific.pictureBoxSpecificProduct.Image = Image.FromFile(read["productImage"].ToString());
                            }
                            else
                            {
                                specific.pictureBoxSpecificProduct.Image = Image.FromFile(@"C:\Users\MONSTER\OneDrive\Resimler\Images\no_Photo.png");
                            }

                            flowLayoutPanelSpecificProduct.Controls.Add(specific);


                        }
                    }
                    cnt.Close();
                }
            }
            catch
            {
                MessageBox.Show("Lütfen bütün alanları doldurunuz");
                cnt.Close();
            }


        }









        private void SpecifiProductInfoForm_Load(object sender, EventArgs e)
        {
            cnt.Open();

            SqlCommand categories = new SqlCommand("select CategoryName from Tbl_ProductCategory", cnt);
            SqlDataReader read = categories.ExecuteReader();


            comboBoxProductCategorie.Items.Clear();
            

            while (read.Read())
            {

                var item = read["CategoryName"].ToString();

                if (!string.IsNullOrWhiteSpace(item))
                {

                    comboBoxProductCategorie.Items.Add(item);

                }
            }
            read.Close();
            cnt.Close();
        }


        private void comboBoxProductCategorie_SelectedIndexChanged(object sender, EventArgs e)
        {

            SqlCommand cmdName = new SqlCommand("SELECT productName FROM Tbl_Products WHERE productCategorId = (SELECT CategoryId FROM Tbl_ProductCategory WHERE CategoryName = @kategori)", cnt);


            cmdName.Parameters.AddWithValue("@kategori", comboBoxProductCategorie.SelectedItem);

            cnt.Open();

            SqlDataReader read2 = cmdName.ExecuteReader();
            comboBoxProductName.Items.Clear();
            

            while (read2.Read())
            {
                var itemProductName = read2["productName"].ToString();
                if (!string.IsNullOrWhiteSpace(itemProductName))
                {
                    comboBoxProductName.Items.Add(itemProductName);
                }
            }
            read2.Close();
           
            comboBoxProductName.Enabled = true; 
            
            cnt.Close();
        }





        private void comboBoxProductName_SelectedIndexChanged(object sender, EventArgs e)
        {
            SqlCommand cmdName = new SqlCommand("SELECT productModel FROM Tbl_Products WHERE productName = @productName", cnt);

            cmdName.Parameters.AddWithValue("@productName", comboBoxProductName.SelectedItem);
            cnt.Open();
            SqlDataReader read3 = cmdName.ExecuteReader();



            comboBoxProductModel.Items.Clear();
            comboBoxProductModel.Text = "Product Categorie";

            try
            {
                while (read3.Read())
                {

                    var itemProductModel = read3["productModel"].ToString();



                    if (!string.IsNullOrWhiteSpace(itemProductModel))
                    {


                        comboBoxProductModel.Items.Add(itemProductModel);

                    }

                }
                read3.Close();
                cnt.Close();
                comboBoxProductModel.Enabled = true;
            }
            catch
            {
                MessageBox.Show("Önce Kategori ismi seçmelisiniz", "Dikkat", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cnt.Close();
            }
        }
    }
}
