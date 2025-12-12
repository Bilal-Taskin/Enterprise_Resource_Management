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
	public partial class ShowSpecialManagerPassword: DevExpress.XtraEditors.XtraForm
	{
        public ShowSpecialManagerPassword()
		{
            InitializeComponent();
		}
        SqlConnection cnt = new SqlConnection("Server = MILAL\\SQLEXPRESS; Database = EnterpriseResourcePlanningDB; Trusted_Connection = True;");
        private void ShowManagerID_Load(object sender, EventArgs e)
        {
            cnt.Open();

            string sorgu = "Select  passwordId, password from Tbl_ManagerPassword";
            SqlCommand query = new SqlCommand(sorgu, cnt);
            SqlDataAdapter adptr = new SqlDataAdapter(query);
            DataTable tbl = new DataTable();
            adptr.Fill(tbl);
            dataGridViewManagerPassword.DataSource = tbl;

            cnt.Close();
        }
    }
}