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
using System.Runtime.Remoting.Messaging;
using System.Data.SqlClient;
using System.Linq.Expressions;

namespace Enterprise_Resource_Management.FormPages
{
    public partial class CriticalProducts : DevExpress.XtraEditors.XtraForm
    {
        SqlConnection cnt = new SqlConnection("Server = MILAL\\SQLEXPRESS; Database = EnterpriseResourcePlanningDB; Trusted_Connection = True;");
        public CriticalProducts()
        {
            InitializeComponent();
        }

        private void CriticalProducts_Load(object sender, EventArgs e)
        {
            try
            {
                cnt.Open();





                String[] isimler = new string[200];
                string query = $"Select p.productName, p.productAmount, p.productBrand, p.productImage, p.productUpperBound, c.CategoryName from Tbl_Products p  INNER JOIN Tbl_ProductCategory c on p.productCategorId = c.CategoryId where  p.productAmount < p.productLowerBound or productAmount < p.productLowerBound+5 ";

                using (SqlCommand products = new SqlCommand(query, cnt))
                {

                    using (SqlDataReader read = products.ExecuteReader())
                    {

                        while (read.Read())
                        {

                            CriticProduct critic = new CriticProduct();


                            int max = Convert.ToInt32(read["productUpperBound"]);
                            int currentAmount = Convert.ToInt32(read["productAmount"]);

                            string names = read["productName"].ToString();

                            critic.lblCategoriName.Text = read["CategoryName"].ToString();
                            critic.lblProductName.Text = read["productName"].ToString();
                            critic.lblProductBrand.Text = read["productBrand"].ToString();
                            critic.progressBarCurrentAmount.Value = calculatePerCent(max, currentAmount);
                            critic.lblCurrentAmount.Text = read["productAmount"].ToString();
                            critic.lblpercentAmount.Text = calculatePerCent(max, currentAmount).ToString();

                            if (System.IO.File.Exists(read["productImage"].ToString()))
                            {
                                critic.pictureBoxCriticProduct.Image = Image.FromFile(read["productImage"].ToString());
                            }
                            else
                            {
                                critic.pictureBoxCriticProduct.Image = Image.FromFile(@"C:\Users\MONSTER\OneDrive\Resimler\Images\no_Photo.png");
                            }

                            flowLayoutPanelCriticProduct.Controls.Add(critic);


                        }
                    }
                    cnt.Close();
                }

            }
            catch
            {
                MessageBox.Show("Bir hata meydana geldi");
            }

        }








        


        public int calculatePerCent(int maxAmount, int currentAmount)
        {
            int perCent = (currentAmount * 100) / maxAmount;

            return perCent;
        }


    }

}