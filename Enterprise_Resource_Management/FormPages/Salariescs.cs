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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Diagnostics.Eventing.Reader;

namespace Enterprise_Resource_Management.FormPages
{
    public partial class Salariescs : DevExpress.XtraEditors.XtraForm
    {
        public Salariescs()
        {
            InitializeComponent();
        }
        SqlConnection cnt = new SqlConnection("Server = MILAL\\SQLEXPRESS; Database = EnterpriseResourcePlanningDB; Trusted_Connection = True;");

       
        public void LoadGrid()
        {
            cnt.Open();

            string sorgu = "Select  employeeId, employeName, employeSurname, employeeSalary, employeGender, employePhoneNumber from Tbl_Employees";
            SqlCommand query = new SqlCommand(sorgu, cnt);
            SqlDataAdapter adptr = new SqlDataAdapter(query);
            DataTable tbl = new DataTable();
            adptr.Fill(tbl);
            dataGridViewSalryInfo.DataSource = tbl;

            cnt.Close();
        }
        
        private void Salariescs_Load(object sender, EventArgs e)
        {
            LoadGrid();

           
            cnt.Open();
            SqlCommand rooms = new SqlCommand("select employeUserName from Tbl_Employees where employeeStatusId = 1 ", cnt);
            SqlDataReader read1 = rooms.ExecuteReader();


            comboBoxEmployeeName.Items.Clear();


            while (read1.Read())
            {

                var item = read1["employeUserName"].ToString();

                if (!string.IsNullOrWhiteSpace(item))
                {

                    comboBoxEmployeeName.Items.Add(item);

                }
            }
            read1.Close();

            cnt.Close();

        }

        private void comboBoxEmployeeName_SelectedIndexChanged(object sender, EventArgs e)
        {

            cnt.Open();

            string query = "SELECT employeeSalary FROM Tbl_Employees WHERE employeUserName = @employeUserName";

            SqlCommand cmd = new SqlCommand(query, cnt);
           

                cmd.Parameters.AddWithValue("@employeUserName", comboBoxEmployeeName.SelectedItem);
                SqlDataReader read = cmd.ExecuteReader();
                read.Read();
                numericUpDownCurretnSalary.Value = Convert.ToInt32(read["employeeSalary"]);
                read.Close();


                cnt.Close();


           }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Maaş güncellem işllemini onaylıyor musunu?", "Onaylama", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes) { 
            cnt.Open();
            SqlCommand updateSalary = new SqlCommand("update  Tbl_Employees set employeeSalary = @employeeSalary where employeUserName = @employeUserName and employeeStatusId=1", cnt);
            updateSalary.Parameters.AddWithValue("@employeeSalary", numericUpDownUpdateSalary.Value);
            updateSalary.Parameters.AddWithValue("@employeUserName", comboBoxEmployeeName.SelectedItem);
            updateSalary.ExecuteNonQuery();
            cnt.Close();
                MessageBox.Show("Güncelleme işlemi yapıldı");
                LoadGrid();
            }
            else
            {
                MessageBox.Show("Güncelleme işlemi iptal");
            }
        }
    }

    }

