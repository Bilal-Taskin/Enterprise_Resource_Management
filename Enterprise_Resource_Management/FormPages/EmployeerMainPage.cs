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
	public partial class EmployeerMainPage: DevExpress.XtraEditors.XtraForm
	{
         int employeeId;
        public EmployeerMainPage(int userId)
		{
            employeeId = userId;
            InitializeComponent();
		}
        SqlConnection cnt = new SqlConnection("Server = MILAL\\SQLEXPRESS; Database = EnterpriseResourcePlanningDB; Trusted_Connection = True;");
        
        private void EmployeerMainPage_Load(object sender, EventArgs e)
        {
            string query2 = "select t.taskId ,t.taskHeader ,t.taskDescription, t.taskStartDate, t.taskEndDate, s.taskSituationText  from Tbl_Employee_Tasks t inner join Tbl_TaskSituation s on t.taskSituation = s.taskSituationId where t.taskEmployeeId = @employeeId and t.taskSituation = 2";

            SqlCommand request2 = new SqlCommand(query2, cnt);
            request2.Parameters.AddWithValue("@employeeId",employeeId);

            flowLayoutPanelShowTasks.Controls.Clear();
            cnt.Open();
            SqlDataReader read2 = request2.ExecuteReader();

            while (read2.Read())
            {
                EmployeePageShowTasksUserController task = new EmployeePageShowTasksUserController();
                
                task.numericUpDownTaskID.Value = Convert.ToInt32( read2["taskId"]);
                task.lblTaskHeader.Text = read2["taskHeader"].ToString();
                task.lblTaskSituation.Text = read2["taskSituationText"].ToString();
                task.textBoxTaskDescription.Text = read2["taskDescription"].ToString();
                task.dateTimePickerTaskDeliveryDate.Value = Convert.ToDateTime(read2["taskStartDate"]);
                task.dateTimePickerTaskDeliveryDate.Value = Convert.ToDateTime(read2["taskEndDate"]);
                

                flowLayoutPanelShowTasks.Controls.Add(task);

            }

            read2.Close();

            cnt.Close();
        }

        private void btnSendMessage_Click(object sender, EventArgs e)
        {

            DialogResult resualt = MessageBox.Show("Mesajı göndermeyi onaylıyor musunu", "onaylama", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resualt == DialogResult.Yes)
            {
                if (!string.IsNullOrWhiteSpace(textBoxSendMessage.Text) && textBoxSendMessage.TextLength >= 30)
                {
                    cnt.Open();
                    SqlCommand request = new SqlCommand("insert into Tbl_Message (messageDescription,messageSenderId,messageSituationId) values (@messageDescription,@messageSenderId,2)", cnt);
                    request.Parameters.AddWithValue("@messageDescription", textBoxSendMessage.Text);
                    request.Parameters.AddWithValue("@messageSenderId", employeeId);
                    request.ExecuteNonQuery();
                    cnt.Close();
                    MessageBox.Show("Mesaj gönderildi");
                    textBoxSendMessage.Text = "";
                }
                else
                {
                    MessageBox.Show("Lütfen mesaj alanını doldurunuz ve en az 30 karakter olsun");
                }



               
            }
            else
            {
                MessageBox.Show("Mesaj gönderimi iptal");
                textBoxSendMessage.Text = "";
            }

            
        }
    }
}