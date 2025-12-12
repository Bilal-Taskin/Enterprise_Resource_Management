using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using System.Data.SqlClient;

namespace Enterprise_Resource_Management.FormPages
{
	public partial class EmployeePageShowTasksUserController: DevExpress.XtraEditors.XtraUserControl
	{
        public EmployeePageShowTasksUserController()
		{
            InitializeComponent();
		}
        SqlConnection cnt = new SqlConnection("Server = MILAL\\SQLEXPRESS; Database = EnterpriseResourcePlanningDB; Trusted_Connection = True;");
        private void btnComplated_Click(object sender, EventArgs e)
        {
            cnt.Open();
            SqlCommand signRead = new SqlCommand("UPDATE Tbl_Employee_Tasks SET taskSituation = 1 where taskId = @taskId", cnt);
            signRead.Parameters.AddWithValue("@taskId",numericUpDownTaskID.Value);
            signRead.ExecuteNonQuery();
            cnt.Close();
            MessageBox.Show("Görev yapıldı olarak işaretlendi");
            this.Hide();
        }
    }
}
