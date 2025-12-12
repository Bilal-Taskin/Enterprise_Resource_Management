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
using DevExpress.Utils.Extensions;
using System.Data.SqlClient;
using System.Data.Common;

namespace Enterprise_Resource_Management.FormPages
{
    public partial class stockStatusUpdate : DevExpress.XtraEditors.XtraForm
    {
        public stockStatusUpdate()
        {
            InitializeComponent();

        }
        SqlConnection cnt = new SqlConnection("Server = MILAL\\SQLEXPRESS; Database = EnterpriseResourcePlanningDB; Trusted_Connection = True;");



        public void updateCart(int id)
        {
            cnt.Open();

            flowLayoutPanelStokStatusMain.Controls.Clear();

            string query = $"Select p.productId, p.productName, p.productAmount, p.productBrand, p.productModel, p.productImage from Tbl_Products p  INNER JOIN Tbl_ProductCategory c on p.productCategorId = c.CategoryId where  p.productCategorId={id}";//product id'yi buraya manuel girmek hi sağlıklı değil bunu düzelt

            SqlCommand products = new SqlCommand(query, cnt);



            SqlDataReader read = products.ExecuteReader();

            while (read.Read())
            {
                StokStatusElektronicTools electronic = new StokStatusElektronicTools();


                electronic.numericUpDownStockStatusProductId.Value = (int)read["productId"];
                electronic.lblStockStatusUpdateElectronicName.Text = read["productName"].ToString();
                electronic.lblStockStatusUpdateElectronicModel.Text = read["productModel"].ToString();
                electronic.lblStockStatusUpdateElectronicBrand.Text = read["productBrand"].ToString();
                electronic.lblStockStatusUpdateQurrentQuantity.Text = (read["productAmount"].ToString());
                
                if (System.IO.File.Exists(read["productImage"].ToString()))
                {
                    electronic.pictureBoxStokStatusUpdateElectronic.Image = Image.FromFile(read["productImage"].ToString());
                }
                else
                {
                    electronic.pictureBoxStokStatusUpdateElectronic.Image = Image.FromFile(@"C:\Users\MONSTER\OneDrive\Resimler\Images\no_Photo.png");
                }

                flowLayoutPanelStokStatusMain.AddControl(electronic);
            }

            cnt.Close();



        }

        private void StokStatusUpdateButtonsClick(object sender, EventArgs e)
        {
            Button clickedButton = (Button)sender;
            int id = Convert.ToInt32(clickedButton.Tag);
            updateCart(id);

        }









        private void CategoryButton_Click(object sender, EventArgs e)
        {
            MessageBox.Show("oldu");

        }





 


    }
}