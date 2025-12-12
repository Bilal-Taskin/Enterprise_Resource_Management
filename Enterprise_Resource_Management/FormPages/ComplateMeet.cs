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
	public partial class ComplateMeet: DevExpress.XtraEditors.XtraForm
	{
        public ComplateMeet()
		{
            InitializeComponent();
		}
        SqlConnection cnt = new SqlConnection("Server = MILAL\\SQLEXPRESS; Database = EnterpriseResourcePlanningDB; Trusted_Connection = True;");
        private void ComplateMeet_Load(object sender, EventArgs e)
        {
            string query2 = "select p.meetId,p.meetCaption, p.meetDate, p.meetCreateDate,p.meetParticipant ,p.meetDescription, p.meetOwner, c.roomName from Tbl_MeetInfos p inner join Tbl_MeetRooms c on p.meetRoomId = c.roomId where p.meetSituation = 2  and GETDATE() > p.meetDate order by meetDate DESC";

            SqlCommand request2 = new SqlCommand(query2, cnt);

            flowLayoutPanelComplateMeet.Controls.Clear();
            cnt.Open();
            SqlDataReader read2 = request2.ExecuteReader();

            while (read2.Read())
            {
                ComplateMeetUserControl meet2 = new ComplateMeetUserControl();
                
                meet2.numericUpDownMeetId.Value = Convert.ToInt32(read2["meetId"]);
                meet2.lblMeetCaption.Text = read2["meetCaption"].ToString();
                meet2.lblowner.Text = read2["meetOwner"].ToString();
                meet2.dateTimePickerMeetDate.Value = Convert.ToDateTime(read2["meetDate"]);
                meet2.dateTimePickerMeetCreateDate.Value = Convert.ToDateTime(read2["meetCreateDate"]);
                meet2.lblMeetRoom.Text = (read2["roomName"].ToString());
                meet2.textBoxMeetDescription.Text = read2["meetDescription"].ToString();
                meet2.textBoxMeetParticipant.Text = read2["meetParticipant"].ToString();

                flowLayoutPanelComplateMeet.Controls.Add(meet2);

            }

            read2.Close();

            cnt.Close();
        }
    }
}