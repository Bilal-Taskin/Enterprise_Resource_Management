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

namespace Enterprise_Resource_Management.FormPages
{
	public partial class GiveTask: DevExpress.XtraEditors.XtraForm
	{
        SqlConnection cnt = new SqlConnection("Server = MILAL\\SQLEXPRESS; Database = EnterpriseResourcePlanningDB; Trusted_Connection = True;");
        public GiveTask()
		{
            InitializeComponent();
		}

        private void GiveTask_Load(object sender, EventArgs e)
        {
          
            cnt.Open();

            SqlDataAdapter da = new SqlDataAdapter("SELECT employeeId, employeUserName FROM Tbl_Employees where employeeStatusId = 1", cnt);
            DataTable dt = new DataTable();
            da.Fill(dt);

            // ComboBox'u temizle
            comboBoxEmployeeUserName.DataSource = null;
            comboBoxEmployeeUserName.Items.Clear();

            // ComboBox'a veri bağla
            comboBoxEmployeeUserName.DataSource = dt;
            comboBoxEmployeeUserName.DisplayMember = "employeUserName"; // Kullanıcıya görünen
            comboBoxEmployeeUserName.ValueMember = "employeeId";        // Veritabanına gönderilecek değer

            cnt.Close();
        }

        private void btnGiveTaskConfirm_Click(object sender, EventArgs e)
        {
            cnt.Open();
            SqlCommand query = new SqlCommand("Insert  into Tbl_Employee_Tasks (taskEmployeeId, taskHeader, taskDescription, taskSituation, taskStartDate, taskEndDate) VALUES (@taskEmployeeId,@taskHeader,@taskDescription,@taskSituation, @taskStartDate, @taskEndDay)", cnt);
            
            
            
           if(comboBoxEmployeeUserName.SelectedIndex != -1 && !string.IsNullOrWhiteSpace(textBoxGiveTaskTaskDescripton.Text)   && !string.IsNullOrWhiteSpace(textBoxGiveTaskTaskHeader.Text))
            {

            int selectedEmployeeId = Convert.ToInt32(comboBoxEmployeeUserName.SelectedValue);


            query.Parameters.AddWithValue("@taskEmployeeId", selectedEmployeeId);
            query.Parameters.AddWithValue("@taskHeader",textBoxGiveTaskTaskHeader.Text);
            query.Parameters.AddWithValue("@taskDescription", textBoxGiveTaskTaskDescripton.Text);
            query.Parameters.AddWithValue("@taskSituation",2);
            query.Parameters.AddWithValue("@taskStartDate", DateTime.Now);
            query.Parameters.AddWithValue("@taskEndDay", dateTimePickerTaskLastDay.Value);

            query.ExecuteNonQuery();
            MessageBox.Show("Task is added successfully");
                textBoxGiveTaskTaskDescripton.Text = "";
                comboBoxEmployeeUserName.SelectedIndex = -1;
                textBoxGiveTaskTaskHeader.Text = "";
                dateTimePickerTaskLastDay.Value = dateTimePickerTaskLastDay.MinDate;
            }
            else
            {
                MessageBox.Show("Please fill all of the areas");
                

            }
                cnt.Close();
            
            
            
        }

       
    }
}