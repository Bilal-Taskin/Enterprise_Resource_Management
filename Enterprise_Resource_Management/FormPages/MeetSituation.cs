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
using DevExpress.Utils.Extensions;

namespace Enterprise_Resource_Management.FormPages
{
	public partial class MeetSituation: DevExpress.XtraEditors.XtraForm
	{
        public MeetSituation()
		{
            InitializeComponent();
		}
        
        SqlConnection cnt = new SqlConnection("Server = MILAL\\SQLEXPRESS; Database = EnterpriseResourcePlanningDB; Trusted_Connection = True;");

        private void MeetSituation_Load(object sender, EventArgs e)
        {
            cnt.Open();
            string query1 = "select p.meetCaption, p.meetDate, p.meetCreateDate,p.meetParticipant ,p.meetDescription, p.meetOwner, c.roomName from Tbl_MeetInfos p inner join Tbl_MeetRooms c on p.meetRoomId = c.roomId where p.meetSituation = 2  and GETDATE() < p.meetDate order by meetDate ASC";

            SqlCommand request1 = new SqlCommand(query1, cnt);
            
               
                
               

                FlowLayoutWaitingMeet.Controls.Clear();

                SqlDataReader read = request1.ExecuteReader();

                while (read.Read())
                {
                   
                    MeetSituationUserController meet = new MeetSituationUserController();
                    meet.lblMeetCaption.Text = read["meetCaption"].ToString();
                    meet.lblowner.Text = read["meetOwner"].ToString();
                    meet.dateTimePickerMeetDate.Value= Convert.ToDateTime(read["meetDate"]);
                    meet.dateTimePickerMeetCreateDate.Value = Convert.ToDateTime(read["meetCreateDate"]);
                    meet.lblMeetRoom.Text = (read["roomName"].ToString());
                    meet.textBoxMeetDescription.Text = read["meetDescription"].ToString();
                    meet.textBoxMeetParticipant.Text = read["meetParticipant"].ToString();

                    FlowLayoutWaitingMeet.Controls.Add(meet);
                
                }
                
            read.Close();

            /////////////////////////////////////////////////////////////////
    
            
            string query2 = "select p.meetCaption, p.meetDate, p.meetCreateDate,p.meetParticipant ,p.meetDescription, p.meetOwner, c.roomName from Tbl_MeetInfos p inner join Tbl_MeetRooms c on p.meetRoomId = c.roomId where p.meetSituation = 2  and GETDATE() > p.meetDate order by meetDate DESC";

            SqlCommand request2 = new SqlCommand(query2, cnt);

            flowLayoutPanelMissMeet.Controls.Clear();

            SqlDataReader read2 = request2.ExecuteReader();

            while (read2.Read())
            {
                MeetSituationUserController meet2 = new MeetSituationUserController();
                meet2.lblMeetCaption.Text = read2["meetCaption"].ToString();
                meet2.lblowner.Text = read2["meetOwner"].ToString();
                meet2.dateTimePickerMeetDate.Value = Convert.ToDateTime(read2["meetDate"]);
                meet2.dateTimePickerMeetCreateDate.Value = Convert.ToDateTime(read2["meetCreateDate"]);
                meet2.lblMeetRoom.Text = (read2["roomName"].ToString());
                meet2.textBoxMeetDescription.Text = read2["meetDescription"].ToString();
                meet2.textBoxMeetParticipant.Text = read2["meetParticipant"].ToString();

                flowLayoutPanelMissMeet.Controls.Add(meet2);

            }

            read2.Close(); 

            cnt.Close();
        } 
      }
    }
