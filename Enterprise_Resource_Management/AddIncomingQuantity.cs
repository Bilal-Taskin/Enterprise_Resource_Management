using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Enterprise_Resource_Management
{
    public class AddIncomingQuantity
    {  
        string selectedBillPath = null;
        
        SqlConnection cnt = new SqlConnection("Server = MILAL\\SQLEXPRESS; Database = EnterpriseResourcePlanningDB; Trusted_Connection = True;");


        public void AddİncomingQuantity(NumericUpDown a)
        {
            string query = "Update Tbl_Products set productAmount = productAmount + @IncomingQuantity where productId=@productId ";
            try
            {
                
                if (selectedBillPath != null) { }

                DialogResult resualt = MessageBox.Show("Ekleme işlemini onaylıyor musunuz", "Onaylama", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (resualt == DialogResult.Yes)
                {
                    using (SqlCommand add = new SqlCommand(query, cnt))
                    {
                        cnt.Open();
                        add.Parameters.AddWithValue("@productId", Convert.ToInt32(a.Value));
                        add.Parameters.AddWithValue("@IncomingQuantity", a.Value);
                        add.ExecuteNonQuery();
                        cnt.Close();
                        MessageBox.Show("Başarıyla eklendi");
                    }
                }
                else
                {
                    MessageBox.Show("Ekleme işlemi iptal edildi");
                }
            }
            catch
            {
                MessageBox.Show("hata meydana geldi");
            }


        }



    }
}
