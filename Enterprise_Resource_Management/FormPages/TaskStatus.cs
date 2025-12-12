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
	public partial class TaskStatus: DevExpress.XtraEditors.XtraForm
	{
        SqlConnection cnt = new SqlConnection("Server = MILAL\\SQLEXPRESS; Database = EnterpriseResourcePlanningDB; Trusted_Connection = True;");
        public TaskStatus()
		{
            InitializeComponent();
		}

        private void TaskStatus_Load(object sender, EventArgs e)
        {
            flowLayoutPanelTaskSituation.Controls.Clear();

               


            cnt.Open();
            string query= "Select t.taskId, t.taskHeader, t.taskDescription, t.taskStartDate, t.taskEndDate, t.taskSituation, e.employeName, e.employeSurname From   Tbl_Employee_Tasks t Inner Join  Tbl_Employees e ON t.taskEmployeeId = e.employeeId ORDER BY t.taskStartDate DESC";
            
            SqlCommand listing = new SqlCommand(query, cnt);
            SqlDataReader read = listing.ExecuteReader();

            while (read.Read() )
            {
                
                
                    
                TaskSitutaitons tskstitn = new TaskSitutaitons();
                
                
                tskstitn.lblTaskHeader.Text = read["taskHeader"].ToString();
                tskstitn.lblResponsibleEmployee.Text = read["employeName"].ToString() + " " + read["employeSurname"].ToString(); 
                tskstitn.dateTimePickerTaskDeliveryDate.Value= Convert.ToDateTime(read["taskStartDate"]) ;
                tskstitn.dateTimePickerTaskLastDay.Value = Convert.ToDateTime(read["taskEndDate"]);
                tskstitn.memoEditTaskDescription.Text = read["taskDescription"].ToString();
                
                var situation = Convert.ToInt32( read["taskSituation"]);

                if (situation == 1)
                {
                    tskstitn.lblTaskSituation.Text ="yapıldı";
                }
                else
                {
                    tskstitn.lblTaskSituation.Text = "yapılıyor";
                }

                flowLayoutPanelTaskSituation.Controls.Add(tskstitn);

            } 
            cnt.Close();
        
        }

        private void btnGetSpecificEmployee_Click(object sender, EventArgs e)
        {
            cnt.Open();
            string query2 = "SELECT  t.taskId, t.taskDescription, t.taskHeader, t.taskStartDate, t.taskEndDate, t.taskSituation   FROM Tbl_Employee_Tasks t INNER JOIN tbl_Employees E ON t.taskEmployeeId = E.employeeId WHERE E.employeName = @employeName AND E.employeSurname = @employeeSurname ORDER BY t.taskStartDate DESC";
            
            SqlCommand getSpecificEmployeeTask = new SqlCommand(query2, cnt);
            
            getSpecificEmployeeTask.Parameters.AddWithValue("@employeName", textBoxSpecificEmployeeName.Text.ToLower());
            getSpecificEmployeeTask.Parameters.AddWithValue("@employeeSurname", textBoxSpecificEmployeeSurname.Text.ToLower());

            SqlDataReader read = getSpecificEmployeeTask.ExecuteReader();

            while (read.Read())
            {
                SpecificPersonelTasks specificEmployee = new SpecificPersonelTasks();
               

                specificEmployee.lblSpecificEmployeeHeader.Text = read["taskHeader"].ToString();
                specificEmployee.dateTimePickerTaskSpecificEmployeeLastDay.Value = Convert.ToDateTime(read["taskEndDate"]);
                specificEmployee.dateTimePickerTaskSpesificEmployeeStartDate.Value = Convert.ToDateTime(read["taskStartDate"]);
                specificEmployee.memoEditSpesificEmployeeTaskDescription.Text = read["taskDescription"].ToString();


                var situation = Convert.ToInt32( read["taskSituation"]);

                if (situation == 1)
                {
                   specificEmployee.lblSpecificEmployeeSituation.Text = "yapıldı";
                }
                else
                {
                    specificEmployee.lblSpecificEmployeeSituation.Text = "yapılıyor";
                }
                flowLayoutPanelGetSpecificEmployeeTask.Controls.Add(specificEmployee);
            }
            cnt.Close();
        }

        
    }
}