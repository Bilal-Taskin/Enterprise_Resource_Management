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
using System.Security.Cryptography;
using System.Data.SqlClient;
using System.Drawing.Imaging;

namespace Enterprise_Resource_Management.FormPages
{
    public partial class AddProducts : DevExpress.XtraEditors.XtraForm
    {
        SqlConnection cnt = new SqlConnection("Server = MILAL\\SQLEXPRESS; Database = EnterpriseResourcePlanningDB; Trusted_Connection = True;");

        public AddProducts()
        {
            InitializeComponent();
        }




        private void btnAddProductImage_Click(object sender, EventArgs e) //burada kullanıcı foto girmediği durumda default bir fotonun tutlmasını istiyorum ama yapamadım , buna tekrar bak
        {

            OpenFileDialog opnfl = new OpenFileDialog();
            opnfl.Title = "Choode Image";
            opnfl.Filter = "Image Fields (*.jpg; *.jpeg; *.png; *.bmp)|*.jpg;*.jpeg;*.png;*.bmp";
            opnfl.Multiselect = false;

            if (opnfl.ShowDialog() == DialogResult.OK)
            {

                pictureBoxAddProductImage.Image = Image.FromFile(opnfl.FileName);
                pictureBoxAddProductImage.Tag = opnfl.FileName;

            }



        }

        private void btnAddNewProduct_Click(object sender, EventArgs e)
        {
            string query = "insert into Tbl_Products (productName, productBrand, productModel, productImage, productPrice, productAmount, productLowerBound, productUpperBound, productCategorId) select @productName,@productBrand,@productModel,@productImage, @productPrice, @productAmount, @productLowerBound, @productUpperBound, c.CategoryId from Tbl_ProductCategory c where c.CategoryName = @SelectedCategoryName ";

            string imagePath = pictureBoxAddProductImage.Tag as string;

            if (string.IsNullOrEmpty(imagePath))
            {
                imagePath = "C:\\Users\\MONSTER\\OneDrive\\Resimler\\Images\\no_Photo.png";
            }
            try
            {
                cnt.Open();

                if (numericUpDownProductLowerBound.Value < numericUpDownProductUpperBound.Value) { 

            SqlCommand request = new SqlCommand(query, cnt);

            request.Parameters.AddWithValue("@productName", textBoxProductName.Text.ToLower());
            request.Parameters.AddWithValue("@productBrand", textBoxProductBrand.Text.ToLower());
            request.Parameters.AddWithValue("@productModel", textBoxProductModel.Text.ToLower());
            request.Parameters.AddWithValue("@productImage", imagePath);
            request.Parameters.AddWithValue("@productPrice", numericUpDownProductPrice.Value);
            request.Parameters.AddWithValue("@productAmount", numericUpDownProductLowerBound.Value);
            request.Parameters.AddWithValue("@SelectedCategoryName", comboBoxProductCategory.SelectedItem?.ToString());

            if (numericUpDownProductLowerBound.Value != 0 && numericUpDownProductUpperBound.Value != 0 && numericUpDownProductPrice.Value != 0)
            {
                request.Parameters.AddWithValue("@productLowerBound", numericUpDownProductLowerBound.Value);
                request.Parameters.AddWithValue("@productUpperBound", numericUpDownProductUpperBound.Value);
            }



            request.ExecuteNonQuery();

            MessageBox.Show("Ürün Kaydedildi");
            cnt.Close();
            textBoxProductBrand.Text = "";
            textBoxProductModel.Text = "";
            textBoxProductName.Text = "";
            numericUpDownProductLowerBound.Value = 0;
            numericUpDownProductPrice.Value = 0;
            numericUpDownProductUpperBound.Value = 0;
                }
                else
                {
                    MessageBox.Show("Ürün alt sınır üst sınırdan büyük olamaz");
                    numericUpDownProductUpperBound.Value = 0;
                    numericUpDownProductLowerBound.Value = 0;
                }
            }

            catch 
            {
                MessageBox.Show("Tüm alanlarını doldurunuz");
                cnt.Close();
            }


}

private void AddProducts_Load(object sender, EventArgs e)
{
    SqlCommand categories = new SqlCommand("select CategoryName from Tbl_ProductCategory", cnt);

    cnt.Open();

    SqlDataReader read = categories.ExecuteReader();
    comboBoxProductCategory.Items.Clear();
    try
    {

        while (read.Read())
        {

            var item = read["CategoryName"].ToString();

            if (!string.IsNullOrWhiteSpace(item))
            {

                comboBoxProductCategory.Items.Add(item);

            }
        }
    }
    catch (Exception ex)
    {
        MessageBox.Show("Hata ", ex.Message);
    }


    cnt.Close();
}


    }
}