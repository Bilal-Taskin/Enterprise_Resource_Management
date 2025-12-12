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
using DevExpress.Pdf.Xmp;

namespace Enterprise_Resource_Management.FormPages
{
	public partial class DeleteBill: DevExpress.XtraEditors.XtraForm
	{
        public DeleteBill()
		{
            InitializeComponent();
		}
        SqlConnection cnt = new SqlConnection("Server = MILAL\\SQLEXPRESS; Database = EnterpriseResourcePlanningDB; Trusted_Connection = True;");

        private void DeleteBill_Load(object sender, EventArgs e)
        {
            cnt.Open();

            SqlCommand categories = new SqlCommand("select billCategoryName from Tbl_BillCategory ", cnt);
            SqlDataReader read = categories.ExecuteReader();


            comboBoxDeleteBillCategory.Items.Clear();


            while (read.Read())
            {

                var item = read["billCategoryName"].ToString();

                if (!string.IsNullOrWhiteSpace(item))
                {

                    comboBoxDeleteBillCategory.Items.Add(item);

                }
            }
            read.Close();
            cnt.Close();
        }

        private void comboBoxDeleteBillCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            SqlCommand bllName = new SqlCommand("SELECT billName FROM Tbl_Bills WHERE billCategoriesId = (SELECT billCategoryId FROM Tbl_BillCategory WHERE billCategoryName = @billCategoryName)", cnt);

            bllName.Parameters.AddWithValue("@billCategoryName", comboBoxDeleteBillCategory.SelectedItem);
            cnt.Open();

            SqlDataReader read2 = bllName.ExecuteReader();
            comboBoxDeleteBillName.Items.Clear();


            while (read2.Read())
            {
                var billName = read2["billName"].ToString();
                if (!string.IsNullOrWhiteSpace(billName))
                {
                    comboBoxDeleteBillName.Items.Add(billName);
                }
            }
            read2.Close();
            cnt.Close();
            comboBoxDeleteBillName.Enabled = true;
        }

        private void btnDeleteBillShow_Click(object sender, EventArgs e)
        {
            if(comboBoxDeleteBillCategory.SelectedIndex != -1 && comboBoxDeleteBillName.SelectedIndex != -1) { 
            string query = "select billFile from Tbl_Bills where billName = @billName";
            cnt.Open();
            SqlCommand request = new SqlCommand(query,cnt);
            request.Parameters.AddWithValue("@billName",comboBoxDeleteBillName.SelectedItem);
            SqlDataReader read = request.ExecuteReader();

            
            read.Read();
            pdfViewerDeleteBill.DocumentFilePath = read["billFile"].ToString();
            read.Close();
            cnt.Close();
            btnDelteBill.Enabled = true;
                btnDelteBill.BackColor = Color.Red;
            }
            else
            {
                MessageBox.Show("Please choose bill categorie and name");
                cnt.Close();
            }
        }

        private void btnDelteBill_Click(object sender, EventArgs e)
        {
            DialogResult resualt =  MessageBox.Show("Are you sure to delete this bill","Confirm",MessageBoxButtons.YesNo,MessageBoxIcon.Question);
            if(resualt == DialogResult.Yes)
            {
                using (SqlCommand request = new SqlCommand("Delete from Tbl_Bills where billName = @billName", cnt))
                {
                    cnt.Open();
                    request.Parameters.AddWithValue("@billName",comboBoxDeleteBillName.SelectedItem);
                    request.ExecuteNonQuery();
                    cnt.Close();
                   
                    btnDelteBill.Enabled = false;
                    btnDelteBill.BackColor = Color.Silver;
                    pdfViewerDeleteBill.DocumentFilePath = pdfViewerDeleteBill.DefaultDocumentDirectory;
                }
                MessageBox.Show("Deletion operation completed");
            }
            else
            {
                MessageBox.Show("Deleting operaiton canceled");
            }
        }
    }
}