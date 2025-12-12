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
	public partial class ShowComplatedMeet: DevExpress.XtraEditors.XtraForm
	{
      

         SqlConnection cnt = new SqlConnection("Server = MILAL\\SQLEXPRESS; Database = EnterpriseResourcePlanningDB; Trusted_Connection = True;");

        public ShowComplatedMeet()
		{
            InitializeComponent();
		}

        private void ShowComplatedMeet_Load(object sender, EventArgs e)
        {
            cnt.Open();

            SqlCommand rooms = new SqlCommand("select meetDate from Tbl_MeetInfos where meetSituation = 1 order by meetDate DESC", cnt);
            SqlDataReader read1 = rooms.ExecuteReader();


            comboBoxMeetDates.Items.Clear();


            while (read1.Read())
            {

                var item = read1["meetDate"].ToString();

                if (!string.IsNullOrWhiteSpace(item))
                {

                    comboBoxMeetDates.Items.Add(item);

                }
            }
            cnt.Close();
        }

        private void comboBoxMeetDates_SelectedIndexChanged(object sender, EventArgs e)
        {
            cnt.Open();
            SqlCommand requets = new SqlCommand("select p.meetParticipant, p.meetCaption, p.meetNotes ,p.meetDescription, p.meetOwner, c.roomName from Tbl_MeetInfos p inner join Tbl_MeetRooms c on p.meetRoomId = c.roomId where p.meetDate = @meetDate ", cnt);
            requets.Parameters.AddWithValue("@meetDate",comboBoxMeetDates.SelectedItem);

            SqlDataReader read = requets.ExecuteReader();

            read.Read();
            textBoxMeetCaption.Text = read["meetCaption"].ToString();
            textBoxMeetDescription.Text = read["meetDescription"].ToString();
            textBoxMeetNotes.Text = read["meetNotes"].ToString();
            textBoxMeetOwner.Text = read["meetOwner"].ToString();
            textBoxMeetRoom.Text = read["roomName"].ToString();
            textBoxParticiband.Text = read["meetParticipant"].ToString();
            read.Close();
            cnt.Close();


        }
    }
}