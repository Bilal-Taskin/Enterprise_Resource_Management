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
	public partial class ShowProductBrands: DevExpress.XtraEditors.XtraForm
	{
        SqlConnection cnt = new SqlConnection("Server = MILAL\\SQLEXPRESS; Database = EnterpriseResourcePlanningDB; Trusted_Connection = True;");
        public ShowProductBrands()
		{
            InitializeComponent();
		}

        private void ShowProductBrands_Load(object sender, EventArgs e)
        {
            cnt.Open();

            SqlCommand categories = new SqlCommand("select CategoryName from Tbl_ProductCategory", cnt);
            SqlDataReader read = categories.ExecuteReader();


            comboBoxProductCategory.Items.Clear();


            while (read.Read())
            {

                var item = read["CategoryName"].ToString();

                if (!string.IsNullOrWhiteSpace(item))
                {

                    comboBoxProductCategory.Items.Add(item);

                }
            }
            read.Close();
            cnt.Close();
        }

        private void buttonSearchBrand_Click(object sender, EventArgs e)
        {
            try
            {
                string sorgu = "SELECT p.productName, p.productBrand, p.productModel FROM Tbl_Products  p Inner join Tbl_ProductCategory c on p.productCategorId = c.CategoryId where c.CategoryName = @Kategoriname ORDER BY p.productName ASC";


                SqlCommand komut = new SqlCommand(sorgu, cnt);
                komut.Parameters.AddWithValue("@Kategoriname", comboBoxProductCategory.SelectedItem);


                SqlDataAdapter adapter = new SqlDataAdapter(komut);
                DataTable tablo = new DataTable();


                adapter.Fill(tablo);

                if (tablo.Rows.Count > 0)
                {
                    // Kayıt bulundu, tabloyu göster
                    dataGridViewBrands.DataSource = tablo;
                }
                else
                {
                    // Kayıt yok, kullanıcıya mesaj ver
                    MessageBox.Show("Aradığınız ürün veritabanında bulunamadı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dataGridViewBrands.DataSource = null; // önceki sonuçları da temizle
                }
            }
            catch
            {
                MessageBox.Show("Please chose a categorie", "Null categorie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void comboBoxProductCategory_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}