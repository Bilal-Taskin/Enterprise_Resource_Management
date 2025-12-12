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
	public partial class ShowMessage: DevExpress.XtraEditors.XtraForm
	{
        public ShowMessage()
		{
            InitializeComponent();
		}
        SqlConnection cnt = new SqlConnection("Server = MILAL\\SQLEXPRESS; Database = EnterpriseResourcePlanningDB; Trusted_Connection = True");
        private void ShowMessage_Load(object sender, EventArgs e)
        {
            string query = "select m.messageId ,m.messageDescription, e.employeUserName, e.employeSurname from Tbl_Message m inner join Tbl_Employees e on m.messageSenderId = e.employeeId where m.messageSituationId=2";

            SqlCommand request2 = new SqlCommand(query, cnt);

            flowLayoutPanelListMessage.Controls.Clear();
            cnt.Open();
            SqlDataReader read2 = request2.ExecuteReader();

            while (read2.Read())
            {
                MessagesCardUSerController meessage = new MessagesCardUSerController();

                string nameSurname = read2["employeUserName"].ToString() + " " +read2["employeSurname"].ToString();

                meessage.textBoxMessageDescription.Text = read2["messageDescription"].ToString();
                meessage.numericUpDownMessageId.Value = (int)read2["messageId"];
                meessage.lblMessageSenderName.Text = nameSurname;

                flowLayoutPanelListMessage.Controls.Add(meessage);

            }

            read2.Close();

            cnt.Close();
        }
    }
}