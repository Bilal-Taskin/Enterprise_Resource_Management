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
using DevExpress.Data.Mask.Internal;
using System.Data.SqlClient;
using System.Reflection;
using DevExpress.Utils.About;

namespace Enterprise_Resource_Management.FormPages
{
    public partial class DeleteProduct : DevExpress.XtraEditors.XtraForm
    {
        public DeleteProduct()
        {
            InitializeComponent();
        }
        string connstr = "Server = MILAL\\SQLEXPRESS; Database = EnterpriseResourcePlanningDB; Trusted_Connection = True;";

        public void UpdateCard(int id)
        {
            flowLayoutDeleteProductStatusMain.Controls.Clear();

            using (SqlConnection cnt = new SqlConnection(connstr))
            {
                cnt.Open();

                string check = $"SELECT COUNT(*) FROM Tbl_Products WHERE productCategorId = {id}";
                SqlCommand checker = new SqlCommand(check, cnt);
                int isThere = (int)checker.ExecuteScalar();

                if (isThere > 0)
                {

                    string queryStr = $"Select p.productId, p.productName, p.productAmount, p.productBrand, p.productModel, p.productImage from Tbl_Products p  INNER JOIN Tbl_ProductCategory c on p.productCategorId = c.CategoryId where p.productCategorId ={id}";

                    using (SqlCommand query = new SqlCommand(queryStr, cnt))
                    {
                        using (SqlDataReader read = query.ExecuteReader())
                        {
                            while (read.Read())
                            {
                                DelteProductElektronicTools dlt = new DelteProductElektronicTools();


                                dlt.numericUpDownDeleteProductId.Value = Convert.ToInt32(read["productId"]);
                                dlt.lblDeleteProductElectronicBrand.Text = read["productBrand"].ToString();
                                dlt.lblDeleteProductElectronicModel.Text = read["productModel"].ToString();
                                dlt.lblDeleteProductElectronicName.Text = read["productName"].ToString();
                                if (System.IO.File.Exists(read["productImage"].ToString()))
                                {
                                    dlt.pictureBoxDeleteProductElectronic.Image = Image.FromFile(read["productImage"].ToString());
                                }
                                else
                                {
                                    dlt.pictureBoxDeleteProductElectronic.Image = Image.FromFile(@"C:\Users\MONSTER\OneDrive\Resimler\Images\no_Photo.png");
                                }
                                flowLayoutDeleteProductStatusMain.Controls.Add(dlt);
                            }
                        }
                    }

                    cnt.Close();
                }
                else
                {
                    MessageBox.Show("İlgili ketogoride ürün bulunmamaktadır");
                }
            }
        }

        

        private void DelteProducts(object sender, EventArgs e)
        {
            Button clickedBtn = (Button)sender;
            int BtnId = Convert.ToInt32( clickedBtn.Tag);
            UpdateCard(BtnId);
        }

        private void DeleteProduct_Load(object sender, EventArgs e)
        {
            
        }










        //private void btnnDeleteProductElectronical_Click(object sender, EventArgs e)
        //{


        //    flowLayoutDeleteProductStatusMain.Controls.Clear();

        //    using (SqlConnection cnt = new SqlConnection(connstr))
        //    {
        //        cnt.Open();

        //        string check = "SELECT COUNT(*) FROM Tbl_Products WHERE productCategorId = 1";
        //        SqlCommand checker = new SqlCommand(check, cnt);
        //        int isThere = (int)checker.ExecuteScalar();

        //        if (isThere > 0) { 

        //          string queryStr = "Select p.productId, p.productName, p.productAmount, p.productBrand, p.productModel, p.productImage from Tbl_Products p  INNER JOIN Tbl_ProductCategory c on p.productCategorId = c.CategoryId where p.productCategorId = 1";

        //        using (SqlCommand query = new SqlCommand(queryStr, cnt))
        //        {
        //            using (SqlDataReader read = query.ExecuteReader())
        //            {
        //                while (read.Read())
        //                {
        //                    DelteProductElektronicTools dlt = new DelteProductElektronicTools();


        //                    dlt.numericUpDownDeleteProductId.Value = Convert.ToInt32(read["productId"]);
        //                    dlt.lblDeleteProductElectronicBrand.Text = read["productBrand"].ToString();
        //                    dlt.lblDeleteProductElectronicModel.Text = read["productModel"].ToString();
        //                    dlt.lblDeleteProductElectronicName.Text = read["productName"].ToString();
        //                    if (System.IO.File.Exists(read["productImage"].ToString()))
        //                    {
        //                        dlt.pictureBoxDeleteProductElectronic.Image = Image.FromFile(read["productImage"].ToString());
        //                    }
        //                    else
        //                    {
        //                        dlt.pictureBoxDeleteProductElectronic.Image = Image.FromFile(@"C:\Users\MONSTER\OneDrive\Resimler\Images\no_Photo.png");
        //                    }
        //                    flowLayoutDeleteProductStatusMain.Controls.Add(dlt);
        //                }
        //            }
        //        }

        //        cnt.Close();
        //    }
        //        else
        //        {
        //            MessageBox.Show("İlgili ketogoride ürün bulunmamaktadır");
        //        }
        //}
        //  }


    }
}