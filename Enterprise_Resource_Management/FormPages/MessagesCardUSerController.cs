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
	public partial class MessagesCardUSerController: DevExpress.XtraEditors.XtraUserControl
	{
        SqlConnection cnt = new SqlConnection("Server = MILAL\\SQLEXPRESS; Database = EnterpriseResourcePlanningDB; Trusted_Connection = True");
        public MessagesCardUSerController()
		{
            InitializeComponent();
		}

        private void buttonRead_Click(object sender, EventArgs e)
        {
            cnt.Open();
            SqlCommand request = new SqlCommand("update Tbl_Message set messageSituationId = 1 where messageId = @messageId", cnt);
            request.Parameters.AddWithValue("@messageId",numericUpDownMessageId.Value);
            request.ExecuteNonQuery();
            cnt.Close();
            MessageBox.Show("Messaj okunudu olarak işaretlendi");
            this.Hide();
        }
    }
}
