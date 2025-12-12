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
	public partial class ShowBill: DevExpress.XtraEditors.XtraForm
	{
        public ShowBill()
		{
            InitializeComponent();
		}
        SqlConnection cnt = new SqlConnection("Server = MILAL\\SQLEXPRESS; Database = EnterpriseResourcePlanningDB; Trusted_Connection = True");

        private void ShowBill_Load(object sender, EventArgs e)
        {
            cnt.Open();

            SqlCommand categories = new SqlCommand("select billCategoryName from Tbl_BillCategory  ", cnt);
            SqlDataReader read = categories.ExecuteReader();


            comboBoxShowBillCategory.Items.Clear();


            while (read.Read())
            {

                var item = read["billCategoryName"].ToString();

                if (!string.IsNullOrWhiteSpace(item))
                {

                    comboBoxShowBillCategory.Items.Add(item);

                }
            }
            read.Close();
            cnt.Close();
        }

        private void comboBoxShowBillCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            SqlCommand bllName = new SqlCommand("SELECT billName FROM Tbl_Bills WHERE billCategoriesId = (SELECT billCategoryId FROM Tbl_BillCategory WHERE billCategoryName = @billCategoryName )", cnt);

            bllName.Parameters.AddWithValue("@billCategoryName", comboBoxShowBillCategory.SelectedItem);
            cnt.Open();

            SqlDataReader read2 = bllName.ExecuteReader();
            comboBoxShowBillName.Items.Clear();


            while (read2.Read())
            {
                var billName = read2["billName"].ToString();
                if (!string.IsNullOrWhiteSpace(billName))
                {
                    comboBoxShowBillName.Items.Add(billName);
                }
            }
            read2.Close();
            cnt.Close();
            comboBoxShowBillName.Enabled = true;
            
            if(comboBoxShowBillCategory.SelectedItem.ToString() == "Products")
            { 
            lblProductOfBill.Visible = true;
            lblProductOfBills.Visible = true;
            }
            else
            {
                lblProductOfBill.Visible = false;
                lblProductOfBills.Visible = false;
            }


        }

        private void comboBoxShowBillName_SelectedIndexChanged(object sender, EventArgs e)
        {
            string query1 = "select billFile from Tbl_Bills where billName = @billName";
            string query2 = "SELECT b.billName, b.billDescription ,b.billCutOffDate, p.productName FROM Tbl_Bills b LEFT JOIN Tbl_Products p ON b.billProductId = p.productId WHERE b.billName = @billname";

           

            cnt.Open();
            
            SqlCommand request1 = new SqlCommand(query1, cnt);
            SqlCommand request2 = new SqlCommand(query2, cnt);
            ;
            
            request1.Parameters.AddWithValue("@billName", comboBoxShowBillName.SelectedItem);
            request2.Parameters.AddWithValue("@billname",comboBoxShowBillName.SelectedItem);
            

            
            
            SqlDataReader read1 = request1.ExecuteReader();
            read1.Read();
            pdfViewerShowBill.DocumentFilePath = read1["billFile"].ToString();
            read1.Close();

            SqlDataReader read2 = request2.ExecuteReader();
            read2.Read();

            if (comboBoxShowBillCategory.SelectedItem.ToString() == "Products" )
            {
                lblProductOfBill.Text = read2["productName"].ToString();
            }

            textBoxBillDescription.Text = read2["billDescription"].ToString();
            lblBillName.Text = read2["billName"].ToString();
            dateTimePicker1.Value = Convert.ToDateTime(read2["billCutOffDate"]);



            read2.Close();
            cnt.Close();
        }

       
    }
}