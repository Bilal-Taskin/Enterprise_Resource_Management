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
using System.Xml.Linq;
using DevExpress.Internal;

namespace Enterprise_Resource_Management.FormPages
{

    public partial class CurrentStokSituation : DevExpress.XtraEditors.XtraForm
    {
        SqlConnection cnt = new SqlConnection("Server = MILAL\\SQLEXPRESS; Database = EnterpriseResourcePlanningDB; Trusted_Connection = True;");
        public CurrentStokSituation()
        {
            InitializeComponent();
        }
        private void CurrentStokSituation_Load(object sender, EventArgs e)
        {
            SqlCommand categories = new SqlCommand("select CategoryName from Tbl_ProductCategory", cnt);


            cnt.Open();

            SqlDataReader read = categories.ExecuteReader();


            comboBoxShowSpecificCategoriesProducts.Items.Clear();

            try
            {

            while (read.Read())
            {

                var item = read["CategoryName"].ToString();

                if (!string.IsNullOrWhiteSpace(item))
                {

                    comboBoxShowSpecificCategoriesProducts.Items.Add(item);
                    



                }

            }
            read.Close();

            using (SqlCommand totalProductAmount = new SqlCommand("SELECT SUM(productAmount) AS TotalAmount FROM Tbl_Products", cnt))
            {


                object total = totalProductAmount.ExecuteScalar();

                lblTotalProduct.Text = total != DBNull.Value ? total.ToString() : "0";


            }
           
            cnt.Close();

        }
        catch (Exception ex)
        {
            MessageBox.Show("Hata ", ex.Message);
        }
        }
        
        
        
        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                string sorgu = "SELECT p.productName, p.productAmount FROM Tbl_Products p Inner join Tbl_ProductCategory c on p.productCategorId = c.CategoryId where c.CategoryName = @Kategoriname ORDER BY p.productName ASC";


                SqlCommand komut = new SqlCommand(sorgu, cnt);
                komut.Parameters.AddWithValue("@Kategoriname", comboBoxShowSpecificCategoriesProducts.SelectedItem);


                SqlDataAdapter adapter = new SqlDataAdapter(komut);
                DataTable tablo = new DataTable();


                adapter.Fill(tablo);

                if (tablo.Rows.Count > 0)
                {
                    // Kayıt bulundu, tabloyu göster
                    dataGridViewSpecificCategorie.DataSource = tablo;
                }
                else
                {
                    // Kayıt yok, kullanıcıya mesaj ver
                    MessageBox.Show("Aradığınız ürün veritabanında bulunamadı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dataGridViewSpecificCategorie.DataSource = null; // önceki sonuçları da temizle
                }
            }
            catch
            {
                MessageBox.Show("Please chose a categorie", "Null categorie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

       

      
         //spesifik bir ürününün bilgilerini alma
        private void pictureBoxCriticalProducts_Click(object sender, EventArgs e)
        {
            CriticalProducts crtprdct = new CriticalProducts();
            crtprdct.ShowDialog();
        }

      
        private void pictureBoxSearchSpecificProduct_Click(object sender, EventArgs e)
        {
            SpecifiProductInfoForm specifiProduct = new SpecifiProductInfoForm();
            specifiProduct.ShowDialog();
        }






        private void pictureBoxCriticalProducts_MouseEnter(object sender, EventArgs e)
        {
            pictureBoxCriticalProducts.BackColor = Color.LightYellow;
        }

        private void pictureBoxCriticalProducts_MouseLeave(object sender, EventArgs e)
        {
            pictureBoxCriticalProducts.BackColor = Color.Snow;
        }

        private void pictureBoxSearchSpecificProduct_MouseEnter(object sender, EventArgs e)
        {
            pictureBoxSearchSpecificProduct.BackColor = Color.LightYellow;
        }

        private void pictureBoxSearchSpecificProduct_MouseLeave(object sender, EventArgs e)
        {
            pictureBoxSearchSpecificProduct.BackColor = Color.Snow;
        }

        private void pictureBoxProductInfo_MouseEnter(object sender, EventArgs e)
        {
            pictureBoxProductInfo.BackColor = Color.LightYellow;
        }

        private void pictureBoxProductInfo_MouseLeave(object sender, EventArgs e)
        {
            pictureBoxProductInfo.BackColor = Color.Snow;
        }

        private void pictureBoxProductBrand_MouseEnter(object sender, EventArgs e)
        {
            pictureBoxProductBrand.BackColor = Color.LightYellow;
        }

        private void pictureBoxProductBrand_MouseLeave(object sender, EventArgs e)
        {
            pictureBoxProductBrand.BackColor = Color.Snow;
        }

        private void pictureBoxProductBrand_Click(object sender, EventArgs e)
        {
            ShowProductBrands brand = new ShowProductBrands();
            brand.ShowDialog();
        }

        private void pictureBoxProductInfo_Click(object sender, EventArgs e)
        {
            ProductGraphs graph = new ProductGraphs();
            graph.ShowDialog();
        }
    }
}