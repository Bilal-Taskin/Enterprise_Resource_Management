using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using DevExpress.Utils.Design;
using DevExpress.Internal.WinApi.Windows.UI.Notifications;

namespace Enterprise_Resource_Management.FormPages
{

    public partial class DelteProductElektronicTools : UserControl
    {


        public DelteProductElektronicTools()
        {
            InitializeComponent();
        }

        string connstr = "Server = MILAL\\SQLEXPRESS; Database = EnterpriseResourcePlanningDB; Trusted_Connection = True;";


        private void btnDeleteProduct_Click(object sender, EventArgs e)
        {
            try
            {

                DialogResult resualt = MessageBox.Show("İşlemi Onayılıyor musunuz, onayladıktan sonraa ürün ve ürüne ait bütün faturalar silinecektir", "Onay", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

                if (resualt == DialogResult.OK)
                {

                    using (SqlConnection cnt = new SqlConnection(connstr))
                    {
                        cnt.Open();
                        string queryStr = "Delete from Tbl_Products where productId = @ProductId";
                        string queryDeleteBill = "Delete from Tbl_Bills where billProductId=@billProductId";

                        using (SqlCommand queryDelte = new SqlCommand(queryDeleteBill, cnt))
                        {
                            queryDelte.Parameters.AddWithValue("@billProductId", numericUpDownDeleteProductId.Value);
                            queryDelte.ExecuteNonQuery();
                        }

                        using (SqlCommand query = new SqlCommand(queryStr, cnt))
                        {
                            query.Parameters.AddWithValue("@ProductId", numericUpDownDeleteProductId.Value);
                            query.ExecuteNonQuery();
                        }

                        cnt.Close();
                        MessageBox.Show("Silme işlemi başarılı");
                        this.Hide();

                    }

                }
                else
                {
                    MessageBox.Show("İşlem iptal");
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Bir hata meydana geldi" + ex.Message);
            }

        }




    }
    }
